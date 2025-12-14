//! Checksummed string value type

use super::DecodeError;
#[allow(deprecated)]
use super::WireCodec;
use std::fmt;

/// A string with an associated checksum byte.
///
/// The checksum is computed as the sum of ASCII bytes modulo 256.
/// This type stores both the string content and the received checksum,
/// allowing validation to be performed lazily.
///
/// Used for: serial_number_chk (0x131)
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
    pub fn from_wire_bytes(bytes: &[u8]) -> Self {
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

    /// Consume and return the inner string
    pub fn into_string(self) -> String {
        self.content
    }
}

#[allow(deprecated)]
impl WireCodec for ChecksummedString {
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
        Ok(Self::from_wire_bytes(bytes))
    }

    fn to_wire(&self) -> Vec<u8> {
        let mut bytes = self.content.as_bytes().to_vec();
        bytes.push(self.expected_checksum());
        bytes
    }

    fn as_text(&self) -> String {
        // Just return the content for basic text output
        self.content.clone()
    }

    // No numeric representation for strings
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

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn compute_checksum() {
        assert_eq!(ChecksummedString::compute_checksum(b""), 0);
        assert_eq!(ChecksummedString::compute_checksum(b"A"), 65);
        assert_eq!(ChecksummedString::compute_checksum(b"hello"), 20); // 532 mod 256
        assert_eq!(ChecksummedString::compute_checksum(b"FA8T034100037"), 0xD5);
    }

    #[test]
    fn from_content() {
        let cs = ChecksummedString::from_content("hello".to_string());
        assert_eq!(cs.as_str(), "hello");
        assert_eq!(cs.received_checksum(), 20);
        assert!(cs.is_valid());
    }

    #[test]
    fn from_wire_valid() {
        let cs = ChecksummedString::from_wire_bytes(b"hello\x14");
        assert_eq!(cs.as_str(), "hello");
        assert!(cs.is_valid());
    }

    #[test]
    fn from_wire_invalid_checksum() {
        let cs = ChecksummedString::from_wire_bytes(b"hello\xFF");
        assert_eq!(cs.as_str(), "hello");
        assert!(!cs.is_valid());
        assert_eq!(cs.received_checksum(), 0xFF);
        assert_eq!(cs.expected_checksum(), 20);
    }

    #[test]
    fn to_wire() {
        let cs = ChecksummedString::from_content("hello".to_string());
        assert_eq!(cs.to_wire(), b"hello\x14".to_vec());
    }

    #[test]
    fn display_valid() {
        let cs = ChecksummedString::from_content("hello".to_string());
        assert_eq!(format!("{}", cs), "hello [chk: 20 ✓]");
    }

    #[test]
    fn display_invalid() {
        let cs = ChecksummedString::new("hello".to_string(), 0xFF);
        assert_eq!(format!("{}", cs), "hello [chk: 255 ✗]");
    }

    #[test]
    fn roundtrip() {
        for content in ["", "A", "hello", "FA8T034100037"] {
            let cs = ChecksummedString::from_content(content.to_string());
            let wire = cs.to_wire();
            let decoded = ChecksummedString::from_wire_bytes(&wire);
            assert_eq!(cs.as_str(), decoded.as_str());
            assert!(decoded.is_valid());
        }
    }

    #[test]
    fn empty() {
        let cs = ChecksummedString::from_wire_bytes(b"");
        assert_eq!(cs.as_str(), "");
        assert!(cs.is_valid());
    }

    #[test]
    fn real_serial() {
        // Serial "FA8T034100037" has checksum 0xD5
        let cs = ChecksummedString::from_wire_bytes(b"FA8T034100037\xD5");
        assert_eq!(cs.as_str(), "FA8T034100037");
        assert!(cs.is_valid());
    }

    // Additional tests for full coverage

    #[test]
    fn into_string() {
        let cs = ChecksummedString::from_content("test".to_string());
        let s = cs.into_string();
        assert_eq!(s, "test");
    }

    #[test]
    fn as_ref() {
        let cs = ChecksummedString::from_content("test".to_string());
        let s: &str = cs.as_ref();
        assert_eq!(s, "test");
    }

    #[test]
    fn wire_codec_from_wire() {
        let cs = ChecksummedString::from_wire(b"ABC\x00").unwrap();
        // Should strip null bytes from content
        assert!(cs.as_str().contains('A'));
    }

    #[test]
    fn wire_codec_as_text() {
        let cs = ChecksummedString::from_content("hello".to_string());
        assert_eq!(cs.as_text(), "hello");
    }

    #[test]
    fn from_wire_filters_non_printable() {
        // Non-printable characters should be filtered
        let cs = ChecksummedString::from_wire_bytes(b"A\x01B\x02C\x00");
        assert_eq!(cs.as_str(), "ABC");
    }

    #[test]
    fn eq_and_clone() {
        let cs1 = ChecksummedString::from_content("test".to_string());
        let cs2 = cs1.clone();
        assert_eq!(cs1, cs2);
    }

    #[test]
    fn debug_impl() {
        let cs = ChecksummedString::from_content("test".to_string());
        let debug = format!("{:?}", cs);
        assert!(debug.contains("ChecksummedString"));
    }
}
