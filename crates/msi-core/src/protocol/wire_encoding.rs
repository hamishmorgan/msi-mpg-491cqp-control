//! Wire encoding strategies for MSI protocol values.
//!
//! This module defines how values are serialized to and deserialized from
//! the USB HID wire format. Each encoding strategy handles a specific
//! representation used by the MSI protocol.
//!
//! # Encoding Strategies
//!
//! - [`Decimal`](WireEncoding::Decimal): 3-4 digit ASCII decimal
//! - [`Base208`](WireEncoding::Base208): Positional base-208 encoding
//! - [`String`](WireEncoding::String): Printable UTF-8 text
//! - [`ChecksummedString`](WireEncoding::ChecksummedString): Text with trailing checksum
//! - [`Triple`](WireEncoding::Triple): Comma-separated decimals "50,60,70"
//! - [`Raw`](WireEncoding::Raw): Opaque passthrough
//!
//! # Example
//!
//! ```
//! use msi_core::protocol::{WireEncoding, ProtocolValue};
//!
//! // Encode an integer as decimal
//! let value = ProtocolValue::Integer(75);
//! let mut buf = [0u8; 64];
//! let len = WireEncoding::Decimal.encode(&value, &mut buf).unwrap();
//! assert_eq!(&buf[..len], b"075");
//!
//! // Decode decimal bytes
//! let decoded = WireEncoding::Decimal.decode(b"075").unwrap();
//! assert_eq!(decoded.as_integer(), Some(75));
//! ```

use super::encoding::{EncodingError, base208};
use super::value::{ByteBuffer, ChecksummedString, ProtocolValue};
use std::fmt;
use thiserror::Error;

/// Wire encoding strategies for protocol values.
///
/// Each variant represents a different way that values are serialized
/// on the USB HID wire. The protocol layer is strict: invalid bytes
/// return errors. Higher layers may choose lenient fallback behavior.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum WireEncoding {
    /// ASCII decimal: 3 digits for 0-999, 4 digits for 1000+ (protocol spec).
    ///
    /// Wire format: `"075"`, `"100"`, `"1000"`, `"9999"`
    Decimal,

    /// Base-208 positional encoding for version/model numbers.
    ///
    /// Each byte represents a digit 0-207 (byte - 0x30).
    /// Wire format: `"00\x85"` for 85.
    Base208,

    /// Printable UTF-8 string (strict).
    ///
    /// Returns `DecodeError` for non-UTF-8 or non-printable bytes.
    String,

    /// UTF-8/ASCII string with trailing checksum byte (sum mod 256).
    ///
    /// When encoding: takes `ProtocolValue::String`, encoder computes checksum.
    /// When decoding: returns `ProtocolValue::ChecksummedString` with wire checksum.
    ChecksummedString,

    /// Comma-separated decimal triple: "50,60,70".
    ///
    /// Always exactly 3 values (e.g., RGB components).
    Triple,

    /// Passthrough (opaque bytes, no interpretation).
    ///
    /// Use for unknown features or binary data.
    Raw,
}

impl WireEncoding {
    /// Encode a protocol value into a buffer.
    ///
    /// Returns the number of bytes written on success.
    ///
    /// # Errors
    ///
    /// Returns `EncodeError::TypeMismatch` if the value type doesn't match
    /// the encoding (e.g., encoding a String as Decimal).
    ///
    /// Returns `EncodeError::BufferTooSmall` if the output buffer is too small.
    ///
    /// # Example
    ///
    /// ```
    /// use msi_core::protocol::{WireEncoding, ProtocolValue};
    ///
    /// let value = ProtocolValue::Integer(42);
    /// let mut buf = [0u8; 64];
    /// let len = WireEncoding::Decimal.encode(&value, &mut buf).unwrap();
    /// assert_eq!(&buf[..len], b"042");
    /// ```
    pub fn encode(&self, value: &ProtocolValue, buf: &mut [u8]) -> Result<usize, EncodeError> {
        match self {
            Self::Decimal => encode_decimal(value, buf),
            Self::Base208 => encode_base208(value, buf),
            Self::String => encode_string(value, buf, false),
            Self::ChecksummedString => encode_string(value, buf, true),
            Self::Triple => encode_triple(value, buf),
            Self::Raw => encode_raw(value, buf),
        }
    }

