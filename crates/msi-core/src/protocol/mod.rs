//! USB HID protocol implementation

pub mod command;
pub mod response;

pub use command::{build_get_command, build_set_command, HID_REPORT_SIZE, REPORT_ID};
pub use response::Response;
