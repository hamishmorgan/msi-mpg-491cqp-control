//! High-level monitor control interface

use crate::device::HidDevice;
use crate::error::{MonitorError, Result};
use crate::features::{FeatureCode, FeatureValue, FEATURE_REGISTRY};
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

        let device_info = devices
            .get(*index)
            .ok_or(MonitorError::DeviceNotFound {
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

        // Get model ID
        let model_response = dev.get_feature(FeatureCode::MODEL_ID)?;
        let model_id = Response::parse(&model_response)?
            .value()
            .ok_or(MonitorError::ProtocolError("Expected value response".into()))?;

        // Get UART version (string response)
        let uart_response = dev.get_feature(FeatureCode::UART_VERSION)?;
        let uart_str = parse_string_response(&uart_response)?;

        // Get firmware version
        let fw_response = dev.get_feature(FeatureCode::FW_VERSION)?;
        let fw_version = Response::parse(&fw_response)?
            .value()
            .ok_or(MonitorError::ProtocolError("Expected value response".into()))?;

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
        tracing::debug!(feature = %code, "Reading feature");
        let start = std::time::Instant::now();

        let dev = self.device.lock();
        let response = dev.get_feature(code)?;
        let parsed = Response::parse(&response)?;

        let elapsed_ms = start.elapsed().as_millis();

        match parsed {
            Response::Value { value, .. } => {
                tracing::info!(feature = %code, value = value, elapsed_ms = elapsed_ms, "Feature read");
                Ok(value)
            }
            Response::StringValue { value, .. } => {
                // Try to parse string as number
                match value.parse::<u16>() {
                    Ok(v) => {
                        tracing::info!(feature = %code, value = v, elapsed_ms = elapsed_ms, "Feature read (string)");
                        Ok(v)
                    }
                    Err(_) => {
                        tracing::error!(feature = %code, value = %value, elapsed_ms = elapsed_ms, "Non-numeric value");
                        Err(MonitorError::ProtocolError(
                            format!("Feature {} returned non-numeric value: {}", code, value)
                        ))
                    }
                }
            }
            Response::NotSupported => {
                tracing::warn!(feature = %code, elapsed_ms = elapsed_ms, "Feature not supported");
                Err(MonitorError::UnsupportedFeature(code.to_string()))
            }
            _ => {
                tracing::error!(feature = %code, elapsed_ms = elapsed_ms, "Unexpected response type");
                Err(MonitorError::ProtocolError(
                    "Expected value response".into(),
                ))
            }
        }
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
        tracing::debug!(feature = %code, value = value, "Setting feature");
        let start = std::time::Instant::now();

        // Validate if feature is registered
        if let Some(feature) = FEATURE_REGISTRY.get(&code) {
            if let Err(e) = feature.validate(value) {
                tracing::warn!(feature = %code, value = value, error = %e, "Validation failed");
                return Err(e);
            }
        }

        let dev = self.device.lock();
        let response = dev.set_feature(code, value)?;
        let parsed = Response::parse(&response)?;

        let elapsed_ms = start.elapsed().as_millis();

        match parsed {
            Response::Ack => {
                tracing::info!(feature = %code, value = value, elapsed_ms = elapsed_ms, "Feature set");
                Ok(())
            }
            Response::Error => {
                tracing::error!(feature = %code, value = value, elapsed_ms = elapsed_ms, "Command rejected by monitor");
                Err(MonitorError::CommandRejected {
                    feature: code.to_string(),
                })
            }
            _ => {
                tracing::error!(feature = %code, elapsed_ms = elapsed_ms, "Unexpected response to SET");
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
}

/// Parse string response (for features like UART version)
fn parse_string_response(data: &[u8]) -> Result<String> {
    let response = Response::parse(data)?;

    match response {
        Response::StringValue { value, .. } => {
            Ok(value)
        }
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
