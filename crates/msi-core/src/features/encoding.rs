//! Wire encoding for feature values
//!
//! Specifies how feature values are encoded/decoded on the USB HID protocol.

/// Wire encoding for feature values on the USB HID protocol.
///
/// Specifies how a feature's value is encoded/decoded on the wire.
/// Different features use different encodings - most use decimal ASCII,
/// but some use base-208, strings, or specialized formats.
///
/// # Default
///
/// The default is [`RawBytes`](Self::RawBytes) to fail-safe: if a feature
/// doesn't have an explicit encoding, we preserve the raw bytes rather than
/// potentially misinterpreting them.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash, Default)]
pub enum Encoding {
    /// Raw bytes, returned as-is without interpretation.
    ///
    /// This is the default - unknown features preserve their raw wire data
    /// for debugging rather than being silently misparsed.
    ///
    /// Used by: LED data, unknown binary responses, features without explicit encoding.
    #[default]
    RawBytes,

    /// Decimal ASCII: "070" → 70, "3001" → 3001
    ///
    /// Most common encoding. Values are ASCII decimal digits:
    /// - 3 digits for values 0-999 (e.g., "075")
    /// - 4 digits for values 1000+ (e.g., "3001")
    ///
    /// Used by: brightness, contrast, sharpness, most numeric features.
    Decimal,

    /// Base-208 positional encoding.
    ///
    /// Each byte encodes a digit 0-207 by adding 0x30 ('0').
    /// `value = d[0] * 208^(n-1) + d[1] * 208^(n-2) + ... + d[n-1]`
    ///
    /// Example: bytes `[0x30, 0x30, 0x9b]` → digits [0, 0, 107] → value 107
    ///
    /// Used by: UART version (0x140), model identifiers, some timer values.
    Base208,

    /// Raw ASCII string (variable length).
    ///
    /// Response is ASCII characters, not interpreted as a number.
    /// Typically null-terminated or \r-terminated.
    ///
    /// Used by: serial (0x130), controller ID (0x150), panel model (0x1F0).
    String,

    /// ASCII string followed by 1-byte checksum.
    ///
    /// Checksum = sum of ASCII bytes mod 256.
    ///
    /// Used by: serial_with_checksum (0x131).
    StringWithChecksum,

    /// Triple comma-separated values: "50,50,50" → (50, 50, 50)
    ///
    /// Format: "v1,v2,v3" where each value is typically 0-100.
    /// Used for RGB color adjustments.
    ///
    /// Used by: color_rgb (0x434), hue_rgb, saturation_rgb.
    Triple,

    /// Alarm time encoding (base 60 for mm:ss).
    ///
    /// Encodes time as minutes:seconds using mixed radix.
    /// Range: 0 to 5999 (representing 00:00 to 99:59).
    ///
    /// Used by: alarm_clock_time (0x262).
    AlarmTime,

    /// Quad alarm format: "a1,a2,a3,a4,n" (write-only).
    ///
    /// Four alarm time values plus current alarm index.
    /// This is a write-only command format.
    ///
    /// Used by: alarm4x (0x01F).
    Alarm4x,
}

impl Encoding {
    /// Returns true if this encoding produces a numeric value
    pub fn is_numeric(&self) -> bool {
        matches!(self, Self::Decimal | Self::Base208 | Self::AlarmTime)
    }

    /// Returns true if this encoding produces a string value
    pub fn is_string(&self) -> bool {
        matches!(self, Self::String | Self::StringWithChecksum)
    }

    /// Returns true if this encoding produces multiple values
    pub fn is_composite(&self) -> bool {
        matches!(self, Self::Triple | Self::Alarm4x)
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn default_is_raw_bytes() {
        assert_eq!(Encoding::default(), Encoding::RawBytes);
    }

    #[test]
    fn is_numeric() {
        assert!(Encoding::Decimal.is_numeric());
        assert!(Encoding::Base208.is_numeric());
        assert!(Encoding::AlarmTime.is_numeric());

        assert!(!Encoding::RawBytes.is_numeric());
        assert!(!Encoding::String.is_numeric());
        assert!(!Encoding::Triple.is_numeric());
    }

    #[test]
    fn is_string() {
        assert!(Encoding::String.is_string());
        assert!(Encoding::StringWithChecksum.is_string());

        assert!(!Encoding::Decimal.is_string());
        assert!(!Encoding::RawBytes.is_string());
    }

    #[test]
    fn is_composite() {
        assert!(Encoding::Triple.is_composite());
        assert!(Encoding::Alarm4x.is_composite());

        assert!(!Encoding::Decimal.is_composite());
        assert!(!Encoding::String.is_composite());
    }
}

