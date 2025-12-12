//! High-level monitor control interface

use crate::device::HidDevice;
use crate::error::{MonitorError, Result};
use crate::features::{
    DecodedValue, Encoding, FEATURE_GROUPS, FEATURE_REGISTRY, FeatureCode, FeatureValue,
    SubFeature,
};
use crate::monitor::{DeviceInfo, MonitorConfig};
use crate::protocol::Response;
use crate::types::DeviceIndex;
use parking_lot::Mutex;
use std::sync::Arc;

/// High-level monitor control interface
///
/// Provides validated GET/SET operations with automatic response parsing
pub struct Monitor {
    device: Arc<Mutex<HidDevice>>,
    info: DeviceInfo,
    config: MonitorConfig,
}

impl Monitor {
    /// Open monitor by index (0-based)
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::types::DeviceIndex;
    /// let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// println!("Monitor: {}", monitor.info());
    /// ```
    pub fn open(index: DeviceIndex) -> Result<Self> {
        tracing::debug!(index = *index, "Opening monitor");
        let start = std::time::Instant::now();

        let devices = HidDevice::enumerate()?;

        let device_info = devices.get(*index).ok_or(MonitorError::DeviceNotFound {
            vid: crate::types::VendorId::new(0x1462),
            pid: crate::types::ProductId::new(0x3FA4),
        })?;

        // Open the device
        let device = HidDevice::open(device_info.vendor_id(), device_info.product_id())?;
        let device = Arc::new(Mutex::new(device));

        // Query device info
        let info = Self::query_device_info(&device)?;

        // Load config
        let config = MonitorConfig::load(info.usb_pid, info.model_id).ok_or(
            MonitorError::UnsupportedMonitor {
                vid: info.usb_vid,
                pid: info.usb_pid,
                model: info.model_id,
            },
        )?;

        let elapsed_ms = start.elapsed().as_millis();
        tracing::info!(
            monitor = %info,
            elapsed_ms = elapsed_ms,
            "Monitor opened"
        );

        Ok(Self {
            device,
            info,
            config,
        })
    }

    /// Query device identification info via HID
    fn query_device_info(device: &Arc<Mutex<HidDevice>>) -> Result<DeviceInfo> {
        let dev = device.lock();

        // Get USB device info
        let usb_info = dev.device_info()?;

        // Get power status (0x100) - historically misnamed as "model_id"
        // TODO: This value (typically 1 = on) is stored as model_id but doesn't
        // identify the monitor model. USB PID is the actual identifier.
        // Consider removing this field or renaming to power_status.
        let model_response = dev.get_feature(FeatureCode::POWER_STATUS)?;
        let model_id =
            Response::parse(&model_response)?
                .value()
                .ok_or(MonitorError::ProtocolError(
                    "Expected value response".into(),
                ))?;

        // Get UART version (string response)
        let uart_response = dev.get_feature(FeatureCode::UART_VERSION)?;
        let uart_str = parse_string_response(&uart_response)?;

        // Get firmware version
        let fw_response = dev.get_feature(FeatureCode::FW_VERSION)?;
        let fw_version =
            Response::parse(&fw_response)?
                .value()
                .ok_or(MonitorError::ProtocolError(
                    "Expected value response".into(),
                ))?;

        tracing::debug!(
            "Device info: model=0x{:04X}, uart={}, fw={}",
            model_id,
            uart_str,
            fw_version
        );

        Ok(DeviceInfo::new(
            usb_info,
            crate::types::ModelId::new(model_id),
            uart_str,
            crate::types::FirmwareVersion::new(fw_version),
        ))
    }

    /// Get device information
    pub fn info(&self) -> &DeviceInfo {
        &self.info
    }

    /// Get monitor configuration
    pub fn config(&self) -> &MonitorConfig {
        &self.config
    }

