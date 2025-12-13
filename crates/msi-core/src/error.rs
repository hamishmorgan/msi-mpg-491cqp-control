//! Error types for MSI monitor control
//!
//! This module provides a hierarchical error system where each subsystem
//! has its own error type that composes into the top-level `Error`.
//!
//! # Error Hierarchy
//!
//! ```text
//! Error (top-level)
//! ├── Device(DeviceError)     - USB HID layer
//! ├── Protocol(ProtocolError) - Wire protocol layer
//! ├── Feature(FeatureError)   - Feature validation/lookup
//! ├── Input(InputError)       - User input parsing
//! └── Config(String)          - Configuration issues
//! ```
//!
//! Each subsystem error can be used directly in low-level code, and will
//! automatically convert to the top-level `Error` when returned from
//! public APIs.

use thiserror::Error;

// Re-export subsystem errors for convenience
pub use crate::device::DeviceError;
pub use crate::encoding::EncodingError;
pub use crate::features::{FeatureError, InputError};
pub use crate::protocol::ProtocolError;

/// Result type for monitor operations
pub type Result<T> = std::result::Result<T, Error>;

/// Top-level error type for MSI monitor control
///
/// This enum composes all subsystem errors. Use pattern matching to handle
/// specific error cases, or use the helper methods for common checks.
#[derive(Error, Debug)]
pub enum Error {
    /// USB HID device errors (connection, timeout, I/O)
    #[error(transparent)]
    Device(#[from] DeviceError),

    /// Protocol-level errors (encoding, response parsing)
    #[error(transparent)]
    Protocol(#[from] ProtocolError),

    /// Feature errors (not found, validation failed)
    #[error(transparent)]
    Feature(#[from] FeatureError),

    /// Input parsing errors (invalid boolean, number, etc.)
    #[error(transparent)]
    Input(#[from] InputError),

    /// Configuration error
    #[error("Configuration error: {0}")]
    Config(String),
}

impl Error {
    /// Returns true if this error indicates a likely device disconnection
    ///
    /// This includes both explicit disconnection and HID errors that typically
    /// indicate the device is no longer available.
    pub fn is_disconnection(&self) -> bool {
        match self {
            Self::Device(e) => e.is_disconnection(),
            _ => false,
        }
    }

    /// Returns true if this is a timeout error
    pub fn is_timeout(&self) -> bool {
        matches!(self, Self::Device(DeviceError::Timeout(_)))
    }

    /// Returns true if the operation can be retried
    ///
    /// Timeouts and transient HID errors may succeed on retry.
    /// Disconnections and validation errors will not.
    pub fn is_retriable(&self) -> bool {
        match self {
            Self::Device(e) => e.is_retriable(),
            Self::Protocol(ProtocolError::CommandRejected { .. }) => true,
            Self::Protocol(_) | Self::Feature(_) | Self::Input(_) | Self::Config(_) => false,
        }
    }
}

// Convenience conversions for common external error types
impl From<std::str::Utf8Error> for Error {
    fn from(e: std::str::Utf8Error) -> Self {
        Self::Protocol(ProtocolError::MalformedResponse(format!(
            "UTF-8 error: {}",
            e
        )))
    }
}

impl From<std::num::ParseIntError> for Error {
    fn from(e: std::num::ParseIntError) -> Self {
        Self::Input(InputError::InvalidNumber(e.to_string()))
    }
}

// Allow EncodingError to convert directly to top-level Error via Protocol
impl From<crate::encoding::EncodingError> for Error {
    fn from(e: crate::encoding::EncodingError) -> Self {
        Self::Protocol(ProtocolError::Encoding(e))
    }
}

// Allow DecodeError to convert directly to top-level Error via Feature
impl From<crate::features::DecodeError> for Error {
    fn from(e: crate::features::DecodeError) -> Self {
        Self::Feature(FeatureError::Decode(e))
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::time::Duration;

    #[test]
    fn device_error_converts_to_error() {
        let device_err = DeviceError::Disconnected;
        let error: Error = device_err.into();
        assert!(error.is_disconnection());
    }

    #[test]
    fn timeout_error_is_retriable() {
        let error: Error = DeviceError::Timeout(Duration::from_secs(1)).into();
        assert!(error.is_timeout());
        assert!(error.is_retriable());
    }

    #[test]
    fn feature_error_not_retriable() {
        let error: Error = FeatureError::NotSupported("test".into()).into();
        assert!(!error.is_retriable());
    }

    #[test]
    fn input_error_converts() {
        let error: Error = InputError::InvalidBoolean("maybe".into()).into();
        assert!(!error.is_retriable());
        assert!(error.to_string().contains("maybe"));
    }

    #[test]
    fn protocol_command_rejected_is_retriable() {
        let error: Error = ProtocolError::CommandRejected {
            feature: "test".into(),
        }
        .into();
        assert!(error.is_retriable());
    }
}
