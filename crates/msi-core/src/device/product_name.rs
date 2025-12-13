//! USB device product name type

use crate::error::{Error, Result};
use std::ops::Deref;

/// Product name
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct ProductName(String);

impl ProductName {
    /// Create a new product name
    pub fn try_new(value: String) -> Result<Self> {
        if value.trim().is_empty() {
            Err(Error::ParseError("Product name cannot be empty".into()))
        } else {
            Ok(Self(value))
        }
    }

    /// Get the raw value
    pub fn value(&self) -> &str {
        &self.0
    }
}

impl TryFrom<String> for ProductName {
    type Error = Error;

    fn try_from(value: String) -> Result<Self> {
        Self::try_new(value)
    }
}

impl Deref for ProductName {
    type Target = str;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for ProductName {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}", self.0)
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_valid() {
        let name = ProductName::try_new("MPG 491CQP".into()).unwrap();
        assert_eq!(name.value(), "MPG 491CQP");
        assert_eq!(format!("{name}"), "MPG 491CQP");
        assert_eq!(&*name, "MPG 491CQP");
    }

    #[test]
    fn test_invalid() {
        assert!(ProductName::try_new("".into()).is_err());
        assert!(ProductName::try_new("   ".into()).is_err());
    }

    #[test]
    fn test_try_from() {
        let name: Result<ProductName> = "Monitor".to_string().try_into();
        assert!(name.is_ok());

        let invalid: Result<ProductName> = "".to_string().try_into();
        assert!(invalid.is_err());
    }
}
