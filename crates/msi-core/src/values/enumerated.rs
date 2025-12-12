//! Enumerated value type with named values

use super::{DecodeError, Value};

/// An enumerated value with named options.
///
/// Used for features with discrete named options like:
/// - KVM mode: Auto, Upstream, Type-C
/// - Response time: Off, Fast, Fastest
/// - Image mode: User, FPS, Racing, etc.
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct EnumValue {
    /// The raw numeric value
    value: u16,
    /// The index into the values/names arrays
    index: Option<usize>,
    /// Allowed values (static reference)
    values: &'static [u16],
    /// Human-readable names for each value (static reference)
    names: &'static [&'static str],
}

impl EnumValue {
    /// Create a new enum value if it's one of the allowed values
    pub fn new(
        value: u16,
        values: &'static [u16],
        names: &'static [&'static str],
    ) -> Option<Self> {
        let index = values.iter().position(|&v| v == value);
        if index.is_some() {
            Some(Self {
                value,
                index,
                values,
                names,
            })
        } else {
            None
        }
    }

    /// Create a new enum value, even if not in the allowed list
    ///
    /// This is useful for handling unexpected values from the monitor.
    pub fn new_unchecked(
        value: u16,
        values: &'static [u16],
        names: &'static [&'static str],
    ) -> Self {
        let index = values.iter().position(|&v| v == value);
        Self {
            value,
            index,
            values,
            names,
        }
    }

    /// Get the raw numeric value
    pub fn value(&self) -> u16 {
        self.value
    }

    /// Get the human-readable name, if this is a known value
    pub fn name(&self) -> Option<&'static str> {
        self.index.and_then(|i| self.names.get(i).copied())
    }

    /// Get the index into the values array, if known
    pub fn index(&self) -> Option<usize> {
        self.index
    }

    /// Get the allowed values
    pub fn allowed_values(&self) -> &'static [u16] {
        self.values
    }

    /// Get the names for each value
    pub fn allowed_names(&self) -> &'static [&'static str] {
        self.names
    }

    /// Decode from wire bytes with specific enum definition
    pub fn from_wire_enum(
        bytes: &[u8],
        values: &'static [u16],
        names: &'static [&'static str],
    ) -> Result<Self, DecodeError> {
        let s = std::str::from_utf8(bytes)?.trim_matches(['\0', '\r', ' ']);
        if s.is_empty() {
            return Err(DecodeError::InvalidNumber);
        }
        let v: u16 = s.parse()?;

        // Accept even if not in allowed list (for robustness)
        Ok(Self::new_unchecked(v, values, names))
    }
}

impl Value for EnumValue {
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
        // Without enum context, treat as arbitrary value
        static EMPTY_VALUES: &[u16] = &[];
        static EMPTY_NAMES: &[&str] = &[];
        Self::from_wire_enum(bytes, EMPTY_VALUES, EMPTY_NAMES)
    }

    fn to_wire(&self) -> Vec<u8> {
        format!("{:03}", self.value).into_bytes()
    }

    fn as_text(&self) -> String {
        match self.name() {
            Some(name) => name.to_string(),
            None => format!("Unknown({})", self.value),
        }
    }

    fn as_number(&self) -> Option<i64> {
        Some(self.value as i64)
    }

    fn from_number(n: i64) -> Option<Self> {
        if n >= 0 && n <= u16::MAX as i64 {
            static EMPTY_VALUES: &[u16] = &[];
            static EMPTY_NAMES: &[&str] = &[];
            Some(Self::new_unchecked(n as u16, EMPTY_VALUES, EMPTY_NAMES))
        } else {
            None
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    static TEST_VALUES: &[u16] = &[0, 1, 2];
    static TEST_NAMES: &[&str] = &["Auto", "Upstream", "Type-C"];

    #[test]
    fn new_valid() {
        let e = EnumValue::new(0, TEST_VALUES, TEST_NAMES).unwrap();
        assert_eq!(e.value(), 0);
        assert_eq!(e.name(), Some("Auto"));
        assert_eq!(e.index(), Some(0));
    }

    #[test]
    fn new_invalid() {
        assert!(EnumValue::new(99, TEST_VALUES, TEST_NAMES).is_none());
    }

    #[test]
    fn new_unchecked_unknown() {
        let e = EnumValue::new_unchecked(99, TEST_VALUES, TEST_NAMES);
        assert_eq!(e.value(), 99);
        assert_eq!(e.name(), None);
        assert_eq!(e.index(), None);
    }

    #[test]
    fn from_wire_enum() {
        let e = EnumValue::from_wire_enum(b"001", TEST_VALUES, TEST_NAMES).unwrap();
        assert_eq!(e.value(), 1);
        assert_eq!(e.name(), Some("Upstream"));
    }

    #[test]
    fn to_wire() {
        let e = EnumValue::new(2, TEST_VALUES, TEST_NAMES).unwrap();
        assert_eq!(e.to_wire(), b"002");
    }

    #[test]
    fn as_text_known() {
        let e = EnumValue::new(1, TEST_VALUES, TEST_NAMES).unwrap();
        assert_eq!(e.as_text(), "Upstream");
    }

    #[test]
    fn as_text_unknown() {
        let e = EnumValue::new_unchecked(99, TEST_VALUES, TEST_NAMES);
        assert_eq!(e.as_text(), "Unknown(99)");
    }

    #[test]
    fn roundtrip() {
        for &v in TEST_VALUES {
            let e = EnumValue::new(v, TEST_VALUES, TEST_NAMES).unwrap();
            let wire = e.to_wire();
            let decoded = EnumValue::from_wire_enum(&wire, TEST_VALUES, TEST_NAMES).unwrap();
            assert_eq!(e.value(), decoded.value());
        }
    }
}

