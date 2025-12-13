//! Device abstraction layer

mod device_index;
mod device_info;
pub mod hid;
mod manufacturer_name;
mod product_id;
mod product_name;
mod serial_number;
mod vendor_id;

pub use device_index::DeviceIndex;
pub use device_info::DeviceInfo;
pub use hid::{
    DEFAULT_READ_TIMEOUT, DEFAULT_READ_TIMEOUT_MS, HidDevice, MSI_MPG_491CQP_PID, MSI_VENDOR_ID,
};
pub use manufacturer_name::ManufacturerName;
pub use product_id::ProductId;
pub use product_name::ProductName;
pub use serial_number::SerialNumber;
pub use vendor_id::VendorId;
