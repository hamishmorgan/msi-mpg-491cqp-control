//! Error types for MSI monitor control

use crate::types::{ModelId, ProductId, VendorId};
use std::time::Duration;
use thiserror::Error;

/// Result type for monitor operations
pub type Result<T> = std::result::Result<T, MonitorError>;

/// Errors that can occur during monitor operations
#[derive(Error, Debug)]
pub enum MonitorError {
    /// USB HID error from hidapi
    #[error("USB HID error: {0}")]
    HidError(#[from] hidapi::HidError),

    /// No MSI monitors found on the system
    #[error("No MSI monitors found")]
    NoMonitorsFound,

    /// Device not found with specified VID/PID
    #[error("Device not found (VID: {vid}, PID: {pid})")]
    DeviceNotFound { vid: VendorId, pid: ProductId },

    /// Monitor model is not supported
    #[error("Unsupported monitor (VID: {vid}, PID: {pid}, Model: {model})")]
    UnsupportedMonitor {
        vid: VendorId,
        pid: ProductId,
        model: ModelId,
    },

    /// Feature value is invalid or out of range
    #[error("Invalid feature value: {feature} = {value} (expected {constraint})")]
    InvalidValue {
        feature: String,
        value: u16,
        constraint: String,
    },

    /// Protocol-level error (malformed command/response)
    #[error("Protocol error: {0}")]
    ProtocolError(String),

    /// Command was rejected by the device
    #[error("Command rejected by device (feature: {feature})")]
    CommandRejected { feature: String },

    /// Feature is not supported by this monitor
    #[error("Feature not supported: {0}")]
    UnsupportedFeature(String),

    /// Device was disconnected during operation
    ///
    /// This occurs when the USB HID layer reports an I/O error indicating
    /// the device is no longer available (unplugged, powered off, etc.)
    #[error("Device disconnected")]
    DeviceDisconnected,

    /// Read operation timed out
    ///
    /// The device did not respond within the expected time. This can happen if:
    /// - The monitor is busy processing a previous command
    /// - The feature code is invalid (monitor ignores unknown codes)
    /// - USB communication is degraded
    #[error("Read timeout after {0:?} - no response from device")]
    Timeout(Duration),

    /// Configuration error
    #[error("Configuration error: {0}")]
    ConfigError(String),

    /// Value parsing error
    #[error("Parse error: {0}")]
    ParseError(String),

    /// UTF-8 decoding error
    #[error("UTF-8 error: {0}")]
    Utf8Error(#[from] std::str::Utf8Error),

    /// Integer parsing error
    #[error("Integer parse error: {0}")]
    IntParseError(#[from] std::num::ParseIntError),
}

impl MonitorError {
    /// Returns true if this error indicates a likely device disconnection
    ///
    /// This includes both explicit disconnection and HID errors that typically
    /// indicate the device is no longer available.
    pub fn is_disconnection(&self) -> bool {
        match self {
            Self::DeviceDisconnected => true,
            Self::HidError(e) => {
                // Check for common disconnection error patterns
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
    ///
    /// Timeouts and transient HID errors may succeed on retry.
    /// Disconnections and validation errors will not.
    pub fn is_retriable(&self) -> bool {
        match self {
            Self::Timeout(_) => true,
            Self::HidError(_) => !self.is_disconnection(),
            Self::DeviceDisconnected
            | Self::NoMonitorsFound
            | Self::DeviceNotFound { .. }
            | Self::UnsupportedMonitor { .. }
            | Self::InvalidValue { .. }
            | Self::UnsupportedFeature(_) => false,
            // Protocol and parse errors might be transient
            Self::ProtocolError(_) | Self::CommandRejected { .. } => true,
            Self::ConfigError(_)
            | Self::ParseError(_)
            | Self::Utf8Error(_)
            | Self::IntParseError(_) => false,
        }
    }
}
