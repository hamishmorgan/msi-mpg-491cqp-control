//! Device-level error types for USB HID operations

use super::{ProductId, VendorId};
use std::time::Duration;
use thiserror::Error;

/// Errors from USB HID device operations
#[derive(Error, Debug)]
pub enum DeviceError {
    /// USB HID error from hidapi
    #[error("USB HID error: {0}")]
    Hid(#[from] hidapi::HidError),

    /// No MSI monitors found on the system
    #[error("No MSI monitors found")]
    NoMonitorsFound,

    /// Device not found with specified VID/PID
    #[error("Device not found (VID: {vid}, PID: {pid})")]
    NotFound { vid: VendorId, pid: ProductId },

    /// Monitor model is not supported
    #[error("Unsupported monitor (VID: {vid}, PID: {pid})")]
    UnsupportedMonitor { vid: VendorId, pid: ProductId },

    /// Device was disconnected during operation
    #[error("Device disconnected")]
    Disconnected,

    /// Read operation timed out
    #[error("Read timeout after {0:?} - no response from device")]
    Timeout(Duration),
}

impl DeviceError {
    /// Returns true if this error indicates a likely device disconnection
    pub fn is_disconnection(&self) -> bool {
        match self {
            Self::Disconnected => true,
            Self::Hid(e) => {
                let msg = e.to_string().to_lowercase();
                msg.contains("disconnect")
                    || msg.contains("no device")
                    || msg.contains("device not found")
                    || msg.contains("i/o error")
            }
            _ => false,
        }
    }

    /// Returns true if this is a timeout error
    pub fn is_timeout(&self) -> bool {
        matches!(self, Self::Timeout(_))
    }

    /// Returns true if the operation can be retried
    pub fn is_retriable(&self) -> bool {
        match self {
            Self::Timeout(_) => true,
            Self::Hid(_) => !self.is_disconnection(),
            Self::NoMonitorsFound
            | Self::NotFound { .. }
            | Self::UnsupportedMonitor { .. }
            | Self::Disconnected => false,
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::time::Duration;

    #[test]
    fn test_is_disconnection() {
        assert!(DeviceError::Disconnected.is_disconnection());
        assert!(!DeviceError::NoMonitorsFound.is_disconnection());
        assert!(!DeviceError::Timeout(Duration::from_secs(1)).is_disconnection());
        assert!(
            !DeviceError::NotFound {
                vid: VendorId::new(0x1234),
                pid: ProductId::new(0x5678),
            }
            .is_disconnection()
        );
    }

    #[test]
    fn test_is_timeout() {
        assert!(DeviceError::Timeout(Duration::from_secs(1)).is_timeout());
        assert!(!DeviceError::Disconnected.is_timeout());
        assert!(!DeviceError::NoMonitorsFound.is_timeout());
    }

    #[test]
    fn test_is_retriable() {
        // Timeout is retriable
        assert!(DeviceError::Timeout(Duration::from_secs(1)).is_retriable());

        // Non-retriable errors
        assert!(!DeviceError::Disconnected.is_retriable());
        assert!(!DeviceError::NoMonitorsFound.is_retriable());
        assert!(
            !DeviceError::NotFound {
                vid: VendorId::new(0x1234),
                pid: ProductId::new(0x5678),
            }
            .is_retriable()
        );
        assert!(
            !DeviceError::UnsupportedMonitor {
                vid: VendorId::new(0x1234),
                pid: ProductId::new(0x5678),
            }
            .is_retriable()
        );
    }

    #[test]
    fn test_display() {
        let err = DeviceError::NoMonitorsFound;
        assert_eq!(format!("{}", err), "No MSI monitors found");

        let err = DeviceError::Timeout(Duration::from_millis(500));
        assert!(format!("{}", err).contains("500ms"));

        let err = DeviceError::NotFound {
            vid: VendorId::new(0x1462),
            pid: ProductId::new(0x3FA4),
        };
        assert!(format!("{}", err).contains("1462"));
    }
}
