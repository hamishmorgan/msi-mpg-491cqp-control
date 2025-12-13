//! Device abstraction layer

mod device_index;
mod error;
pub mod hid;
mod info;
mod manufacturer_name;
mod product_id;
mod product_name;
mod serial_number;
mod vendor_id;

pub use device_index::DeviceIndex;
pub use error::DeviceError;
pub use hid::{
    DEFAULT_READ_TIMEOUT, DEFAULT_READ_TIMEOUT_MS, HID_REPORT_SIZE, HidDevice, REPORT_ID, Report,
};
pub use info::Info;
pub use manufacturer_name::ManufacturerName;
pub use product_id::ProductId;
pub use product_name::ProductName;
pub use serial_number::SerialNumber;
pub use vendor_id::VendorId;