    /// Decode bytes into a protocol value.
    ///
    /// # Strict by default
    ///
    /// Invalid bytes return `DecodeError`. Higher layers may choose to
    /// catch `DecodeError` and treat the bytes as `Raw`.
    ///
    /// # Example
    ///
    /// ```
    /// use msi_core::protocol::{WireEncoding, ProtocolValue};
    ///
    /// let decoded = WireEncoding::Decimal.decode(b"075").unwrap();
    /// assert_eq!(decoded.as_integer(), Some(75));
    /// ```
    pub fn decode(&self, bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
        match self {
            Self::Decimal => decode_decimal(bytes),
            Self::Base208 => decode_base208(bytes),
            Self::String => decode_string(bytes),
            Self::ChecksummedString => decode_checksummed_string(bytes),
            Self::Triple => decode_triple(bytes),
            Self::Raw => decode_raw(bytes),
        }
    }

    /// Get a descriptive name for error messages.
    #[must_use]
    pub const fn name(&self) -> &'static str {
        match self {
            Self::Decimal => "Decimal",
            Self::Base208 => "Base208",
            Self::String => "String",
            Self::ChecksummedString => "ChecksummedString",
            Self::Triple => "Triple",
            Self::Raw => "Raw",
        }
    }
}

impl fmt::Display for WireEncoding {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{}", self.name())
    }
}

// ============================================================================
// Error Types
// ============================================================================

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

// ============================================================================
// Decimal Encoding
// ============================================================================

fn encode_decimal(value: &ProtocolValue, buf: &mut [u8]) -> Result<usize, EncodeError> {
    let n = match value {
        ProtocolValue::Integer(v) => *v,
        other => {
            return Err(EncodeError::TypeMismatch {
                expected: "Integer",
                got: other.type_name(),
            });
        }
    };

    // Width: 3 digits for 0-999, 4 digits for 1000+
    let width = if n > 999 { 4 } else { 3 };

    if buf.len() < width {
        return Err(EncodeError::BufferTooSmall {
            need: width,
            have: buf.len(),
        });
    }

    // Encode as zero-padded decimal
    let s = if width == 4 {
        format!("{:04}", n)
    } else {
        format!("{:03}", n)
    };

    buf[..width].copy_from_slice(s.as_bytes());
    Ok(width)
}

fn decode_decimal(bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
    // Trim null bytes, carriage returns, and spaces
    let trimmed: Vec<u8> = bytes
        .iter()
        .filter(|&&b| b != 0 && b != b'\r' && b != b' ')
        .copied()
        .collect();

    if trimmed.is_empty() {
        return Err(DecodeError::InvalidDecimal("empty input".to_string()));
    }

    let s = std::str::from_utf8(&trimmed)
        .map_err(|e| DecodeError::InvalidDecimal(format!("not utf8: {}", e)))?;

    // Parse as u16
    let v: u16 = s
        .parse()
        .map_err(|e| DecodeError::InvalidDecimal(format!("parse error: {}", e)))?;

    Ok(ProtocolValue::Integer(v))
}

// ============================================================================
// Base-208 Encoding
// ============================================================================

fn encode_base208(value: &ProtocolValue, buf: &mut [u8]) -> Result<usize, EncodeError> {
    let n = match value {
        ProtocolValue::Integer(v) => *v as u64,
        other => {
            return Err(EncodeError::TypeMismatch {
                expected: "Integer",
                got: other.type_name(),
            });
        }
    };

    // Use 3-byte encoding (enough for u16 values)
    const WIDTH: usize = 3;

    if buf.len() < WIDTH {
        return Err(EncodeError::BufferTooSmall {
            need: WIDTH,
            have: buf.len(),
        });
    }

    let encoded = base208::encode(n, WIDTH);
    buf[..WIDTH].copy_from_slice(&encoded);
    Ok(WIDTH)
}

