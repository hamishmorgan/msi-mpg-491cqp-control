//! HID device wrapper for MSI monitors
//!
//! This module provides low-level USB HID communication. It is intentionally
//! unaware of the protocol or feature abstractions - it just sends and receives
//! raw byte buffers.

use super::{DeviceError, Info, ManufacturerName, ProductId, ProductName, SerialNumber, VendorId};
use std::time::Duration;

/// Result type for device operations
pub type Result<T> = std::result::Result<T, DeviceError>;

/// HID report size (1 byte report ID + 64 bytes payload)
pub const HID_REPORT_SIZE: usize = 65;

/// Report ID for MSI monitor commands
pub const REPORT_ID: u8 = 0x01;

/// A fixed-size HID report buffer
///
/// This is the fundamental unit of communication with the device.
/// Reports are 65 bytes: 1 byte report ID + 64 bytes payload.
#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub struct Report(pub [u8; HID_REPORT_SIZE]);

impl Report {
    /// Create a new zeroed report
    pub const fn new() -> Self {
        Self([0u8; HID_REPORT_SIZE])
    }

    /// Create a report from a byte array
    pub const fn from_bytes(bytes: [u8; HID_REPORT_SIZE]) -> Self {
        Self(bytes)
    }

    /// Get the report as a byte slice
    pub fn as_bytes(&self) -> &[u8; HID_REPORT_SIZE] {
        &self.0
    }

    /// Get the report as a mutable byte slice
    pub fn as_bytes_mut(&mut self) -> &mut [u8; HID_REPORT_SIZE] {
        &mut self.0
    }

    /// Convert to a Vec for cases that need owned data
    pub fn to_vec(&self) -> Vec<u8> {
        self.0.to_vec()
    }
}

impl Default for Report {
    fn default() -> Self {
        Self::new()
    }
}

impl AsRef<[u8]> for Report {
    fn as_ref(&self) -> &[u8] {
        &self.0
    }
}

impl std::ops::Deref for Report {
    type Target = [u8];
    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::ops::DerefMut for Report {
    fn deref_mut(&mut self) -> &mut Self::Target {
        &mut self.0
    }
}

impl std::ops::Index<usize> for Report {
    type Output = u8;
    fn index(&self, index: usize) -> &Self::Output {
        &self.0[index]
    }
}

impl std::ops::IndexMut<usize> for Report {
    fn index_mut(&mut self, index: usize) -> &mut Self::Output {
        &mut self.0[index]
    }
}

impl std::ops::Index<std::ops::Range<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::Range<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeFrom<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeFrom<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeTo<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeTo<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeFull> for Report {
    type Output = [u8];
    fn index(&self, _: std::ops::RangeFull) -> &Self::Output {
        &self.0
    }
}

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

