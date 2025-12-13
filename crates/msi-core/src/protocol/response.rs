//! Response parsing for USB HID protocol

use super::ProtocolError;
use crate::features::{AnyValue, FeatureCode, ValueSpec};

/// Result type for protocol operations
pub type Result<T> = std::result::Result<T, ProtocolError>;

/// Response from monitor
#[derive(Debug, Clone, PartialEq)]
pub enum Response {
    /// GET response with integer value
    ///
    /// Format: `5b{feature}{value}\r`
    /// Example: `5b00400070\r` (brightness 00400 = 70)
    Value { feature: FeatureCode, value: u16 },

    /// GET response with string value (for version strings, etc.)
    ///
    /// Format: `5b{feature}{string}\r`
    /// Example: `5b001400V59\r` (UART version = "0V59")
    StringValue { feature: FeatureCode, value: String },

    /// GET response with spec-aware decoded value
    ///
    /// This variant is returned by `parse_with_spec()` and contains
    /// the value decoded according to the feature's value specification.
    Decoded {
        feature: FeatureCode,
        value: AnyValue,
        /// Raw bytes from wire (for debugging)
        raw: Vec<u8>,
    },

    /// SET acknowledgment (success)
    ///
    /// Format: `5600+\r`
    Ack,

    /// SET error (command rejected)
    ///
    /// Format: `5600-\r`
    Error,

    /// Feature not supported/available
    ///
    /// Format: `56006\r` (or other 5600{digit} codes)
    NotSupported,
}

impl Response {
    /// Parse response from raw HID data
    ///
    /// # Arguments
    /// * `data` - Raw 65-byte HID report (including report ID)
    ///
    /// # Example
    /// ```
    /// # use msi_core::protocol::Response;
    /// let mut data = [0u8; 65];
    /// data[0] = 0x01;
    /// data[1..12].copy_from_slice(b"5b00400070\r");
    /// let response = Response::parse(&data).unwrap();
    /// assert_eq!(response.value(), Some(70));
    /// ```
    pub fn parse(data: &[u8]) -> Result<Self> {
        // Debug: log raw hex for troubleshooting
        tracing::trace!("Raw response bytes: {:02x?}", &data[..16.min(data.len())]);

        // Convert to string, using lossy conversion for non-UTF8 bytes
        // This handles responses that may contain binary data
        let s = String::from_utf8_lossy(data);
        let s = s.trim_matches('\0').trim();

        // Skip report ID if present
        let s = s.strip_prefix('\x01').unwrap_or(s);

        tracing::debug!("Parsing response: {:?}", s);

        if s.starts_with("5b") && !s.starts_with("5600") {
            // GET response: "5b{feature}{value}\r"
            Self::parse_value_response(s)
        } else if s.starts_with("5600+") {
            Ok(Self::Ack)
        } else if s.starts_with("5600-") {
            Ok(Self::Error)
        } else if s.starts_with("5600") {
            // Other 5600{digit} codes = feature not supported
            Ok(Self::NotSupported)
        } else {
            Err(ProtocolError::MalformedResponse(format!(
                "Unknown response format: {}",
                s
            )))
        }
    }

