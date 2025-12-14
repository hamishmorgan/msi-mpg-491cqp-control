//! Protocol-level error types
//!
//! This module contains all error types for the protocol layer:
//! - [`ProtocolError`] - Top-level errors from protocol operations
//! - [`EncodeError`] - Errors encoding values to wire format
//! - [`DecodeError`] - Errors decoding bytes from wire format

use super::encoding::EncodingError;
use thiserror::Error;

/// Errors from protocol-level operations (commands, responses)
#[derive(Error, Debug)]
pub enum ProtocolError {
    /// Encoding/decoding error in wire format (legacy)
    #[error(transparent)]
    Encoding(#[from] EncodingError),

    /// Error encoding a value to wire format
    #[error("encode error: {0}")]
    Encode(#[from] EncodeError),

    /// Error decoding bytes from wire format
    #[error("decode error: {0}")]
    Decode(#[from] DecodeError),

    /// Response format is malformed or unrecognized
    #[error("Malformed response: {0}")]
    MalformedResponse(String),

    /// Response is too short to parse
    #[error("Response too short: expected at least {expected} bytes, got {got}")]
    ResponseTooShort { expected: usize, got: usize },

    /// Unexpected response type for the operation
    #[error("Unexpected response type: expected {expected}, got {got}")]
    UnexpectedResponseType {
        expected: &'static str,
        got: &'static str,
    },

    /// Command was rejected by the device
    #[error("Command rejected by device (feature: {feature})")]
    CommandRejected { feature: String },

    /// Feature code in response doesn't match request
    #[error("Feature code mismatch: expected {expected}, got {got}")]
    FeatureCodeMismatch { expected: String, got: String },

    /// Feature is not supported
    #[error("Feature not supported")]
    NotSupported,

    /// Monitor returned an error response
    #[error("Monitor returned error")]
    MonitorError,
}

/// Error encoding a value to wire format.
#[derive(Debug, Clone, Error, PartialEq, Eq)]
pub enum EncodeError {
    /// Value type doesn't match the encoding.
    #[error("type mismatch: expected {expected}, got {got}")]
    TypeMismatch {
        expected: &'static str,
        got: &'static str,
    },

    /// Output buffer is too small.
    #[error("buffer too small: need {need} bytes, have {have}")]
    BufferTooSmall { need: usize, have: usize },

    /// Integer value is out of range for the encoding.
    #[error("value out of range: {value} (max {max})")]
    ValueOutOfRange { value: u64, max: u64 },
}

/// Error decoding bytes from wire format.
#[derive(Debug, Clone, Error, PartialEq, Eq)]
pub enum DecodeError {
    /// Invalid decimal format.
    #[error("invalid decimal: {0}")]
    InvalidDecimal(String),

    /// Invalid base-208 encoding.
    #[error("invalid base208: {0}")]
    InvalidBase208(String),

    /// Invalid triple format (expected 3 comma-separated values).
    #[error("invalid triple format: {0}")]
    InvalidTriple(String),

    /// Invalid UTF-8 bytes.
    #[error("invalid utf8: {0}")]
    InvalidUtf8(String),

    /// Non-printable character in string.
    #[error("non-printable character at position {position}: 0x{byte:02x}")]
    NonPrintable { position: usize, byte: u8 },

    /// Buffer too large for ByteBuffer.
    #[error("data too large: {size} bytes exceeds max {max}")]
    DataTooLarge { size: usize, max: usize },
}

impl From<EncodingError> for DecodeError {
    fn from(err: EncodingError) -> Self {
        Self::InvalidBase208(err.to_string())
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn encode_error_display() {
        let err = EncodeError::TypeMismatch {
            expected: "Integer",
            got: "String",
        };
        let msg = format!("{}", err);
        assert!(msg.contains("Integer"));
        assert!(msg.contains("String"));
    }

    #[test]
    fn encode_error_buffer_too_small() {
        let err = EncodeError::BufferTooSmall { need: 10, have: 5 };
        let msg = format!("{}", err);
        assert!(msg.contains("10"));
        assert!(msg.contains("5"));
    }

    #[test]
    fn decode_error_display() {
        let err = DecodeError::InvalidDecimal("test".to_string());
        assert!(format!("{}", err).contains("test"));
    }

    #[test]
    fn decode_error_non_printable() {
        let err = DecodeError::NonPrintable {
            position: 5,
            byte: 0x01,
        };
        let msg = format!("{}", err);
        assert!(msg.contains("5"));
        assert!(msg.contains("0x01"));
    }

    #[test]
    fn protocol_error_from_encode() {
        let enc_err = EncodeError::TypeMismatch {
            expected: "Integer",
            got: "String",
        };
        let proto_err: ProtocolError = enc_err.into();
        assert!(matches!(proto_err, ProtocolError::Encode(_)));
    }

    #[test]
    fn protocol_error_from_decode() {
        let dec_err = DecodeError::InvalidDecimal("test".to_string());
        let proto_err: ProtocolError = dec_err.into();
        assert!(matches!(proto_err, ProtocolError::Decode(_)));
    }
}
