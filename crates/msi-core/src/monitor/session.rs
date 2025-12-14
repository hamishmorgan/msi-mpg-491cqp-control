//! Monitor session - high-level control interface for USB HID communication

use crate::catalog::{Catalog, DeviceDefinition};
use crate::device::{DeviceError, DeviceIndex, HidDevice, ProductId, VendorId};
use crate::error::Result;
use crate::features::{AnyValue, FeatureCode, FeatureError, ParsedInput, SubFeature, ValueSpec};
use crate::monitor::{FirmwareVersion, Info, PowerStatus};
use crate::protocol::{
    MsiProtocol, ProtocolError, ProtocolValue, Response, WireEncoding, build_get_command,
    build_set_command,
};
use parking_lot::Mutex;
use std::sync::Arc;

/// A session with an open monitor for reading and writing features
///
/// `MonitorSession` provides the high-level API for communicating with a monitor
/// over USB HID. It wraps the low-level HID device and provides:
/// - Feature get/set operations with validation
/// - Response parsing and decoding
/// - Access to the device definition (available features, groups)
///
/// The session holds a connection to the monitor and should be kept alive
/// for the duration of use. When dropped, the connection is closed.
pub struct MonitorSession {
    /// Low-level device access (legacy path)
    device: Arc<Mutex<HidDevice>>,
    /// Protocol-level access (new API, wraps device)
    protocol: MsiProtocol,
    info: Info,
    definition: &'static DeviceDefinition,
}

impl MonitorSession {
    /// Open a session with a monitor by index (0-based)
    ///
    /// # Arguments
    /// * `catalog` - The monitor catalog (create once, pass everywhere)
    /// * `index` - Which monitor to open (0 = first)
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// let catalog = Catalog::new();
    /// let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// println!("Monitor: {}", session.info());
    /// ```
    pub fn open(catalog: &Catalog, index: DeviceIndex) -> Result<Self> {
        tracing::debug!(index = *index, "Opening monitor");
        let start = std::time::Instant::now();

        let devices = catalog.enumerate_monitors()?;

        let device_info = devices.get(*index).ok_or(DeviceError::NotFound {
            vid: VendorId::new(0x1462),
            pid: ProductId::new(0x3FA4),
        })?;

        // Open the device
        let device = HidDevice::open(device_info.vendor_id(), device_info.product_id())?;
        let device = Arc::new(Mutex::new(device));

        // Query device info
        let info = Self::query_device_info(&device)?;

        // Look up monitor definition
        let definition = catalog
            .lookup(info.usb_pid)
            .ok_or(DeviceError::UnsupportedMonitor {
                vid: info.usb_vid,
                pid: info.usb_pid,
            })?;

        let elapsed_ms = start.elapsed().as_millis();
        tracing::info!(
            monitor = %info,
            elapsed_ms = elapsed_ms,
            "Monitor opened"
        );

        // Create MsiProtocol wrapping the same device
        let protocol = MsiProtocol::from_device(Arc::clone(&device));

        Ok(Self {
            device,
            protocol,
            info,
            definition,
        })
    }

    /// Query device identification info via HID
    fn query_device_info(device: &Arc<Mutex<HidDevice>>) -> Result<Info> {
        let dev = device.lock();

        // Get USB device info
        let usb_info = dev.device_info()?;

        // Get power status (0x100)
        let power_response = dev.send_command(&build_get_command(FeatureCode::POWER_STATUS))?;
        let power_status = Response::parse(power_response.payload())?.value().ok_or(
            ProtocolError::UnexpectedResponseType {
                expected: "Value",
                got: "other",
            },
        )?;

        // Get UART version (string response)
        let uart_response = dev.send_command(&build_get_command(FeatureCode::UART_VERSION))?;
        let uart_str = parse_string_response(uart_response.payload())?;

        // Get firmware version
        let fw_response = dev.send_command(&build_get_command(FeatureCode::FW_VERSION))?;
        let fw_version = Response::parse(fw_response.payload())?.value().ok_or(
            ProtocolError::UnexpectedResponseType {
                expected: "Value",
                got: "other",
            },
        )?;

        tracing::debug!(
            "Device info: power_status={}, uart={}, fw={}",
            power_status,
            uart_str,
            fw_version
        );

        Ok(Info::new(
            usb_info,
            PowerStatus::new(power_status),
            uart_str,
            FirmwareVersion::new(fw_version),
        ))
    }

    /// Get device information
    pub fn info(&self) -> &Info {
        &self.info
    }

