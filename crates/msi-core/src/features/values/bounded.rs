//! Bounded integer value type with arbitrary range

use super::DecodeError;
#[allow(deprecated)]
use super::WireCodec;

/// An integer value with explicit min/max bounds.
///
/// Used for features that have non-percentage ranges like:
/// - Sharpness (0-5)
/// - Response time (0-3)
/// - Refresh rate overrides (0-9999)
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct BoundedValue {
    value: u16,
    min: u16,
    max: u16,
}

impl BoundedValue {
    /// Create a new bounded value if within range
    pub fn new(value: u16, min: u16, max: u16) -> Option<Self> {
        if value >= min && value <= max {
            Some(Self { value, min, max })
        } else {
            None
        }
    }

    /// Create a bounded value, clamping to the range
    pub fn new_clamped(value: u16, min: u16, max: u16) -> Self {
        Self {
            value: value.clamp(min, max),
            min,
            max,
        }
    }

    /// Create a percentage value (0-100), clamping to range
    pub fn percentage(value: u8) -> Self {
        Self::new_clamped(value as u16, 0, 100)
    }

    /// Check if this value represents a percentage (0-100 range)
    pub fn is_percentage(&self) -> bool {
        self.min == 0 && self.max == 100
    }

    /// Get the value
    pub fn value(&self) -> u16 {
        self.value
    }

    /// Get the minimum allowed value
    pub fn min(&self) -> u16 {
        self.min
    }

    /// Get the maximum allowed value
    pub fn max(&self) -> u16 {
        self.max
    }

    /// Decode from wire bytes with specific bounds
    pub fn from_wire_ranged(bytes: &[u8], min: u16, max: u16) -> Result<Self, DecodeError> {
        let s = std::str::from_utf8(bytes)?.trim_matches(['\0', '\r', ' ']);
        if s.is_empty() {
            return Err(DecodeError::InvalidNumber);
        }
        let v: u16 = s.parse()?;
        if v < min || v > max {
            return Err(DecodeError::OutOfRange {
                value: v as i64,
                min: min as i64,
                max: max as i64,
            });
        }
        Ok(Self { value: v, min, max })
    }
}

#[allow(deprecated)]
impl WireCodec for BoundedValue {
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
        // Without range context, accept any u16
        Self::from_wire_ranged(bytes, 0, u16::MAX)
    }

    fn to_wire(&self) -> Vec<u8> {
        if self.value > 999 {
            format!("{:04}", self.value).into_bytes()
        } else {
            format!("{:03}", self.value).into_bytes()
        }
    }

    fn as_text(&self) -> String {
        self.value.to_string()
    }

    fn as_number(&self) -> Option<i64> {
        Some(self.value as i64)
    }

    fn from_number(n: i64) -> Option<Self> {
        if n >= 0 && n <= u16::MAX as i64 {
            Some(Self {
                value: n as u16,
                min: 0,
                max: u16::MAX,
            })
        } else {
            None
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn new_valid() {
        assert!(BoundedValue::new(50, 0, 100).is_some());
        assert!(BoundedValue::new(0, 0, 100).is_some());
        assert!(BoundedValue::new(100, 0, 100).is_some());
    }

    #[test]
    fn new_invalid() {
        assert!(BoundedValue::new(101, 0, 100).is_none());
        assert!(BoundedValue::new(0, 10, 100).is_none());
    }

    #[test]
    fn new_clamped() {
        let v = BoundedValue::new_clamped(150, 0, 100);
        assert_eq!(v.value(), 100);

        let v = BoundedValue::new_clamped(5, 10, 100);
        assert_eq!(v.value(), 10);
    }

    #[test]
    fn from_wire_ranged() {
        let v = BoundedValue::from_wire_ranged(b"050", 0, 100).unwrap();
        assert_eq!(v.value(), 50);
        assert_eq!(v.min(), 0);
        assert_eq!(v.max(), 100);
    }

    #[test]
    fn from_wire_ranged_invalid() {
        assert!(BoundedValue::from_wire_ranged(b"101", 0, 100).is_err());
        assert!(BoundedValue::from_wire_ranged(b"abc", 0, 100).is_err());
    }

    #[test]
    fn to_wire_3_digit() {
        let v = BoundedValue::new(75, 0, 100).unwrap();
        assert_eq!(v.to_wire(), b"075");
    }

    #[test]
    fn to_wire_4_digit() {
        let v = BoundedValue::new(3001, 0, 9999).unwrap();
        assert_eq!(v.to_wire(), b"3001");
    }

    #[test]
    fn as_text() {
        let v = BoundedValue::new(75, 0, 100).unwrap();
        assert_eq!(v.as_text(), "75");
    }

    #[test]
    fn roundtrip() {
        for val in [0, 50, 100, 500, 1000, 9999] {
            let v = BoundedValue::new_clamped(val, 0, 9999);
            let wire = v.to_wire();
            let decoded = BoundedValue::from_wire_ranged(&wire, 0, 9999).unwrap();
            assert_eq!(v.value(), decoded.value());
        }
    }

    // Additional tests for full coverage

    #[test]
    fn percentage_creator() {
        let v = BoundedValue::percentage(75);
        assert_eq!(v.value(), 75);
        assert!(v.is_percentage());
    }

    #[test]
    fn percentage_clamps() {
        let v = BoundedValue::percentage(200);
        assert_eq!(v.value(), 100);
    }

    #[test]
    fn is_percentage_true() {
        let v = BoundedValue::new(50, 0, 100).unwrap();
        assert!(v.is_percentage());
    }

    #[test]
    fn is_percentage_false() {
        let v = BoundedValue::new(3, 0, 5).unwrap();
        assert!(!v.is_percentage());
    }

    #[test]
    fn from_wire_with_padding() {
        let v = BoundedValue::from_wire_ranged(b"050\r\0", 0, 100).unwrap();
        assert_eq!(v.value(), 50);
    }

    #[test]
    fn from_wire_with_spaces() {
        let v = BoundedValue::from_wire_ranged(b" 050 ", 0, 100).unwrap();
        assert_eq!(v.value(), 50);
    }

    #[test]
    fn wire_codec_from_wire() {
        let v = BoundedValue::from_wire(b"042").unwrap();
        assert_eq!(v.value(), 42);
        // Uses 0..u16::MAX range
    }

    #[test]
    fn wire_codec_as_number() {
        let v = BoundedValue::new(75, 0, 100).unwrap();
        assert_eq!(v.as_number(), Some(75));
    }

    #[test]
    fn wire_codec_from_number_valid() {
        let v = BoundedValue::from_number(42).unwrap();
        assert_eq!(v.value(), 42);
    }

    #[test]
    fn wire_codec_from_number_negative() {
        assert!(BoundedValue::from_number(-1).is_none());
    }

    #[test]
    fn wire_codec_from_number_too_large() {
        assert!(BoundedValue::from_number(i64::MAX).is_none());
    }

    #[test]
    fn hash_impl() {
        use std::collections::HashSet;
        let mut set = HashSet::new();
        set.insert(BoundedValue::new(50, 0, 100).unwrap());
        assert!(set.contains(&BoundedValue::new(50, 0, 100).unwrap()));
    }

    #[test]
    fn copy_impl() {
        let v1 = BoundedValue::new(50, 0, 100).unwrap();
        let v2 = v1; // Copy
        assert_eq!(v1.value(), v2.value());
    }

    #[test]
    fn debug_impl() {
        let v = BoundedValue::new(50, 0, 100).unwrap();
        let debug = format!("{:?}", v);
        assert!(debug.contains("BoundedValue"));
    }
}
