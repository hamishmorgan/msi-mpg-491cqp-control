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

/// Monitor model identifier
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct ModelId(u16);

impl ModelId {
    /// Create a new model ID
    pub fn new(value: u16) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }
}

impl From<u16> for ModelId {
    fn from(value: u16) -> Self {
        Self(value)
    }
}

impl Deref for ModelId {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for ModelId {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "0x{:04X}", self.0)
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
    fn test_model_id_display() {
        let model = ModelId::new(0x4000);
        assert_eq!(format!("{}", model), "0x4000");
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
}
