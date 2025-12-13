//! Protocol-level error types for command/response handling

use crate::encoding::EncodingError;
use thiserror::Error;

/// Errors from protocol-level operations (commands, responses)
#[derive(Error, Debug)]
pub enum ProtocolError {
    /// Encoding/decoding error in wire format
    #[error(transparent)]
    Encoding(#[from] EncodingError),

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
}
