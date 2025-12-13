//! Monitor and device information

use crate::device::DeviceInfo as UsbDeviceInfo;
use crate::types::{
    FirmwareVersion, ManufacturerName, PowerStatus, ProductId, ProductName, SerialNumber, VendorId,
};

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
    fn test_device_info_display() {
        use crate::types::*;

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
}
