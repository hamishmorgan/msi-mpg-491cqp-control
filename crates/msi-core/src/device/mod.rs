//! Device abstraction layer
//!
//! This module provides pure HID abstractions that are device-agnostic.
//! Protocol-specific constants (report size, report ID) belong in the
//! `protocol` module.

mod device_index;
mod error;
pub mod hid;
mod info;
mod manufacturer_name;
mod product_id;
mod product_name;
mod report;
mod serial_number;
mod vendor_id;

pub use device_index::DeviceIndex;
pub use error::DeviceError;
pub use hid::{DEFAULT_READ_TIMEOUT, DEFAULT_READ_TIMEOUT_MS, HidDevice};
pub use info::Info;
pub use manufacturer_name::ManufacturerName;
pub use product_id::ProductId;
pub use product_name::ProductName;
pub use report::{Report, ReportBuilder};
pub use serial_number::SerialNumber;
pub use vendor_id::VendorId;