fn decode_base208(bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
    let value = base208::decode(bytes)?;

    // Clamp to u16 range
    let v = value.min(u16::MAX as u64) as u16;
    Ok(ProtocolValue::Integer(v))
}

// ============================================================================
// String Encoding
// ============================================================================

fn encode_string(
    value: &ProtocolValue,
    buf: &mut [u8],
    with_checksum: bool,
) -> Result<usize, EncodeError> {
    let data = match value {
        ProtocolValue::String(b) => b.as_bytes(),
        ProtocolValue::ChecksummedString(cs) => cs.content().as_bytes(),
        other => {
            return Err(EncodeError::TypeMismatch {
                expected: "String or ChecksummedString",
                got: other.type_name(),
            });
        }
    };

    let needed = if with_checksum {
        data.len() + 1
    } else {
        data.len()
    };

    if buf.len() < needed {
        return Err(EncodeError::BufferTooSmall {
            need: needed,
            have: buf.len(),
        });
    }

    buf[..data.len()].copy_from_slice(data);

    if with_checksum {
        let checksum = super::value::ChecksummedString::compute_checksum(data);
        buf[data.len()] = checksum;
        Ok(needed)
    } else {
        Ok(data.len())
    }
}

fn decode_string(bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
    // Validate UTF-8
    let s = std::str::from_utf8(bytes).map_err(|e| DecodeError::InvalidUtf8(format!("{}", e)))?;

    // Check for non-printable characters (strict)
    for (i, &b) in bytes.iter().enumerate() {
        // Allow printable ASCII, space, and common control chars that might appear
        if b != 0 && b != b'\r' && b != b'\n' && b != b'\t' && !b.is_ascii_graphic() && b != b' ' {
            return Err(DecodeError::NonPrintable {
                position: i,
                byte: b,
            });
        }
    }

    // Filter out nulls and carriage returns for the result
    let filtered: String = s.chars().filter(|&c| c != '\0' && c != '\r').collect();

    let buf = ByteBuffer::try_new(filtered.as_bytes()).map_err(|_| DecodeError::DataTooLarge {
        size: filtered.len(),
        max: super::value::MAX_PAYLOAD_LEN,
    })?;

    Ok(ProtocolValue::String(buf))
}

fn decode_checksummed_string(bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
    if bytes.is_empty() {
        let buf = ByteBuffer::empty();
        let cs = ChecksummedString::new(buf, 0);
        return Ok(ProtocolValue::ChecksummedString(cs));
    }

    // Split into content and checksum byte
    let (content_bytes, checksum_byte) = bytes.split_at(bytes.len().saturating_sub(1));
    let received_checksum = checksum_byte.first().copied().unwrap_or(0);

    // Filter to printable ASCII (lenient for checksummed strings)
    let filtered: Vec<u8> = content_bytes
        .iter()
        .filter(|&&b| b != 0 && b != b'\r')
        .filter(|&&b| b.is_ascii_graphic() || b == b' ')
        .copied()
        .collect();

    let buf = ByteBuffer::try_new(&filtered).map_err(|_| DecodeError::DataTooLarge {
        size: filtered.len(),
        max: super::value::MAX_PAYLOAD_LEN,
    })?;

    let cs = ChecksummedString::new(buf, received_checksum);
    Ok(ProtocolValue::ChecksummedString(cs))
}

// ============================================================================
// Triple Encoding
// ============================================================================

fn encode_triple(value: &ProtocolValue, buf: &mut [u8]) -> Result<usize, EncodeError> {
    let [a, b, c] = match value {
        ProtocolValue::Triple(v) => *v,
        other => {
            return Err(EncodeError::TypeMismatch {
                expected: "Triple",
                got: other.type_name(),
            });
        }
    };

    let s = format!("{},{},{}", a, b, c);
    let bytes = s.as_bytes();

    if buf.len() < bytes.len() {
        return Err(EncodeError::BufferTooSmall {
            need: bytes.len(),
            have: buf.len(),
        });
    }

    buf[..bytes.len()].copy_from_slice(bytes);
    Ok(bytes.len())
}

