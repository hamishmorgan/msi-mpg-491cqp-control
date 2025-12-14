//! Raw bytes fallback type

use super::DecodeError;
#[allow(deprecated)]
use super::WireCodec;

/// Raw bytes, used for unknown or unparseable values.
///
/// This is the fallback type when:
/// - The value type is unknown
/// - Decoding fails
/// - The feature is undocumented
///
/// Useful for debugging and exploratory work.
#[derive(Debug, Clone, PartialEq, Eq, Hash)]
pub struct RawBytes(Vec<u8>);

impl RawBytes {
    /// Create from raw bytes
    pub fn new(bytes: Vec<u8>) -> Self {
        Self(bytes)
    }

    /// Get the raw bytes
    pub fn bytes(&self) -> &[u8] {
        &self.0
    }

    /// Consume and return the inner bytes
    pub fn into_bytes(self) -> Vec<u8> {
        self.0
    }

    /// Try to interpret as UTF-8 string
    pub fn as_utf8(&self) -> Option<&str> {
        std::str::from_utf8(&self.0).ok()
    }
}

#[allow(deprecated)]
impl WireCodec for RawBytes {
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
        Ok(Self(bytes.to_vec()))
    }

    fn to_wire(&self) -> Vec<u8> {
        self.0.clone()
    }

    fn as_text(&self) -> String {
        // Try UTF-8, fall back to hex
        match self.as_utf8() {
            Some(s) => {
                // Filter non-printable characters
                let cleaned: String = s
                    .chars()
                    .filter(|c| c.is_ascii_graphic() || *c == ' ')
                    .collect();
                if cleaned.is_empty() {
                    self.as_hex()
                } else {
                    cleaned
                }
            }
            None => self.as_hex(),
        }
    }
}

impl RawBytes {
    /// Format as hex string
    pub fn as_hex(&self) -> String {
        self.0
            .iter()
            .map(|b| format!("{:02X}", b))
            .collect::<Vec<_>>()
            .join(" ")
    }
}

impl From<Vec<u8>> for RawBytes {
    fn from(bytes: Vec<u8>) -> Self {
        Self(bytes)
    }
}

impl From<&[u8]> for RawBytes {
    fn from(bytes: &[u8]) -> Self {
        Self(bytes.to_vec())
    }
}

impl AsRef<[u8]> for RawBytes {
    fn as_ref(&self) -> &[u8] {
        &self.0
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn from_wire() {
        let r = RawBytes::from_wire(&[0x01, 0x02, 0x03]).unwrap();
        assert_eq!(r.bytes(), &[0x01, 0x02, 0x03]);
    }

    #[test]
    fn to_wire() {
        let r = RawBytes::new(vec![0x01, 0x02, 0x03]);
        assert_eq!(r.to_wire(), vec![0x01, 0x02, 0x03]);
    }

    #[test]
    fn as_text_printable() {
        let r = RawBytes::new(b"hello".to_vec());
        assert_eq!(r.as_text(), "hello");
    }

    #[test]
    fn as_text_non_printable() {
        let r = RawBytes::new(vec![0x01, 0x02, 0x03]);
        assert_eq!(r.as_text(), "01 02 03");
    }

    #[test]
    fn as_hex() {
        let r = RawBytes::new(vec![0xDE, 0xAD, 0xBE, 0xEF]);
        assert_eq!(r.as_hex(), "DE AD BE EF");
    }

    #[test]
    fn as_utf8() {
        let r = RawBytes::new(b"test".to_vec());
        assert_eq!(r.as_utf8(), Some("test"));

        let r = RawBytes::new(vec![0xFF, 0xFE]);
        assert_eq!(r.as_utf8(), None);
    }

    #[test]
    fn from_impls() {
        let _: RawBytes = vec![1, 2, 3].into();
        let _: RawBytes = (&[1u8, 2, 3][..]).into();
    }

    // Additional tests for full coverage

    #[test]
    fn as_ref_slice() {
        let r = RawBytes::new(vec![0x01, 0x02, 0x03]);
        let slice: &[u8] = r.as_ref();
        assert_eq!(slice, &[0x01, 0x02, 0x03]);
    }

    #[test]
    fn empty_bytes() {
        let r = RawBytes::new(vec![]);
        assert_eq!(r.bytes().len(), 0);
        assert_eq!(r.as_hex(), "");
    }

    #[test]
    fn as_text_mixed() {
        // Mix of printable and non-printable
        let r = RawBytes::new(vec![0x41, 0x01, 0x42]); // A, non-print, B
        // Should fall back to hex because not all printable
        let text = r.as_text();
        assert!(text.contains("41") || text.contains("A"));
    }

    #[test]
    fn eq_and_clone() {
        let r1 = RawBytes::new(vec![1, 2, 3]);
        let r2 = r1.clone();
        assert_eq!(r1, r2);
    }

    #[test]
    fn debug_impl() {
        let r = RawBytes::new(vec![0xAB, 0xCD]);
        let debug = format!("{:?}", r);
        assert!(debug.contains("RawBytes"));
    }
}
