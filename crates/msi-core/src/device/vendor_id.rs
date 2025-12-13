//! USB Vendor ID type

use std::ops::Deref;

/// USB Vendor ID
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct VendorId(u16);

impl VendorId {
    /// Create a new vendor ID
    pub const fn new(value: u16) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }
}

impl From<u16> for VendorId {
    fn from(value: u16) -> Self {
        Self(value)
    }
}

impl Deref for VendorId {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for VendorId {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{:04x}", self.0)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[test]
    fn test_display() {
        let vid = VendorId::new(0x1462);
        assert_eq!(format!("{vid}"), "1462");
    }

    #[test]
    fn test_value_and_from() {
        let vid = VendorId::new(0x1462);
        assert_eq!(vid.value(), 0x1462);
        assert_eq!(*vid, 0x1462);

        let vid2: VendorId = 0x1234u16.into();
        assert_eq!(vid2.value(), 0x1234);
    }

    #[test]
    fn test_equality() {
        assert_eq!(VendorId::new(0x1462), VendorId::new(0x1462));
        assert_ne!(VendorId::new(0x1462), VendorId::new(0x1234));
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(VendorId::new(0x1462));
        assert!(set.contains(&VendorId::new(0x1462)));
    }
}
