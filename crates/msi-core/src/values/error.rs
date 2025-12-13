//! Error types for value decoding

use std::fmt;

/// Error when decoding wire bytes to a value
#[derive(Debug, Clone, PartialEq, Eq)]
pub enum DecodeError {
    /// Wire bytes are not valid UTF-8
    InvalidUtf8,
    /// Wire bytes don't represent a valid number
    InvalidNumber,
    /// Value is out of expected range
    OutOfRange { value: i64, min: i64, max: i64 },
    /// Wire format is malformed
    MalformedFormat(String),
    /// Not enough bytes
    TooShort { expected: usize, got: usize },
}

impl fmt::Display for DecodeError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Self::InvalidUtf8 => write!(f, "invalid UTF-8 in wire bytes"),
            Self::InvalidNumber => write!(f, "wire bytes don't represent a valid number"),
            Self::OutOfRange { value, min, max } => {
                write!(f, "value {} out of range [{}, {}]", value, min, max)
            }
            Self::MalformedFormat(msg) => write!(f, "malformed format: {}", msg),
            Self::TooShort { expected, got } => {
                write!(f, "expected {} bytes, got {}", expected, got)
            }
        }
    }
}

impl std::error::Error for DecodeError {}

impl From<std::str::Utf8Error> for DecodeError {
    fn from(_: std::str::Utf8Error) -> Self {
        Self::InvalidUtf8
    }
}

impl From<std::num::ParseIntError> for DecodeError {
    fn from(_: std::num::ParseIntError) -> Self {
        Self::InvalidNumber
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn display_errors() {
        assert!(DecodeError::InvalidUtf8.to_string().contains("UTF-8"));
        assert!(DecodeError::InvalidNumber.to_string().contains("number"));
        assert!(
            DecodeError::OutOfRange {
                value: 150,
                min: 0,
                max: 100
            }
            .to_string()
            .contains("150")
        );
    }

    #[test]
    fn from_utf8_error() {
        // Use black_box to prevent compile-time invalid_from_utf8 lint
        let invalid_utf8 = std::hint::black_box([0xFF_u8, 0xFE]);
        let err = std::str::from_utf8(&invalid_utf8).unwrap_err();
        let decode_err: DecodeError = err.into();
        assert_eq!(decode_err, DecodeError::InvalidUtf8);
    }

    #[test]
    fn from_parse_int_error() {
        let err = "abc".parse::<u16>().unwrap_err();
        let decode_err: DecodeError = err.into();
        assert_eq!(decode_err, DecodeError::InvalidNumber);
    }
}
