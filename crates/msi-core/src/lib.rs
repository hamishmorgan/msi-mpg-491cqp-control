//! MSI Monitor Control Core Library
//!
//! This library provides low-level USB HID control for MSI monitors.
//!
//! # Example
//!
//! ```no_run
//! use msi_core::features::FeatureCode;
//! use msi_core::protocol::{build_get_command, build_set_command, Response};
//!
//! // Build a GET command
//! let get_cmd = build_get_command(FeatureCode::BRIGHTNESS);
//!
//! // Build a SET command
//! let set_cmd = build_set_command(FeatureCode::BRIGHTNESS, 75);
//! ```

pub mod error;
pub mod features;
pub mod protocol;

// Re-export commonly used types
pub use error::{MonitorError, Result};
pub use features::FeatureCode;
pub use protocol::{build_get_command, build_set_command, Response};