    /// Parse response with explicit encoding
    ///
    /// Use this when you know the feature's wire encoding (from registry).
    /// Returns a `Decoded` variant with properly decoded value.
    ///
    /// # Arguments
    /// * `data` - Raw 65-byte HID report (including report ID)
    /// * `spec` - Value specification for the feature
    ///
    /// # Example
    /// ```
    /// # use msi_core::protocol::Response;
    /// # use msi_core::features::ValueSpec;
    /// let mut data = [0u8; 65];
    /// data[0] = 0x01;
    /// data[1..12].copy_from_slice(b"5b00400070\r");
    /// let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();
    /// if let Response::Decoded { value, .. } = response {
    ///     assert_eq!(value.as_u16(), Some(70));
    /// }
    /// ```
    pub fn parse_with_spec(data: &[u8], spec: &ValueSpec) -> Result<Self> {
        tracing::trace!("Raw response bytes: {:02x?}", &data[..16.min(data.len())]);

        // Find the actual content, skipping report ID and trailing nulls
        let content_start = if data.first() == Some(&0x01) { 1 } else { 0 };
        let content_end = data
            .iter()
            .skip(content_start)
            .position(|&b| b == b'\r' || b == 0)
            .map(|p| content_start + p)
            .unwrap_or(data.len());
        let content = &data[content_start..content_end];

        tracing::debug!(
            "Parsing response with spec {:?}: {:02x?}",
            spec,
            &content[..content.len().min(16)]
        );

        // Handle control responses (Ack/Error/NotSupported)
        // These are always ASCII, so check as bytes
        if content.starts_with(b"5600+") {
            return Ok(Self::Ack);
        } else if content.starts_with(b"5600-") {
            return Ok(Self::Error);
        } else if content.starts_with(b"5600") {
            return Ok(Self::NotSupported);
        }

        // Parse GET response: "5b{feature}{value}"
        // The "5b" and feature code are always ASCII, value may contain arbitrary bytes
        if content.starts_with(b"5b") && content.len() >= 7 {
            let feature_bytes: [u8; 5] = content[2..7]
                .try_into()
                .map_err(|_| ProtocolError::MalformedResponse("Invalid feature code".into()))?;
            let feature = FeatureCode::decode(&feature_bytes)?;

            // Extract raw value bytes (everything after "5b" + feature, up to \r or null)
            let raw_bytes = content[7..].to_vec();

            // Decode using the value specification
            let decoded = spec.decode(&raw_bytes).unwrap_or_else(|e| {
                tracing::warn!("Failed to decode value: {}", e);
                AnyValue::Raw(crate::features::values::RawBytes::new(raw_bytes.clone()))
            });

            tracing::debug!(
                "Parsed GET response: feature={}, raw={:?}, decoded={:?}",
                feature,
                raw_bytes,
                decoded
            );

            return Ok(Self::Decoded {
                feature,
                value: decoded,
                raw: raw_bytes,
            });
        }

        Err(ProtocolError::MalformedResponse(format!(
            "Unknown response format: {:02x?}",
            &content[..content.len().min(20)]
        )))
    }

    /// Parse GET response: `5b{feature}{value}\r`
    fn parse_value_response(s: &str) -> Result<Self> {
        // Minimum length: "5b" + 5-char feature + 1-digit value = 8 chars
        // (\r may be stripped by trim)
        if s.len() < 8 {
            return Err(ProtocolError::ResponseTooShort {
                expected: 8,
                got: s.len(),
            });
        }

        // Extract feature code (bytes 2-6, after "5b" prefix)
        let feature_bytes: [u8; 5] = s.as_bytes()[2..7]
            .try_into()
            .map_err(|_| ProtocolError::MalformedResponse("Invalid feature code".into()))?;
        let feature = FeatureCode::decode(&feature_bytes)?;

        // Extract value (everything after feature code, trimming \r and \0 if present)
        let value_str = s[7..].trim_end_matches('\r').trim_end_matches('\0');

        // Try to parse as u16, if it fails, treat as string
        match value_str.parse::<u16>() {
            Ok(value) => {
                tracing::debug!("Parsed GET response: feature={}, value={}", feature, value);
                Ok(Self::Value { feature, value })
            }
            Err(_) => {
                // Sanitize string value - filter out non-printable characters
                let sanitized: String = value_str
                    .chars()
                    .filter(|c| c.is_ascii_graphic() || c.is_ascii_whitespace())
                    .collect();

                tracing::debug!(
                    "Parsed GET response: feature={}, string={:?}",
                    feature,
                    sanitized
                );
                Ok(Self::StringValue {
                    feature,
                    value: sanitized,
                })
            }
        }
    }

    /// Extract value from Value response
    ///
    /// # Example
    /// ```
    /// # use msi_core::protocol::Response;
    /// # use msi_core::features::FeatureCode;
    /// let response = Response::Value {
    ///     feature: FeatureCode::BRIGHTNESS,
    ///     value: 75,
    /// };
    /// assert_eq!(response.value(), Some(75));
    /// ```
    pub fn value(&self) -> Option<u16> {
        match self {
            Self::Value { value, .. } => Some(*value),
            Self::Decoded { value, .. } => value.as_u16(),
            _ => None,
        }
    }

