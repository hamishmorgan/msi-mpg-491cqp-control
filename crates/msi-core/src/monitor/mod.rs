//! High-level monitor abstraction

mod config;
mod firmware_version;
mod info;
#[allow(clippy::module_inception)]
pub mod monitor;
mod power_status;

pub use config::MonitorConfig;
pub use firmware_version::FirmwareVersion;
pub use info::DeviceInfo;
pub use monitor::Monitor;
pub use power_status::PowerStatus;
