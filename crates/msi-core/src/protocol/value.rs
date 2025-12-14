//! Protocol layer value types - structural representation with no semantic interpretation.
//!
//! These types use fixed-size buffers to avoid heap allocation. HID payloads are bounded
//! (64 bytes max), so fixed arrays suffice for all protocol-layer operations.
//!
//! # Types
//!
//! - [`ByteBuffer`] - Fixed-size byte buffer for string/raw data
//! - [`ChecksummedString`] - String with trailing checksum byte
//! - [`ProtocolValue`] - Decoded protocol value enum
//!
//! # Example
//!
//! ```
//! use msi_core::protocol::value::{ByteBuffer, ProtocolValue};
//!
//! // Create a buffer from bytes
//! let buf = ByteBuffer::try_new(b"Hello").unwrap();
//! assert_eq!(buf.as_bytes(), b"Hello");
//! assert_eq!(buf.as_str().unwrap(), "Hello");
//!
//! // Protocol values are fixed-size and Copy
//! let value = ProtocolValue::Integer(100);
//! let copy = value;
//! assert_eq!(value, copy);
//! ```

use std::fmt;
use std::str::Utf8Error;

/// Maximum HID payload size (excluding report ID).
///
/// Note: The value portion of a GET/SET frame is smaller (payload minus prefix,
/// feature code, and terminator), but sizing to the full payload keeps this
/// buffer reusable and avoids cross-layer knowledge.
pub const MAX_PAYLOAD_LEN: usize = 64;

/// Fixed-size byte buffer with length.
///
/// This type provides a zero-heap-allocation buffer for string and raw data
/// in the protocol layer. It's sized to hold any valid HID payload.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::value::ByteBuffer;
///
/// let buf = ByteBuffer::try_new(b"Hello").unwrap();
/// assert_eq!(buf.len(), 5);
/// assert_eq!(buf.as_bytes(), b"Hello");
///
/// // View as string if valid UTF-8
/// assert_eq!(buf.as_str().unwrap(), "Hello");
/// ```
#[derive(Clone, Copy, PartialEq, Eq)]
pub struct ByteBuffer {
    data: [u8; MAX_PAYLOAD_LEN],
    len: usize,
}

impl ByteBuffer {
    /// Create an empty buffer.
    #[must_use]
    pub const fn empty() -> Self {
        Self {
            data: [0u8; MAX_PAYLOAD_LEN],
            len: 0,
        }
    }

    /// Create a buffer from a slice (fallible).
    ///
    /// Returns `Err(BufferTooLarge)` if the slice exceeds [`MAX_PAYLOAD_LEN`] bytes.
    ///
    /// # Examples
    ///
    /// ```
    /// use msi_core::protocol::value::ByteBuffer;
    ///
    /// // Valid creation
    /// let buf = ByteBuffer::try_new(b"test").unwrap();
    /// assert_eq!(buf.len(), 4);
    ///
    /// // Too large
    /// let oversized = [0u8; 100];
    /// assert!(ByteBuffer::try_new(&oversized).is_err());
    /// ```
    pub fn try_new(data: &[u8]) -> Result<Self, BufferError> {
        if data.len() > MAX_PAYLOAD_LEN {
            return Err(BufferError::TooLarge {
                size: data.len(),
                max: MAX_PAYLOAD_LEN,
            });
        }
        let mut buf = Self {
            data: [0u8; MAX_PAYLOAD_LEN],
            len: data.len(),
        };
        buf.data[..data.len()].copy_from_slice(data);
        Ok(buf)
    }

    /// Create a buffer from a slice, panicking if too large.
    ///
    /// # Panics
    ///
    /// Panics if `data.len() > MAX_PAYLOAD_LEN`.
    #[must_use]
    pub fn new(data: &[u8]) -> Self {
        Self::try_new(data).expect("data exceeds MAX_PAYLOAD_LEN")
    }

    /// View the buffer as bytes.
    #[must_use]
    pub fn as_bytes(&self) -> &[u8] {
        &self.data[..self.len]
    }

    /// Get the length of data in the buffer.
    #[must_use]
    pub const fn len(&self) -> usize {
        self.len
    }

    /// Check if the buffer is empty.
    #[must_use]
    pub const fn is_empty(&self) -> bool {
        self.len == 0
    }

