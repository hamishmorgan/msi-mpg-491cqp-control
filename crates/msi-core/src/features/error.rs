//! Feature-level error types for validation and lookup

use super::values::DecodeError;
use thiserror::Error;

/// Errors from feature operations (lookup, validation)
#[derive(Error, Debug)]
pub enum FeatureError {
    /// Feature is not supported by this monitor
    #[error("Feature not supported: {0}")]
    NotSupported(String),

    /// Feature is read-only and cannot be written
    #[error("Feature is read-only: {0}")]
    ReadOnly(String),

    /// Feature value is invalid or out of range
    #[error("Invalid value for {feature}: {value} ({constraint})")]
    InvalidValue {
        feature: String,
        value: u16,
        constraint: String,
    },

    /// Error decoding feature value from wire format
    #[error("Failed to decode feature value: {0}")]
    Decode(#[from] DecodeError),
}

/// Errors from parsing user input strings
#[derive(Error, Debug, Clone, PartialEq, Eq)]
pub enum InputError {
    /// Invalid boolean string
    #[error("Invalid boolean value: '{0}' (expected true/false, on/off, yes/no, 1/0)")]
    InvalidBoolean(String),

    /// Invalid numeric string
    #[error("Invalid number: '{0}'")]
    InvalidNumber(String),

    /// Invalid percentage value
    #[error("Invalid percentage: '{0}' (must be 0-100)")]
    InvalidPercentage(String),

    /// String values cannot be set
    #[error("String values cannot be set directly")]
    StringNotSettable,
}