fn decode_triple(bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
    // Trim null bytes, carriage returns, and spaces
    let s = std::str::from_utf8(bytes)
        .map_err(|e| DecodeError::InvalidTriple(format!("not utf8: {}", e)))?;

    let trimmed = s.trim_matches(['\0', '\r', ' ']);

    let parts: Vec<&str> = trimmed.split(',').collect();
    if parts.len() != 3 {
        return Err(DecodeError::InvalidTriple(format!(
            "expected 3 values, got {}",
            parts.len()
        )));
    }

    let a: u16 = parts[0]
        .trim()
        .parse()
        .map_err(|_| DecodeError::InvalidTriple("first value not numeric".to_string()))?;
    let b: u16 = parts[1]
        .trim()
        .parse()
        .map_err(|_| DecodeError::InvalidTriple("second value not numeric".to_string()))?;
    let c: u16 = parts[2]
        .trim()
        .parse()
        .map_err(|_| DecodeError::InvalidTriple("third value not numeric".to_string()))?;

    Ok(ProtocolValue::Triple([a, b, c]))
}

// ============================================================================
// Raw Encoding
// ============================================================================

fn encode_raw(value: &ProtocolValue, buf: &mut [u8]) -> Result<usize, EncodeError> {
    let data = match value {
        ProtocolValue::Raw(b) => b.as_bytes(),
        // Allow any value type to be encoded as raw
        ProtocolValue::Integer(v) => {
            // Encode as 3-digit decimal for raw
            let s = format!("{:03}", v);
            let bytes = s.as_bytes();
            if buf.len() < bytes.len() {
                return Err(EncodeError::BufferTooSmall {
                    need: bytes.len(),
                    have: buf.len(),
                });
            }
            buf[..bytes.len()].copy_from_slice(bytes);
            return Ok(bytes.len());
        }
        ProtocolValue::String(b) => b.as_bytes(),
        ProtocolValue::ChecksummedString(cs) => cs.content().as_bytes(),
        ProtocolValue::Triple([a, b, c]) => {
            let s = format!("{},{},{}", a, b, c);
            let bytes = s.as_bytes();
            if buf.len() < bytes.len() {
                return Err(EncodeError::BufferTooSmall {
                    need: bytes.len(),
                    have: buf.len(),
                });
            }
            buf[..bytes.len()].copy_from_slice(bytes);
            return Ok(bytes.len());
        }
    };

    if buf.len() < data.len() {
        return Err(EncodeError::BufferTooSmall {
            need: data.len(),
            have: buf.len(),
        });
    }

    buf[..data.len()].copy_from_slice(data);
    Ok(data.len())
}

fn decode_raw(bytes: &[u8]) -> Result<ProtocolValue, DecodeError> {
    let buf = ByteBuffer::try_new(bytes).map_err(|_| DecodeError::DataTooLarge {
        size: bytes.len(),
        max: super::value::MAX_PAYLOAD_LEN,
    })?;
    Ok(ProtocolValue::Raw(buf))
}

#[cfg(test)]
mod tests {
    use super::*;

    mod decimal {
        use super::*;

        #[test]
        fn encode_small() {
            let mut buf = [0u8; 64];
            let len = WireEncoding::Decimal
                .encode(&ProtocolValue::Integer(75), &mut buf)
                .unwrap();
            assert_eq!(&buf[..len], b"075");
        }

        #[test]
        fn encode_zero() {
            let mut buf = [0u8; 64];
            let len = WireEncoding::Decimal
                .encode(&ProtocolValue::Integer(0), &mut buf)
                .unwrap();
            assert_eq!(&buf[..len], b"000");
        }

        #[test]
        fn encode_999() {
            let mut buf = [0u8; 64];
            let len = WireEncoding::Decimal
                .encode(&ProtocolValue::Integer(999), &mut buf)
                .unwrap();
            assert_eq!(&buf[..len], b"999");
        }

