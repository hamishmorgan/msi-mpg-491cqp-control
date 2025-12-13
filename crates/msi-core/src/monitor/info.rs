//! Monitor and device information

use crate::device::{
    DeviceInfo as UsbDeviceInfo, ManufacturerName, ProductId, ProductName, SerialNumber, VendorId,
};
use std::ops::Deref;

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
            v => write!(f, "Unknown ({v})"),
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

/// Complete device identification information
///
/// Combines USB descriptor info with HID-queried values
#[derive(Debug, Clone)]
pub struct DeviceInfo {
    // USB descriptor info
    pub usb_vid: VendorId,
    pub usb_pid: ProductId,
    pub manufacturer: ManufacturerName,
    pub product: ProductName,
    pub serial_number: SerialNumber,

    // HID query results
    pub power_status: PowerStatus,
    pub uart_version: String,
    pub firmware_version: FirmwareVersion,
}

impl DeviceInfo {
    /// Create from USB info and HID queries
    pub fn new(
        usb_info: UsbDeviceInfo,
        power_status: PowerStatus,
        uart_version: String,
        firmware_version: FirmwareVersion,
    ) -> Self {
        Self {
            usb_vid: usb_info.vendor_id,
            usb_pid: usb_info.product_id,
            manufacturer: usb_info.manufacturer,
            product: usb_info.product,
            serial_number: usb_info.serial_number,
            power_status,
            uart_version,
            firmware_version,
        }
    }
}

impl std::fmt::Display for DeviceInfo {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(
            f,
            "{} {} (Power: {}, FW: {}, S/N: {})",
            self.manufacturer,
            self.product,
            self.power_status,
            self.firmware_version,
            self.serial_number
        )
    }
}

/// Monitor configuration
#[derive(Debug, Clone)]
pub struct MonitorConfig {
    pub name: String,
    pub usb_pid: ProductId,
}

impl MonitorConfig {
    /// Load configuration for a specific monitor
    ///
    /// Configuration is determined by USB PID alone. Power status is informational.
    pub fn load(usb_pid: ProductId) -> Option<Self> {
        // For now, we only support MPG 491CQP
        match *usb_pid {
            0x3FA4 => Some(Self {
                name: "MSI MPG 491CQP".to_string(),
                usb_pid,
            }),
            _ => None,
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::device::DeviceInfo as UsbDeviceInfo;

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
    fn test_power_status_value_and_from() {
        let status = PowerStatus::new(1);
        assert_eq!(status.value(), 1);
        assert_eq!(*status, 1);

        let status2: PowerStatus = 0u16.into();
        assert_eq!(status2.value(), 0);
    }

    #[test]
    fn test_firmware_version_display() {
        let fw = FirmwareVersion::new(13);
        assert_eq!(format!("{fw}"), "v1.3");
        assert_eq!(fw.major(), 1);
        assert_eq!(fw.minor(), 3);
    }

    #[test]
    fn test_firmware_version_edge_cases() {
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
    fn test_device_info_display() {
        let usb_info = UsbDeviceInfo {
            vendor_id: VendorId::new(0x1462),
            product_id: ProductId::new(0x3FA4),
            manufacturer: ManufacturerName::try_new("MSI".to_string()).unwrap(),
            product: ProductName::try_new("Gaming Controller".to_string()).unwrap(),
            serial_number: SerialNumber::try_new("ABC123".to_string()).unwrap(),
        };

        let info = DeviceInfo::new(
            usb_info,
            PowerStatus::new(1),
            "0V59".to_string(),
            FirmwareVersion::new(13),
        );

        let display = format!("{info}");
        assert!(display.contains("MSI"));
        assert!(display.contains("Gaming Controller"));
        assert!(display.contains("On")); // Power status displays as "On"
        assert!(display.contains("v1.3"));
        assert!(display.contains("ABC123"));
    }

    #[test]
    fn test_monitor_config_load() {
        let config = MonitorConfig::load(ProductId::new(0x3FA4));
        assert!(config.is_some());
        assert_eq!(config.unwrap().name, "MSI MPG 491CQP");

        let unknown = MonitorConfig::load(ProductId::new(0x0000));
        assert!(unknown.is_none());
    }

    #[test]
    fn test_hash_types() {
        use std::collections::HashSet;

        // PowerStatus
        let mut status_set = HashSet::new();
        status_set.insert(PowerStatus::new(1));
        assert!(status_set.contains(&PowerStatus::new(1)));

        // FirmwareVersion
        let mut fw_set = HashSet::new();
        fw_set.insert(FirmwareVersion::new(42));
        assert!(fw_set.contains(&FirmwareVersion::new(42)));
    }
}