    /// View the buffer as a UTF-8 string (fallible).
    ///
    /// # Errors
    ///
    /// Returns `Utf8Error` if the buffer contains invalid UTF-8.
    pub fn as_str(&self) -> Result<&str, Utf8Error> {
        std::str::from_utf8(self.as_bytes())
    }

    /// Convert to an owned String (for higher layers).
    ///
    /// # Errors
    ///
    /// Returns `Utf8Error` if the buffer contains invalid UTF-8.
    pub fn to_string(&self) -> Result<String, Utf8Error> {
        self.as_str().map(ToString::to_string)
    }
}

impl Default for ByteBuffer {
    fn default() -> Self {
        Self::empty()
    }
}

impl fmt::Debug for ByteBuffer {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self.as_str() {
            Ok(s) => write!(f, "ByteBuffer({:?})", s),
            Err(_) => write!(f, "ByteBuffer({:?})", self.as_bytes()),
        }
    }
}

impl fmt::Display for ByteBuffer {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self.as_str() {
            Ok(s) => write!(f, "{}", s),
            Err(_) => {
                // Hex dump for non-UTF-8
                for b in self.as_bytes() {
                    write!(f, "{:02x}", b)?;
                }
                Ok(())
            }
        }
    }
}

impl AsRef<[u8]> for ByteBuffer {
    fn as_ref(&self) -> &[u8] {
        self.as_bytes()
    }
}

/// Error creating a ByteBuffer
#[derive(Debug, Clone, PartialEq, Eq, thiserror::Error)]
pub enum BufferError {
    /// Data exceeds maximum buffer size
    #[error("buffer too large: {size} bytes exceeds max {max}")]
    TooLarge {
        /// Actual size of the input
        size: usize,
        /// Maximum allowed size
        max: usize,
    },
}

/// String with trailing checksum byte (decode-only representation).
///
/// The checksum is computed as the sum of content bytes modulo 256.
/// This type stores both the content and the received checksum byte,
/// allowing validation to be performed.
///
/// # Encoding/Decoding Asymmetry
///
/// When encoding: pass `ProtocolValue::String`, the encoder computes the checksum.
/// When decoding: returns `ProtocolValue::ChecksummedString` with the wire checksum for validation.
///
/// # Example
///
/// ```
/// use msi_core::protocol::value::{ByteBuffer, ChecksummedString};
///
/// let content = ByteBuffer::try_new(b"hello").unwrap();
/// let cs = ChecksummedString::new(content, 20); // 20 is checksum of "hello"
/// assert!(cs.is_valid());
/// assert_eq!(cs.as_str().unwrap(), "hello");
/// ```
#[derive(Clone, Copy, PartialEq, Eq)]
pub struct ChecksummedString {
    content: ByteBuffer,
    checksum: u8,
}

impl ChecksummedString {
    /// Create a checksummed string from content and wire checksum.
    #[must_use]
    pub const fn new(content: ByteBuffer, checksum: u8) -> Self {
        Self { content, checksum }
    }

    /// Create a checksummed string by computing the checksum from content.
    #[must_use]
    pub fn from_content(content: ByteBuffer) -> Self {
        let checksum = Self::compute_checksum(content.as_bytes());
        Self { content, checksum }
    }

    /// Get the string content as a buffer.
    #[must_use]
    pub const fn content(&self) -> &ByteBuffer {
        &self.content
    }

    /// View the content as a UTF-8 string.
    pub fn as_str(&self) -> Result<&str, Utf8Error> {
        self.content.as_str()
    }

    /// Get the checksum byte that was on the wire.
    #[must_use]
    pub const fn checksum(&self) -> u8 {
        self.checksum
    }

    /// Compute the expected checksum from the content: sum(bytes) mod 256.
    #[must_use]
    pub fn expected_checksum(&self) -> u8 {
        Self::compute_checksum(self.content.as_bytes())
    }

    /// Check if the wire checksum matches the expected checksum.
    #[must_use]
    pub fn is_valid(&self) -> bool {
        self.checksum == self.expected_checksum()
    }

    /// Compute checksum for a byte slice: sum of bytes mod 256.
    #[must_use]
    pub fn compute_checksum(bytes: &[u8]) -> u8 {
        bytes.iter().fold(0u8, |acc, &b| acc.wrapping_add(b))
    }
}

