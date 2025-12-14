//! Semantic value types for monitor features
//!
//! Each value type provides:
//! - Decoding from wire bytes (via `from_wire_*` methods)
//! - Basic text representation (via `as_text()` methods)
//! - Type-specific accessors
//!
//! Wire encoding is handled by [`crate::protocol::WireEncoding`].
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
