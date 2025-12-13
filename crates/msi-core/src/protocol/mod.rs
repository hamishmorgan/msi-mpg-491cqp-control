//! USB HID protocol implementation

pub mod command;
mod error;
pub mod response;

pub use command::{build_get_command, build_set_command, build_set_command_with_spec};

// Re-export device constants for convenience (they're the canonical source)
pub use crate::device::{HID_REPORT_SIZE, REPORT_ID};
pub use error::ProtocolError;
pub use response::Response;
