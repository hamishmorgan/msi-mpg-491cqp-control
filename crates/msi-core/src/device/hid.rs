//! HID device wrapper for MSI monitors

use crate::error::{MonitorError, Result};
use crate::features::FeatureCode;
use crate::protocol::{HID_REPORT_SIZE, build_get_command, build_set_command};
use crate::types::{ManufacturerName, ProductId, ProductName, SerialNumber, VendorId};
use std::time::Duration;

/// USB Vendor ID for MSI
pub const MSI_VENDOR_ID: u16 = 0x1462;

/// USB Product ID for MSI MPG 491CQP
pub const MSI_MPG_491CQP_PID: u16 = 0x3FA4;

/// Default read timeout in milliseconds
pub const DEFAULT_READ_TIMEOUT_MS: u32 = 1000;

/// Default read timeout as Duration
pub const DEFAULT_READ_TIMEOUT: Duration = Duration::from_millis(DEFAULT_READ_TIMEOUT_MS as u64);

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

    /// Get HID report descriptor (describes report structure)
    ///
    /// The report descriptor defines:
    /// - Report IDs and their purposes
    /// - Report sizes and formats
    /// - Usage pages (what the device does)
    pub fn get_report_descriptor(&self) -> Result<Vec<u8>> {
        let mut buf = [0u8; hidapi::MAX_REPORT_DESCRIPTOR_SIZE];
        let len = self.device.get_report_descriptor(&mut buf)?;
        Ok(buf[..len].to_vec())
    }

    /// Get a feature report from the device
    ///
    /// Feature reports use the Control endpoint (Set_Report/Get_Report),
    /// different from Input/Output reports which use Interrupt endpoints.
    pub fn get_hid_feature_report(&self, report_id: u8) -> Result<Vec<u8>> {
        let mut buf = [0u8; 256];
        buf[0] = report_id;
        let len = self.device.get_feature_report(&mut buf)?;
        Ok(buf[..len].to_vec())
    }

    /// Send a feature report to the device
    pub fn send_hid_feature_report(&self, data: &[u8]) -> Result<()> {
        self.device.send_feature_report(data)?;
        Ok(())
    }

    /// Get device information
    pub fn device_info(&self) -> Result<DeviceInfo> {
        let info = self.device.get_device_info()?;

        let manufacturer =
            ManufacturerName::try_new(info.manufacturer_string().unwrap_or("Unknown").to_string())
                .unwrap_or_else(|_| ManufacturerName::try_new("Unknown".to_string()).unwrap());

        let product = ProductName::try_new(info.product_string().unwrap_or("Unknown").to_string())
            .unwrap_or_else(|_| ProductName::try_new("Unknown".to_string()).unwrap());

        let serial_number =
            SerialNumber::try_new(info.serial_number().unwrap_or("N/A").to_string())
                .unwrap_or_else(|_| SerialNumber::try_new("N/A".to_string()).unwrap());

        Ok(DeviceInfo {
            vendor_id: VendorId::new(info.vendor_id()),
            product_id: ProductId::new(info.product_id()),
            manufacturer,
            product,
            serial_number,
        })
    }

    /// Send GET command and read response
    ///
    /// # Errors
    ///
    /// - `Timeout` if no response received within 1 second
    /// - `DeviceDisconnected` if the device is no longer available
    /// - `HidError` for other USB HID communication failures
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::device::HidDevice;
    /// # use msi_core::features::FeatureCode;
    /// # let mut device = HidDevice::open(0x1462, 0x3FA4).unwrap();
    /// let response = device.get_feature(FeatureCode::BRIGHTNESS).unwrap();
    /// ```
    pub fn get_feature(&self, feature: FeatureCode) -> Result<[u8; HID_REPORT_SIZE]> {
        self.get_feature_with_timeout(feature, DEFAULT_READ_TIMEOUT)
    }

    /// Send GET command and read response with custom timeout
    ///
    /// # Errors
    ///
    /// - `Timeout` if no response received within specified duration
    /// - `DeviceDisconnected` if the device is no longer available
    /// - `HidError` for other USB HID communication failures
    pub fn get_feature_with_timeout(
        &self,
        feature: FeatureCode,
        timeout: Duration,
    ) -> Result<[u8; HID_REPORT_SIZE]> {
        let command = build_get_command(feature);

        tracing::debug!("Sending GET command for feature: {}", feature);

        // Write command - this will fail with HidError if device is disconnected
        self.write_command(&command)?;

        // Read response with custom timeout
        self.read_response_with_timeout(timeout)
    }

    /// Send SET command and read response
    ///
    /// # Errors
    ///
    /// - `Timeout` if no response received within 1 second
    /// - `DeviceDisconnected` if the device is no longer available
    /// - `HidError` for other USB HID communication failures
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::device::HidDevice;
    /// # use msi_core::features::FeatureCode;
    /// # let mut device = HidDevice::open(0x1462, 0x3FA4).unwrap();
    /// device.set_feature(FeatureCode::BRIGHTNESS, 75).unwrap();
    /// ```
    pub fn set_feature(&self, feature: FeatureCode, value: u16) -> Result<[u8; HID_REPORT_SIZE]> {
        let command = build_set_command(feature, value);

        tracing::debug!("Sending SET command for feature: {}={}", feature, value);

        // Write command - this will fail with HidError if device is disconnected
        self.write_command(&command)?;

        // Read response (acknowledgment or error)
        self.read_response()
    }

    /// Write a command to the device
    ///
    /// Converts HID errors to appropriate MonitorError variants.
    fn write_command(&self, command: &[u8; HID_REPORT_SIZE]) -> Result<()> {
        match self.device.write(command) {
            Ok(_) => Ok(()),
            Err(e) => {
                let error = MonitorError::HidError(e);
                if error.is_disconnection() {
                    tracing::warn!("Device appears disconnected during write");
                    Err(MonitorError::DeviceDisconnected)
                } else {
                    Err(error)
                }
            }
        }
    }

    /// Read a response from the device with default timeout
    ///
    /// Returns `Timeout` if no data received within DEFAULT_READ_TIMEOUT.
    /// Returns `DeviceDisconnected` if the underlying HID error indicates disconnection.
    fn read_response(&self) -> Result<[u8; HID_REPORT_SIZE]> {
        self.read_response_with_timeout(DEFAULT_READ_TIMEOUT)
    }

    /// Read a response from the device with custom timeout
    ///
    /// Returns `Timeout` if no data received within the specified duration.
    /// Returns `DeviceDisconnected` if the underlying HID error indicates disconnection.
    pub fn read_response_with_timeout(
        &self,
        timeout: Duration,
    ) -> Result<[u8; HID_REPORT_SIZE]> {
        let mut response = [0u8; HID_REPORT_SIZE];
        let timeout_ms = timeout.as_millis() as i32;

        match self.device.read_timeout(&mut response, timeout_ms) {
            Ok(0) => {
                // read_timeout returns 0 when no data is available within the timeout
                // This is NOT a disconnection - it's a timeout
                tracing::debug!(
                    "Read timeout after {}ms - device did not respond",
                    timeout_ms
                );
                Err(MonitorError::Timeout(timeout))
            }
            Ok(bytes_read) => {
                tracing::debug!(
                    "Received {} bytes: {}",
                    bytes_read,
                    String::from_utf8_lossy(&response[..bytes_read.min(20)])
                );
                Ok(response)
            }
            Err(e) => {
                let error = MonitorError::HidError(e);
                if error.is_disconnection() {
                    tracing::warn!("Device appears disconnected during read");
                    Err(MonitorError::DeviceDisconnected)
                } else {
                    Err(error)
                }
            }
        }
    }

    /// Raw write to device (for testing/debugging)
    ///
    /// Writes the buffer directly to the HID device without any processing.
    /// The first byte should be the Report ID.
    pub fn raw_write(&self, buffer: &[u8]) -> Result<usize> {
        self.device.write(buffer).map_err(MonitorError::HidError)
    }

    /// Raw read from device with timeout (for testing/debugging)
    ///
    /// Reads directly from the HID device into the provided buffer.
    /// Returns the number of bytes read, or 0 on timeout.
    pub fn raw_read_timeout(&self, buffer: &mut [u8], timeout_ms: i32) -> Result<usize> {
        self.device
            .read_timeout(buffer, timeout_ms)
            .map_err(MonitorError::HidError)
    }
}

/// Device information
#[derive(Debug, Clone)]
pub struct DeviceInfo {
    pub vendor_id: VendorId,
    pub product_id: ProductId,
    pub manufacturer: ManufacturerName,
    pub product: ProductName,
    pub serial_number: SerialNumber,
}

impl std::fmt::Display for DeviceInfo {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(
            f,
            "{} {} (VID:{} PID:{}, S/N:{})",
            self.manufacturer, self.product, self.vendor_id, self.product_id, self.serial_number
        )
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_device_info_display() {
        let info = DeviceInfo {
            vendor_id: VendorId::new(0x1462),
            product_id: ProductId::new(0x3FA4),
            manufacturer: ManufacturerName::try_new("MSI".to_string()).unwrap(),
            product: ProductName::try_new("Gaming Controller".to_string()).unwrap(),
            serial_number: SerialNumber::try_new("ABC123".to_string()).unwrap(),
        };

        let display = format!("{}", info);
        assert!(display.contains("MSI"));
        assert!(display.contains("Gaming Controller"));
        assert!(display.contains("ABC123"));
        assert!(display.contains("1462"));
        assert!(display.contains("3fa4"));
    }
}
