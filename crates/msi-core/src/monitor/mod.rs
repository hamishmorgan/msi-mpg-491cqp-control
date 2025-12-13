//! High-level monitor abstraction

pub mod info;
#[allow(clippy::module_inception)]
pub mod monitor;

pub use info::{DeviceInfo, FirmwareVersion, MonitorConfig, PowerStatus};
pub use monitor::Monitor;