        #[test]
        fn encode_1000() {
            let mut buf = [0u8; 64];
            let len = WireEncoding::Decimal
                .encode(&ProtocolValue::Integer(1000), &mut buf)
                .unwrap();
            assert_eq!(&buf[..len], b"1000");
        }

        #[test]
        fn encode_large() {
            let mut buf = [0u8; 64];
            let len = WireEncoding::Decimal
                .encode(&ProtocolValue::Integer(9999), &mut buf)
                .unwrap();
            assert_eq!(&buf[..len], b"9999");
        }

        #[test]
        fn encode_type_mismatch() {
            let mut buf = [0u8; 64];
            let buf_str = ByteBuffer::new(b"test");
            let result = WireEncoding::Decimal.encode(&ProtocolValue::String(buf_str), &mut buf);
            assert!(matches!(result, Err(EncodeError::TypeMismatch { .. })));
        }

        #[test]
        fn encode_buffer_too_small() {
            let mut buf = [0u8; 2];
            let result = WireEncoding::Decimal.encode(&ProtocolValue::Integer(75), &mut buf);
            assert!(matches!(result, Err(EncodeError::BufferTooSmall { .. })));
        }

        #[test]
        fn decode_simple() {
            let result = WireEncoding::Decimal.decode(b"075").unwrap();
            assert_eq!(result.as_integer(), Some(75));
        }

        #[test]
        fn decode_with_padding() {
            let result = WireEncoding::Decimal.decode(b"000").unwrap();
            assert_eq!(result.as_integer(), Some(0));
        }

        #[test]
        fn decode_with_whitespace() {
            let result = WireEncoding::Decimal.decode(b"075\r").unwrap();
            assert_eq!(result.as_integer(), Some(75));
        }

        #[test]
        fn decode_with_nulls() {
            let result = WireEncoding::Decimal.decode(b"075\0\0").unwrap();
            assert_eq!(result.as_integer(), Some(75));
        }

        #[test]
        fn decode_four_digit() {
            let result = WireEncoding::Decimal.decode(b"1234").unwrap();
            assert_eq!(result.as_integer(), Some(1234));
        }

        #[test]
        fn decode_empty() {
            let result = WireEncoding::Decimal.decode(b"");
            assert!(matches!(result, Err(DecodeError::InvalidDecimal(_))));
        }

        #[test]
        fn decode_invalid() {
            let result = WireEncoding::Decimal.decode(b"abc");
            assert!(matches!(result, Err(DecodeError::InvalidDecimal(_))));
        }

        #[test]
        fn roundtrip() {
            for v in [0, 1, 50, 100, 999, 1000, 5000, 9999] {
                let mut buf = [0u8; 64];
                let len = WireEncoding::Decimal
                    .encode(&ProtocolValue::Integer(v), &mut buf)
                    .unwrap();
                let decoded = WireEncoding::Decimal.decode(&buf[..len]).unwrap();
                assert_eq!(decoded.as_integer(), Some(v), "roundtrip failed for {}", v);
            }
        }
    }

    mod base208 {
        use super::*;

        #[test]
        fn encode_small() {
            let mut buf = [0u8; 64];
            let len = WireEncoding::Base208
                .encode(&ProtocolValue::Integer(85), &mut buf)
                .unwrap();
            assert_eq!(len, 3);
            // 85 encodes as 00\x85 (0x85 = 0x30 + 85)
            assert_eq!(buf[0], b'0');
            assert_eq!(buf[1], b'0');
            assert_eq!(buf[2], 0x30 + 85);
        }

        #[test]
        fn decode_small() {
            let result = WireEncoding::Base208.decode(b"00\x85").unwrap();
            assert_eq!(result.as_integer(), Some(85));
        }

        #[test]
        fn roundtrip() {
            for v in [0, 1, 85, 207, 208, 500, 1000] {
                let mut buf = [0u8; 64];
                let len = WireEncoding::Base208
                    .encode(&ProtocolValue::Integer(v), &mut buf)
                    .unwrap();
                let decoded = WireEncoding::Base208.decode(&buf[..len]).unwrap();
                assert_eq!(decoded.as_integer(), Some(v), "roundtrip failed for {}", v);
            }
        }
    }

