//! Command building for MSI monitor USB HID protocol
//!
//! This module contains the MSI-specific protocol framing. The report size,
//! report ID, command prefixes, and terminator are all specific to MSI monitors.

use crate::device::Report;
use crate::features::{FeatureCode, ValueSpec};

/// MSI monitor HID report size
///
/// This is the report size used by MSI monitors (1 byte report ID + 64 bytes payload).
/// Different HID devices may use different report sizes.
pub const REPORT_SIZE: usize = 65;

/// Report ID for MSI monitor commands
///
/// This is the HID report ID used by MSI monitors. Different devices
/// may use different report IDs.
pub const REPORT_ID: u8 = 0x01;

/// Command terminator
const TERMINATOR: u8 = b'\r';

/// GET command prefix
const GET_PREFIX: &[u8] = b"58";

/// SET command prefix
const SET_PREFIX: &[u8] = b"5b";

/// Type alias for MSI monitor reports
pub type MsiReport = Report<REPORT_SIZE>;

/// Build GET command packet
///
/// Format: `[0x01][58][feature_code][\r][padding...]`
///
/// # Example
/// ```
/// # use msi_core::protocol::build_get_command;
/// # use msi_core::features::FeatureCode;
/// let report = build_get_command(FeatureCode::BRIGHTNESS);
/// assert_eq!(report[0], 0x01); // Report ID
/// assert_eq!(&report[1..3], b"58"); // GET prefix
/// assert_eq!(&report[3..8], b"00400"); // Feature code
/// assert_eq!(report[8], b'\r'); // Terminator
/// ```
pub fn build_get_command(feature: FeatureCode) -> MsiReport {
    let builder = MsiReport::builder()
        .write_byte(REPORT_ID)
        .write_bytes(GET_PREFIX)
        .write_bytes(&feature.encode())
        .write_byte(TERMINATOR);

    tracing::debug!(
        "Built GET command for feature {}: {:?}",
        feature,
        String::from_utf8_lossy(&builder.written()[1..]) // Skip report ID in log
    );

    builder.build()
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
/// let report = build_set_command(FeatureCode::BRIGHTNESS, 75);
/// assert_eq!(report[0], 0x01); // Report ID
/// assert_eq!(&report[1..3], b"5b"); // SET prefix
/// assert_eq!(&report[3..8], b"00400"); // Feature code
/// assert_eq!(&report[8..11], b"075"); // Value (3 digits)
/// assert_eq!(report[11], b'\r'); // Terminator
/// ```
pub fn build_set_command(feature: FeatureCode, value: u16) -> MsiReport {
    // Composite features (FPS, crosshair, etc.) use 4-digit values (1000-3999)
    let value_str = if value >= 1000 {
        format!("{:04}", value)
    } else {
        format!("{:03}", value)
    };

    let builder = MsiReport::builder()
        .write_byte(REPORT_ID)
        .write_bytes(SET_PREFIX)
        .write_bytes(&feature.encode())
        .write_bytes(value_str.as_bytes())
        .write_byte(TERMINATOR);

    tracing::debug!(
        "Built SET command for feature {}={}: {:?}",
        feature,
        value,
        String::from_utf8_lossy(&builder.written()[1..])
    );

    builder.build()
}

/// Build SET command packet using explicit value specification
///
/// Format: `[0x01][5b][feature_code][encoded_value][\r][padding...]`
///
/// The value is encoded according to the feature's value specification.
///
/// # Arguments
/// * `feature` - Feature code to set
/// * `value` - Value to set
/// * `spec` - Value specification for wire encoding
///
/// # Returns
/// Some(report) if encoding succeeds, None if the spec doesn't support u16 values
///
/// # Example
/// ```
/// # use msi_core::protocol::build_set_command_with_spec;
/// # use msi_core::features::{FeatureCode, ValueSpec};
/// let report = build_set_command_with_spec(
///     FeatureCode::BRIGHTNESS,
///     75,
///     &ValueSpec::Percentage
/// ).unwrap();
/// assert_eq!(&report[8..11], b"075"); // Value encoded as percentage
/// ```
pub fn build_set_command_with_spec(
    feature: FeatureCode,
    value: u16,
    spec: &ValueSpec,
) -> Option<MsiReport> {
    // Encode the value using the specification
    let encoded = spec.encode_u16(value)?;

    // Check if encoded value fits (report ID + prefix + code + value + terminator)
    // Position after report ID (1) + SET prefix (2) + feature code (5) = 8
    if 8 + encoded.len() + 1 > REPORT_SIZE {
        return None;
    }

    let builder = MsiReport::builder()
        .write_byte(REPORT_ID)
        .write_bytes(SET_PREFIX)
        .write_bytes(&feature.encode())
        .write_bytes(&encoded)
        .write_byte(TERMINATOR);

    tracing::debug!(
        "Built SET command for feature {}={} (spec={:?}): {:?}",
        feature,
        value,
        spec,
        String::from_utf8_lossy(&builder.written()[1..])
    );

    Some(builder.build())
}

#[cfg(test)]
mod tests {
    use super::REPORT_ID;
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
    // build_set_command_with_spec tests
    // ========================================================================

    #[test]
    fn test_build_set_command_with_spec_percentage() {
        let packet =
            build_set_command_with_spec(FeatureCode::BRIGHTNESS, 75, &ValueSpec::Percentage)
                .unwrap();

        assert_eq!(packet[0], REPORT_ID);
        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"00400");
        assert_eq!(&packet[8..11], b"075");
        assert_eq!(packet[11], b'\r');
    }

    #[test]
    fn test_build_set_command_with_spec_base208() {
        // 107 should encode to [0x30, 0x30, 0x9B]
        let packet =
            build_set_command_with_spec(FeatureCode::UART_VERSION, 107, &ValueSpec::Base208)
                .unwrap();

        assert_eq!(packet[0], REPORT_ID);
        assert_eq!(&packet[1..3], b"5b");
        assert_eq!(&packet[3..8], b"00140");
        assert_eq!(&packet[8..11], &[0x30, 0x30, 0x9B]);
        assert_eq!(packet[11], b'\r');
    }

    #[test]
    fn test_build_set_command_with_spec_unsupported() {
        // String spec doesn't support u16 values
        let result = build_set_command_with_spec(FeatureCode::SERIAL_NUMBER, 0, &ValueSpec::String);
        assert!(result.is_none());

        // Raw spec doesn't support u16 encoding
        let result = build_set_command_with_spec(FeatureCode::BRIGHTNESS, 75, &ValueSpec::Raw);
        assert!(result.is_none());
    }

    #[test]
    fn test_build_set_command_with_spec_bounded() {
        // Bounded value (using arbitrary bounds)
        let packet = build_set_command_with_spec(
            FeatureCode::GAME_TIMER,
            3661,
            &ValueSpec::Bounded { min: 0, max: 9999 },
        )
        .unwrap();

        assert_eq!(&packet[8..12], b"3661");
    }
}
