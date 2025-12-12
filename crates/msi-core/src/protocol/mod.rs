//! USB HID protocol implementation

pub mod command;
pub mod response;

pub use command::{
    HID_REPORT_SIZE, REPORT_ID, build_get_command, build_set_command,
    build_set_command_with_encoding,
};
pub use response::Response;