    mod string {
        use super::*;

        #[test]
        fn encode() {
            let mut buf = [0u8; 64];
            let value = ProtocolValue::String(ByteBuffer::new(b"Hello"));
            let len = WireEncoding::String.encode(&value, &mut buf).unwrap();
            assert_eq!(&buf[..len], b"Hello");
        }

        #[test]
        fn decode() {
            let result = WireEncoding::String.decode(b"Hello").unwrap();
            assert!(result.is_string());
            assert_eq!(result.as_string().unwrap().as_str().unwrap(), "Hello");
        }

        #[test]
        fn decode_strips_nulls() {
            let result = WireEncoding::String.decode(b"Hello\0\0").unwrap();
            assert_eq!(result.as_string().unwrap().as_str().unwrap(), "Hello");
        }

        #[test]
        fn decode_strips_cr() {
            let result = WireEncoding::String.decode(b"Hello\r").unwrap();
            assert_eq!(result.as_string().unwrap().as_str().unwrap(), "Hello");
        }

        #[test]
        fn decode_invalid_utf8() {
            let result = WireEncoding::String.decode(&[0xFF, 0xFE]);
            assert!(matches!(result, Err(DecodeError::InvalidUtf8(_))));
        }

        #[test]
        fn roundtrip() {
            let mut buf = [0u8; 64];
            let value = ProtocolValue::String(ByteBuffer::new(b"Test String"));
            let len = WireEncoding::String.encode(&value, &mut buf).unwrap();
            let decoded = WireEncoding::String.decode(&buf[..len]).unwrap();
            assert_eq!(
                decoded.as_string().unwrap().as_str().unwrap(),
                "Test String"
            );
        }
    }

    mod checksummed_string {
        use super::*;

        #[test]
        fn encode() {
            let mut buf = [0u8; 64];
            let value = ProtocolValue::String(ByteBuffer::new(b"hello"));
            let len = WireEncoding::ChecksummedString
                .encode(&value, &mut buf)
                .unwrap();
            // "hello" + checksum byte (20)
            assert_eq!(&buf[..len - 1], b"hello");
            assert_eq!(buf[len - 1], 20); // 'h'+'e'+'l'+'l'+'o' = 532 mod 256 = 20
        }

        #[test]
        fn decode() {
            let result = WireEncoding::ChecksummedString
                .decode(b"hello\x14")
                .unwrap();
            let cs = result.as_checksummed_string().unwrap();
            assert_eq!(cs.as_str().unwrap(), "hello");
            assert!(cs.is_valid());
        }

        #[test]
        fn decode_invalid_checksum() {
            let result = WireEncoding::ChecksummedString
                .decode(b"hello\xFF")
                .unwrap();
            let cs = result.as_checksummed_string().unwrap();
            assert_eq!(cs.as_str().unwrap(), "hello");
            assert!(!cs.is_valid());
        }

        #[test]
        fn decode_empty() {
            let result = WireEncoding::ChecksummedString.decode(b"").unwrap();
            let cs = result.as_checksummed_string().unwrap();
            assert_eq!(cs.content().len(), 0);
        }

        #[test]
        fn decode_real_serial() {
            // Serial "FA8T034100037" with checksum 0xD5
            let result = WireEncoding::ChecksummedString
                .decode(b"FA8T034100037\xD5")
                .unwrap();
            let cs = result.as_checksummed_string().unwrap();
            assert_eq!(cs.as_str().unwrap(), "FA8T034100037");
            assert!(cs.is_valid());
        }
    }

    mod triple {
        use super::*;

        #[test]
        fn encode() {
            let mut buf = [0u8; 64];
            let value = ProtocolValue::Triple([50, 60, 70]);
            let len = WireEncoding::Triple.encode(&value, &mut buf).unwrap();
            assert_eq!(&buf[..len], b"50,60,70");
        }