    /// Enumerate all HID devices on the system
    ///
    /// Returns raw HID device info. Use `Catalog::new().enumerate_monitors()`
    /// for a filtered list of supported monitors.
    pub fn enumerate_all() -> Result<Vec<hidapi::DeviceInfo>> {
        let api = hidapi::HidApi::new()?;
        let devices: Vec<_> = api.device_list().cloned().collect();
        tracing::debug!("Found {} HID device(s)", devices.len());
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
    pub fn device_info(&self) -> Result<Info> {
        let info = self.device.get_device_info()?;

        let manufacturer =
            ManufacturerName::new(info.manufacturer_string().unwrap_or("Unknown").to_string())
                .unwrap_or_else(|| ManufacturerName::new_unchecked("Unknown"));

        let product = ProductName::new(info.product_string().unwrap_or("Unknown").to_string())
            .unwrap_or_else(|| ProductName::new_unchecked("Unknown"));

        let serial_number = SerialNumber::new(info.serial_number().unwrap_or("N/A").to_string())
            .unwrap_or_else(|| SerialNumber::new_unchecked("N/A"));

        Ok(Info {
            vendor_id: VendorId::new(info.vendor_id()),
            product_id: ProductId::new(info.product_id()),
            manufacturer,
            product,
            serial_number,
        })
    }

    /// Send a report and read the response
    ///
    /// This is the primary method for communicating with the device.
    /// Use `protocol::build_get_command` or `protocol::build_set_command` to
    /// construct the report.
    ///
    /// # Errors
    ///
    /// - `Timeout` if no response received within default timeout (1 second)
    /// - `Disconnected` if the device is no longer available
    /// - `Hid` for other USB HID communication failures
    ///
    /// # Example
    /// ```no_run
    /// # use msi_core::device::HidDevice;
    /// # use msi_core::protocol::build_get_command;
    /// # use msi_core::features::FeatureCode;
    /// # let device = HidDevice::open(0x1462, 0x3FA4).unwrap();
    /// let report = build_get_command(FeatureCode::BRIGHTNESS);
    /// let response = device.send_command(&report).unwrap();
    /// ```
    pub fn send_command(&self, report: &Report) -> Result<Report> {
        self.send_command_with_timeout(report, DEFAULT_READ_TIMEOUT)
    }

    /// Send a report and read the response with custom timeout
    ///
    /// # Errors
    ///
    /// - `Timeout` if no response received within specified duration
    /// - `Disconnected` if the device is no longer available
    /// - `Hid` for other USB HID communication failures
    pub fn send_command_with_timeout(&self, report: &Report, timeout: Duration) -> Result<Report> {
        // Write report - this will fail with HidError if device is disconnected
        self.write_report(report)?;

        // Read response with custom timeout
        self.read_response_with_timeout(timeout)
    }

    /// Write a report to the device
    ///
    /// Converts HID errors to appropriate DeviceError variants.
    fn write_report(&self, report: &Report) -> Result<()> {
        match self.device.write(report.as_bytes()) {
            Ok(_) => Ok(()),
            Err(e) => {
                let error = DeviceError::Hid(e);
                if error.is_disconnection() {
                    tracing::warn!("Device appears disconnected during write");
                    Err(DeviceError::Disconnected)
                } else {
                    Err(error)
                }
            }
        }
    }

    /// Read a response from the device with custom timeout
    ///
    /// Returns `Timeout` if no data received within the specified duration.
    /// Returns `Disconnected` if the underlying HID error indicates disconnection.
    pub fn read_response_with_timeout(&self, timeout: Duration) -> Result<Report> {
        let mut response = Report::new();
        let timeout_ms = timeout.as_millis() as i32;

        match self
            .device
            .read_timeout(response.as_bytes_mut(), timeout_ms)
        {
            Ok(0) => {
                // read_timeout returns 0 when no data is available within the timeout
                // This is NOT a disconnection - it's a timeout
                tracing::debug!(
                    "Read timeout after {}ms - device did not respond",
                    timeout_ms
                );
                Err(DeviceError::Timeout(timeout))
            }
            Ok(bytes_read) => {
                tracing::debug!(
                    "Received {} bytes: {}",
                    bytes_read,
                    String::from_utf8_lossy(&response.0[..bytes_read.min(20)])
                );
                Ok(response)
            }
            Err(e) => {
                let error = DeviceError::Hid(e);
                if error.is_disconnection() {
                    tracing::warn!("Device appears disconnected during read");
                    Err(DeviceError::Disconnected)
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
        self.device.write(buffer).map_err(DeviceError::Hid)
    }

    /// Raw read from device with timeout (for testing/debugging)
    ///
    /// Reads directly from the HID device into the provided buffer.
    /// Returns the number of bytes read, or 0 on timeout.
    pub fn raw_read_timeout(&self, buffer: &mut [u8], timeout_ms: i32) -> Result<usize> {
        self.device
            .read_timeout(buffer, timeout_ms)
            .map_err(DeviceError::Hid)
    }
}
