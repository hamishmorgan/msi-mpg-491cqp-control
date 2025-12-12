//! Command building for USB HID protocol

use crate::features::{Encoding, FeatureCode};

/// HID report size (1 byte report ID + 64 bytes payload)
pub const HID_REPORT_SIZE: usize = 65;

/// Report ID for MSI monitor commands
pub const REPORT_ID: u8 = 0x01;

/// Command terminator
const TERMINATOR: u8 = b'\r';

/// GET command prefix
const GET_PREFIX: &[u8] = b"58";

/// SET command prefix
const SET_PREFIX: &[u8] = b"5b";

/// Build GET command packet
///
/// Format: `[0x01][58][feature_code][\r][padding...]`
///
/// # Example
/// ```
/// # use msi_core::protocol::build_get_command;
/// # use msi_core::features::FeatureCode;
/// let packet = build_get_command(FeatureCode::BRIGHTNESS);
/// assert_eq!(packet[0], 0x01); // Report ID
/// assert_eq!(&packet[1..3], b"58"); // GET prefix
/// assert_eq!(&packet[3..8], b"00400"); // Feature code
/// assert_eq!(packet[8], b'\r'); // Terminator
/// ```
pub fn build_get_command(feature: FeatureCode) -> [u8; HID_REPORT_SIZE] {
    let mut report = [0u8; HID_REPORT_SIZE];

    report[0] = REPORT_ID;

    let mut pos = 1;

    // Add GET prefix
    report[pos..pos + GET_PREFIX.len()].copy_from_slice(GET_PREFIX);
    pos += GET_PREFIX.len();

    // Add feature code (encode to BCD-ASCII)
    report[pos..pos + 5].copy_from_slice(&feature.encode());
    pos += 5;

    // Add terminator
    report[pos] = TERMINATOR;

    tracing::debug!(
        "Built GET command for feature {}: {:?}",
        feature,
        String::from_utf8_lossy(&report[1..pos + 1])
    );

    report
}

/// Build SET command packet
///
/// Format: `[0x01][5b][feature_code][value][\r][padding...]`
///
/// Values are encoded as:
/// - 3 digits (000-999) for most features
/// - 4 digits (0000-9999) for composite features (FPS counter, crosshair, etc.)
///
/// # Example
/// ```
/// # use msi_core::protocol::build_set_command;
/// # use msi_core::features::FeatureCode;
/// let packet = build_set_command(FeatureCode::BRIGHTNESS, 75);
/// assert_eq!(packet[0], 0x01); // Report ID
/// assert_eq!(&packet[1..3], b"5b"); // SET prefix
/// assert_eq!(&packet[3..8], b"00400"); // Feature code
/// assert_eq!(&packet[8..11], b"075"); // Value (3 digits)
/// assert_eq!(packet[11], b'\r'); // Terminator
/// ```
pub fn build_set_command(feature: FeatureCode, value: u16) -> [u8; HID_REPORT_SIZE] {
    let mut report = [0u8; HID_REPORT_SIZE];

    report[0] = REPORT_ID;

    let mut pos = 1;

    // Add SET prefix
    report[pos..pos + SET_PREFIX.len()].copy_from_slice(SET_PREFIX);
    pos += SET_PREFIX.len();

    // Add feature code (encode to BCD-ASCII)
    report[pos..pos + 5].copy_from_slice(&feature.encode());
    pos += 5;

    // Add value (3 or 4 digits depending on value size)
    // Composite features (FPS, crosshair, etc.) use 4-digit values (1000-3999)
    let value_str = if value >= 1000 {
        format!("{:04}", value) // 4 digits for values >= 1000
    } else {
        format!("{:03}", value) // 3 digits for values < 1000
    };
    let value_len = value_str.len();
    report[pos..pos + value_len].copy_from_slice(value_str.as_bytes());
    pos += value_len;

    // Add terminator
    report[pos] = TERMINATOR;

    tracing::debug!(
        "Built SET command for feature {}={}: {:?}",
        feature,
        value,
        String::from_utf8_lossy(&report[1..pos + 1])
    );

    report
}