    /// Get feature value by code
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// let brightness = monitor.get_feature(FeatureCode::BRIGHTNESS).unwrap();
    /// println!("Brightness: {}", brightness);
    /// ```
    pub fn get_feature(&self, code: FeatureCode) -> Result<u16> {
        let feature_name = FEATURE_REGISTRY
            .get(&code)
            .map(|f| f.name)
            .unwrap_or("unknown");

        tracing::debug!(feature = %code, name = feature_name, "Reading feature");
        let start = std::time::Instant::now();

        let dev = self.device.lock();
        let response = dev.get_feature(code)?;
        let parsed = Response::parse(&response)?;

        let elapsed_ms = start.elapsed().as_millis();

        match parsed {
            Response::Value { value, .. } => {
                tracing::info!(feature = %code, name = feature_name, value = value, elapsed_ms = elapsed_ms, "Feature read");
                Ok(value)
            }
            Response::StringValue { value, .. } => {
                // Some features return string identifiers that should be preserved
                // Display controller returns "V59" which is a model identifier
                let is_string_identifier = code == FeatureCode::DISPLAY_CONTROLLER_ID;

                if is_string_identifier {
                    // For string identifiers, try to parse as-is first, then without prefix
                    // This preserves "V59" as 59 for backward compatibility but logs the full string
                    let cleaned = value.trim_start_matches('V').trim_start_matches('H');
                    match cleaned.parse::<u16>() {
                        Ok(v) => {
                            tracing::info!(feature = %code, name = feature_name, value = v, string_id = %value, elapsed_ms = elapsed_ms, "Feature read (string identifier)");
                            Ok(v)
                        }
                        Err(_) => {
                            tracing::error!(feature = %code, name = feature_name, value = %value, elapsed_ms = elapsed_ms, "Non-numeric string identifier");
                            Err(MonitorError::ProtocolError(format!(
                                "Feature {} returned non-numeric string: {}",
                                code, value
                            )))
                        }
                    }
                } else {
                    // Try to parse string as number, stripping common prefixes
                    let cleaned = value.trim_start_matches('V').trim_start_matches('H');
                    match cleaned.parse::<u16>() {
                        Ok(v) => {
                            tracing::info!(feature = %code, name = feature_name, value = v, string = %value, elapsed_ms = elapsed_ms, "Feature read (string)");
                            Ok(v)
                        }
                        Err(_) => {
                            tracing::error!(feature = %code, name = feature_name, value = %value, elapsed_ms = elapsed_ms, "Non-numeric value");
                            Err(MonitorError::ProtocolError(format!(
                                "Feature {} returned non-numeric value: {}",
                                code, value
                            )))
                        }
                    }
                }
            }
            Response::NotSupported => {
                tracing::warn!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Feature not supported");
                Err(MonitorError::UnsupportedFeature(code.to_string()))
            }
            _ => {
                tracing::error!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Unexpected response type");
                Err(MonitorError::ProtocolError(
                    "Expected value response".into(),
                ))
            }
        }
    }

    /// Get raw feature response bytes (for debugging/testing)
    ///
    /// **WARNING:** This bypasses all parsing and validation. Use only for
    /// debugging unknown features. The returned bytes include the full USB
    /// HID response.
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// let raw = monitor.get_feature_raw(FeatureCode::BRIGHTNESS).unwrap();
    /// println!("Raw bytes: {:?}", raw);
    /// ```
    pub fn get_feature_raw(&self, code: FeatureCode) -> Result<Vec<u8>> {
        tracing::debug!(feature = %code, "Reading RAW feature bytes");

        let dev = self.device.lock();
        let response = dev.get_feature(code)?;

        Ok(response.to_vec())
    }

    /// Get raw feature response bytes with custom timeout
    ///
    /// Like `get_feature_raw`, but allows specifying a custom read timeout.
    /// Useful for scanning where faster timeouts may be desired.
    pub fn get_feature_raw_with_timeout(
        &self,
        code: FeatureCode,
        timeout: std::time::Duration,
    ) -> Result<Vec<u8>> {
        tracing::debug!(feature = %code, timeout_ms = timeout.as_millis(), "Reading RAW feature bytes");

        let dev = self.device.lock();
        let response = dev.get_feature_with_timeout(code, timeout)?;

        Ok(response.to_vec())
    }

    /// Get feature with encoding-aware decoding
    ///
    /// This method uses the feature's wire encoding from the registry to properly
    /// decode the response. Returns a `DecodedValue` which can be an integer,
    /// string, triple, or raw bytes depending on the encoding.
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::features::{FeatureCode, DecodedValue};
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// let (value, raw) = monitor.get_feature_decoded(FeatureCode::BRIGHTNESS).unwrap();
    /// match value {
    ///     DecodedValue::Integer(v) => println!("Brightness: {}", v),
    ///     _ => println!("Unexpected value type"),
    /// }
    /// ```
    pub fn get_feature_decoded(&self, code: FeatureCode) -> Result<(DecodedValue, Vec<u8>)> {
        let feature = FEATURE_REGISTRY.get(&code);
        let feature_name = feature.map(|f| f.name).unwrap_or("unknown");
        let encoding = feature.map(|f| f.encoding).unwrap_or(Encoding::RawBytes);

        tracing::debug!(feature = %code, name = feature_name, encoding = ?encoding, "Reading feature (encoded)");
        let start = std::time::Instant::now();

        let dev = self.device.lock();
        let response = dev.get_feature(code)?;
        let parsed = Response::parse_with_encoding(&response, encoding)?;

        let elapsed_ms = start.elapsed().as_millis();

        match parsed {
            Response::DecodedValue { value, raw, .. } => {
                tracing::info!(
                    feature = %code,
                    name = feature_name,
                    value = ?value,
                    encoding = ?encoding,
                    elapsed_ms = elapsed_ms,
                    "Feature read (decoded)"
                );
                Ok((value, raw))
            }
            Response::NotSupported => {
                tracing::warn!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Feature not supported");
                Err(MonitorError::UnsupportedFeature(code.to_string()))
            }
            _ => {
                tracing::error!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Unexpected response type");
                Err(MonitorError::ProtocolError(
                    "Expected DecodedValue response".into(),
                ))
            }
        }
    }

