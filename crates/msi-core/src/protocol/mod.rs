//! MSI monitor USB HID protocol implementation
//!
//! This module contains the MSI-specific protocol. The payload size, report ID,
//! and command format are all specific to MSI monitors.

pub mod command;
mod error;
pub mod response;

pub use command::{
    MsiReport, PAYLOAD_SIZE, REPORT_ID, build_get_command, build_set_command,
    build_set_command_with_spec,
};
pub use error::ProtocolError;
pub use response::Response;
