//! USB device manufacturer name type

use std::ops::Deref;

/// Manufacturer name
#[derive(Debug, Clone, PartialEq, Eq)]
pub struct ManufacturerName(String);

impl ManufacturerName {
    /// Create a new manufacturer name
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

    /// Create a manufacturer name, panicking if invalid
    ///
    /// Use only in const contexts or when you're certain the value is valid.
    #[track_caller]
    pub fn new_unchecked(value: impl Into<String>) -> Self {
        Self::new(value).expect("manufacturer name cannot be empty")
    }

    /// Get the raw value
    pub fn value(&self) -> &str {
        &self.0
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
        let mfg = ManufacturerName::new("MSI").unwrap();
        assert_eq!(mfg.value(), "MSI");
        assert_eq!(format!("{mfg}"), "MSI");
        assert_eq!(&*mfg, "MSI");
    }

    #[test]
    fn test_invalid() {
        assert!(ManufacturerName::new("").is_none());
        assert!(ManufacturerName::new("   ").is_none());
    }

    #[test]
    fn test_new_unchecked() {
        let mfg = ManufacturerName::new_unchecked("Micro-Star");
        assert_eq!(mfg.value(), "Micro-Star");
    }

    #[test]
    #[should_panic(expected = "manufacturer name cannot be empty")]
    fn test_new_unchecked_panics() {
        ManufacturerName::new_unchecked("");
    }
}