    /// Get feature by name with encoding-aware decoding
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::features::DecodedValue;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// let (value, _raw) = monitor.get_feature_decoded_by_name("brightness").unwrap();
    /// if let DecodedValue::Integer(v) = value {
    ///     println!("Brightness: {}", v);
    /// }
    /// ```
    pub fn get_feature_decoded_by_name(&self, name: &str) -> Result<(DecodedValue, Vec<u8>)> {
        let feature = FEATURE_REGISTRY
            .get_by_name(name)
            .ok_or_else(|| MonitorError::UnsupportedFeature(name.to_string()))?;

        self.get_feature_decoded(feature.code)
    }

    /// Set feature value by code (with validation)
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// monitor.set_feature(FeatureCode::BRIGHTNESS, 75).unwrap();
    /// ```
    pub fn set_feature(&self, code: FeatureCode, value: u16) -> Result<()> {
        let feature_name = FEATURE_REGISTRY
            .get(&code)
            .map(|f| f.name)
            .unwrap_or("unknown");

        tracing::debug!(feature = %code, name = feature_name, value = value, "Setting feature");
        let start = std::time::Instant::now();

        // Validate if feature is registered
        if let Some(feature) = FEATURE_REGISTRY.get(&code)
            && let Err(e) = feature.validate(value)
        {
            tracing::warn!(feature = %code, name = feature_name, value = value, error = %e, "Validation failed");
            return Err(e);
        }

        let dev = self.device.lock();
        let response = dev.set_feature(code, value)?;
        let parsed = Response::parse(&response)?;

        let elapsed_ms = start.elapsed().as_millis();

        match parsed {
            Response::Ack => {
                tracing::info!(feature = %code, name = feature_name, value = value, elapsed_ms = elapsed_ms, "Feature set");
                Ok(())
            }
            Response::Error => {
                tracing::error!(feature = %code, name = feature_name, value = value, elapsed_ms = elapsed_ms, "Command rejected by monitor");
                Err(MonitorError::CommandRejected {
                    feature: code.to_string(),
                })
            }
            _ => {
                tracing::error!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Unexpected response to SET");
                Err(MonitorError::ProtocolError(
                    "Unexpected response to SET".into(),
                ))
            }
        }
    }

    /// Get feature value by name
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// let brightness = monitor.get_feature_by_name("brightness").unwrap();
    /// println!("Brightness: {}", brightness);
    /// ```
    pub fn get_feature_by_name(&self, name: &str) -> Result<u16> {
        let feature = FEATURE_REGISTRY
            .get_by_name(name)
            .ok_or_else(|| MonitorError::UnsupportedFeature(name.to_string()))?;

        self.get_feature(feature.code)
    }

    /// Set feature value by name (with validation)
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// monitor.set_feature_by_name("brightness", 75).unwrap();
    /// ```
    pub fn set_feature_by_name(&self, name: &str, value: u16) -> Result<()> {
        let feature = FEATURE_REGISTRY
            .get_by_name(name)
            .ok_or_else(|| MonitorError::UnsupportedFeature(name.to_string()))?;

        self.set_feature(feature.code, value)
    }

    /// Get feature value as FeatureValue enum
    pub fn get_value(&self, name: &str) -> Result<FeatureValue> {
        let feature = FEATURE_REGISTRY
            .get_by_name(name)
            .ok_or_else(|| MonitorError::UnsupportedFeature(name.to_string()))?;

        let raw_value = self.get_feature(feature.code)?;
        let hint = feature.constraint.value_hint();

        Ok(FeatureValue::from_u16(raw_value, hint))
    }

    /// Set feature value from FeatureValue enum
    pub fn set_value(&self, name: &str, value: FeatureValue) -> Result<()> {
        let raw_value = value.to_u16()?;
        self.set_feature_by_name(name, raw_value)
    }

