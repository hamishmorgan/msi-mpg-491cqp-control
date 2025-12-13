//! Monitor firmware version

use std::ops::Deref;

/// Firmware version
#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord, Hash)]
pub struct FirmwareVersion(u16);

impl FirmwareVersion {
    /// Create a new firmware version
    pub fn new(value: u16) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }

    /// Get major version
    pub fn major(&self) -> u16 {
        self.0 / 10
    }

    /// Get minor version
    pub fn minor(&self) -> u16 {
        self.0 % 10
    }
}

impl From<u16> for FirmwareVersion {
    fn from(value: u16) -> Self {
        Self(value)
    }
}

impl Deref for FirmwareVersion {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for FirmwareVersion {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "v{}.{}", self.major(), self.minor())
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[test]
    fn test_display() {
        let fw = FirmwareVersion::new(13);
        assert_eq!(format!("{fw}"), "v1.3");
        assert_eq!(fw.major(), 1);
        assert_eq!(fw.minor(), 3);
    }

    #[test]
    fn test_edge_cases() {
        // Single digit version
        let fw = FirmwareVersion::new(5);
        assert_eq!(fw.major(), 0);
        assert_eq!(fw.minor(), 5);
        assert_eq!(format!("{fw}"), "v0.5");

        // Two digit version
        let fw2 = FirmwareVersion::new(45);
        assert_eq!(fw2.major(), 4);
        assert_eq!(fw2.minor(), 5);
        assert_eq!(format!("{fw2}"), "v4.5");

        // Larger version
        let fw3 = FirmwareVersion::new(123);
        assert_eq!(fw3.major(), 12);
        assert_eq!(fw3.minor(), 3);
        assert_eq!(format!("{fw3}"), "v12.3");
    }

    #[test]
    fn test_from_and_deref() {
        let fw: FirmwareVersion = 42u16.into();
        assert_eq!(fw.value(), 42);
        assert_eq!(*fw, 42);
    }

    #[test]
    fn test_ordering() {
        let fw1 = FirmwareVersion::new(10);
        let fw2 = FirmwareVersion::new(20);
        let fw3 = FirmwareVersion::new(10);

        assert!(fw1 < fw2);
        assert!(fw2 > fw1);
        assert_eq!(fw1, fw3);
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(FirmwareVersion::new(42));
        assert!(set.contains(&FirmwareVersion::new(42)));
    }
}
