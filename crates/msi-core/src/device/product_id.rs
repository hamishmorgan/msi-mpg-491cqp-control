//! USB Product ID type

use std::ops::Deref;

/// USB Product ID
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct ProductId(u16);

impl ProductId {
    /// Create a new product ID
    pub const fn new(value: u16) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }
}

impl From<u16> for ProductId {
    fn from(value: u16) -> Self {
        Self(value)
    }
}

impl Deref for ProductId {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for ProductId {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{:04x}", self.0)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[test]
    fn test_display_and_value() {
        let pid = ProductId::new(0xABCD);
        assert_eq!(format!("{pid}"), "abcd");
        assert_eq!(pid.value(), 0xABCD);
        assert_eq!(*pid, 0xABCD);
    }

    #[test]
    fn test_from() {
        let pid: ProductId = 0x5678u16.into();
        assert_eq!(pid.value(), 0x5678);
    }

    #[test]
    fn test_equality() {
        assert_eq!(ProductId::new(0xABCD), ProductId::new(0xABCD));
        assert_ne!(ProductId::new(0xABCD), ProductId::new(0x1234));
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(ProductId::new(0xABCD));
        assert!(set.contains(&ProductId::new(0xABCD)));
    }
}
