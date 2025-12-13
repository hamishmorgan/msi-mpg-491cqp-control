//! Semantic value types for monitor features
//!
//! Each value type knows how to:
//! - Decode from wire bytes
//! - Encode to wire bytes
//! - Provide a basic text representation
//!
//! UI-specific rendering is handled by each UI layer (CLI, GUI).

mod any;
mod bounded;
mod checksummed;
mod enumerated;
mod error;
mod raw;
mod triple;

pub use any::AnyValue;
pub use bounded::BoundedValue;
pub use checksummed::ChecksummedString;
pub use enumerated::EnumValue;
pub use error::DecodeError;
pub use raw::RawBytes;
pub use triple::Triple;

/// Wire encoding/decoding for value types.
///
/// This trait defines how values are serialized to and from the USB HID wire format.
/// Each concrete type handles its own encoding/decoding logic.
///
/// NOTE: No Display impl required here - rendering is layer-specific.
/// Core provides `as_text()` for basic output; GUI/CLI handle rich formatting.
pub trait WireCodec: Clone + Send + Sync + std::fmt::Debug {
    /// Decode from wire bytes
    fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError>
    where
        Self: Sized;

    /// Encode to wire bytes for sending to monitor
    fn to_wire(&self) -> Vec<u8>;

    /// Simple text representation (for logging, basic output)
    ///
    /// This is NOT for rich UI display - use layer-specific rendering for that.
    fn as_text(&self) -> String;

    /// Get numeric value if this type supports it (for slider controls)
    fn as_number(&self) -> Option<i64> {
        None
    }

    /// Create from numeric value if this type supports it
    fn from_number(_n: i64) -> Option<Self>
    where
        Self: Sized,
    {
        None
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    // Test type that uses default trait implementations
    #[derive(Debug, Clone)]
    struct TestValue(String);

    impl WireCodec for TestValue {
        fn from_wire(bytes: &[u8]) -> Result<Self, DecodeError> {
            Ok(TestValue(
                std::str::from_utf8(bytes)
                    .map_err(|_| DecodeError::InvalidUtf8)?
                    .to_string(),
            ))
        }

        fn to_wire(&self) -> Vec<u8> {
            self.0.as_bytes().to_vec()
        }

        fn as_text(&self) -> String {
            self.0.clone()
        }
        // Uses default as_number and from_number
    }

    #[test]
    fn default_as_number_returns_none() {
        let v = TestValue("test".to_string());
        assert_eq!(v.as_number(), None);
    }

    #[test]
    fn default_from_number_returns_none() {
        assert!(TestValue::from_number(42).is_none());
    }

    #[test]
    fn test_value_from_wire() {
        let v = TestValue::from_wire(b"hello").unwrap();
        assert_eq!(v.as_text(), "hello");
    }

    #[test]
    fn test_value_to_wire() {
        let v = TestValue("world".to_string());
        assert_eq!(v.to_wire(), b"world");
    }

    #[test]
    fn test_value_from_wire_invalid_utf8() {
        let result = TestValue::from_wire(&[0xFF, 0xFE]);
        assert!(result.is_err());
    }

    #[test]
    fn test_value_clone_and_debug() {
        let v = TestValue("test".to_string());
        let v2 = v.clone();
        assert_eq!(v.as_text(), v2.as_text());
        let debug = format!("{:?}", v);
        assert!(debug.contains("TestValue"));
    }
}
