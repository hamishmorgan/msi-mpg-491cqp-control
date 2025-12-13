//! Newtype wrappers for primitive types with validation

use crate::error::{MonitorError, Result};
use std::ops::Deref;

/// Percentage value (0-100)
#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord, Hash)]
pub struct Percentage(u16);

impl Percentage {
    /// Create a new percentage value (0-100)
    pub fn try_new(value: u16) -> Result<Self> {
        if value > 100 {
            Err(MonitorError::ParseError(format!(
                "Percentage must be 0-100, got {}",
                value
            )))
        } else {
            Ok(Self(value))
        }
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }
}

impl TryFrom<u16> for Percentage {
    type Error = MonitorError;

    fn try_from(value: u16) -> Result<Self> {
        Self::try_new(value)
    }
}

impl Deref for Percentage {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for Percentage {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}%", self.0)
    }
}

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

/// Power status read from feature 0x100
///
/// Typically 1 = on, 0 = standby. The exact values may vary by model.
/// Note: This was historically misnamed as "model_id" but doesn't identify
/// the monitor model - the USB PID is the actual model identifier.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct PowerStatus(u16);

impl PowerStatus {
    /// Create a new power status value
    pub fn new(value: u16) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }

    /// Check if monitor is powered on (value == 1)
    pub fn is_on(&self) -> bool {
        self.0 == 1
    }
}

impl From<u16> for PowerStatus {
    fn from(value: u16) -> Self {
        Self(value)
    }
}

impl Deref for PowerStatus {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for PowerStatus {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self.0 {
            1 => write!(f, "On"),
            0 => write!(f, "Standby"),
            v => write!(f, "Unknown ({})", v),
        }
    }
}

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

/// Device serial number
#[derive(Debug, Clone, PartialEq, Eq, Hash)]
pub struct SerialNumber(String);

