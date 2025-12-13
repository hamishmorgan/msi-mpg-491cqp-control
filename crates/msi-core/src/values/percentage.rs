//! Percentage value type (0-100) for wire encoding
//!
//! Note: There is also `types::Percentage` which is a domain model type.
//! This type (`WirePercentage`) is specifically for encoding/decoding values
//! to/from the USB HID wire format.

use super::{DecodeError, Value};

/// A percentage value in the range 0-100 for wire encoding.
///
/// This is the most common value type for monitor features like
/// brightness, contrast, sharpness, etc.
///
/// Note: This is distinct from `types::Percentage` which is the domain model.
/// `WirePercentage` implements the `Value` trait for wire encoding/decoding.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct WirePercentage(u8);

impl WirePercentage {
    /// Create a new percentage if value is in range 0-100
    pub fn new(value: u8) -> Option<Self> {
        (value <= 100).then_some(Self(value))
    }

    /// Create a new percentage, clamping to 0-100
    pub fn new_clamped(value: u8) -> Self {
        Self(value.min(100))
    }

    /// Get the raw percentage value (0-100)
    pub fn value(&self) -> u8 {
        self.0
    }
}

impl Value for WirePercentage {
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
        let s = std::str::from_utf8(bytes)?.trim_matches(['\0', '\r', ' ']);
        if s.is_empty() {
            return Err(DecodeError::InvalidNumber);
        }
        let v: u16 = s.parse()?;
        if v > 100 {
            return Err(DecodeError::OutOfRange {
                value: v as i64,
                min: 0,
                max: 100,
            });
        }
        Ok(Self(v as u8))
    }

    fn to_wire(&self) -> Vec<u8> {
        format!("{:03}", self.0).into_bytes()
    }

    fn as_text(&self) -> String {
        format!("{}%", self.0)
    }

    fn as_number(&self) -> Option<i64> {
        Some(self.0 as i64)
    }

    fn from_number(n: i64) -> Option<Self> {
        if (0..=100).contains(&n) {
            Some(Self(n as u8))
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
        assert!(WirePercentage::new(0).is_some());
        assert!(WirePercentage::new(50).is_some());
        assert!(WirePercentage::new(100).is_some());
    }

    #[test]
    fn new_invalid() {
        assert!(WirePercentage::new(101).is_none());
        assert!(WirePercentage::new(255).is_none());
    }

    #[test]
    fn new_clamped() {
        assert_eq!(WirePercentage::new_clamped(150).value(), 100);
        assert_eq!(WirePercentage::new_clamped(50).value(), 50);
    }

    #[test]
    fn from_wire_valid() {
        assert_eq!(WirePercentage::from_wire(b"000").unwrap().value(), 0);
        assert_eq!(WirePercentage::from_wire(b"050").unwrap().value(), 50);
        assert_eq!(WirePercentage::from_wire(b"100").unwrap().value(), 100);
        assert_eq!(WirePercentage::from_wire(b"75\r\0").unwrap().value(), 75);
    }

    #[test]
    fn from_wire_invalid() {
        assert!(WirePercentage::from_wire(b"101").is_err());
        assert!(WirePercentage::from_wire(b"abc").is_err());
        assert!(WirePercentage::from_wire(b"").is_err());
    }

    #[test]
    fn to_wire() {
        assert_eq!(WirePercentage::new(0).unwrap().to_wire(), b"000");
        assert_eq!(WirePercentage::new(75).unwrap().to_wire(), b"075");
        assert_eq!(WirePercentage::new(100).unwrap().to_wire(), b"100");
    }

    #[test]
    fn as_text() {
        assert_eq!(WirePercentage::new(75).unwrap().as_text(), "75%");
        assert_eq!(WirePercentage::new(0).unwrap().as_text(), "0%");
        assert_eq!(WirePercentage::new(100).unwrap().as_text(), "100%");
    }

    #[test]
    fn roundtrip() {
        for v in [0, 25, 50, 75, 100] {
            let p = WirePercentage::new(v).unwrap();
            let wire = p.to_wire();
            let decoded = WirePercentage::from_wire(&wire).unwrap();
            assert_eq!(p, decoded);
        }
    }

    #[test]
    fn numeric_conversion() {
        assert_eq!(WirePercentage::new(75).unwrap().as_number(), Some(75));
        assert_eq!(WirePercentage::from_number(50), WirePercentage::new(50));
        assert_eq!(WirePercentage::from_number(101), None);
        assert_eq!(WirePercentage::from_number(-1), None);
    }
}
