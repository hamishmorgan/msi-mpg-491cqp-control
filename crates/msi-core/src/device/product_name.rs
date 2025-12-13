//! USB device product name type

use std::ops::Deref;

/// Product name
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct ProductName(String);

impl ProductName {
    /// Create a new product name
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

    /// Create a product name, panicking if invalid
    ///
    /// Use only in const contexts or when you're certain the value is valid.
    #[track_caller]
    pub fn new_unchecked(value: impl Into<String>) -> Self {
        Self::new(value).expect("product name cannot be empty")
    }

    /// Get the raw value
    pub fn value(&self) -> &str {
        &self.0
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
        let name = ProductName::new("MPG 491CQP").unwrap();
        assert_eq!(name.value(), "MPG 491CQP");
        assert_eq!(format!("{name}"), "MPG 491CQP");
        assert_eq!(&*name, "MPG 491CQP");
    }

    #[test]
    fn test_invalid() {
        assert!(ProductName::new("").is_none());
        assert!(ProductName::new("   ").is_none());
    }

    #[test]
    fn test_new_unchecked() {
        let name = ProductName::new_unchecked("Monitor");
        assert_eq!(name.value(), "Monitor");
    }
}