impl fmt::Debug for ChecksummedString {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.debug_struct("ChecksummedString")
            .field("content", &self.content)
            .field("checksum", &self.checksum)
            .field("expected", &self.expected_checksum())
            .field("valid", &self.is_valid())
            .finish()
    }
}

impl fmt::Display for ChecksummedString {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        let status = if self.is_valid() { "✓" } else { "✗" };
        match self.as_str() {
            Ok(s) => write!(f, "{} [chk: {} {}]", s, self.checksum, status),
            Err(_) => write!(f, "{} [chk: {} {}]", self.content, self.checksum, status),
        }
    }
}

/// Decoded protocol value - structural, no semantic interpretation.
///
/// Uses fixed-size types to avoid heap allocation. All variants are `Copy`.
///
/// # Variants
///
/// - `Integer(u16)` - Numeric value from decimal or base208 encoding
/// - `String(ByteBuffer)` - Printable UTF-8 text
/// - `ChecksummedString(ChecksummedString)` - String with checksum byte
/// - `Triple([u16; 3])` - Three comma-separated values (RGB, etc.)
/// - `Raw(ByteBuffer)` - Opaque bytes (unknown encoding or binary)
///
/// # Example
///
/// ```
/// use msi_core::protocol::value::{ByteBuffer, ProtocolValue};
///
/// // Integer values
/// let brightness = ProtocolValue::Integer(75);
///
/// // String values
/// let name = ProtocolValue::String(ByteBuffer::new(b"MPG 491CQP"));
///
/// // Triple values (e.g., RGB)
/// let color = ProtocolValue::Triple([128, 255, 64]);
///
/// // Raw bytes for unknown encodings
/// let raw = ProtocolValue::Raw(ByteBuffer::new(&[0x01, 0x02, 0x03]));
/// ```
#[derive(Clone, Copy, PartialEq, Eq)]
pub enum ProtocolValue {
    /// Numeric value (from decimal or base208 encoding)
    Integer(u16),
    /// Printable UTF-8 string
    String(ByteBuffer),
    /// UTF-8 string with trailing checksum byte
    ChecksummedString(ChecksummedString),
    /// Three values (always 3 elements, e.g., RGB)
    Triple([u16; 3]),
    /// Opaque bytes (unknown encoding or binary data)
    Raw(ByteBuffer),
}

impl ProtocolValue {
    /// Returns `true` if this is an integer value.
    #[must_use]
    pub const fn is_integer(&self) -> bool {
        matches!(self, Self::Integer(_))
    }

    /// Returns `true` if this is a string value.
    #[must_use]
    pub const fn is_string(&self) -> bool {
        matches!(self, Self::String(_))
    }

    /// Returns `true` if this is a checksummed string value.
    #[must_use]
    pub const fn is_checksummed_string(&self) -> bool {
        matches!(self, Self::ChecksummedString(_))
    }

    /// Returns `true` if this is a triple value.
    #[must_use]
    pub const fn is_triple(&self) -> bool {
        matches!(self, Self::Triple(_))
    }

    /// Returns `true` if this is a raw value.
    #[must_use]
    pub const fn is_raw(&self) -> bool {
        matches!(self, Self::Raw(_))
    }

    /// Try to get the integer value.
    #[must_use]
    pub const fn as_integer(&self) -> Option<u16> {
        match self {
            Self::Integer(v) => Some(*v),
            _ => None,
        }
    }

    /// Try to get the string buffer.
    #[must_use]
    pub const fn as_string(&self) -> Option<&ByteBuffer> {
        match self {
            Self::String(buf) => Some(buf),
            _ => None,
        }
    }

    /// Try to get the checksummed string.
    #[must_use]
    pub const fn as_checksummed_string(&self) -> Option<&ChecksummedString> {
        match self {
            Self::ChecksummedString(cs) => Some(cs),
            _ => None,
        }
    }

    /// Try to get the triple values.
    #[must_use]
    pub const fn as_triple(&self) -> Option<[u16; 3]> {
        match self {
            Self::Triple(v) => Some(*v),
            _ => None,
        }
    }

    /// Try to get the raw buffer.
    #[must_use]
    pub const fn as_raw(&self) -> Option<&ByteBuffer> {
        match self {
            Self::Raw(buf) => Some(buf),
            _ => None,
        }
    }

