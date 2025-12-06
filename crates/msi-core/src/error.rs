//! Error types for MSI monitor control

use crate::types::{ModelId, ProductId, VendorId};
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
    #[error("Device disconnected")]
    DeviceDisconnected,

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
