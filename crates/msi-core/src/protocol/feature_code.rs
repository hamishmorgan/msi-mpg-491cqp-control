//! Feature code type for wire encoding
//!
//! This module defines [`FeatureCode`], a 20-bit value used to identify monitor
//! features in the MSI USB HID protocol.
//!
//! # Wire Format
//!
//! Feature codes are encoded as 5 bytes using BCD-ASCII encoding:
//! - 0x0-0x9 → '0'-'9' (0x30-0x39)
//! - 0xA-0xF → ':;<=>?' (0x3A-0x3F)
//!
//! # Example
//!
//! ```
//! use msi_core::protocol::FeatureCode;
//!
//! // Create from numeric value
//! let code = FeatureCode::new(0x400);
//! assert_eq!(code.value(), 0x400);
//!
//! // Encode to wire format
//! assert_eq!(code.encode(), *b"00400");
//!
//! // Decode from wire format
//! let decoded = FeatureCode::decode(b"008>0").unwrap();
//! assert_eq!(decoded.value(), 0x8E0);
//! ```
//!
//! # Known Feature Codes
//!
//! For named constants (e.g., `BRIGHTNESS`, `CONTRAST`), see the
//! [`features::FeatureCode`](crate::features::FeatureCode) re-export which
//! includes all known feature code constants for the supported monitors.

use super::encoding::{EncodingError, bcd_ascii};

/// Feature code identifier (20-bit value)
///
/// Represents a monitor feature as a 20-bit integer. Feature codes are encoded
/// as 5 BCD-ASCII bytes for the wire protocol, but stored internally as integers
/// for clarity and type safety.
///
/// This is a wire-level primitive. For named constants, see the re-export in
/// [`crate::features::FeatureCode`].
#[derive(Copy, Clone, PartialEq, Eq, Hash, PartialOrd, Ord)]
pub struct FeatureCode(u32);

impl FeatureCode {
    /// Maximum value for a 5-nibble (20-bit) feature code
    pub const MAX_VALUE: u32 = 0xFFFFF;

    /// Create a new feature code from a 20-bit value (const-friendly)
    ///
    /// # Panics
    ///
    /// Panics if `value > 0xFFFFF` (20 bits).
    ///
    /// # Example
    /// ```
    /// use msi_core::protocol::FeatureCode;
    /// const MY_FEATURE: FeatureCode = FeatureCode::new(0x400);
    /// ```
    #[inline]
    pub const fn new(value: u32) -> Self {
        assert!(value <= Self::MAX_VALUE, "Feature code exceeds 20 bits");
        Self(value)
    }

    /// Create a new feature code, returning `None` if out of range
    ///
    /// # Example
    /// ```
    /// use msi_core::protocol::FeatureCode;
    /// assert!(FeatureCode::try_new(0x400).is_some());
    /// assert!(FeatureCode::try_new(0x100000).is_none()); // > 20 bits
    /// ```
    #[inline]
    pub const fn try_new(value: u32) -> Option<Self> {
        if value <= Self::MAX_VALUE {
            Some(Self(value))
        } else {
            None
        }
    }

    /// Decode from BCD-ASCII encoded bytes (wire format)
    ///
    /// # Errors
    ///
    /// Returns an error if any byte is not a valid BCD-ASCII nibble (0x30-0x3F).
    ///
    /// # Example
    /// ```
    /// use msi_core::protocol::FeatureCode;
    /// let code = FeatureCode::decode(b"00400").unwrap();
    /// assert_eq!(code.value(), 0x400);
    ///
    /// let kvm = FeatureCode::decode(b"008>0").unwrap();
    /// assert_eq!(kvm.value(), 0x8E0);
    /// ```
    pub fn decode(bytes: &[u8; 5]) -> Result<Self, EncodingError> {
        let value = bcd_ascii::decode_n::<5>(bytes)?;
        Ok(Self(value))
    }

    /// Encode to BCD-ASCII bytes (wire format)
    ///
    /// # Example
    /// ```
    /// use msi_core::protocol::FeatureCode;
    /// assert_eq!(FeatureCode::new(0x400).encode(), *b"00400");
    /// assert_eq!(FeatureCode::new(0x8E0).encode(), *b"008>0");
    /// ```
    #[inline]
    pub const fn encode(&self) -> [u8; 5] {
        bcd_ascii::encode_n::<5>(self.0)
    }

    /// Get the raw 20-bit value
    #[inline]
    pub const fn value(&self) -> u32 {
        self.0
    }

    /// Get encoded representation as a string slice
    ///
    /// Note: This allocates a temporary buffer. For repeated use, call `encode()`
    /// once and convert to string.
    pub fn as_encoded_str(&self) -> String {
        let bytes = self.encode();
        // Safety: BCD-ASCII bytes are always valid UTF-8 (0x30-0x3F)
        unsafe { String::from_utf8_unchecked(bytes.to_vec()) }
    }
}

impl std::fmt::Debug for FeatureCode {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "FeatureCode(0x{:05X})", self.0)
    }
}

impl std::fmt::Display for FeatureCode {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "0x{:05X}", self.0)
    }
}

impl From<FeatureCode> for u32 {
    fn from(code: FeatureCode) -> u32 {
        code.0
    }
}