    /// Extract string value from StringValue or Decoded response
    pub fn string_value(&self) -> Option<&str> {
        match self {
            Self::StringValue { value, .. } => Some(value.as_str()),
            Self::Decoded { value, .. } => value.as_string(),
            _ => None,
        }
    }

    /// Extract decoded value from Decoded response
    pub fn decoded_value(&self) -> Option<&AnyValue> {
        match self {
            Self::Decoded { value, .. } => Some(value),
            _ => None,
        }
    }

    /// Extract raw bytes from Decoded response
    pub fn raw_bytes(&self) -> Option<&[u8]> {
        match self {
            Self::Decoded { raw, .. } => Some(raw),
            _ => None,
        }
    }

    /// Check if response is acknowledgment
    pub fn is_ack(&self) -> bool {
        matches!(self, Self::Ack)
    }

    /// Check if response is error
    pub fn is_error(&self) -> bool {
        matches!(self, Self::Error)
    }

    /// Check if response is not supported
    pub fn is_not_supported(&self) -> bool {
        matches!(self, Self::NotSupported)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::features::ValueSpec;
    use crate::features::values::BoundedValue;

    #[test]
    fn test_parse_get_response() {
        let data = b"\x015b00400070\r\x00\x00\x00\x00\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();

        match response {
            Response::Value { feature, value } => {
                assert_eq!(feature, FeatureCode::BRIGHTNESS);
                assert_eq!(value, 70);
            }
            _ => panic!("Expected Value response"),
        }
    }

    #[test]
    fn test_parse_set_ack() {
        let data = b"\x015600+\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response, Response::Ack);
        assert!(response.is_ack());
    }

    #[test]
    fn test_parse_set_error() {
        let data = b"\x015600-\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response, Response::Error);
        assert!(response.is_error());
    }

    #[test]
    fn test_parse_kvm_response() {
        // KVM mode response: 008>0 = 0x8E0
        let data = b"\x015b008>0001\r\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();

        match response {
            Response::Value { feature, value } => {
                assert_eq!(feature, FeatureCode::KVM_MODE);
                assert_eq!(value, 1); // Upstream mode
            }
            _ => panic!("Expected Value response"),
        }
    }

    #[test]
    fn test_value_extraction() {
        let response = Response::Value {
            feature: FeatureCode::BRIGHTNESS,
            value: 75,
        };
        assert_eq!(response.value(), Some(75));

        let ack = Response::Ack;
        assert_eq!(ack.value(), None);
    }

    #[test]
    fn test_parse_not_supported() {
        // 56006 = feature not supported
        let data = b"\x0156006\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response, Response::NotSupported);
        assert!(response.is_not_supported());

        // Other digit codes also mean not supported
        let data2 = b"\x0156001\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let response2 = Response::parse(data2).unwrap();
        assert_eq!(response2, Response::NotSupported);
    }

    #[test]
    fn test_parse_string_value() {
        // Version string response
        let data = b"\x015b00150V59\r\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();

        match response {
            Response::StringValue { feature, value } => {
                assert_eq!(feature, FeatureCode::DISPLAY_CONTROLLER_ID);
                assert_eq!(value, "V59");
            }
            _ => panic!("Expected StringValue response"),
        }
    }

    #[test]
    fn test_string_value_extraction() {
        let response = Response::StringValue {
            feature: FeatureCode::DISPLAY_CONTROLLER_ID,
            value: "V59".to_string(),
        };
        assert_eq!(response.string_value(), Some("V59"));
        assert_eq!(response.value(), None);

        let ack = Response::Ack;
        assert_eq!(ack.string_value(), None);
    }

    #[test]
    fn test_is_methods() {
        let ack = Response::Ack;
        assert!(ack.is_ack());
        assert!(!ack.is_error());
        assert!(!ack.is_not_supported());

        let error = Response::Error;
        assert!(!error.is_ack());
        assert!(error.is_error());
        assert!(!error.is_not_supported());

        let not_supported = Response::NotSupported;
        assert!(!not_supported.is_ack());
        assert!(!not_supported.is_error());
        assert!(not_supported.is_not_supported());
    }

    #[test]
    fn test_parse_unknown_format() {
        let data = b"\x01UNKNOWN\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let result = Response::parse(data);
        assert!(result.is_err());
        assert!(matches!(
            result.unwrap_err(),
            ProtocolError::MalformedResponse(_)
        ));
    }

    #[test]
    fn test_parse_response_too_short() {
        // "5b" + less than 5 chars
        let data = b"\x015b004\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let result = Response::parse(data);
        assert!(result.is_err());
    }

    #[test]
    fn test_parse_without_report_id() {
        // Response without leading \x01 report ID
        let data = b"5b00400070\r\x00\x00\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response.value(), Some(70));
    }

    #[test]
    fn test_parse_multi_digit_value() {
        // Value with multiple digits (e.g., 100)
        let data = b"\x015b00400100\r\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response.value(), Some(100));
    }

    #[test]
    fn test_parse_zero_value() {
        let data = b"\x015b004000\r\x00\x00\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response.value(), Some(0));
    }

    #[test]
    fn test_parse_max_value() {
        // Max u16 value = 65535
        let data = b"\x015b0040065535\r\x00\x00\x00\x00";
        let response = Response::parse(data).unwrap();
        assert_eq!(response.value(), Some(65535));
    }

    #[test]
    fn test_string_value_sanitization() {
        // Response with non-printable characters should be sanitized
        let mut data = [0u8; 20];
        data[0] = 0x01;
        data[1..8].copy_from_slice(b"5b00150");
        data[8..11].copy_from_slice(b"AB\x03"); // \x03 is non-printable
        data[11] = b'\r';
        let response = Response::parse(&data).unwrap();

        match response {
            Response::StringValue { value, .. } => {
                // Non-printable should be filtered out
                assert_eq!(value, "AB");
            }
            _ => panic!("Expected StringValue response"),
        }
    }

    #[test]
    fn test_response_equality() {
        let resp1 = Response::Value {
            feature: FeatureCode::BRIGHTNESS,
            value: 50,
        };
        let resp2 = Response::Value {
            feature: FeatureCode::BRIGHTNESS,
            value: 50,
        };
        let resp3 = Response::Value {
            feature: FeatureCode::BRIGHTNESS,
            value: 75,
        };

        assert_eq!(resp1, resp2);
        assert_ne!(resp1, resp3);
    }

    // ========================================================================
    // parse_with_spec tests
    // ========================================================================

    #[test]
    fn test_parse_with_spec_percentage() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..12].copy_from_slice(b"5b00400070\r");

