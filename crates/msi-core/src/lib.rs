//! MSI Monitor Control Core Library
//!
//! This library provides high-level control for MSI monitors via USB HID.
//!
//! # Example
//!
//! ```no_run
//! use msi_core::monitor::Monitor;
//! use msi_core::types::DeviceIndex;
//!
//! // Open first monitor
//! let monitor = Monitor::open(DeviceIndex::new(0)).unwrap();
//! println!("Monitor: {}", monitor.info());
//!
//! // Get brightness
//! let brightness = monitor.get_feature_by_name("brightness").unwrap();
//! println!("Brightness: {}", brightness);
//!
//! // Set brightness (validated automatically)
//! monitor.set_feature_by_name("brightness", 75).unwrap();
//!
//! // Smart string parsing
//! monitor.set_from_string("brightness", "80%").unwrap();
//! monitor.set_from_string("fps_counter", "on").unwrap();
//! ```

pub mod device;
pub mod error;
pub mod features;
pub mod monitor;
pub mod protocol;
pub mod types;

// Re-export commonly used types
pub use device::{DeviceInfo as UsbDeviceInfo, HidDevice};
pub use error::{MonitorError, Result};
pub use features::FeatureCode;
pub use monitor::{DeviceInfo, Monitor, MonitorConfig};
pub use protocol::{build_get_command, build_set_command, Response};
