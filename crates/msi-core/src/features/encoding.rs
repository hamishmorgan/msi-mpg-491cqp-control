//! Wire encoding for feature values
//!
//! Specifies how feature values are encoded/decoded on the USB HID protocol.
//!
//! NOTE: This module is being migrated to the new `values` module.
//! - `ChecksummedString` here duplicates `values::ChecksummedString`
//! - `DecodedValue` will eventually be replaced by `values::AnyValue`
//! - `Encoding` will be replaced by `features::ValueSpec`

use crate::encoding::base208;
use std::fmt;

/// A string with an associated checksum byte.
///
/// DEPRECATED: Prefer `crate::values::ChecksummedString` for new code.
/// This duplicate exists for backward compatibility with `DecodedValue`.
///
/// The checksum is computed as the sum of ASCII bytes modulo 256.
/// This type stores both the string content and the received checksum,
/// allowing validation to be performed lazily.
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct ChecksummedString {
    /// The string content
    content: String,
    /// The received checksum byte
    received_checksum: u8,
}

impl ChecksummedString {
    /// Create a new checksummed string from content and received checksum
    pub fn new(content: String, received_checksum: u8) -> Self {
        Self {
            content,
            received_checksum,
        }
    }

    /// Create a checksummed string by computing the checksum from content
    pub fn from_content(content: String) -> Self {
        let checksum = Self::compute_checksum(content.as_bytes());
        Self {
            content,
            received_checksum: checksum,
        }
    }

    /// Parse from wire bytes: string bytes followed by 1-byte checksum
    pub fn from_wire(bytes: &[u8]) -> Self {
        if bytes.is_empty() {
            return Self::new(String::new(), 0);
        }

        let (string_bytes, checksum_byte) = bytes.split_at(bytes.len().saturating_sub(1));
        let received_checksum = checksum_byte.first().copied().unwrap_or(0);

        // Filter to printable ASCII
        let content: String = string_bytes
            .iter()
            .filter(|&&b| b != 0 && b != b'\r')
            .filter_map(|&b| {
                if b.is_ascii_graphic() || b == b' ' {
                    Some(b as char)
                } else {
                    None
                }
            })
            .collect();

        let result = Self::new(content, received_checksum);

        // Log warning if checksum doesn't match
        if !result.is_valid() {
            tracing::warn!(
                "Checksum mismatch for '{}': expected {}, got {}",
                result.content,
                result.expected_checksum(),
                result.received_checksum
            );
        }

        result
    }

    /// Compute checksum for a byte slice: sum of bytes mod 256
    pub fn compute_checksum(bytes: &[u8]) -> u8 {
        bytes.iter().fold(0u8, |acc, &b| acc.wrapping_add(b))
    }

    /// Get the string content
    pub fn as_str(&self) -> &str {
        &self.content
    }

    /// Get the received checksum
    pub fn received_checksum(&self) -> u8 {
        self.received_checksum
    }

    /// Compute the expected checksum from the content
    pub fn expected_checksum(&self) -> u8 {
        Self::compute_checksum(self.content.as_bytes())
    }

    /// Check if the received checksum matches the expected checksum
    pub fn is_valid(&self) -> bool {
        self.received_checksum == self.expected_checksum()
    }

    /// Encode to wire format: content bytes followed by checksum byte
    pub fn to_wire(&self) -> Vec<u8> {
        let mut bytes = self.content.as_bytes().to_vec();
        bytes.push(self.expected_checksum());
        bytes
    }

    /// Consume and return the inner string
    pub fn into_string(self) -> String {
        self.content
    }
}

impl fmt::Display for ChecksummedString {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        let status = if self.is_valid() { "✓" } else { "✗" };
        write!(
            f,
            "{} [chk: {} {}]",
            self.content, self.received_checksum, status
        )
    }
}

impl AsRef<str> for ChecksummedString {
    fn as_ref(&self) -> &str {
        &self.content
    }
}

