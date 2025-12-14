//! MSI monitor USB HID protocol implementation
//!
//! This module contains the MSI-specific protocol. The payload size, report ID,
//! and command format are all specific to MSI monitors.
//!
//! # Architecture
//!
//! The protocol layer is responsible for:
//! - Wire encoding/decoding (encoding/)
//! - Command/response framing (command.rs, response.rs)
//! - Device I/O encapsulation (msi.rs)
//!
//! Higher layers (features/, monitor/) handle semantics and validation.

pub mod command;
pub mod encoding;
mod error;
mod feature_code;
mod msi;
pub mod response;
pub mod value;
pub mod wire_encoding;

pub use command::{
    MsiReport, PAYLOAD_SIZE, REPORT_ID, build_get_command, build_set_command,
    build_set_command_with_spec,
};
pub use encoding::EncodingError;
pub use error::{DecodeError, EncodeError, ProtocolError};
pub use feature_code::FeatureCode;
pub use msi::{DEFAULT_TIMEOUT, MsiProtocol};
pub use response::Response;
pub use value::{BufferError, ByteBuffer, ChecksummedString, MAX_PAYLOAD_LEN, ProtocolValue};
pub use wire_encoding::WireEncoding;