impl SerialNumber {
    /// Create a new serial number
    pub fn try_new(value: String) -> Result<Self> {
        if value.trim().is_empty() {
            Err(MonitorError::ParseError(
                "Serial number cannot be empty".into(),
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

impl TryFrom<String> for SerialNumber {
    type Error = MonitorError;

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
            Err(MonitorError::ParseError(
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
    type Error = MonitorError;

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
            Err(MonitorError::ParseError(
                "Product name cannot be empty".into(),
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

impl TryFrom<String> for ProductName {
    type Error = MonitorError;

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

    #[test]
    fn test_percentage_valid() {
        assert!(Percentage::try_new(0).is_ok());
        assert!(Percentage::try_new(50).is_ok());
        assert!(Percentage::try_new(100).is_ok());
    }

    #[test]
    fn test_percentage_invalid() {
        assert!(Percentage::try_new(101).is_err());
        assert!(Percentage::try_new(200).is_err());
    }

    #[test]
    fn test_percentage_display() {
        let p = Percentage::try_new(75).unwrap();
        assert_eq!(format!("{}", p), "75%");
    }

    #[test]
    fn test_firmware_version_display() {
        let fw = FirmwareVersion::new(13);
        assert_eq!(format!("{}", fw), "v1.3");
        assert_eq!(fw.major(), 1);
        assert_eq!(fw.minor(), 3);
    }

    #[test]
    fn test_vendor_id_display() {
        let vid = VendorId::new(0x1462);
        assert_eq!(format!("{}", vid), "1462");
    }

    #[test]
    fn test_power_status_display() {
        assert_eq!(format!("{}", PowerStatus::new(1)), "On");
        assert_eq!(format!("{}", PowerStatus::new(0)), "Standby");
        assert_eq!(format!("{}", PowerStatus::new(99)), "Unknown (99)");
    }

    #[test]
    fn test_power_status_is_on() {
        assert!(PowerStatus::new(1).is_on());
        assert!(!PowerStatus::new(0).is_on());
        assert!(!PowerStatus::new(99).is_on());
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
    fn test_deref() {
        let p = Percentage::try_new(75).unwrap();
        assert_eq!(*p, 75);

        let idx = DeviceIndex::new(0);
        assert_eq!(*idx, 0);
    }

    #[test]
    fn test_percentage_try_from() {
        let p: Result<Percentage> = 50u16.try_into();
        assert!(p.is_ok());
        assert_eq!(p.unwrap().value(), 50);

        let invalid: Result<Percentage> = 150u16.try_into();
        assert!(invalid.is_err());
    }

    #[test]
    fn test_percentage_value() {
        let p = Percentage::try_new(42).unwrap();
        assert_eq!(p.value(), 42);
    }

    #[test]
    fn test_percentage_ordering() {
        let p1 = Percentage::try_new(25).unwrap();
        let p2 = Percentage::try_new(50).unwrap();
        let p3 = Percentage::try_new(25).unwrap();

        assert!(p1 < p2);
        assert!(p2 > p1);
        assert_eq!(p1, p3);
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
        assert_eq!(format!("{}", pid), "abcd");
        assert_eq!(pid.value(), 0xABCD);
        assert_eq!(*pid, 0xABCD);
    }

    #[test]
    fn test_product_id_from() {
        let pid: ProductId = 0x5678u16.into();
        assert_eq!(pid.value(), 0x5678);
    }

    #[test]
    fn test_power_status_value_and_from() {
        let status = PowerStatus::new(1);
        assert_eq!(status.value(), 1);
        assert_eq!(*status, 1);

        let status2: PowerStatus = 0u16.into();
        assert_eq!(status2.value(), 0);
    }

    #[test]
    fn test_firmware_version_edge_cases() {
        // Single digit version
        let fw = FirmwareVersion::new(5);
        assert_eq!(fw.major(), 0);
        assert_eq!(fw.minor(), 5);
        assert_eq!(format!("{}", fw), "v0.5");

        // Two digit version
        let fw2 = FirmwareVersion::new(45);
        assert_eq!(fw2.major(), 4);
        assert_eq!(fw2.minor(), 5);
        assert_eq!(format!("{}", fw2), "v4.5");

        // Larger version
        let fw3 = FirmwareVersion::new(123);
        assert_eq!(fw3.major(), 12);
        assert_eq!(fw3.minor(), 3);
        assert_eq!(format!("{}", fw3), "v12.3");
    }

    #[test]
    fn test_firmware_version_from_and_deref() {
        let fw: FirmwareVersion = 42u16.into();
        assert_eq!(fw.value(), 42);
        assert_eq!(*fw, 42);
    }

    #[test]
    fn test_firmware_version_ordering() {
        let fw1 = FirmwareVersion::new(10);
        let fw2 = FirmwareVersion::new(20);
        let fw3 = FirmwareVersion::new(10);

        assert!(fw1 < fw2);
        assert!(fw2 > fw1);
        assert_eq!(fw1, fw3);
    }

    #[test]
    fn test_serial_number_display_and_deref() {
        let sn = SerialNumber::try_new("ABC123XYZ".into()).unwrap();
        assert_eq!(format!("{}", sn), "ABC123XYZ");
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
        assert_eq!(format!("{}", mfg), "MSI");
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
        assert_eq!(format!("{}", name), "MPG 491CQP");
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
    fn test_device_index_display_and_from() {
        let idx = DeviceIndex::new(5);
        assert_eq!(format!("{}", idx), "5");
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
    fn test_type_equality() {
        // VendorId equality
        assert_eq!(VendorId::new(0x1462), VendorId::new(0x1462));
        assert_ne!(VendorId::new(0x1462), VendorId::new(0x1234));

        // ProductId equality
        assert_eq!(ProductId::new(0xABCD), ProductId::new(0xABCD));
        assert_ne!(ProductId::new(0xABCD), ProductId::new(0x1234));

        // PowerStatus equality
        assert_eq!(PowerStatus::new(1), PowerStatus::new(1));

        // SerialNumber equality
        assert_eq!(
            SerialNumber::try_new("ABC".into()).unwrap(),
            SerialNumber::try_new("ABC".into()).unwrap()
        );

        // FirmwareVersion equality
        assert_eq!(FirmwareVersion::new(42), FirmwareVersion::new(42));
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

        // PowerStatus
        let mut status_set = HashSet::new();
        status_set.insert(PowerStatus::new(1));
        assert!(status_set.contains(&PowerStatus::new(1)));

        // SerialNumber
        let mut serial_set = HashSet::new();
        serial_set.insert(SerialNumber::try_new("ABC".into()).unwrap());
        assert!(serial_set.contains(&SerialNumber::try_new("ABC".into()).unwrap()));

        // DeviceIndex
        let mut idx_set = HashSet::new();
        idx_set.insert(DeviceIndex::new(0));
        assert!(idx_set.contains(&DeviceIndex::new(0)));

        // FirmwareVersion
        let mut fw_set = HashSet::new();
        fw_set.insert(FirmwareVersion::new(42));
        assert!(fw_set.contains(&FirmwareVersion::new(42)));

        // Percentage
        let mut pct_set = HashSet::new();
        pct_set.insert(Percentage::try_new(50).unwrap());
        assert!(pct_set.contains(&Percentage::try_new(50).unwrap()));
    }
}
