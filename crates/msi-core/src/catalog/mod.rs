//! Monitor catalog - definitions of supported monitor models
//!
//! The primary entry point is the [`Catalog`] type, which provides access to
//! all known monitor definitions and enumeration functions.
//!
//! # Example
//!
//! ```no_run
//! use msi_core::catalog::Catalog;
//! use msi_core::device::ProductId;
//!
//! let catalog = Catalog::new();
//!
//! // Look up by product ID
//! if let Some(def) = catalog.lookup(ProductId::new(0x3FA4)) {
//!     println!("Found: {}", def.name);
//!     for feature in def.features() {
//!         println!("  - {}", feature.name);
//!     }
//! }
//!
//! // Enumerate connected monitors
//! for device in catalog.enumerate_monitors().unwrap() {
//!     println!("Connected: {:04x}:{:04x}", device.vendor_id(), device.product_id());
//! }
//! ```
//!
//! All access to definitions, features, and groups goes through `Catalog`.

mod device_definition;
pub mod mpg_491cqp;

use crate::device::{HidDevice, ProductId};
use crate::error::Result;
use std::sync::LazyLock;

pub use device_definition::DeviceDefinition;

// =============================================================================
// Catalog type
// =============================================================================

/// All known monitor definitions (initialized once on first access)
static ALL_DEFINITIONS: LazyLock<Vec<DeviceDefinition>> =
    LazyLock::new(|| vec![mpg_491cqp::create_definition()]);

/// The monitor catalog - single point of access to all monitor definitions
///
/// Use this instead of global statics to access monitor definitions,
/// feature registries, and enumeration functions.
///
/// # Example
///
/// ```no_run
/// use msi_core::catalog::Catalog;
/// use msi_core::device::ProductId;
///
/// let catalog = Catalog::new();
///
/// // Look up a specific monitor
/// if let Some(def) = catalog.lookup(ProductId::new(0x3FA4)) {
///     println!("Found: {}", def.name);
/// }
///
/// // Enumerate connected monitors
/// for device in catalog.enumerate_monitors().unwrap() {
///     println!("Connected: {:04x}:{:04x}", device.vendor_id(), device.product_id());
/// }
/// ```
#[derive(Debug, Clone, Copy)]
pub struct Catalog {
    definitions: &'static LazyLock<Vec<DeviceDefinition>>,
}

impl Catalog {
    /// Create a new catalog with all known monitor definitions
    pub fn new() -> Self {
        Self {
            definitions: &ALL_DEFINITIONS,
        }
    }

    /// Get all known monitor definitions
    pub fn definitions(&self) -> &'static [DeviceDefinition] {
        // Safe: ALL_DEFINITIONS is a static LazyLock
        ALL_DEFINITIONS.as_slice()
    }

    /// Look up a monitor definition by USB Product ID
    ///
    /// Returns `None` if the product ID is not recognized.
    pub fn lookup(&self, pid: ProductId) -> Option<&'static DeviceDefinition> {
        // Safe: ALL_DEFINITIONS is a static LazyLock
        ALL_DEFINITIONS.iter().find(|d| d.pid == pid)
    }

    /// Enumerate all connected monitors that have a known definition
    ///
    /// Returns the raw HID device info for each supported monitor found.
    pub fn enumerate_monitors(&self) -> Result<Vec<hidapi::DeviceInfo>> {
        let all_devices = HidDevice::enumerate_all()?;

        let monitors: Vec<_> = all_devices
            .into_iter()
            .filter(|d| {
                self.definitions
                    .iter()
                    .any(|def| d.vendor_id() == *def.vid && d.product_id() == *def.pid)
            })
            .collect();

        tracing::debug!("Found {} supported monitor(s)", monitors.len());

        if monitors.is_empty() {
            return Err(crate::device::DeviceError::NoMonitorsFound.into());
        }

        Ok(monitors)
    }
}

impl Default for Catalog {
    fn default() -> Self {
        Self::new()
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::error::Error;

    #[test]
    fn test_catalog_new() {
        let catalog = Catalog::new();
        assert!(!catalog.definitions().is_empty());
    }

    #[test]
    fn test_catalog_lookup_known() {
        let catalog = Catalog::new();
        let def = catalog.lookup(ProductId::new(0x3FA4));
        assert!(def.is_some());
        let def = def.unwrap();
        assert_eq!(def.name, "MSI MPG 491CQP");
        assert_eq!(*def.vid, 0x1462);
        assert_eq!(*def.pid, 0x3FA4);
    }

    #[test]
    fn test_catalog_lookup_unknown() {
        let catalog = Catalog::new();
        let def = catalog.lookup(ProductId::new(0x0000));
        assert!(def.is_none());
    }

    #[test]
    fn test_catalog_definitions() {
        let catalog = Catalog::new();
        let defs = catalog.definitions();
        assert_eq!(defs.len(), 1);
        assert_eq!(defs[0].name, "MSI MPG 491CQP");
    }

    #[test]
    fn test_catalog_is_copy() {
        let catalog = Catalog::new();
        let catalog2 = catalog; // Copy - Catalog just holds a static reference
        assert_eq!(catalog.definitions().len(), catalog2.definitions().len());
    }

    #[test]
    fn test_catalog_default() {
        let catalog = Catalog::default();
        assert!(!catalog.definitions().is_empty());
        // Default should be same as new
        let catalog2 = Catalog::new();
        assert_eq!(catalog.definitions().len(), catalog2.definitions().len());
    }

    #[test]
    fn test_catalog_debug() {
        let catalog = Catalog::new();
        let debug_str = format!("{:?}", catalog);
        assert!(debug_str.contains("Catalog"));
    }

    #[test]
    fn test_enumerate_monitors_no_hardware() {
        // When no supported monitors are connected, should return NoMonitorsFound
        // This tests the error path which is the expected case in CI
        let catalog = Catalog::new();
        let result = catalog.enumerate_monitors();

        // In most test environments (CI, etc.) there's no monitor connected
        // so we expect NoMonitorsFound. If a monitor IS connected, Ok is fine too.
        match result {
            Ok(monitors) => {
                // Monitor is connected - verify it's a known definition
                assert!(!monitors.is_empty());
                for m in &monitors {
                    let known = catalog
                        .definitions()
                        .iter()
                        .any(|d| *d.vid == m.vendor_id() && *d.pid == m.product_id());
                    assert!(known, "Returned monitor should be in catalog");
                }
            }
            Err(e) => {
                // No monitors - this is the expected case in CI
                assert!(
                    matches!(
                        e,
                        Error::Device(
                            crate::device::DeviceError::NoMonitorsFound
                                | crate::device::DeviceError::Hid(_)
                        )
                    ),
                    "Expected NoMonitorsFound or HidError, got: {:?}",
                    e
                );
            }
        }
    }

    #[test]
    fn test_filter_supported_devices() {
        // Test the filtering logic used by enumerate_monitors
        // We can test this by checking that our definitions would match expected VID/PID
        let catalog = Catalog::new();

        let expected_vid = 0x1462u16; // MSI
        let expected_pid = 0x3FA4u16; // MPG 491CQP

        // Verify definitions contain expected VID/PID pairs
        let has_match = catalog
            .definitions()
            .iter()
            .any(|d| *d.vid == expected_vid && *d.pid == expected_pid);

        assert!(
            has_match,
            "Catalog should contain MSI MPG 491CQP definition"
        );
    }
}