        let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();

        match &response {
            Response::Decoded {
                feature,
                value,
                raw,
            } => {
                assert_eq!(*feature, FeatureCode::BRIGHTNESS);
                assert_eq!(value.as_u16(), Some(70));
                assert_eq!(raw.as_slice(), b"070");
            }
            _ => panic!("Expected Decoded response"),
        }

        // Check helper methods work
        assert_eq!(response.value(), Some(70));
    }

    #[test]
    fn test_parse_with_spec_base208() {
        // UART version (0x140) with base-208 encoded value
        // Value bytes: 0x30 0x30 0x9B = 107 in base-208
        // (0x30 - 0x30 = 0, 0x30 - 0x30 = 0, 0x9B - 0x30 = 107)
        // Base-208: 0*208*208 + 0*208 + 107 = 107
        // Feature code for UART_VERSION is 0x140 = "00140"
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..10].copy_from_slice(b"5b00140\x30\x30"); // "5b" + "00140" + two 0x30 bytes
        data[10] = 0x9B; // Third byte of base-208: 0x9B - 0x30 = 107
        data[11] = b'\r';

        let response = Response::parse_with_spec(&data, &ValueSpec::Base208).unwrap();

        match &response {
            Response::Decoded {
                feature,
                value,
                raw,
            } => {
                assert_eq!(*feature, FeatureCode::UART_VERSION);
                assert_eq!(value.as_u16(), Some(107));
                assert_eq!(*raw, vec![0x30, 0x30, 0x9B]);
            }
            _ => panic!("Expected Decoded response"),
        }
    }

    #[test]
    fn test_parse_with_spec_string() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..12].copy_from_slice(b"5b00150V59\r");

        let response = Response::parse_with_spec(&data, &ValueSpec::String).unwrap();

        match &response {
            Response::Decoded { feature, value, .. } => {
                assert_eq!(*feature, FeatureCode::DISPLAY_CONTROLLER_ID);
                assert_eq!(value.as_string(), Some("V59"));
            }
            _ => panic!("Expected Decoded response"),
        }

        assert_eq!(response.string_value(), Some("V59"));
    }

    #[test]
    fn test_parse_with_spec_ack() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"5600+\r");

        let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();
        assert_eq!(response, Response::Ack);
    }

    #[test]
    fn test_parse_with_spec_error() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"5600-\r");

        let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();
        assert_eq!(response, Response::Error);
    }

    #[test]
    fn test_parse_with_spec_not_supported() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"56006\r");

        let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();
        assert_eq!(response, Response::NotSupported);
    }

    #[test]
    fn test_decoded_value_accessors() {
        let response = Response::Decoded {
            feature: FeatureCode::BRIGHTNESS,
            value: AnyValue::Bounded(BoundedValue::new(75, 0, 100).unwrap()),
            raw: vec![0x30, 0x37, 0x35],
        };

        assert_eq!(response.value(), Some(75));
        assert_eq!(
            response.decoded_value(),
            Some(&AnyValue::Bounded(BoundedValue::new(75, 0, 100).unwrap()))
        );
        assert_eq!(response.raw_bytes(), Some(&[0x30, 0x37, 0x35][..]));
    }

    // Additional tests for full coverage

    #[test]
    fn test_string_value_from_string_value() {
        let response = Response::StringValue {
            feature: FeatureCode::BRIGHTNESS,
            value: "test".to_string(),
        };
        assert_eq!(response.string_value(), Some("test"));
    }

    #[test]
    fn test_string_value_from_decoded_string() {
        let response = Response::Decoded {
            feature: FeatureCode::BRIGHTNESS,
            value: AnyValue::String("hello".to_string()),
            raw: vec![],
        };
        assert_eq!(response.string_value(), Some("hello"));
    }

    #[test]
    fn test_string_value_none_for_ack() {
        assert_eq!(Response::Ack.string_value(), None);
    }

    #[test]
    fn test_decoded_value_none_for_value() {
        let response = Response::Value {
            feature: FeatureCode::BRIGHTNESS,
            value: 75,
        };
        assert!(response.decoded_value().is_none());
    }

    #[test]
    fn test_raw_bytes_none_for_value() {
        let response = Response::Value {
            feature: FeatureCode::BRIGHTNESS,
            value: 75,
        };
        assert!(response.raw_bytes().is_none());
    }

    #[test]
    fn test_parse_with_spec_decode_failure_fallback() {
        // Test that decode failure falls back to Raw
        let mut data = [0u8; 65];
        data[0] = 0x01;
        // Invalid percentage value (not a number)
        data[1..14].copy_from_slice(b"5b00400XXX\r\0\0");

        let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();
        if let Response::Decoded { value, .. } = response {
            assert!(matches!(value, AnyValue::Raw(_)));
        } else {
            panic!("Expected Decoded variant");
        }
    }

    #[test]
    fn test_parse_with_spec_no_report_id() {
        // Test parsing without leading 0x01 report ID
        let mut data = [0u8; 65];
        data[0..11].copy_from_slice(b"5b00400070\r");

        let response = Response::parse_with_spec(&data, &ValueSpec::Percentage).unwrap();
        assert_eq!(response.value(), Some(70));
    }

    #[test]
    fn test_parse_with_spec_malformed() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..5].copy_from_slice(b"bad\r");

        let result = Response::parse_with_spec(&data, &ValueSpec::Percentage);
        assert!(result.is_err());
    }

    #[test]
    fn test_eq_and_clone() {
        let r1 = Response::Ack;
        let r2 = r1.clone();
        assert_eq!(r1, r2);

        let r3 = Response::Error;
        assert_ne!(r1, r3);
    }

    #[test]
    fn test_debug_impl() {
        let r = Response::Ack;
        let debug = format!("{:?}", r);
        assert!(debug.contains("Ack"));
    }
}