    /// Get monitor definition
    pub fn definition(&self) -> &'static DeviceDefinition {
        self.definition
    }

    /// Get monitor name
    pub fn name(&self) -> &'static str {
        self.definition.name
    }

    /// Get access to the underlying protocol layer.
    ///
    /// This provides lower-level access for advanced use cases:
    /// - Testing unknown feature codes
    /// - Raw byte-level access
    /// - Custom encoding/decoding
    ///
    /// For most use cases, prefer the higher-level methods like
    /// `get_feature()` and `set_feature()`.
    pub fn protocol(&self) -> &MsiProtocol {
        &self.protocol
    }

    /// Get feature value by code
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// let brightness = session.get_feature(FeatureCode::BRIGHTNESS).unwrap();
    /// println!("Brightness: {}", brightness);
    /// ```
    pub fn get_feature(&self, code: FeatureCode) -> Result<u16> {
        let feature_name = self
            .definition
            .get_feature(&code)
            .map(|f| f.name)
            .unwrap_or("unknown");

        tracing::debug!(feature = %code, name = feature_name, "Reading feature");
        let start = std::time::Instant::now();

        let dev = self.device.lock();
        let response = dev.send_command(&build_get_command(code))?;
        let parsed = Response::parse(response.payload())?;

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
                            Err(ProtocolError::MalformedResponse(format!(
                                "Feature {} returned non-numeric string: {}",
                                code, value
                            ))
                            .into())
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
                            Err(ProtocolError::MalformedResponse(format!(
                                "Feature {} returned non-numeric value: {}",
                                code, value
                            ))
                            .into())
                        }
                    }
                }
            }
            Response::NotSupported => {
                tracing::warn!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Feature not supported");
                Err(FeatureError::NotSupported(code.to_string()).into())
            }
            _ => {
                tracing::error!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Unexpected response type");
                Err(ProtocolError::UnexpectedResponseType {
                    expected: "Value",
                    got: "other",
                }
                .into())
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
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// let raw = session.get_feature_raw(FeatureCode::BRIGHTNESS).unwrap();
    /// println!("Raw bytes: {:?}", raw);
    /// ```
    pub fn get_feature_raw(&self, code: FeatureCode) -> Result<Vec<u8>> {
        tracing::debug!(feature = %code, "Reading RAW feature bytes");

        let dev = self.device.lock();
        let response = dev.send_command(&build_get_command(code))?;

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
        let response = dev.send_command_with_timeout(&build_get_command(code), timeout)?;

        Ok(response.to_vec())
    }

    /// Get feature with spec-aware decoding
    ///
    /// This method uses the feature's value specification and wire encoding from the
    /// catalog to properly decode the response. Returns an `AnyValue` which can be a
    /// percentage, bounded, enum, string, triple, or raw bytes depending on the spec.
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::features::AnyValue;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// let (value, raw) = session.get_feature_decoded(FeatureCode::BRIGHTNESS).unwrap();
    /// if let Some(v) = value.as_u16() {
    ///     println!("Brightness: {}", v);
    /// }
    /// ```
    pub fn get_feature_decoded(&self, code: FeatureCode) -> Result<(AnyValue, Vec<u8>)> {
        let feature = self.definition.get_feature(&code);
        let feature_name = feature.map(|f| f.name).unwrap_or("unknown");
        let spec = feature.map(|f| f.spec()).unwrap_or(&ValueSpec::Raw);
        let encoding = feature.map(|f| f.encoding()).unwrap_or(WireEncoding::Raw);

        tracing::debug!(
            feature = %code,
            name = feature_name,
            spec = ?spec,
            encoding = %encoding,
            "Reading feature (decoded)"
        );
        let start = std::time::Instant::now();

        // Use the protocol layer with the feature's encoding
        let protocol_value = self.protocol.get(code, encoding)?;

        let elapsed_ms = start.elapsed().as_millis();

        // Convert ProtocolValue to AnyValue using the feature's spec
        let any_value = protocol_value_to_any_value(protocol_value, spec);

        // Generate raw bytes from the ProtocolValue for compatibility
        let raw = protocol_value_to_raw_bytes(&protocol_value);

        tracing::info!(
            feature = %code,
            name = feature_name,
            value = ?any_value,
            spec = ?spec,
            encoding = %encoding,
            elapsed_ms = elapsed_ms,
            "Feature read (decoded via protocol layer)"
        );

        Ok((any_value, raw))
    }

    /// Get feature by name with spec-aware decoding
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::features::AnyValue;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// let (value, _raw) = session.get_feature_decoded_by_name("brightness").unwrap();
    /// if let Some(v) = value.as_u16() {
    ///     println!("Brightness: {}", v);
    /// }
    /// ```
    pub fn get_feature_decoded_by_name(&self, name: &str) -> Result<(AnyValue, Vec<u8>)> {
        let feature = self
            .definition
            .get_feature_by_name(name)
            .ok_or_else(|| FeatureError::NotSupported(name.to_string()))?;

        self.get_feature_decoded(feature.code)
    }

    /// Set feature value by code (with validation)
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::features::FeatureCode;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// session.set_feature(FeatureCode::BRIGHTNESS, 75).unwrap();
    /// ```
    pub fn set_feature(&self, code: FeatureCode, value: u16) -> Result<()> {
        let feature_name = self
            .definition
            .get_feature(&code)
            .map(|f| f.name)
            .unwrap_or("unknown");

        tracing::debug!(feature = %code, name = feature_name, value = value, "Setting feature");
        let start = std::time::Instant::now();

        // Validate if feature is registered
        if let Some(feature) = self.definition.get_feature(&code)
            && let Err(e) = feature.validate(value)
        {
            tracing::warn!(feature = %code, name = feature_name, value = value, error = %e, "Validation failed");
            return Err(e.into());
        }

        let dev = self.device.lock();
        let response = dev.send_command(&build_set_command(code, value))?;
        let parsed = Response::parse(response.payload())?;

        let elapsed_ms = start.elapsed().as_millis();

        match parsed {
            Response::Ack => {
                tracing::info!(feature = %code, name = feature_name, value = value, elapsed_ms = elapsed_ms, "Feature set");
                Ok(())
            }
            Response::Error => {
                tracing::error!(feature = %code, name = feature_name, value = value, elapsed_ms = elapsed_ms, "Command rejected by monitor");
                Err(ProtocolError::CommandRejected {
                    feature: code.to_string(),
                }
                .into())
            }
            _ => {
                tracing::error!(feature = %code, name = feature_name, elapsed_ms = elapsed_ms, "Unexpected response to SET");
                Err(ProtocolError::UnexpectedResponseType {
                    expected: "Ack",
                    got: "other",
                }
                .into())
            }
        }
    }

    /// Get feature value by name
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// let brightness = session.get_feature_by_name("brightness").unwrap();
    /// println!("Brightness: {}", brightness);
    /// ```
    pub fn get_feature_by_name(&self, name: &str) -> Result<u16> {
        let feature = self
            .definition
            .get_feature_by_name(name)
            .ok_or_else(|| FeatureError::NotSupported(name.to_string()))?;

        self.get_feature(feature.code)
    }

    /// Set feature value by name (with validation)
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// session.set_feature_by_name("brightness", 75).unwrap();
    /// ```
    pub fn set_feature_by_name(&self, name: &str, value: u16) -> Result<()> {
        let feature = self
            .definition
            .get_feature_by_name(name)
            .ok_or_else(|| FeatureError::NotSupported(name.to_string()))?;

        self.set_feature(feature.code, value)
    }

    /// Get feature value as ParsedInput enum
    pub fn get_value(&self, name: &str) -> Result<ParsedInput> {
        let feature = self
            .definition
            .get_feature_by_name(name)
            .ok_or_else(|| FeatureError::NotSupported(name.to_string()))?;

        let raw_value = self.get_feature(feature.code)?;
        let kind = feature.spec.input_kind();

        Ok(ParsedInput::from_u16(raw_value, kind))
    }

    /// Set feature value from ParsedInput enum
    pub fn set_value(&self, name: &str, value: ParsedInput) -> Result<()> {
        let raw_value = value.to_u16()?;
        self.set_feature_by_name(name, raw_value)
    }

    /// Parse string value and set feature
    ///
    /// Handles smart parsing of booleans, percentages, etc.
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::monitor::MonitorSession;
    /// # use msi_core::device::DeviceIndex;
    /// # use msi_core::catalog::Catalog;
    /// # let catalog = Catalog::new();
    /// # let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
    /// session.set_from_string("brightness", "75%").unwrap();
    /// session.set_from_string("fps_counter", "on").unwrap();
    /// ```
    pub fn set_from_string(&self, name: &str, value_str: &str) -> Result<()> {
        let feature = self
            .definition
            .get_feature_by_name(name)
            .ok_or_else(|| FeatureError::NotSupported(name.to_string()))?;

        let kind = feature.spec.input_kind();
        let value = ParsedInput::parse(value_str, kind)?;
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
            if matches!(sub_feature.spec, crate::features::ValueSpec::Boolean) {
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
        // Validate value against sub-feature spec
        sub_feature
            .spec
            .validate(value)
            .map_err(|msg| FeatureError::InvalidValue {
                feature: sub_feature.name.to_string(),
                value,
                constraint: msg,
            })?;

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
        let group = self
            .definition
            .groups()
            .get(&group_id)
            .ok_or_else(|| FeatureError::NotSupported(format!("{:?}", group_id)))?;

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
fn parse_string_response(payload: &[u8]) -> Result<String> {
    let response = Response::parse(payload)?;

    match response {
        Response::StringValue { value, .. } => Ok(value),
        Response::Value { value, .. } => {
            // Fallback: convert integer to hex string
            Ok(format!("{:04X}", value))
        }
        _ => Err(ProtocolError::UnexpectedResponseType {
            expected: "Value or StringValue",
            got: "other",
        }
        .into()),
    }
}

/// Convert a ProtocolValue to raw bytes for compatibility with legacy API
fn protocol_value_to_raw_bytes(value: &ProtocolValue) -> Vec<u8> {
    match value {
        ProtocolValue::Integer(v) => {
            // Format as 3-digit decimal string (MSI protocol convention)
            format!("{:03}", v).into_bytes()
        }
        ProtocolValue::String(buf) => buf.as_bytes().to_vec(),
        ProtocolValue::ChecksummedString(cs) => {
            let mut bytes = cs.content().as_bytes().to_vec();
            bytes.push(cs.checksum());
            bytes
        }
        ProtocolValue::Triple([a, b, c]) => {
            // Format as three 3-digit decimal values
            format!("{:03}{:03}{:03}", a, b, c).into_bytes()
        }
        ProtocolValue::Raw(buf) => buf.as_bytes().to_vec(),
    }
}

/// Convert a protocol-layer ProtocolValue to a features-layer AnyValue
///
/// This bridges the protocol layer (wire values) to the feature layer (semantic values).
/// The ValueSpec is used to properly construct the semantic type with validation.
fn protocol_value_to_any_value(value: ProtocolValue, spec: &ValueSpec) -> AnyValue {
    use crate::features::values::{BoundedValue, ChecksummedString, EnumValue, RawBytes, Triple};

    match (value, spec) {
        // Integer values get interpreted based on the spec
        (ProtocolValue::Integer(v), ValueSpec::Boolean) => AnyValue::Boolean(v != 0),
        (ProtocolValue::Integer(v), ValueSpec::Percentage) => {
            let clamped = v.min(100) as u8;
            AnyValue::Percentage(BoundedValue::percentage(clamped))
        }
        (ProtocolValue::Integer(v), ValueSpec::Bounded { min, max }) => {
            AnyValue::Bounded(BoundedValue::new_clamped(v, *min, *max))
        }
        (ProtocolValue::Integer(v), ValueSpec::Enum { values, names })
        | (ProtocolValue::Integer(v), ValueSpec::EnumWithDisabled { values, names, .. }) => {
            AnyValue::Enum(EnumValue::new_unchecked(v, values, names))
        }
        (ProtocolValue::Integer(v), _) => {
            // Default: treat as bounded 0-65535
            AnyValue::Bounded(BoundedValue::new_clamped(v, 0, u16::MAX))
        }

        // String values
        (ProtocolValue::String(buf), _) => {
            let s = buf.as_str().unwrap_or("").to_string();
            AnyValue::String(s)
        }

        // Checksummed string values - convert protocol ChecksummedString to features ChecksummedString
        (ProtocolValue::ChecksummedString(cs), _) => {
            // Parse the raw bytes as checksummed string using the features layer's type
            let bytes = cs.content().as_bytes();
            let mut all_bytes = bytes.to_vec();
            all_bytes.push(cs.checksum());
            AnyValue::Checksummed(ChecksummedString::from_wire_bytes(&all_bytes))
        }

        // Triple values - get bounds from spec if available
        (ProtocolValue::Triple([a, b, c]), ValueSpec::Triple { min, max }) => {
            AnyValue::Triple(Triple::new_clamped(a, b, c, *min, *max))
        }
        (ProtocolValue::Triple([a, b, c]), _) => {
            // Default to 0-100 range
            AnyValue::Triple(Triple::new_clamped(a, b, c, 0, 100))
        }

        // Raw values
        (ProtocolValue::Raw(buf), _) => AnyValue::Raw(RawBytes::new(buf.as_bytes().to_vec())),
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
