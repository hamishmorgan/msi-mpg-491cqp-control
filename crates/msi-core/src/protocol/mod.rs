//! MSI monitor USB HID protocol implementation
//!
//! This module contains the MSI-specific protocol. The report ID and command
//! format are specific to MSI monitors.

pub mod command;
mod error;
pub mod response;

pub use command::{REPORT_ID, build_get_command, build_set_command, build_set_command_with_spec};
pub use error::ProtocolError;
pub use response::Response;
