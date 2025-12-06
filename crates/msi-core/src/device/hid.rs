//! HID device wrapper for MSI monitors

use crate::error::{MonitorError, Result};
use crate::features::FeatureCode;
use crate::protocol::{build_get_command, build_set_command, HID_REPORT_SIZE};
use std::time::Duration;

/// USB Vendor ID for MSI
pub const MSI_VENDOR_ID: u16 = 0x1462;

/// USB Product ID for MSI MPG 491CQP
pub const MSI_MPG_491CQP_PID: u16 = 0x3FA4;

/// Default read timeout
const READ_TIMEOUT_MS: i32 = 1000;

/// HID device wrapper
pub struct HidDevice {
    device: hidapi::HidDevice,
}

impl HidDevice {
    /// Open device by vendor/product ID
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::device::HidDevice;
    /// let device = HidDevice::open(0x1462, 0x3FA4).unwrap();
    /// ```
    pub fn open(vendor_id: u16, product_id: u16) -> Result<Self> {
        let api = hidapi::HidApi::new()?;
        let device = api.open(vendor_id, product_id)?;

        tracing::info!(
            "Opened HID device: VID={:04x}, PID={:04x}",
            vendor_id,
            product_id
        );

        Ok(Self { device })
    }

    /// Enumerate all MSI monitor devices
    pub fn enumerate() -> Result<Vec<hidapi::DeviceInfo>> {
        let api = hidapi::HidApi::new()?;

        let devices: Vec<_> = api
            .device_list()
            .filter(|d| d.vendor_id() == MSI_VENDOR_ID)
            .filter(|d| {
                // Filter for known MSI monitor PIDs
                matches!(d.product_id(), MSI_MPG_491CQP_PID)
            })
            .cloned()
            .collect();

        tracing::debug!("Found {} MSI monitor device(s)", devices.len());

        if devices.is_empty() {
            return Err(MonitorError::NoMonitorsFound);
        }

        Ok(devices)
    }

    /// Get device information
    pub fn device_info(&self) -> Result<DeviceInfo> {
        let info = self.device.get_device_info()?;

        Ok(DeviceInfo {
            vendor_id: info.vendor_id(),
            product_id: info.product_id(),
            manufacturer: info
                .manufacturer_string()
                .unwrap_or("Unknown")
                .to_string(),
            product: info.product_string().unwrap_or("Unknown").to_string(),
            serial_number: info.serial_number().unwrap_or("").to_string(),
        })
    }

    /// Send GET command and read response
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::device::HidDevice;
    /// # use msi_core::features::FeatureCode;
    /// # let mut device = HidDevice::open(0x1462, 0x3FA4).unwrap();
    /// let response = device.get_feature(FeatureCode::BRIGHTNESS).unwrap();
    /// ```
    pub fn get_feature(&self, feature: FeatureCode) -> Result<[u8; HID_REPORT_SIZE]> {
        let command = build_get_command(feature);

        tracing::debug!("Sending GET command for feature: {}", feature);

        // Write command
        self.device.write(&command)?;

        // Read response
        let mut response = [0u8; HID_REPORT_SIZE];
        let bytes_read = self
            .device
            .read_timeout(&mut response, READ_TIMEOUT_MS)?;

        if bytes_read == 0 {
            return Err(MonitorError::DeviceDisconnected);
        }

        tracing::debug!(
            "Received {} bytes: {}",
            bytes_read,
            String::from_utf8_lossy(&response[..bytes_read.min(20)])
        );

        Ok(response)
    }

    /// Send SET command and read response
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::device::HidDevice;
    /// # use msi_core::features::FeatureCode;
    /// # let mut device = HidDevice::open(0x1462, 0x3FA4).unwrap();
    /// device.set_feature(FeatureCode::BRIGHTNESS, 75).unwrap();
    /// ```
    pub fn set_feature(
        &self,
        feature: FeatureCode,
        value: u16,
    ) -> Result<[u8; HID_REPORT_SIZE]> {
        let command = build_set_command(feature, value);

        tracing::debug!("Sending SET command for feature: {}={}", feature, value);

        // Write command
        self.device.write(&command)?;

        // Read response (acknowledgment or error)
        let mut response = [0u8; HID_REPORT_SIZE];
        let bytes_read = self
            .device
            .read_timeout(&mut response, READ_TIMEOUT_MS)?;

        if bytes_read == 0 {
            return Err(MonitorError::DeviceDisconnected);
        }

        tracing::debug!(
            "Received {} bytes: {}",
            bytes_read,
            String::from_utf8_lossy(&response[..bytes_read.min(20)])
        );

        Ok(response)
    }

    /// Set read timeout
    pub fn set_timeout(&self, _timeout: Duration) -> Result<()> {
        // hidapi uses blocking reads with timeout parameter
        // No need to set it globally
        Ok(())
    }
}

/// Device information
#[derive(Debug, Clone)]
pub struct DeviceInfo {
    pub vendor_id: u16,
    pub product_id: u16,
    pub manufacturer: String,
    pub product: String,
    pub serial_number: String,
}

impl std::fmt::Display for DeviceInfo {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(
            f,
            "{} {} (VID:{:04x} PID:{:04x}, S/N:{})",
            self.manufacturer,
            self.product,
            self.vendor_id,
            self.product_id,
            self.serial_number
        )
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_device_info_display() {
        let info = DeviceInfo {
            vendor_id: 0x1462,
            product_id: 0x3FA4,
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "ABC123".to_string(),
        };

        let display = format!("{}", info);
        assert!(display.contains("MSI"));
        assert!(display.contains("Gaming Controller"));
        assert!(display.contains("ABC123"));
    }
}
