//! Triple value type for RGB-style composite values

use super::DecodeError;
#[allow(deprecated)]
use super::WireCodec;

/// Three related values, typically for RGB color adjustments.
///
/// Wire format: "50,50,50" (comma-separated decimal values)
///
/// Used for: color_rgb (0x434), hue_rgb, saturation_rgb
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct Triple {
    /// First value (e.g., Red)
    pub a: u16,
    /// Second value (e.g., Green)
    pub b: u16,
    /// Third value (e.g., Blue)
    pub c: u16,
    /// Minimum value for each component
    min: u16,
    /// Maximum value for each component
    max: u16,
}

impl Triple {
    /// Create a new triple with explicit bounds
    pub fn new(a: u16, b: u16, c: u16, min: u16, max: u16) -> Option<Self> {
        if a >= min && a <= max && b >= min && b <= max && c >= min && c <= max {
            Some(Self { a, b, c, min, max })
        } else {
            None
        }
    }

    /// Create a triple with default 0-100 range
    pub fn new_default(a: u16, b: u16, c: u16) -> Option<Self> {
        Self::new(a, b, c, 0, 100)
    }

    /// Create a triple, clamping values to bounds
    pub fn new_clamped(a: u16, b: u16, c: u16, min: u16, max: u16) -> Self {
        Self {
            a: a.clamp(min, max),
            b: b.clamp(min, max),
            c: c.clamp(min, max),
            min,
            max,
        }
    }

    /// Get the components as a tuple
    pub fn components(&self) -> (u16, u16, u16) {
        (self.a, self.b, self.c)
    }

    /// Get the bounds
    pub fn bounds(&self) -> (u16, u16) {
        (self.min, self.max)
    }

    /// Decode from wire bytes with specific bounds
    pub fn from_wire_bounded(bytes: &[u8], min: u16, max: u16) -> Result<Self, DecodeError> {
        let s = std::str::from_utf8(bytes)?.trim_matches(['\0', '\r', ' ']);

        let parts: Vec<&str> = s.split(',').collect();
        if parts.len() != 3 {
            return Err(DecodeError::MalformedFormat(format!(
                "expected 3 comma-separated values, got {}",
                parts.len()
            )));
        }

        let a: u16 = parts[0]
            .trim()
            .parse()
            .map_err(|_| DecodeError::InvalidNumber)?;
        let b: u16 = parts[1]
            .trim()
            .parse()
            .map_err(|_| DecodeError::InvalidNumber)?;
        let c: u16 = parts[2]
            .trim()
            .parse()
            .map_err(|_| DecodeError::InvalidNumber)?;

        // Accept values even if out of range (for robustness)
        Ok(Self::new_clamped(a, b, c, min, max))
    }
}

#[allow(deprecated)]
impl WireCodec for Triple {
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
        Self::from_wire_bounded(bytes, 0, 100)
    }

    fn to_wire(&self) -> Vec<u8> {
        format!("{},{},{}", self.a, self.b, self.c).into_bytes()
    }

    fn as_text(&self) -> String {
        format!("{}, {}, {}", self.a, self.b, self.c)
    }

    // No single numeric representation for triples
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn new_valid() {
        let t = Triple::new(50, 50, 50, 0, 100).unwrap();
        assert_eq!(t.components(), (50, 50, 50));
    }

    #[test]
    fn new_invalid() {
        assert!(Triple::new(101, 50, 50, 0, 100).is_none());
        assert!(Triple::new(50, 101, 50, 0, 100).is_none());
        assert!(Triple::new(50, 50, 101, 0, 100).is_none());
    }

    #[test]
    fn new_clamped() {
        let t = Triple::new_clamped(150, 50, 0, 0, 100);
        assert_eq!(t.components(), (100, 50, 0));
    }

    #[test]
    fn from_wire() {
        let t = Triple::from_wire(b"50,50,50").unwrap();
        assert_eq!(t.components(), (50, 50, 50));
    }

    #[test]
    fn from_wire_with_whitespace() {
        let t = Triple::from_wire(b"50, 50, 50\r").unwrap();
        assert_eq!(t.components(), (50, 50, 50));
    }

    #[test]
    fn from_wire_invalid() {
        assert!(Triple::from_wire(b"50,50").is_err()); // Too few
        assert!(Triple::from_wire(b"50,50,50,50").is_err()); // Too many
        assert!(Triple::from_wire(b"abc").is_err()); // Not numeric
    }

    #[test]
    fn to_wire() {
        let t = Triple::new_default(10, 20, 30).unwrap();
        assert_eq!(t.to_wire(), b"10,20,30");
    }

    #[test]
    fn as_text() {
        let t = Triple::new_default(10, 20, 30).unwrap();
        assert_eq!(t.as_text(), "10, 20, 30");
    }

    #[test]
    fn roundtrip() {
        for (a, b, c) in [(0, 0, 0), (50, 50, 50), (100, 100, 100), (10, 20, 30)] {
            let t = Triple::new_default(a, b, c).unwrap();
            let wire = t.to_wire();
            let decoded = Triple::from_wire(&wire).unwrap();
            assert_eq!(t.components(), decoded.components());
        }
    }

    #[test]
    fn bounds() {
        let t = Triple::new(50, 50, 50, 0, 100).unwrap();
        assert_eq!(t.bounds(), (0, 100));
    }
}
