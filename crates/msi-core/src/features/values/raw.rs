//! Raw bytes fallback type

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

    /// Get a text representation of this value
    ///
    /// Tries UTF-8 first (filtering non-printable chars), falls back to hex.
    pub fn as_text(&self) -> String {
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
    fn new_and_bytes() {
        let r = RawBytes::new(vec![0x01, 0x02, 0x03]);
        assert_eq!(r.bytes(), &[0x01, 0x02, 0x03]);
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
    fn as_hex_mixed() {
        // Mix of printable and non-printable - as_hex is always consistent
        let r = RawBytes::new(vec![0x41, 0x01, 0x42]); // A, non-print, B
        assert_eq!(r.as_hex(), "41 01 42");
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
