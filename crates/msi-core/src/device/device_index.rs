//! Device index type for USB device enumeration

use std::ops::Deref;

/// Device index (0-based)
#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord, Hash)]
pub struct DeviceIndex(usize);

impl DeviceIndex {
    /// Create a new device index
    pub fn new(value: usize) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> usize {
        self.0
    }
}

impl From<usize> for DeviceIndex {
    fn from(value: usize) -> Self {
        Self(value)
    }
}

impl Deref for DeviceIndex {
    type Target = usize;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for DeviceIndex {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}", self.0)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[test]
    fn test_display_and_from() {
        let idx = DeviceIndex::new(5);
        assert_eq!(format!("{idx}"), "5");
        assert_eq!(idx.value(), 5);

        let idx2: DeviceIndex = 3usize.into();
        assert_eq!(idx2.value(), 3);
    }

    #[test]
    fn test_ordering() {
        let idx1 = DeviceIndex::new(0);
        let idx2 = DeviceIndex::new(1);

        assert!(idx1 < idx2);
        assert!(idx2 > idx1);
    }

    #[test]
    fn test_deref() {
        let idx = DeviceIndex::new(0);
        assert_eq!(*idx, 0);
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(DeviceIndex::new(0));
        assert!(set.contains(&DeviceIndex::new(0)));
    }
}