    /// Get a descriptive type name for error messages.
    #[must_use]
    pub const fn type_name(&self) -> &'static str {
        match self {
            Self::Integer(_) => "Integer",
            Self::String(_) => "String",
            Self::ChecksummedString(_) => "ChecksummedString",
            Self::Triple(_) => "Triple",
            Self::Raw(_) => "Raw",
        }
    }
}

impl fmt::Debug for ProtocolValue {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Self::Integer(v) => write!(f, "Integer({})", v),
            Self::String(buf) => write!(f, "String({:?})", buf),
            Self::ChecksummedString(cs) => write!(f, "ChecksummedString({:?})", cs),
            Self::Triple(v) => write!(f, "Triple({:?})", v),
            Self::Raw(buf) => write!(f, "Raw({:?})", buf),
        }
    }
}

impl fmt::Display for ProtocolValue {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Self::Integer(v) => write!(f, "{}", v),
            Self::String(buf) => write!(f, "{}", buf),
            Self::ChecksummedString(cs) => write!(f, "{}", cs),
            Self::Triple([a, b, c]) => write!(f, "{},{},{}", a, b, c),
            Self::Raw(buf) => write!(f, "{}", buf),
        }
    }
}

impl From<u16> for ProtocolValue {
    fn from(v: u16) -> Self {
        Self::Integer(v)
    }
}

impl From<[u16; 3]> for ProtocolValue {
    fn from(v: [u16; 3]) -> Self {
        Self::Triple(v)
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    mod byte_buffer {
        use super::*;

        #[test]
        fn empty() {
            let buf = ByteBuffer::empty();
            assert!(buf.is_empty());
            assert_eq!(buf.len(), 0);
            assert_eq!(buf.as_bytes(), &[]);
        }

        #[test]
        fn from_slice() {
            let buf = ByteBuffer::try_new(b"hello").unwrap();
            assert_eq!(buf.len(), 5);
            assert_eq!(buf.as_bytes(), b"hello");
        }

        #[test]
        fn too_large() {
            let oversized = [0u8; 100];
            let result = ByteBuffer::try_new(&oversized);
            assert!(result.is_err());
            match result {
                Err(BufferError::TooLarge { size, max }) => {
                    assert_eq!(size, 100);
                    assert_eq!(max, MAX_PAYLOAD_LEN);
                }
                _ => panic!("expected TooLarge error"),
            }
        }

        #[test]
        fn max_size() {
            let data = [0u8; MAX_PAYLOAD_LEN];
            let buf = ByteBuffer::try_new(&data).unwrap();
            assert_eq!(buf.len(), MAX_PAYLOAD_LEN);
        }

        #[test]
        fn as_str_valid_utf8() {
            let buf = ByteBuffer::try_new(b"hello").unwrap();
            assert_eq!(buf.as_str().unwrap(), "hello");
        }

        #[test]
        fn as_str_invalid_utf8() {
            let buf = ByteBuffer::try_new(&[0xFF, 0xFE]).unwrap();
            assert!(buf.as_str().is_err());
        }

        #[test]
        fn to_string_heap() {
            let buf = ByteBuffer::try_new(b"hello").unwrap();
            let s = buf.to_string().unwrap();
            assert_eq!(s, "hello");
        }

        #[test]
        fn display_utf8() {
            let buf = ByteBuffer::try_new(b"hello").unwrap();
            assert_eq!(format!("{}", buf), "hello");
        }

        #[test]
        fn display_binary() {
            // Use bytes that are definitely invalid UTF-8 (lone continuation byte)
            let buf = ByteBuffer::try_new(&[0x80, 0xFF]).unwrap();
            assert_eq!(format!("{}", buf), "80ff");
        }

        #[test]
        fn debug_utf8() {
            let buf = ByteBuffer::try_new(b"hello").unwrap();
            assert!(format!("{:?}", buf).contains("hello"));
        }

        #[test]
        fn copy_semantics() {
            let buf1 = ByteBuffer::try_new(b"test").unwrap();
            let buf2 = buf1;
            assert_eq!(buf1, buf2);
        }

        #[test]
        fn default() {
            let buf = ByteBuffer::default();
            assert!(buf.is_empty());
        }
    }

    mod checksummed_string {
        use super::*;

        #[test]
        fn compute_checksum_empty() {
            assert_eq!(ChecksummedString::compute_checksum(&[]), 0);
        }

        #[test]
        fn compute_checksum_hello() {
            // 'h' + 'e' + 'l' + 'l' + 'o' = 104 + 101 + 108 + 108 + 111 = 532 = 20 mod 256
            assert_eq!(ChecksummedString::compute_checksum(b"hello"), 20);
        }

        #[test]
        fn compute_checksum_real_serial() {
            // Known serial with checksum from hardware
            assert_eq!(ChecksummedString::compute_checksum(b"FA8T034100037"), 0xD5);
        }

        #[test]
        fn valid_checksum() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::new(content, 20);
            assert!(cs.is_valid());
            assert_eq!(cs.checksum(), 20);
            assert_eq!(cs.expected_checksum(), 20);
        }

        #[test]
        fn invalid_checksum() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::new(content, 0xFF);
            assert!(!cs.is_valid());
            assert_eq!(cs.checksum(), 0xFF);
            assert_eq!(cs.expected_checksum(), 20);
        }