/// Decoded value from wire format
#[derive(Debug, Clone, PartialEq)]
pub enum DecodedValue {
    /// Numeric value (from Decimal, Base208, AlarmTime)
    Integer(u64),
    /// String value (from String encoding)
    String(std::string::String),
    /// String with checksum (from StringWithChecksum encoding)
    ChecksummedString(ChecksummedString),
    /// Triple values (from Triple encoding: r,g,b)
    Triple(u16, u16, u16),
    /// Raw bytes (from RawBytes or failed decode)
    Raw(Vec<u8>),
}

impl DecodedValue {
    /// Get as integer if this is an Integer variant
    pub fn as_integer(&self) -> Option<u64> {
        match self {
            Self::Integer(v) => Some(*v),
            _ => None,
        }
    }

    /// Get as u16 if this is an Integer variant and fits
    pub fn as_u16(&self) -> Option<u16> {
        match self {
            Self::Integer(v) if *v <= u16::MAX as u64 => Some(*v as u16),
            _ => None,
        }
    }

    /// Get as string if this is a String or ChecksummedString variant
    pub fn as_string(&self) -> Option<&str> {
        match self {
            Self::String(s) => Some(s.as_str()),
            Self::ChecksummedString(cs) => Some(cs.as_str()),
            _ => None,
        }
    }

    /// Get as checksummed string if this is a ChecksummedString variant
    pub fn as_checksummed_string(&self) -> Option<&ChecksummedString> {
        match self {
            Self::ChecksummedString(cs) => Some(cs),
            _ => None,
        }
    }

    /// Get as triple if this is a Triple variant
    pub fn as_triple(&self) -> Option<(u16, u16, u16)> {
        match self {
            Self::Triple(a, b, c) => Some((*a, *b, *c)),
            _ => None,
        }
    }