impl AsRef<u32> for FeatureCode {
    fn as_ref(&self) -> &u32 {
        &self.0
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_new() {
        let code = FeatureCode::new(0x400);
        assert_eq!(code.value(), 0x400);
    }

    #[test]
    #[should_panic(expected = "exceeds 20 bits")]
    fn test_new_out_of_range() {
        let _ = FeatureCode::new(0x100000);
    }

    #[test]
    fn test_try_new() {
        assert!(FeatureCode::try_new(0x400).is_some());
        assert!(FeatureCode::try_new(0xFFFFF).is_some());
        assert!(FeatureCode::try_new(0x100000).is_none());
    }

    #[test]
    fn test_encode() {
        assert_eq!(FeatureCode::new(0x400).encode(), *b"00400");
        assert_eq!(FeatureCode::new(0x410).encode(), *b"00410");
        assert_eq!(FeatureCode::new(0x8E0).encode(), *b"008>0");
        assert_eq!(FeatureCode::new(0x1C0).encode(), *b"001<0");
        assert_eq!(FeatureCode::new(0x2B0).encode(), *b"002;0");
        assert_eq!(FeatureCode::new(0x4A0).encode(), *b"004:0");
    }

    #[test]
    fn test_decode() {
        assert_eq!(FeatureCode::decode(b"00400").unwrap().value(), 0x400);
        assert_eq!(FeatureCode::decode(b"008>0").unwrap().value(), 0x8E0);
        assert_eq!(FeatureCode::decode(b"001<0").unwrap().value(), 0x1C0);
    }

    #[test]
    fn test_decode_invalid() {
        assert!(FeatureCode::decode(b"ABCDE").is_err());
        assert!(FeatureCode::decode(b"00@00").is_err());
    }

    #[test]
    fn test_roundtrip() {
        let original = 0x8E0;
        let code = FeatureCode::new(original);
        let encoded = code.encode();
        let decoded = FeatureCode::decode(&encoded).unwrap();
        assert_eq!(decoded.value(), original);
    }

    #[test]
    fn test_display() {
        assert_eq!(format!("{}", FeatureCode::new(0x400)), "0x00400");
        assert_eq!(format!("{}", FeatureCode::new(0x8E0)), "0x008E0");
    }

    #[test]
    fn test_eq_and_hash() {
        use std::collections::HashSet;

        let code1 = FeatureCode::new(0x400);
        let code2 = FeatureCode::new(0x400);
        let code3 = FeatureCode::new(0x410);

        assert_eq!(code1, code2);
        assert_ne!(code1, code3);

        let mut set = HashSet::new();
        set.insert(code1);
        assert!(set.contains(&code2));
        assert!(!set.contains(&code3));
    }

    #[test]
    fn test_all_hex_digits_encode() {
        assert_eq!(FeatureCode::new(0x1234).encode(), *b"01234");
        assert_eq!(FeatureCode::new(0x56789).encode(), *b"56789");
        assert_eq!(FeatureCode::new(0xABCDE).encode(), *b":;<=>");
        assert_eq!(FeatureCode::new(0xF).encode(), *b"0000?");
    }

    #[test]
    fn test_encode_special_chars() {
        // 0xA = ':', 0xB = ';', 0xC = '<', 0xD = '=', 0xE = '>', 0xF = '?'
        assert_eq!(FeatureCode::new(0xA00).encode(), *b"00:00");
        assert_eq!(FeatureCode::new(0xB00).encode(), *b"00;00");
        assert_eq!(FeatureCode::new(0xC00).encode(), *b"00<00");
        assert_eq!(FeatureCode::new(0xD00).encode(), *b"00=00");
        assert_eq!(FeatureCode::new(0xE00).encode(), *b"00>00");
        assert_eq!(FeatureCode::new(0xF00).encode(), *b"00?00");
    }

    #[test]
    fn test_debug_format() {
        assert_eq!(
            format!("{:?}", FeatureCode::new(0x400)),
            "FeatureCode(0x00400)"
        );
        assert_eq!(
            format!("{:?}", FeatureCode::new(0x8E0)),
            "FeatureCode(0x008E0)"
        );
    }

    #[test]
    fn test_ord() {
        assert!(FeatureCode::new(0x400) < FeatureCode::new(0x410));
        assert!(FeatureCode::new(0x100) < FeatureCode::new(0x200));

        let mut codes = vec![
            FeatureCode::new(0x8E0),
            FeatureCode::new(0x400),
            FeatureCode::new(0x410),
        ];
        codes.sort();
        assert_eq!(
            codes,
            vec![
                FeatureCode::new(0x400),
                FeatureCode::new(0x410),
                FeatureCode::new(0x8E0),
            ]
        );
    }

    #[test]
    fn test_from_trait() {
        let code = FeatureCode::new(0x400);
        let value: u32 = code.into();
        assert_eq!(value, 0x400);
    }

    #[test]
    fn test_as_ref() {
        let code = FeatureCode::new(0x400);
        let value_ref: &u32 = code.as_ref();
        assert_eq!(*value_ref, 0x400);

        // Works with generic code expecting AsRef<u32>
        fn accepts_as_ref(x: impl AsRef<u32>) -> u32 {
            *x.as_ref()
        }
        assert_eq!(accepts_as_ref(FeatureCode::new(0x8E0)), 0x8E0);
    }
}
