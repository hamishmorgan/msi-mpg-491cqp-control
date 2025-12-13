//! USB device type definitions
//!
//! Newtype wrappers for USB device identifiers and descriptors.

use crate::error::{Error, Result};
use std::ops::Deref;

/// USB Vendor ID
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct VendorId(u16);

impl VendorId {
    /// Create a new vendor ID
    pub fn new(value: u16) -> Self {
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

/// USB Product ID
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct ProductId(u16);

impl ProductId {
    /// Create a new product ID
    pub fn new(value: u16) -> Self {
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
    fn test_vendor_id_display() {
        let vid = VendorId::new(0x1462);
        assert_eq!(format!("{vid}"), "1462");
    }

    #[test]
    fn test_vendor_id_value_and_from() {
        let vid = VendorId::new(0x1462);
        assert_eq!(vid.value(), 0x1462);
        assert_eq!(*vid, 0x1462);

        let vid2: VendorId = 0x1234u16.into();
        assert_eq!(vid2.value(), 0x1234);
    }

    #[test]
    fn test_product_id_display_and_value() {
        let pid = ProductId::new(0xABCD);
        assert_eq!(format!("{pid}"), "abcd");
        assert_eq!(pid.value(), 0xABCD);
        assert_eq!(*pid, 0xABCD);
    }

    #[test]
    fn test_product_id_from() {
        let pid: ProductId = 0x5678u16.into();
        assert_eq!(pid.value(), 0x5678);
    }

    #[test]
    fn test_device_index_display_and_from() {
        let idx = DeviceIndex::new(5);
        assert_eq!(format!("{idx}"), "5");
        assert_eq!(idx.value(), 5);

        let idx2: DeviceIndex = 3usize.into();
        assert_eq!(idx2.value(), 3);
    }

    #[test]
    fn test_device_index_ordering() {
        let idx1 = DeviceIndex::new(0);
        let idx2 = DeviceIndex::new(1);

        assert!(idx1 < idx2);
        assert!(idx2 > idx1);
    }

    #[test]
    fn test_device_index_deref() {
        let idx = DeviceIndex::new(0);
        assert_eq!(*idx, 0);
    }

    #[test]
    fn test_serial_number_valid() {
        assert!(SerialNumber::try_new("ABC123".into()).is_ok());
    }

    #[test]
    fn test_serial_number_invalid() {
        assert!(SerialNumber::try_new("".into()).is_err());
        assert!(SerialNumber::try_new("   ".into()).is_err());
    }

    #[test]
    fn test_serial_number_display_and_deref() {
        let sn = SerialNumber::try_new("ABC123XYZ".into()).unwrap();
        assert_eq!(format!("{sn}"), "ABC123XYZ");
        assert_eq!(sn.value(), "ABC123XYZ");
        assert_eq!(&*sn, "ABC123XYZ");
    }

    #[test]
    fn test_serial_number_try_from() {
        let sn: Result<SerialNumber> = "TEST123".to_string().try_into();
        assert!(sn.is_ok());

        let invalid: Result<SerialNumber> = "".to_string().try_into();
        assert!(invalid.is_err());
    }

    #[test]
    fn test_manufacturer_name_valid() {
        let mfg = ManufacturerName::try_new("MSI".into()).unwrap();
        assert_eq!(mfg.value(), "MSI");
        assert_eq!(format!("{mfg}"), "MSI");
        assert_eq!(&*mfg, "MSI");
    }

    #[test]
    fn test_manufacturer_name_invalid() {
        assert!(ManufacturerName::try_new("".into()).is_err());
        assert!(ManufacturerName::try_new("   ".into()).is_err());
    }

    #[test]
    fn test_manufacturer_name_try_from() {
        let mfg: Result<ManufacturerName> = "Micro-Star".to_string().try_into();
        assert!(mfg.is_ok());

        let invalid: Result<ManufacturerName> = "".to_string().try_into();
        assert!(invalid.is_err());
    }

    #[test]
    fn test_product_name_valid() {
        let name = ProductName::try_new("MPG 491CQP".into()).unwrap();
        assert_eq!(name.value(), "MPG 491CQP");
        assert_eq!(format!("{name}"), "MPG 491CQP");
        assert_eq!(&*name, "MPG 491CQP");
    }

    #[test]
    fn test_product_name_invalid() {
        assert!(ProductName::try_new("".into()).is_err());
        assert!(ProductName::try_new("   ".into()).is_err());
    }

    #[test]
    fn test_product_name_try_from() {
        let name: Result<ProductName> = "Monitor".to_string().try_into();
        assert!(name.is_ok());

        let invalid: Result<ProductName> = "".to_string().try_into();
        assert!(invalid.is_err());
    }

    #[test]
    fn test_type_equality() {
        // VendorId equality
        assert_eq!(VendorId::new(0x1462), VendorId::new(0x1462));
        assert_ne!(VendorId::new(0x1462), VendorId::new(0x1234));

        // ProductId equality
        assert_eq!(ProductId::new(0xABCD), ProductId::new(0xABCD));
        assert_ne!(ProductId::new(0xABCD), ProductId::new(0x1234));

        // SerialNumber equality
        assert_eq!(
            SerialNumber::try_new("ABC".into()).unwrap(),
            SerialNumber::try_new("ABC".into()).unwrap()
        );
    }

    #[test]
    fn test_hash_types() {
        use std::collections::HashSet;

        // VendorId
        let mut vendor_set = HashSet::new();
        vendor_set.insert(VendorId::new(0x1462));
        assert!(vendor_set.contains(&VendorId::new(0x1462)));

        // ProductId
        let mut product_set = HashSet::new();
        product_set.insert(ProductId::new(0xABCD));
        assert!(product_set.contains(&ProductId::new(0xABCD)));

        // SerialNumber
        let mut serial_set = HashSet::new();
        serial_set.insert(SerialNumber::try_new("ABC".into()).unwrap());
        assert!(serial_set.contains(&SerialNumber::try_new("ABC".into()).unwrap()));

        // DeviceIndex
        let mut idx_set = HashSet::new();
        idx_set.insert(DeviceIndex::new(0));
        assert!(idx_set.contains(&DeviceIndex::new(0)));
    }
}
