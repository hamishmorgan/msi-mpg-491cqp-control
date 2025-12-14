//! MSI Monitor Control Core Library
//!
//! This library provides high-level control for MSI monitors via USB HID.
//!
//! # Example
//!
//! ```no_run
//! use msi_core::monitor::MonitorSession;
//! use msi_core::device::DeviceIndex;
//! use msi_core::catalog::Catalog;
//!
//! // Initialize logging (optional - call once at startup)
//! msi_core::init_logging();
//!
//! // Create catalog (once, then reuse)
//! let catalog = Catalog::new();
//!
//! // Open a session with the first monitor
//! let session = MonitorSession::open(&catalog, DeviceIndex::new(0)).unwrap();
//! println!("Monitor: {}", session.info());
//!
//! // Get brightness
//! let brightness = session.get_feature_by_name("brightness").unwrap();
//! println!("Brightness: {}", brightness);
//!
//! // Set brightness (validated automatically)
//! session.set_feature_by_name("brightness", 75).unwrap();
//!
//! // Smart string parsing
//! session.set_from_string("brightness", "80%").unwrap();
//! session.set_from_string("fps_counter", "on").unwrap();
//! ```

pub mod catalog;
pub mod device;
pub mod error;
pub mod features;
pub mod logging;
pub mod monitor;
pub mod protocol;

// Backward-compatible re-export of encoding module (now lives in protocol/)
pub mod encoding {
    //! Re-export of protocol encoding utilities for backward compatibility.
    //!
    //! The encoding module has moved to `protocol::encoding`. This facade
    //! maintains backward compatibility with existing code that imports from
    //! `msi_core::encoding`.
    pub use crate::protocol::encoding::*;
}

// Re-export commonly used types
pub use catalog::DeviceDefinition;
pub use device::{DeviceError, DeviceIndex, HidDevice};
pub use error::{Error, Result};
pub use features::{FeatureCode, FeatureError, InputError};
pub use logging::init_logging;
pub use monitor::{FirmwareVersion, MonitorSession, PowerStatus};
pub use protocol::{EncodingError, ProtocolError, Response, build_get_command, build_set_command};
