//! MSI Monitor Control Core Library
//!
//! This library provides low-level USB HID control for MSI monitors.
//!
//! # Example
//!
//! ```no_run
//! use msi_core::device::HidDevice;
//! use msi_core::features::FeatureCode;
//! use msi_core::protocol::Response;
//!
//! // Open device
//! let device = HidDevice::open(0x1462, 0x3FA4).unwrap();
//!
//! // Get brightness
//! let response_data = device.get_feature(FeatureCode::BRIGHTNESS).unwrap();
//! let response = Response::parse(&response_data).unwrap();
//! println!("Brightness: {}", response.value().unwrap());
//!
//! // Set brightness
//! let response_data = device.set_feature(FeatureCode::BRIGHTNESS, 75).unwrap();
//! let response = Response::parse(&response_data).unwrap();
//! assert!(response.is_ack());
//! ```

pub mod device;
pub mod error;
pub mod features;
pub mod protocol;

// Re-export commonly used types
pub use device::{DeviceInfo, HidDevice};
pub use error::{MonitorError, Result};
pub use features::FeatureCode;
pub use protocol::{build_get_command, build_set_command, Response};
