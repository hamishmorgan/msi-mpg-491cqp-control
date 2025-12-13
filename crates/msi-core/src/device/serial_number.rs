//! USB device serial number type

use std::ops::Deref;

/// Device serial number
#[derive(Debug, Clone, PartialEq, Eq, Hash)]
pub struct SerialNumber(String);

impl SerialNumber {
    /// Create a new serial number
    ///
    /// Returns `None` if the value is empty or only whitespace.
    pub fn new(value: impl Into<String>) -> Option<Self> {
        let value = value.into();
        if value.trim().is_empty() {
            None
        } else {
            Some(Self(value))
        }
    }

    /// Create a serial number, panicking if invalid
    ///
    /// Use only in const contexts or when you're certain the value is valid.
    #[track_caller]
    pub fn new_unchecked(value: impl Into<String>) -> Self {
        Self::new(value).expect("serial number cannot be empty")
    }

    /// Get the raw value
    pub fn value(&self) -> &str {
        &self.0
    }
}

impl Deref for SerialNumber {
    type Target = str;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for SerialNumber {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}", self.0)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[test]
    fn test_valid() {
        assert!(SerialNumber::new("ABC123").is_some());
    }

    #[test]
    fn test_invalid() {
        assert!(SerialNumber::new("").is_none());
        assert!(SerialNumber::new("   ").is_none());
    }

    #[test]
    fn test_display_and_deref() {
        let sn = SerialNumber::new("ABC123XYZ").unwrap();
        assert_eq!(format!("{sn}"), "ABC123XYZ");
        assert_eq!(sn.value(), "ABC123XYZ");
        assert_eq!(&*sn, "ABC123XYZ");
    }

    #[test]
    fn test_new_unchecked() {
        let sn = SerialNumber::new_unchecked("TEST123");
        assert_eq!(sn.value(), "TEST123");
    }

    #[test]
    fn test_equality() {
        assert_eq!(
            SerialNumber::new("ABC").unwrap(),
            SerialNumber::new("ABC").unwrap()
        );
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(SerialNumber::new("ABC").unwrap());
        assert!(set.contains(&SerialNumber::new("ABC").unwrap()));
    }
}
