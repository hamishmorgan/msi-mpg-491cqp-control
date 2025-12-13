//! USB device manufacturer name type

use crate::error::{Error, Result};
use std::ops::Deref;

/// Manufacturer name
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct ManufacturerName(String);

impl ManufacturerName {
    /// Create a new manufacturer name
    pub fn try_new(value: String) -> Result<Self> {
        if value.trim().is_empty() {
            Err(Error::ParseError(
                "Manufacturer name cannot be empty".into(),
            ))
        } else {
            Ok(Self(value))
        }
    }

    /// Get the raw value
    pub fn value(&self) -> &str {
        &self.0
    }
}

impl TryFrom<String> for ManufacturerName {
    type Error = Error;

    fn try_from(value: String) -> Result<Self> {
        Self::try_new(value)
    }
}

impl Deref for ManufacturerName {
    type Target = str;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for ManufacturerName {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}", self.0)
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_valid() {
        let mfg = ManufacturerName::try_new("MSI".into()).unwrap();
        assert_eq!(mfg.value(), "MSI");
        assert_eq!(format!("{mfg}"), "MSI");
        assert_eq!(&*mfg, "MSI");
    }

    #[test]
    fn test_invalid() {
        assert!(ManufacturerName::try_new("".into()).is_err());
        assert!(ManufacturerName::try_new("   ".into()).is_err());
    }

    #[test]
    fn test_try_from() {
        let mfg: Result<ManufacturerName> = "Micro-Star".to_string().try_into();
        assert!(mfg.is_ok());

        let invalid: Result<ManufacturerName> = "".to_string().try_into();
        assert!(invalid.is_err());
    }
}
