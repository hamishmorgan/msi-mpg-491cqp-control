//! Device abstraction layer

pub mod hid;
pub mod types;

pub use hid::{
    DEFAULT_READ_TIMEOUT, DEFAULT_READ_TIMEOUT_MS, DeviceInfo, HidDevice, MSI_MPG_491CQP_PID,
    MSI_VENDOR_ID,
};
pub use types::{DeviceIndex, ManufacturerName, ProductId, ProductName, SerialNumber, VendorId};
