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
mod percentage;
mod raw;
mod triple;

pub use any::AnyValue;
pub use bounded::BoundedValue;
pub use checksummed::ChecksummedString;
pub use enumerated::EnumValue;
pub use error::DecodeError;
pub use percentage::WirePercentage;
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