/// Build SET command packet using explicit encoding
///
/// Format: `[0x01][5b][feature_code][encoded_value][\r][padding...]`
///
/// The value is encoded according to the feature's wire encoding.
///
/// # Arguments
/// * `feature` - Feature code to set
/// * `value` - Value to set
/// * `encoding` - Wire encoding to use for the value
///
/// # Returns
/// Some(packet) if encoding succeeds, None if the encoding doesn't support u16 values
///
/// # Example
/// ```
/// # use msi_core::protocol::build_set_command_with_encoding;
/// # use msi_core::features::{FeatureCode, Encoding};
/// let packet = build_set_command_with_encoding(
///     FeatureCode::BRIGHTNESS,
///     75,
///     Encoding::Decimal
/// ).unwrap();
/// assert_eq!(&packet[8..11], b"075"); // Value encoded as decimal
/// ```
pub fn build_set_command_with_encoding(
    feature: FeatureCode,
    value: u16,
    encoding: Encoding,
) -> Option<[u8; HID_REPORT_SIZE]> {
    // Encode the value using the specified encoding
    let encoded = encoding.encode_u16(value)?;

    let mut report = [0u8; HID_REPORT_SIZE];

    report[0] = REPORT_ID;

    let mut pos = 1;

    // Add SET prefix
    report[pos..pos + SET_PREFIX.len()].copy_from_slice(SET_PREFIX);
    pos += SET_PREFIX.len();

    // Add feature code (encode to BCD-ASCII)
    report[pos..pos + 5].copy_from_slice(&feature.encode());
    pos += 5;

    // Add encoded value
    let value_len = encoded.len();
    if pos + value_len + 1 > HID_REPORT_SIZE {
        return None; // Value too long for report
    }
    report[pos..pos + value_len].copy_from_slice(&encoded);
    pos += value_len;

    // Add terminator
    report[pos] = TERMINATOR;

    tracing::debug!(
        "Built SET command for feature {}={} (encoding={:?}): {:?}",
        feature,
        value,
        encoding,
        String::from_utf8_lossy(&report[1..pos + 1])
    );

    Some(report)
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_build_get_command() {
        let packet = build_get_command(FeatureCode::BRIGHTNESS);

        assert_eq!(packet[0], REPORT_ID);
        assert_eq!(&packet[1..3], b"58");
        assert_eq!(&packet[3..8], b"00400");
        assert_eq!(packet[8], b'\r');

        // Rest should be zero-padded
        assert_eq!(packet[9], 0);
    }

    #[test]
    fn test_build_set_command() {
        let packet = build_set_command(FeatureCode::BRIGHTNESS, 75);

        assert_eq!(packet[0], REPORT_ID);
        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"00400");
        assert_eq!(&packet[8..11], b"075");
        assert_eq!(packet[11], b'\r');

        // Rest should be zero-padded
        assert_eq!(packet[12], 0);
    }

    #[test]
    fn test_build_set_command_with_padding() {
        // Single digit value should be zero-padded
        let packet = build_set_command(FeatureCode::BRIGHTNESS, 5);
        assert_eq!(&packet[8..11], b"005");

        // Three digit value
        let packet = build_set_command(FeatureCode::BRIGHTNESS, 100);
        assert_eq!(&packet[8..11], b"100");
    }

    #[test]
    fn test_build_kvm_command() {
        // KVM mode = 1 (Upstream)
        let packet = build_set_command(FeatureCode::KVM_MODE, 1);

        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"008>0"); // Special char > = 0x3E
        assert_eq!(&packet[8..11], b"001");
        assert_eq!(packet[11], b'\r');
    }

    #[test]
    fn test_build_set_command_large_value() {
        // Values >= 1000 use 4-digit formatting (composite features)
        let packet = build_set_command(FeatureCode::GAME_TIMER, 3001);

        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"00260"); // Game timer code
        assert_eq!(&packet[8..12], b"3001"); // 4-digit value
        assert_eq!(packet[12], b'\r');
    }

    #[test]
    fn test_build_set_command_boundary_values() {
        // Value at boundary (999 - should use 3 digits)
        let packet = build_set_command(FeatureCode::BRIGHTNESS, 999);
        assert_eq!(&packet[8..11], b"999");

        // Value just above boundary (1000 - should use 4 digits)
        let packet2 = build_set_command(FeatureCode::GAME_TIMER, 1000);
        assert_eq!(&packet2[8..12], b"1000");
    }

    // ========================================================================
    // build_set_command_with_encoding tests
    // ========================================================================

    #[test]
    fn test_build_set_command_with_encoding_decimal() {
        let packet = build_set_command_with_encoding(
            FeatureCode::BRIGHTNESS,
            75,
            Encoding::Decimal,
        )
        .unwrap();

        assert_eq!(packet[0], REPORT_ID);
        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"00400");
        assert_eq!(&packet[8..11], b"075");
        assert_eq!(packet[11], b'\r');
    }

    #[test]
    fn test_build_set_command_with_encoding_base208() {
        // 107 should encode to [0x30, 0x30, 0x9B]
        let packet = build_set_command_with_encoding(
            FeatureCode::UART_VERSION,
            107,
            Encoding::Base208,
        )
        .unwrap();

        assert_eq!(packet[0], REPORT_ID);
        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"00140");
        assert_eq!(&packet[8..11], &[0x30, 0x30, 0x9B]);
        assert_eq!(packet[11], b'\r');
    }

    #[test]
    fn test_build_set_command_with_encoding_unsupported() {
        // String encoding doesn't support u16 values
        let result = build_set_command_with_encoding(
            FeatureCode::SERIAL_NUMBER,
            0,
            Encoding::String,
        );
        assert!(result.is_none());

        // RawBytes doesn't support u16 encoding
        let result = build_set_command_with_encoding(
            FeatureCode::BRIGHTNESS,
            75,
            Encoding::RawBytes,
        );
        assert!(result.is_none());
    }

    #[test]
    fn test_build_set_command_with_encoding_alarm_time() {
        // 3661 = 61 minutes + 1 second
        let packet = build_set_command_with_encoding(
            FeatureCode::GAME_TIMER, // Using game timer as stand-in
            3661,
            Encoding::AlarmTime,
        )
        .unwrap();

        assert_eq!(&packet[8..12], b"3661");
    }
}
