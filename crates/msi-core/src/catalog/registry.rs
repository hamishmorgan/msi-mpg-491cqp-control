//! Backward compatibility - global statics and free functions
//!
//! These are provided for backward compatibility. Prefer using [`Catalog`](super::Catalog)
//! for new code.

use super::{Catalog, Definition, mpg_491cqp};
use crate::device::ProductId;
use crate::error::Result;
use crate::features::{FeatureGroup, FeatureGroupId, FeatureRegistry};
use std::collections::HashMap;
use std::sync::LazyLock;

// =============================================================================
// Global statics for backward compatibility
// =============================================================================

/// Global feature registry instance (uses MPG 491CQP definition)
///
/// **Prefer using `Catalog::new().default_feature_registry()` for new code.**
pub static FEATURE_REGISTRY: LazyLock<FeatureRegistry> =
    LazyLock::new(|| FeatureRegistry::new(mpg_491cqp::features::create_features()));

/// Global feature groups registry (uses MPG 491CQP definition)
///
/// **Prefer using `Catalog::new().default_feature_groups()` for new code.**
pub static FEATURE_GROUPS: LazyLock<HashMap<FeatureGroupId, FeatureGroup>> = LazyLock::new(|| {
    mpg_491cqp::groups::create_groups()
        .into_iter()
        .map(|g| (g.id, g))
        .collect()
});

// =============================================================================
// Free functions for backward compatibility
// =============================================================================

/// Look up a monitor definition by USB Product ID
///
/// **Prefer using `Catalog::new().lookup(pid)` for new code.**
pub fn lookup(pid: ProductId) -> Option<&'static Definition> {
    Catalog::new().lookup(pid)
}

/// Get all supported monitor definitions
///
/// **Prefer using `Catalog::new().definitions()` for new code.**
pub fn all_definitions() -> &'static [&'static Definition] {
    Catalog::new().definitions()
}

/// Enumerate all connected monitors that have a known definition
///
/// **Prefer using `Catalog::new().enumerate_monitors()` for new code.**
pub fn enumerate_monitors() -> Result<Vec<hidapi::DeviceInfo>> {
    Catalog::new().enumerate_monitors()
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_lookup_known_pid() {
        let def = lookup(ProductId::new(0x3FA4));
        assert!(def.is_some());
        let def = def.unwrap();
        assert_eq!(def.name, "MSI MPG 491CQP");
    }

    #[test]
    fn test_lookup_unknown_pid() {
        let def = lookup(ProductId::new(0x0000));
        assert!(def.is_none());
    }

    #[test]
    fn test_all_definitions() {
        let defs = all_definitions();
        assert_eq!(defs.len(), 1);
        assert_eq!(defs[0].name, "MSI MPG 491CQP");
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
