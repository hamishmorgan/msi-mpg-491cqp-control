//! Encoding error types for BCD-ASCII and Base-208 operations

use thiserror::Error;

/// Errors from encoding/decoding operations
#[derive(Error, Debug, Clone, PartialEq, Eq)]
pub enum EncodingError {
    /// Invalid BCD-ASCII byte value
    #[error("Invalid BCD-ASCII byte: 0x{byte:02X} (expected 0x30-0x3F)")]
    InvalidBcdByte { byte: u8 },

    /// Invalid nibble value for BCD encoding
    #[error("Invalid nibble value: 0x{value:02X} (expected 0x00-0x0F)")]
    InvalidNibble { value: u8 },

    /// Invalid base-208 byte value
    #[error("Invalid base-208 byte: 0x{byte:02X} (expected >= 0x30)")]
    InvalidBase208Byte { byte: u8 },

    /// Invalid base-208 digit value
    #[error("Invalid base-208 digit: {value} (expected 0-207)")]
    InvalidBase208Digit { value: u8 },

    /// Empty input where content was expected
    #[error("Cannot decode empty {encoding} string")]
    EmptyInput { encoding: &'static str },

    /// Numeric overflow during decoding
    #[error("Value overflow during {encoding} decoding: {details}")]
    Overflow {
        encoding: &'static str,
        details: String,
    },
}
