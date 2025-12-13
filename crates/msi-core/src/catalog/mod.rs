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
//! # Backward Compatibility
//!
//! The free functions `lookup()`, `all_definitions()`, `enumerate_monitors()`
//! and statics `FEATURE_REGISTRY`, `FEATURE_GROUPS` are provided for backward
//! compatibility. Prefer using `Catalog` for new code.

mod definition;
pub mod mpg_491cqp;

use crate::device::{HidDevice, ProductId};
use crate::error::{Error, Result};
use crate::features::{FeatureGroup, FeatureGroupId, FeatureRegistry};
use std::collections::HashMap;
use std::sync::LazyLock;

pub use definition::Definition;

// =============================================================================
// Global statics
// =============================================================================

/// All known monitor definitions (compile-time constant)
static ALL_DEFINITIONS: &[&Definition] = &[&mpg_491cqp::DEFINITION];

/// Global feature registry (uses MPG 491CQP, lazily initialized)
///
/// For new code, prefer `Catalog::new().default_feature_registry()`.
pub static FEATURE_REGISTRY: LazyLock<FeatureRegistry> =
    LazyLock::new(|| FeatureRegistry::new(mpg_491cqp::features::create_features()));

/// Global feature groups (uses MPG 491CQP, lazily initialized)
///
/// For new code, prefer `Catalog::new().default_feature_groups()`.
pub static FEATURE_GROUPS: LazyLock<HashMap<FeatureGroupId, FeatureGroup>> = LazyLock::new(|| {
    mpg_491cqp::groups::create_groups()
        .into_iter()
        .map(|g| (g.id, g))
        .collect()
});

// =============================================================================
// Free functions (backward compatibility)
// =============================================================================

/// Look up a monitor definition by USB Product ID
///
/// For new code, prefer `Catalog::new().lookup(pid)`.
pub fn lookup(pid: ProductId) -> Option<&'static Definition> {
    Catalog::new().lookup(pid)
}

/// Get all supported monitor definitions
///
/// For new code, prefer `Catalog::new().definitions()`.
pub fn all_definitions() -> &'static [&'static Definition] {
    ALL_DEFINITIONS
}

/// Enumerate all connected monitors that have a known definition
///
/// For new code, prefer `Catalog::new().enumerate_monitors()`.
pub fn enumerate_monitors() -> Result<Vec<hidapi::DeviceInfo>> {
    Catalog::new().enumerate_monitors()
}

// =============================================================================
// Catalog type
// =============================================================================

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
    definitions: &'static [&'static Definition],
}

impl Catalog {
    /// Create a new catalog with all known monitor definitions
    pub fn new() -> Self {
        Self {
            definitions: ALL_DEFINITIONS,
        }
    }

    /// Get all known monitor definitions
    pub fn definitions(&self) -> &'static [&'static Definition] {
        self.definitions
    }

    /// Look up a monitor definition by USB Product ID
    ///
    /// Returns `None` if the product ID is not recognized.
    pub fn lookup(&self, pid: ProductId) -> Option<&'static Definition> {
        self.definitions.iter().find(|d| d.pid == pid).copied()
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
            return Err(Error::NoMonitorsFound);
        }

        Ok(monitors)
    }

    /// Get the default feature registry (MPG 491CQP)
    ///
    /// For monitor-specific lookups, prefer using `catalog.lookup(pid)`
    /// to get the appropriate `Definition` and its feature methods.
    pub fn default_feature_registry(&self) -> &'static FeatureRegistry {
        &FEATURE_REGISTRY
    }

    /// Get the default feature groups (MPG 491CQP)
    ///
    /// For monitor-specific lookups, prefer using `catalog.lookup(pid)`
    /// to get the appropriate `Definition` and its group methods.
    pub fn default_feature_groups(&self) -> &'static HashMap<FeatureGroupId, FeatureGroup> {
        &FEATURE_GROUPS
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
    fn test_catalog_default_registry() {
        let catalog = Catalog::new();
        let registry = catalog.default_feature_registry();
        let brightness = registry.get_by_name("brightness");
        assert!(brightness.is_some());
    }

    #[test]
    fn test_catalog_default_groups() {
        let catalog = Catalog::new();
        let groups = catalog.default_feature_groups();
        assert!(!groups.is_empty());
    }

    #[test]
    fn test_catalog_is_copy() {
        let catalog = Catalog::new();
        let catalog2 = catalog; // Copy
        assert_eq!(catalog.definitions().len(), catalog2.definitions().len());
    }

    // Backward compatibility tests
    #[test]
    fn test_lookup_free_function() {
        let def = lookup(ProductId::new(0x3FA4));
        assert!(def.is_some());
        assert_eq!(def.unwrap().name, "MSI MPG 491CQP");
    }

    #[test]
    fn test_all_definitions_free_function() {
        let defs = all_definitions();
        assert_eq!(defs.len(), 1);
    }

    #[test]
    fn test_feature_registry_static() {
        let brightness = FEATURE_REGISTRY.get_by_name("brightness");
        assert!(brightness.is_some());
    }

    #[test]
    fn test_feature_groups_static() {
        assert!(!FEATURE_GROUPS.is_empty());
    }
}