    /// Get as raw bytes
    pub fn as_raw(&self) -> Option<&[u8]> {
        match self {
            Self::Raw(bytes) => Some(bytes),
            _ => None,
        }
    }
}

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

    /// Decode wire bytes to a semantic value
    ///
    /// # Arguments
    /// * `bytes` - Raw bytes from the wire (after stripping protocol framing)
    ///
    /// # Returns
    /// Decoded value appropriate for this encoding type
    pub fn decode(&self, bytes: &[u8]) -> DecodedValue {
        match self {
            Self::RawBytes => DecodedValue::Raw(bytes.to_vec()),

            Self::Decimal => {
                // Parse ASCII decimal: "070" → 70
                let s = std::str::from_utf8(bytes)
                    .ok()
                    .map(|s| s.trim_end_matches('\0').trim_end_matches('\r'));
                match s.and_then(|s| s.parse::<u64>().ok()) {
                    Some(v) => DecodedValue::Integer(v),
                    None => DecodedValue::Raw(bytes.to_vec()),
                }
            }

            Self::Base208 => {
                // Decode base-208: each byte - 0x30 is a digit
                match base208::decode(bytes) {
                    Ok(v) => DecodedValue::Integer(v),
                    Err(_) => DecodedValue::Raw(bytes.to_vec()),
                }
            }

            Self::String => {
                // Return as string, filtering non-printable
                let s: std::string::String = bytes
                    .iter()
                    .filter(|&&b| b != 0 && b != b'\r')
                    .filter_map(|&b| {
                        if b.is_ascii_graphic() || b == b' ' {
                            Some(b as char)
                        } else {
                            None
                        }
                    })
                    .collect();
                DecodedValue::String(s)
            }

            Self::StringWithChecksum => {
                // String followed by 1-byte checksum
                let cs = ChecksummedString::from_wire(bytes);
                DecodedValue::ChecksummedString(cs)
            }

            Self::Triple => {
                // Parse "50,50,50" format
                let s = std::str::from_utf8(bytes)
                    .ok()
                    .map(|s| s.trim_end_matches('\0').trim_end_matches('\r'));
                if let Some(s) = s {
                    let parts: Vec<&str> = s.split(',').collect();
                    if parts.len() == 3
                        && let (Ok(a), Ok(b), Ok(c)) = (
                            parts[0].parse::<u16>(),
                            parts[1].parse::<u16>(),
                            parts[2].parse::<u16>(),
                        )
                    {
                        return DecodedValue::Triple(a, b, c);
                    }
                }
                DecodedValue::Raw(bytes.to_vec())
            }

            Self::AlarmTime => {
                // Base-60 encoded time: value = minutes * 60 + seconds
                // Wire format is decimal ASCII of the combined value
                let s = std::str::from_utf8(bytes)
                    .ok()
                    .map(|s| s.trim_end_matches('\0').trim_end_matches('\r'));
                match s.and_then(|s| s.parse::<u64>().ok()) {
                    Some(v) => DecodedValue::Integer(v),
                    None => DecodedValue::Raw(bytes.to_vec()),
                }
            }

            Self::Alarm4x => {
                // Write-only format, decode not meaningful
                DecodedValue::Raw(bytes.to_vec())
            }
        }
    }

    /// Encode a semantic value to wire bytes
    ///
    /// # Arguments
    /// * `value` - The value to encode (interpretation depends on encoding type)
    ///
    /// # Returns
    /// Encoded bytes for the wire, or None if encoding fails
    pub fn encode_u16(&self, value: u16) -> Option<Vec<u8>> {
        match self {
            Self::RawBytes => None, // Can't encode arbitrary u16 as raw

            Self::Decimal => {
                // Encode as 3 or 4 digit ASCII decimal
                if value > 9999 {
                    None
                } else if value > 999 {
                    Some(format!("{:04}", value).into_bytes())
                } else {
                    Some(format!("{:03}", value).into_bytes())
                }
            }

            Self::Base208 => {
                // Encode as 3-byte base-208
                Some(base208::encode(value as u64, 3).to_vec())
            }

            Self::String | Self::StringWithChecksum => {
                // Can't encode u16 as string
                None
            }

            Self::Triple => {
                // Can't encode single u16 as triple
                None
            }

            Self::AlarmTime => {
                // Encode as decimal ASCII (value is minutes*60 + seconds)
                if value > 5999 {
                    None
                } else {
                    Some(format!("{:04}", value).into_bytes())
                }
            }

            Self::Alarm4x => {
                // Complex format, not supported via u16
                None
            }
        }
    }

    /// Encode a string value to wire bytes
    ///
    /// # Arguments
    /// * `value` - The string to encode
    ///
    /// # Returns
    /// Encoded bytes for the wire, or None if this encoding doesn't support strings
    pub fn encode_string(&self, value: &str) -> Option<Vec<u8>> {
        match self {
            Self::String => Some(value.as_bytes().to_vec()),

            Self::StringWithChecksum => {
                let cs = ChecksummedString::from_content(value.to_string());
                Some(cs.to_wire())
            }

            // These encodings don't support string values
            Self::RawBytes
            | Self::Decimal
            | Self::Base208
            | Self::Triple
            | Self::AlarmTime
            | Self::Alarm4x => None,
        }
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

    // ========================================================================
    // Decode tests
    // ========================================================================

    #[test]
    fn decode_raw_bytes() {
        let bytes = b"\x01\x02\x03";
        let result = Encoding::RawBytes.decode(bytes);
        assert_eq!(result.as_raw(), Some(&[0x01, 0x02, 0x03][..]));
    }

    #[test]
    fn decode_decimal() {
        // Standard 3-digit
        assert_eq!(Encoding::Decimal.decode(b"070").as_integer(), Some(70));
        assert_eq!(Encoding::Decimal.decode(b"000").as_integer(), Some(0));
        assert_eq!(Encoding::Decimal.decode(b"999").as_integer(), Some(999));

        // 4-digit
        assert_eq!(Encoding::Decimal.decode(b"3001").as_integer(), Some(3001));

        // With trailing \r or \0
        assert_eq!(Encoding::Decimal.decode(b"075\r").as_integer(), Some(75));
        assert_eq!(Encoding::Decimal.decode(b"075\0").as_integer(), Some(75));

        // Invalid falls back to raw
        assert!(Encoding::Decimal.decode(b"abc").as_raw().is_some());
    }

    #[test]
    fn decode_base208() {
        // MPG 491CQP UART version: 0x30 0x30 0x9B = 107
        assert_eq!(
            Encoding::Base208.decode(&[0x30, 0x30, 0x9B]).as_integer(),
            Some(107)
        );

        // Simple cases
        assert_eq!(
            Encoding::Base208.decode(&[0x30, 0x30, 0x30]).as_integer(),
            Some(0)
        );
        assert_eq!(
            Encoding::Base208.decode(&[0x30, 0x30, 0x31]).as_integer(),
            Some(1)
        );
    }

    #[test]
    fn decode_string() {
        assert_eq!(
            Encoding::String.decode(b"FA8T034100037").as_string(),
            Some("FA8T034100037")
        );

        // With trailing null/cr
        assert_eq!(
            Encoding::String.decode(b"V59\r\0").as_string(),
            Some("V59")
        );
    }

    #[test]
    fn decode_string_with_checksum() {
        // Serial "FA8T034100037" has checksum sum of bytes mod 256
        // F(70) + A(65) + 8(56) + T(84) + 0(48) + 3(51) + 4(52) + 1(49) + 0(48) + 0(48) + 0(48) + 3(51) + 7(55) = 725
        // 725 mod 256 = 213 = 0xD5
        let bytes = b"FA8T034100037\xD5";
        let result = Encoding::StringWithChecksum.decode(bytes);

        // as_string still works
        assert_eq!(result.as_string(), Some("FA8T034100037"));

        // But we also get the checksummed string variant
        let cs = result.as_checksummed_string().unwrap();
        assert_eq!(cs.as_str(), "FA8T034100037");
        assert_eq!(cs.received_checksum(), 0xD5);
        assert!(cs.is_valid());
    }

    #[test]
    fn decode_string_with_invalid_checksum() {
        // Same serial but wrong checksum
        let bytes = b"FA8T034100037\xFF";
        let result = Encoding::StringWithChecksum.decode(bytes);

        // as_string still works
        assert_eq!(result.as_string(), Some("FA8T034100037"));

        // But checksum validation fails
        let cs = result.as_checksummed_string().unwrap();
        assert_eq!(cs.received_checksum(), 0xFF);
        assert_eq!(cs.expected_checksum(), 0xD5);
        assert!(!cs.is_valid());
    }

    #[test]
    fn decode_triple() {
        assert_eq!(
            Encoding::Triple.decode(b"50,50,50").as_triple(),
            Some((50, 50, 50))
        );
        assert_eq!(
            Encoding::Triple.decode(b"0,100,50\r").as_triple(),
            Some((0, 100, 50))
        );

        // Invalid format falls back to raw
        assert!(Encoding::Triple.decode(b"50,50").as_raw().is_some());
    }

    #[test]
    fn decode_alarm_time() {
        // 3661 = 61 minutes + 1 second (61*60 + 1)
        assert_eq!(
            Encoding::AlarmTime.decode(b"3661").as_integer(),
            Some(3661)
        );
    }

    // ========================================================================
    // Encode tests
    // ========================================================================

    #[test]
    fn encode_decimal() {
        assert_eq!(Encoding::Decimal.encode_u16(70), Some(b"070".to_vec()));
        assert_eq!(Encoding::Decimal.encode_u16(0), Some(b"000".to_vec()));
        assert_eq!(Encoding::Decimal.encode_u16(999), Some(b"999".to_vec()));
        assert_eq!(Encoding::Decimal.encode_u16(1000), Some(b"1000".to_vec()));
        assert_eq!(Encoding::Decimal.encode_u16(9999), Some(b"9999".to_vec()));
    }

    #[test]
    fn encode_base208() {
        // 107 should encode to [0x30, 0x30, 0x9B]
        let encoded = Encoding::Base208.encode_u16(107).unwrap();
        assert_eq!(encoded, vec![0x30, 0x30, 0x9B]);
    }

    #[test]
    fn encode_alarm_time() {
        assert_eq!(
            Encoding::AlarmTime.encode_u16(3661),
            Some(b"3661".to_vec())
        );
        // Out of range
        assert_eq!(Encoding::AlarmTime.encode_u16(6000), None);
    }

    #[test]
    fn encode_unsupported() {
        // These encodings don't support u16 encoding
        assert_eq!(Encoding::RawBytes.encode_u16(0), None);
        assert_eq!(Encoding::String.encode_u16(0), None);
        assert_eq!(Encoding::Triple.encode_u16(0), None);
        assert_eq!(Encoding::Alarm4x.encode_u16(0), None);
    }

    #[test]
    fn encode_string() {
        assert_eq!(
            Encoding::String.encode_string("hello"),
            Some(b"hello".to_vec())
        );
    }

    #[test]
    fn encode_string_with_checksum() {
        // "hello" checksum: h(104) + e(101) + l(108) + l(108) + o(111) = 532
        // 532 mod 256 = 20 = 0x14
        let encoded = Encoding::StringWithChecksum.encode_string("hello").unwrap();
        assert_eq!(encoded, b"hello\x14".to_vec());
    }

    #[test]
    fn encode_string_unsupported() {
        // These encodings don't support string encoding
        assert_eq!(Encoding::RawBytes.encode_string("test"), None);
        assert_eq!(Encoding::Decimal.encode_string("test"), None);
        assert_eq!(Encoding::Base208.encode_string("test"), None);
        assert_eq!(Encoding::Triple.encode_string("test"), None);
        assert_eq!(Encoding::AlarmTime.encode_string("test"), None);
        assert_eq!(Encoding::Alarm4x.encode_string("test"), None);
    }

    // ========================================================================
    // ChecksummedString tests
    // ========================================================================

    #[test]
    fn checksummed_string_compute_checksum() {
        assert_eq!(ChecksummedString::compute_checksum(b""), 0);
        assert_eq!(ChecksummedString::compute_checksum(b"A"), 65); // 0x41
        assert_eq!(ChecksummedString::compute_checksum(b"hello"), 20); // 532 mod 256

        // Real serial number checksum
        assert_eq!(
            ChecksummedString::compute_checksum(b"FA8T034100037"),
            0xD5
        );
    }

    #[test]
    fn checksummed_string_from_content() {
        let cs = ChecksummedString::from_content("hello".to_string());
        assert_eq!(cs.as_str(), "hello");
        assert_eq!(cs.received_checksum(), 20);
        assert_eq!(cs.expected_checksum(), 20);
        assert!(cs.is_valid());
    }

    #[test]
    fn checksummed_string_from_wire() {
        // Valid checksum
        let cs = ChecksummedString::from_wire(b"hello\x14");
        assert_eq!(cs.as_str(), "hello");
        assert_eq!(cs.received_checksum(), 0x14);
        assert!(cs.is_valid());

        // Invalid checksum
        let cs = ChecksummedString::from_wire(b"hello\xFF");
        assert_eq!(cs.as_str(), "hello");
        assert_eq!(cs.received_checksum(), 0xFF);
        assert!(!cs.is_valid());
    }

    #[test]
    fn checksummed_string_to_wire() {
        let cs = ChecksummedString::from_content("hello".to_string());
        assert_eq!(cs.to_wire(), b"hello\x14".to_vec());
    }

    #[test]
    fn checksummed_string_display() {
        let valid = ChecksummedString::from_content("hello".to_string());
        assert_eq!(format!("{}", valid), "hello [chk: 20 ✓]");

        let invalid = ChecksummedString::new("hello".to_string(), 0xFF);
        assert_eq!(format!("{}", invalid), "hello [chk: 255 ✗]");
    }

    #[test]
    fn checksummed_string_empty() {
        let cs = ChecksummedString::from_wire(b"");
        assert_eq!(cs.as_str(), "");
        assert_eq!(cs.received_checksum(), 0);
        assert!(cs.is_valid()); // Empty string has checksum 0
    }

    #[test]
    fn checksummed_string_single_byte() {
        // Just the checksum byte, no string content
        let cs = ChecksummedString::from_wire(b"\x00");
        assert_eq!(cs.as_str(), "");
        assert_eq!(cs.received_checksum(), 0);
        assert!(cs.is_valid());
    }

    // ========================================================================
    // DecodedValue accessor tests
    // ========================================================================

    #[test]
    fn decoded_value_accessors() {
        let int_val = DecodedValue::Integer(42);
        assert_eq!(int_val.as_integer(), Some(42));
        assert_eq!(int_val.as_u16(), Some(42));
        assert_eq!(int_val.as_string(), None);

        let str_val = DecodedValue::String("test".to_string());
        assert_eq!(str_val.as_string(), Some("test"));
        assert_eq!(str_val.as_integer(), None);

        // ChecksummedString also works with as_string
        let cs = ChecksummedString::from_content("hello".to_string());
        let cs_val = DecodedValue::ChecksummedString(cs);
        assert_eq!(cs_val.as_string(), Some("hello"));
        assert!(cs_val.as_checksummed_string().is_some());
        assert_eq!(cs_val.as_integer(), None);

        let triple_val = DecodedValue::Triple(10, 20, 30);
        assert_eq!(triple_val.as_triple(), Some((10, 20, 30)));

        let raw_val = DecodedValue::Raw(vec![1, 2, 3]);
        assert_eq!(raw_val.as_raw(), Some(&[1, 2, 3][..]));
    }

    #[test]
    fn decoded_value_u16_overflow() {
        // Value too large for u16
        let big = DecodedValue::Integer(u16::MAX as u64 + 1);
        assert_eq!(big.as_u16(), None);
        assert_eq!(big.as_integer(), Some(u16::MAX as u64 + 1));
    }

    // ========================================================================
    // Roundtrip tests (encode -> decode)
    // ========================================================================

    #[test]
    fn roundtrip_decimal() {
        for value in [0, 1, 50, 99, 100, 255, 500, 999, 1000, 5000, 9999] {
            let encoded = Encoding::Decimal.encode_u16(value).unwrap();
            let decoded = Encoding::Decimal.decode(&encoded);
            assert_eq!(
                decoded.as_u16(),
                Some(value),
                "Roundtrip failed for {}",
                value
            );
        }
    }

    #[test]
    fn roundtrip_base208() {
        for value in [0, 1, 100, 207, 208, 500, 1000, 5000, 10000, 40000] {
            let encoded = Encoding::Base208.encode_u16(value).unwrap();
            let decoded = Encoding::Base208.decode(&encoded);
            assert_eq!(
                decoded.as_u16(),
                Some(value),
                "Roundtrip failed for {}",
                value
            );
        }
    }

    #[test]
    fn roundtrip_alarm_time() {
        // Alarm time values 0-5999 (99:59)
        for value in [0, 1, 60, 61, 100, 1000, 3600, 5999] {
            let encoded = Encoding::AlarmTime.encode_u16(value).unwrap();
            let decoded = Encoding::AlarmTime.decode(&encoded);
            assert_eq!(
                decoded.as_u16(),
                Some(value),
                "Roundtrip failed for {}",
                value
            );
        }
    }

    #[test]
    fn roundtrip_string_with_checksum() {
        for value in ["", "A", "hello", "FA8T034100037", "Test String 123"] {
            let encoded = Encoding::StringWithChecksum.encode_string(value).unwrap();
            let decoded = Encoding::StringWithChecksum.decode(&encoded);

            // as_string should return the original content
            assert_eq!(
                decoded.as_string(),
                Some(value),
                "Roundtrip failed for {:?}",
                value
            );

            // Checksum should be valid
            let cs = decoded.as_checksummed_string().unwrap();
            assert!(cs.is_valid(), "Checksum invalid for {:?}", value);
        }
    }

    // ========================================================================
    // Edge cases and error handling
    // ========================================================================

    #[test]
    fn decode_decimal_leading_zeros() {
        // Leading zeros should be handled correctly
        assert_eq!(Encoding::Decimal.decode(b"000").as_integer(), Some(0));
        assert_eq!(Encoding::Decimal.decode(b"001").as_integer(), Some(1));
        assert_eq!(Encoding::Decimal.decode(b"010").as_integer(), Some(10));
        assert_eq!(Encoding::Decimal.decode(b"0001").as_integer(), Some(1));
    }

    #[test]
    fn decode_decimal_whitespace() {
        // Trailing whitespace/null/CR should be trimmed
        assert_eq!(Encoding::Decimal.decode(b"070\r\0").as_integer(), Some(70));
        assert_eq!(Encoding::Decimal.decode(b"070\0\0\0").as_integer(), Some(70));
    }

    #[test]
    fn decode_string_non_ascii() {
        // Non-printable bytes should be filtered
        let bytes = b"Hello\x00\x01World";
        let decoded = Encoding::String.decode(bytes);
        assert_eq!(decoded.as_string(), Some("HelloWorld"));
    }

    #[test]
    fn decode_triple_whitespace() {
        // Triple with trailing CR
        assert_eq!(
            Encoding::Triple.decode(b"10,20,30\r").as_triple(),
            Some((10, 20, 30))
        );
    }

    #[test]
    fn decode_triple_zeros() {
        assert_eq!(
            Encoding::Triple.decode(b"0,0,0").as_triple(),
            Some((0, 0, 0))
        );
    }

    #[test]
    fn decode_triple_max_values() {
        // Each component can be u16
        assert_eq!(
            Encoding::Triple.decode(b"100,100,100").as_triple(),
            Some((100, 100, 100))
        );
    }

    #[test]
    fn decode_triple_invalid_formats() {
        // Wrong number of components
        assert!(Encoding::Triple.decode(b"50,50").as_raw().is_some());
        assert!(Encoding::Triple.decode(b"50,50,50,50").as_raw().is_some());
        // Non-numeric
        assert!(Encoding::Triple.decode(b"a,b,c").as_raw().is_some());
    }

    #[test]
    fn encode_decimal_boundary() {
        // Boundary between 3 and 4 digits
        assert_eq!(Encoding::Decimal.encode_u16(999), Some(b"999".to_vec()));
        assert_eq!(Encoding::Decimal.encode_u16(1000), Some(b"1000".to_vec()));
    }

    #[test]
    fn encode_alarm_time_boundary() {
        // Valid max value
        assert_eq!(
            Encoding::AlarmTime.encode_u16(5999),
            Some(b"5999".to_vec())
        );
        // Invalid (exceeds 99:59)
        assert_eq!(Encoding::AlarmTime.encode_u16(6000), None);
    }

    #[test]
    fn decode_empty_bytes() {
        // Empty input should return raw
        assert!(Encoding::Decimal.decode(b"").as_raw().is_some());
        assert!(Encoding::String.decode(b"").as_string().is_some()); // Empty string
    }

    // ========================================================================
    // Real-world value tests (from actual monitor responses)
    // ========================================================================

    #[test]
    fn decode_real_brightness_values() {
        // Typical brightness responses
        for (raw, expected) in [
            (b"000".as_slice(), 0),
            (b"050", 50),
            (b"070", 70),
            (b"100", 100),
        ] {
            let decoded = Encoding::Decimal.decode(raw);
            assert_eq!(decoded.as_u16(), Some(expected), "Failed for {:?}", raw);
        }
    }

    #[test]
    fn decode_real_serial_number() {
        // Serial number format from MPG 491CQP
        let raw = b"FA8T034100037";
        let decoded = Encoding::String.decode(raw);
        assert_eq!(decoded.as_string(), Some("FA8T034100037"));
    }

    #[test]
    fn decode_real_uart_version() {
        // UART version 107 encoded as base-208
        let raw = [0x30, 0x30, 0x9B]; // 0, 0, 107
        let decoded = Encoding::Base208.decode(&raw);
        assert_eq!(decoded.as_u16(), Some(107));
    }
}

