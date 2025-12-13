//! USB device serial number type

use crate::error::{Error, Result};
use std::ops::Deref;

/// Device serial number
#[derive(Debug, Clone, PartialEq, Eq, Hash)]
pub struct SerialNumber(String);

impl SerialNumber {
    /// Create a new serial number
    pub fn try_new(value: String) -> Result<Self> {
        if value.trim().is_empty() {
            Err(Error::ParseError("Serial number cannot be empty".into()))
        } else {
            Ok(Self(value))
        }
    }

    /// Get the raw value
    pub fn value(&self) -> &str {
        &self.0
    }
}

impl TryFrom<String> for SerialNumber {
    type Error = Error;

    fn try_from(value: String) -> Result<Self> {
        Self::try_new(value)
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
        assert!(SerialNumber::try_new("ABC123".into()).is_ok());
    }

    #[test]
    fn test_invalid() {
        assert!(SerialNumber::try_new("".into()).is_err());
        assert!(SerialNumber::try_new("   ".into()).is_err());
    }

    #[test]
    fn test_display_and_deref() {
        let sn = SerialNumber::try_new("ABC123XYZ".into()).unwrap();
        assert_eq!(format!("{sn}"), "ABC123XYZ");
        assert_eq!(sn.value(), "ABC123XYZ");
        assert_eq!(&*sn, "ABC123XYZ");
    }

    #[test]
    fn test_try_from() {
        let sn: Result<SerialNumber> = "TEST123".to_string().try_into();
        assert!(sn.is_ok());

        let invalid: Result<SerialNumber> = "".to_string().try_into();
        assert!(invalid.is_err());
    }

    #[test]
    fn test_equality() {
        assert_eq!(
            SerialNumber::try_new("ABC".into()).unwrap(),
            SerialNumber::try_new("ABC".into()).unwrap()
        );
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(SerialNumber::try_new("ABC".into()).unwrap());
        assert!(set.contains(&SerialNumber::try_new("ABC".into()).unwrap()));
    }
}