        #[test]
        fn decode() {
            let result = WireEncoding::Triple.decode(b"50,60,70").unwrap();
            assert_eq!(result.as_triple(), Some([50, 60, 70]));
        }

        #[test]
        fn decode_with_whitespace() {
            let result = WireEncoding::Triple.decode(b"50, 60, 70\r").unwrap();
            assert_eq!(result.as_triple(), Some([50, 60, 70]));
        }

        #[test]
        fn decode_too_few() {
            let result = WireEncoding::Triple.decode(b"50,60");
            assert!(matches!(result, Err(DecodeError::InvalidTriple(_))));
        }

        #[test]
        fn decode_too_many() {
            let result = WireEncoding::Triple.decode(b"50,60,70,80");
            assert!(matches!(result, Err(DecodeError::InvalidTriple(_))));
        }

        #[test]
        fn decode_invalid_number() {
            let result = WireEncoding::Triple.decode(b"50,abc,70");
            assert!(matches!(result, Err(DecodeError::InvalidTriple(_))));
        }

        #[test]
        fn roundtrip() {
            for triple in [[0, 0, 0], [50, 50, 50], [100, 100, 100], [10, 20, 30]] {
                let mut buf = [0u8; 64];
                let value = ProtocolValue::Triple(triple);
                let len = WireEncoding::Triple.encode(&value, &mut buf).unwrap();
                let decoded = WireEncoding::Triple.decode(&buf[..len]).unwrap();
                assert_eq!(decoded.as_triple(), Some(triple));
            }
        }
    }

    mod raw {
        use super::*;

        #[test]
        fn encode() {
            let mut buf = [0u8; 64];
            let value = ProtocolValue::Raw(ByteBuffer::new(&[0x01, 0x02, 0x03]));
            let len = WireEncoding::Raw.encode(&value, &mut buf).unwrap();
            assert_eq!(&buf[..len], &[0x01, 0x02, 0x03]);
        }

        #[test]
        fn decode() {
            let result = WireEncoding::Raw.decode(&[0x01, 0x02, 0x03]).unwrap();
            assert!(result.is_raw());
            assert_eq!(result.as_raw().unwrap().as_bytes(), &[0x01, 0x02, 0x03]);
        }

        #[test]
        fn encode_from_integer() {
            // Raw encoding accepts any value type
            let mut buf = [0u8; 64];
            let value = ProtocolValue::Integer(42);
            let len = WireEncoding::Raw.encode(&value, &mut buf).unwrap();
            assert_eq!(&buf[..len], b"042");
        }

        #[test]
        fn roundtrip_binary() {
            let data = [0xFF, 0xFE, 0x00, 0x01];
            let mut buf = [0u8; 64];
            let value = ProtocolValue::Raw(ByteBuffer::new(&data));
            let len = WireEncoding::Raw.encode(&value, &mut buf).unwrap();
            let decoded = WireEncoding::Raw.decode(&buf[..len]).unwrap();
            assert_eq!(decoded.as_raw().unwrap().as_bytes(), &data);
        }
    }

    mod display {
        use super::*;

        #[test]
        fn wire_encoding_display() {
            assert_eq!(format!("{}", WireEncoding::Decimal), "Decimal");
            assert_eq!(format!("{}", WireEncoding::Base208), "Base208");
            assert_eq!(format!("{}", WireEncoding::String), "String");
            assert_eq!(
                format!("{}", WireEncoding::ChecksummedString),
                "ChecksummedString"
            );
            assert_eq!(format!("{}", WireEncoding::Triple), "Triple");
            assert_eq!(format!("{}", WireEncoding::Raw), "Raw");
        }

        #[test]
        fn encode_error_display() {
            let err = EncodeError::TypeMismatch {
                expected: "Integer",
                got: "String",
            };
            assert!(format!("{}", err).contains("Integer"));
            assert!(format!("{}", err).contains("String"));
        }

        #[test]
        fn decode_error_display() {
            let err = DecodeError::InvalidDecimal("test".to_string());
            assert!(format!("{}", err).contains("test"));
        }
    }
}