    /// Parse string value and set feature
    ///
    /// Handles smart parsing of booleans, percentages, etc.
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::Monitor;
    /// # use msi_core::types::DeviceIndex;
    /// # let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
    /// monitor.set_from_string("brightness", "75%").unwrap();
    /// monitor.set_from_string("fps_counter", "on").unwrap();
    /// ```
    pub fn set_from_string(&self, name: &str, value_str: &str) -> Result<()> {
        let feature = FEATURE_REGISTRY
            .get_by_name(name)
            .ok_or_else(|| MonitorError::UnsupportedFeature(name.to_string()))?;

        let hint = feature.constraint.value_hint();
        let value = FeatureValue::parse(value_str, hint)?;
        let raw_value = value.to_u16()?;

        self.set_feature(feature.code, raw_value)
    }

    // ====================================================================
    // Sub-Feature Methods for Composite Features
    // ====================================================================

    /// Get a sub-feature value by decoding the parent feature
    ///
    /// For composite features (FPS counter, crosshair, etc.), this decodes
    /// the appropriate sub-value from the parent feature code.
    pub fn get_sub_feature(&self, sub_feature: &SubFeature) -> Result<u16> {
        let parent_value = self.get_feature(sub_feature.parent_code)?;

        // Decode based on value offset and constraint type
        if sub_feature.value_offset == 0 {
            // Check if this is a boolean or a direct value
            if matches!(sub_feature.constraint, crate::features::Constraint::Boolean) {
                // Boolean toggle: 0 or 1
                if parent_value == 0 {
                    Ok(0) // Off
                } else {
                    Ok(1) // On (any non-zero value)
                }
            } else {
                // Direct value with no offset (e.g., RGB gains, separate feature codes)
                Ok(parent_value)
            }
        } else if sub_feature.value_offset >= 1000 {
            // Large offsets (1000+): true offset encoding, subtract to decode
            if parent_value >= sub_feature.value_offset
                && parent_value < sub_feature.value_offset + 1000
            {
                Ok(parent_value - sub_feature.value_offset)
            } else if parent_value == 0 {
                // Feature is off, return default
                Ok(0)
            } else {
                // Value is in a different sub-feature's range, return current setting
                Ok(0)
            }
        } else {
            // Small offsets (1-999): enum values are absolute, use directly
            if parent_value >= sub_feature.value_offset && parent_value < 100 {
                // Value is in this sub-feature's range (assuming enum values < 100)
                Ok(parent_value)
            } else {
                // Value is 0 or outside expected range
                Ok(0)
            }
        }
    }

    /// Set a sub-feature value by encoding it into the parent feature
    ///
    /// For composite features, this adds the value offset to encode the
    /// sub-feature value correctly for the HID protocol.
    pub fn set_sub_feature(&self, sub_feature: &SubFeature, value: u16) -> Result<()> {
        // Validate value against sub-feature constraint
        sub_feature.constraint.validate(value)?;

        let encoded_value = if sub_feature.value_offset == 0 {
            // Boolean toggle
            value // 0 or 1
        } else if value == 0
            && matches!(
                sub_feature.enabled_when,
                crate::features::EnableCondition::WhenGroupEnabled
            )
        {
            // Setting to 0 might mean "keep current value" or disable
            // For WhenGroupEnabled features, we should disable the parent
            return self.set_feature(sub_feature.parent_code, 0);
        } else if sub_feature.value_offset >= 1000 {
            // Large offsets (1000+) are true offsets to add
            sub_feature.value_offset + value
        } else {
            // Small offsets (1-999): the enum value IS the correct value
            // (value_offset just documents the starting value)
            value
        };

        self.set_feature(sub_feature.parent_code, encoded_value)
    }

    /// Get all sub-feature values for a feature group
    ///
    /// Returns a vector of (sub_feature_name, value) pairs
    pub fn get_group_values(
        &self,
        group_id: crate::features::FeatureGroupId,
    ) -> Result<Vec<(String, u16)>> {
        let group = FEATURE_GROUPS
            .get(&group_id)
            .ok_or_else(|| MonitorError::UnsupportedFeature(format!("{:?}", group_id)))?;

        let mut values = Vec::new();
        for sub_feature in &group.sub_features {
            match self.get_sub_feature(sub_feature) {
                Ok(value) => values.push((sub_feature.name.to_string(), value)),
                Err(_) => continue, // Skip unavailable sub-features
            }
        }

        Ok(values)
    }
}

/// Parse string response (for features like UART version)
fn parse_string_response(data: &[u8]) -> Result<String> {
    let response = Response::parse(data)?;

    match response {
        Response::StringValue { value, .. } => Ok(value),
        Response::Value { value, .. } => {
            // Fallback: convert integer to hex string
            Ok(format!("{:04X}", value))
        }
        _ => Err(MonitorError::ProtocolError(
            "Expected value response".into(),
        )),
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_parse_string_response() {
        // This is a placeholder test - real test would need actual response data
        // For now, just ensure the function exists and compiles
        let data = [0u8; 65];
        let result = parse_string_response(&data);
        assert!(result.is_err()); // Empty data should fail
    }
}
