//! Monitor and device information

use crate::device::DeviceInfo as UsbDeviceInfo;

/// Complete device identification information
///
/// Combines USB descriptor info with HID-queried values
#[derive(Debug, Clone)]
pub struct DeviceInfo {
    // USB descriptor info
    pub usb_vid: u16,
    pub usb_pid: u16,
    pub manufacturer: String,
    pub product: String,
    pub serial_number: String,

    // HID query results
    pub model_id: u16,
    pub uart_version: String,
    pub firmware_version: u16,
}

impl DeviceInfo {
    /// Create from USB info and HID queries
    pub fn new(
        usb_info: UsbDeviceInfo,
        model_id: u16,
        uart_version: String,
        firmware_version: u16,
    ) -> Self {
        Self {
            usb_vid: usb_info.vendor_id,
            usb_pid: usb_info.product_id,
            manufacturer: usb_info.manufacturer,
            product: usb_info.product,
            serial_number: usb_info.serial_number,
            model_id,
            uart_version,
            firmware_version,
        }
    }
}

impl std::fmt::Display for DeviceInfo {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(
            f,
            "{} {} (Model: 0x{:04X}, FW: v{}.{}, S/N: {})",
            self.manufacturer,
            self.product,
            self.model_id,
            self.firmware_version / 10,
            self.firmware_version % 10,
            self.serial_number
        )
    }
}

/// Monitor configuration
#[derive(Debug, Clone)]
pub struct MonitorConfig {
    pub name: String,
    pub usb_pid: u16,
    pub model_id: u16,
}

impl MonitorConfig {
    /// Load configuration for a specific monitor
    pub fn load(usb_pid: u16, model_id: u16) -> Option<Self> {
        // For now, we only support MPG 491CQP
        // Model ID can be 1 or 0x4000 depending on the specific unit
        match usb_pid {
            0x3FA4 => Some(Self {
                name: "MSI MPG 491CQP".to_string(),
                usb_pid: 0x3FA4,
                model_id,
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
        let usb_info = UsbDeviceInfo {
            vendor_id: 0x1462,
            product_id: 0x3FA4,
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "ABC123".to_string(),
        };

        let info = DeviceInfo::new(usb_info, 0x4000, "0V59".to_string(), 13);

        let display = format!("{}", info);
        assert!(display.contains("MSI"));
        assert!(display.contains("Gaming Controller"));
        assert!(display.contains("0x4000"));
        assert!(display.contains("v1.3"));
        assert!(display.contains("ABC123"));
    }

    #[test]
    fn test_monitor_config_load() {
        let config = MonitorConfig::load(0x3FA4, 0x4000);
        assert!(config.is_some());
        assert_eq!(config.unwrap().name, "MSI MPG 491CQP");

        let unknown = MonitorConfig::load(0x0000, 0x0000);
        assert!(unknown.is_none());
    }
}