        #[test]
        fn from_content() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::from_content(content);
            assert!(cs.is_valid());
            assert_eq!(cs.checksum(), 20);
        }

        #[test]
        fn as_str() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::new(content, 20);
            assert_eq!(cs.as_str().unwrap(), "hello");
        }

        #[test]
        fn display_valid() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::new(content, 20);
            assert_eq!(format!("{}", cs), "hello [chk: 20 ✓]");
        }

        #[test]
        fn display_invalid() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::new(content, 0xFF);
            assert_eq!(format!("{}", cs), "hello [chk: 255 ✗]");
        }
    }

    mod protocol_value {
        use super::*;

        #[test]
        fn integer() {
            let v = ProtocolValue::Integer(100);
            assert!(v.is_integer());
            assert_eq!(v.as_integer(), Some(100));
            assert_eq!(v.type_name(), "Integer");
        }

        #[test]
        fn string() {
            let buf = ByteBuffer::try_new(b"test").unwrap();
            let v = ProtocolValue::String(buf);
            assert!(v.is_string());
            assert!(v.as_string().is_some());
            assert_eq!(v.type_name(), "String");
        }

        #[test]
        fn checksummed() {
            let content = ByteBuffer::try_new(b"hello").unwrap();
            let cs = ChecksummedString::new(content, 20);
            let v = ProtocolValue::ChecksummedString(cs);
            assert!(v.is_checksummed_string());
            assert!(v.as_checksummed_string().is_some());
            assert_eq!(v.type_name(), "ChecksummedString");
        }

        #[test]
        fn triple() {
            let v = ProtocolValue::Triple([10, 20, 30]);
            assert!(v.is_triple());
            assert_eq!(v.as_triple(), Some([10, 20, 30]));
            assert_eq!(v.type_name(), "Triple");
        }

        #[test]
        fn raw() {
            let buf = ByteBuffer::try_new(&[0x01, 0x02]).unwrap();
            let v = ProtocolValue::Raw(buf);
            assert!(v.is_raw());
            assert!(v.as_raw().is_some());
            assert_eq!(v.type_name(), "Raw");
        }

        #[test]
        fn display_integer() {
            let v = ProtocolValue::Integer(42);
            assert_eq!(format!("{}", v), "42");
        }

        #[test]
        fn display_triple() {
            let v = ProtocolValue::Triple([1, 2, 3]);
            assert_eq!(format!("{}", v), "1,2,3");
        }

        #[test]
        fn from_u16() {
            let v: ProtocolValue = 42u16.into();
            assert_eq!(v.as_integer(), Some(42));
        }

        #[test]
        fn from_triple_array() {
            let v: ProtocolValue = [10u16, 20, 30].into();
            assert_eq!(v.as_triple(), Some([10, 20, 30]));
        }

        #[test]
        fn copy_semantics() {
            let v1 = ProtocolValue::Integer(100);
            let v2 = v1;
            assert_eq!(v1, v2);
        }
    }

    mod buffer_error {
        use super::*;

        #[test]
        fn display() {
            let err = BufferError::TooLarge { size: 100, max: 64 };
            assert!(format!("{}", err).contains("100"));
            assert!(format!("{}", err).contains("64"));
        }

        #[test]
        fn debug() {
            let err = BufferError::TooLarge { size: 100, max: 64 };
            assert!(format!("{:?}", err).contains("TooLarge"));
        }
    }
}
