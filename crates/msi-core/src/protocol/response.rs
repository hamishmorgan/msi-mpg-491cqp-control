//! Response parsing for USB HID protocol

use crate::error::{MonitorError, Result};
use crate::features::{DecodedValue, Encoding, FeatureCode};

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

    /// GET response with encoding-aware decoded value
    ///
    /// This variant is returned by `parse_with_encoding()` and contains
    /// the value decoded according to the feature's wire encoding.
    DecodedValue {
        feature: FeatureCode,
        value: DecodedValue,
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
            Err(MonitorError::ProtocolError(format!(
                "Unknown response format: {}",
                s
            )))
        }
    }

    /// Parse response with explicit encoding
    ///
    /// Use this when you know the feature's wire encoding (from registry).
    /// Returns a `DecodedValue` variant with properly decoded value.
    ///
    /// # Arguments
    /// * `data` - Raw 65-byte HID report (including report ID)
    /// * `encoding` - Wire encoding for the feature's value
    ///
    /// # Example
    /// ```
    /// # use msi_core::protocol::Response;
    /// # use msi_core::features::{Encoding, DecodedValue};
    /// let mut data = [0u8; 65];
    /// data[0] = 0x01;
    /// data[1..12].copy_from_slice(b"5b00400070\r");
    /// let response = Response::parse_with_encoding(&data, Encoding::Decimal).unwrap();
    /// if let Response::DecodedValue { value, .. } = response {
    ///     assert_eq!(value.as_integer(), Some(70));
    /// }
    /// ```
    pub fn parse_with_encoding(data: &[u8], encoding: Encoding) -> Result<Self> {
        tracing::trace!("Raw response bytes: {:02x?}", &data[..16.min(data.len())]);

        // Find the actual content, skipping report ID and trailing nulls
        let content_start = if data.first() == Some(&0x01) { 1 } else { 0 };
        let content_end = data
            .iter()
            .position(|&b| b == b'\r' || b == 0)
            .unwrap_or(data.len());
        let content = &data[content_start..content_end];

        let s = std::str::from_utf8(content).unwrap_or("");
        tracing::debug!("Parsing response with encoding {:?}: {:?}", encoding, s);

        // Handle control responses (Ack/Error/NotSupported)
        if s.starts_with("5600+") {
            return Ok(Self::Ack);
        } else if s.starts_with("5600-") {
            return Ok(Self::Error);
        } else if s.starts_with("5600") {
            return Ok(Self::NotSupported);
        }

        // Parse GET response: "5b{feature}{value}"
        if s.starts_with("5b") && s.len() >= 7 {
            let feature_bytes: [u8; 5] = s.as_bytes()[2..7]
                .try_into()
                .map_err(|_| MonitorError::ProtocolError("Invalid feature code".into()))?;
            let feature = FeatureCode::decode(&feature_bytes)?;

            // Extract raw value bytes (everything after "5b" + feature)
            let value_start = content_start + 7; // Skip report ID + "5b" + 5-char feature
            let value_end = data
                .iter()
                .skip(value_start)
                .position(|&b| b == b'\r' || b == 0)
                .map(|p| value_start + p)
                .unwrap_or(content_end);
            let raw_bytes = data[value_start..value_end].to_vec();

            // Decode using the specified encoding
            let decoded = encoding.decode(&raw_bytes);

            tracing::debug!(
                "Parsed GET response: feature={}, raw={:?}, decoded={:?}",
                feature,
                raw_bytes,
                decoded
            );

            return Ok(Self::DecodedValue {
                feature,
                value: decoded,
                raw: raw_bytes,
            });
        }

        Err(MonitorError::ProtocolError(format!(
            "Unknown response format: {}",
            s
        )))
    }

    /// Parse GET response: `5b{feature}{value}\r`
    fn parse_value_response(s: &str) -> Result<Self> {
        // Minimum length: "5b" + 5-char feature + 1-digit value = 8 chars
        // (\r may be stripped by trim)
        if s.len() < 8 {
            return Err(MonitorError::ProtocolError(format!(
                "Response too short: {}",
                s
            )));
        }

        // Extract feature code (bytes 2-6, after "5b" prefix)
        let feature_bytes: [u8; 5] = s.as_bytes()[2..7]
            .try_into()
            .map_err(|_| MonitorError::ProtocolError("Invalid feature code".into()))?;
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
            Self::DecodedValue { value, .. } => value.as_u16(),
            _ => None,
        }
    }

    /// Extract string value from StringValue response
    pub fn string_value(&self) -> Option<&str> {
        match self {
            Self::StringValue { value, .. } => Some(value.as_str()),
            Self::DecodedValue { value, .. } => value.as_string(),
            _ => None,
        }
    }

    /// Extract decoded value from DecodedValue response
    pub fn decoded_value(&self) -> Option<&DecodedValue> {
        match self {
            Self::DecodedValue { value, .. } => Some(value),
            _ => None,
        }
    }

    /// Extract raw bytes from DecodedValue response
    pub fn raw_bytes(&self) -> Option<&[u8]> {
        match self {
            Self::DecodedValue { raw, .. } => Some(raw),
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
            MonitorError::ProtocolError(_)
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
    // parse_with_encoding tests
    // ========================================================================

    #[test]
    fn test_parse_with_encoding_decimal() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..12].copy_from_slice(b"5b00400070\r");

        let response = Response::parse_with_encoding(&data, Encoding::Decimal).unwrap();

        match response {
            Response::DecodedValue { feature, value, raw } => {
                assert_eq!(feature, FeatureCode::BRIGHTNESS);
                assert_eq!(value.as_integer(), Some(70));
                assert_eq!(raw, b"070");
            }
            _ => panic!("Expected DecodedValue response"),
        }

        // Check helper methods work
        assert_eq!(response.value(), Some(70));
    }

    #[test]
    fn test_parse_with_encoding_base208() {
        // UART version (0x140) with base-208 encoded value
        // Value bytes: 0x30 0x30 0x9B = 107 in base-208
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"5b0014"); // "5b" + "00140"
        data[7] = 0x30; // '0'
        data[8..10].copy_from_slice(b"00");
        // Actually let's build it properly:
        // Feature code for UART_VERSION is 0x140 = "00140"
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..10].copy_from_slice(b"5b00140\x30\x30"); // "5b" + "00140" + two 0x30 bytes
        data[10] = 0x9B; // Third byte of base-208
        data[11] = b'\r';

        let response = Response::parse_with_encoding(&data, Encoding::Base208).unwrap();

        match response {
            Response::DecodedValue { feature, value, raw } => {
                assert_eq!(feature, FeatureCode::UART_VERSION);
                assert_eq!(value.as_integer(), Some(107));
                assert_eq!(raw, vec![0x30, 0x30, 0x9B]);
            }
            _ => panic!("Expected DecodedValue response"),
        }
    }

    #[test]
    fn test_parse_with_encoding_string() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..12].copy_from_slice(b"5b00150V59\r");

        let response = Response::parse_with_encoding(&data, Encoding::String).unwrap();

        match response {
            Response::DecodedValue { feature, value, .. } => {
                assert_eq!(feature, FeatureCode::DISPLAY_CONTROLLER_ID);
                assert_eq!(value.as_string(), Some("V59"));
            }
            _ => panic!("Expected DecodedValue response"),
        }

        assert_eq!(response.string_value(), Some("V59"));
    }

    #[test]
    fn test_parse_with_encoding_ack() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"5600+\r");

        let response = Response::parse_with_encoding(&data, Encoding::Decimal).unwrap();
        assert_eq!(response, Response::Ack);
    }

    #[test]
    fn test_parse_with_encoding_error() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"5600-\r");

        let response = Response::parse_with_encoding(&data, Encoding::Decimal).unwrap();
        assert_eq!(response, Response::Error);
    }

    #[test]
    fn test_parse_with_encoding_not_supported() {
        let mut data = [0u8; 65];
        data[0] = 0x01;
        data[1..7].copy_from_slice(b"56006\r");

        let response = Response::parse_with_encoding(&data, Encoding::Decimal).unwrap();
        assert_eq!(response, Response::NotSupported);
    }

    #[test]
    fn test_decoded_value_accessors() {
        let response = Response::DecodedValue {
            feature: FeatureCode::BRIGHTNESS,
            value: DecodedValue::Integer(75),
            raw: vec![0x30, 0x37, 0x35],
        };

        assert_eq!(response.value(), Some(75));
        assert_eq!(response.decoded_value(), Some(&DecodedValue::Integer(75)));
        assert_eq!(response.raw_bytes(), Some(&[0x30, 0x37, 0x35][..]));
    }
}
