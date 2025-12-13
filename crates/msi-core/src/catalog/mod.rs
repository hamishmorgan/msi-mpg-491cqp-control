//! Monitor catalog - definitions of supported monitor models
//!
//! Each supported monitor model has a `Definition` containing:
//! - USB identification (VID/PID)
//! - Display name
//! - Feature list and groups (lazily cached)
//!
//! Use `lookup()` to find a definition by product ID.
//! Use `enumerate_monitors()` to find connected supported monitors.

pub mod mpg_491cqp;

use crate::device::{HidDevice, ProductId, VendorId};
use crate::error::{Error, Result};
use crate::features::{Category, Feature, FeatureCode, FeatureGroup, FeatureGroupId};
use std::collections::HashMap;
use std::sync::LazyLock;

/// Definition of a supported monitor model
///
/// Contains all configuration for a specific monitor: USB IDs, name,
/// and the complete list of features and groups it supports.
///
/// Feature and group data is lazily cached on first access.
pub struct Definition {
    /// USB Vendor ID
    pub vid: VendorId,
    /// USB Product ID
    pub pid: ProductId,
    /// Human-readable monitor name
    pub name: &'static str,
    /// Reference to lazily-initialized feature registry
    registry: &'static LazyLock<FeatureRegistry>,
    /// Reference to lazily-initialized feature groups
    groups: &'static LazyLock<HashMap<FeatureGroupId, FeatureGroup>>,
}

impl Definition {
    /// Create a new monitor definition
    pub const fn new(
        vid: VendorId,
        pid: ProductId,
        name: &'static str,
        registry: &'static LazyLock<FeatureRegistry>,
        groups: &'static LazyLock<HashMap<FeatureGroupId, FeatureGroup>>,
    ) -> Self {
        Self {
            vid,
            pid,
            name,
            registry,
            groups,
        }
    }

    /// Get feature by code
    pub fn get_feature(&self, code: &FeatureCode) -> Option<&Feature> {
        self.registry.get(code)
    }

    /// Get feature by name
    pub fn get_feature_by_name(&self, name: &str) -> Option<&Feature> {
        self.registry.get_by_name(name)
    }

    /// Get all features
    pub fn features(&self) -> &[Feature] {
        self.registry.all()
    }

    /// Get features by category
    pub fn features_by_category(&self, category: Category) -> Vec<&Feature> {
        self.registry.by_category(category)
    }

    /// Get all writable features
    pub fn writable_features(&self) -> Vec<&Feature> {
        self.registry.writable()
    }

    /// Get all read-only features
    pub fn read_only_features(&self) -> Vec<&Feature> {
        self.registry.read_only()
    }

    /// Filter features by category and/or search query
    pub fn filter_features(&self, category: Option<Category>, search: &str) -> Vec<&Feature> {
        self.registry.filter(category, search)
    }

    /// Get all feature groups
    pub fn groups(&self) -> &HashMap<FeatureGroupId, FeatureGroup> {
        self.groups
    }

    /// Get a specific feature group by ID
    pub fn get_group(&self, id: FeatureGroupId) -> Option<&FeatureGroup> {
        self.groups.get(&id)
    }
}

impl std::fmt::Debug for Definition {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("Definition")
            .field("vid", &self.vid)
            .field("pid", &self.pid)
            .field("name", &self.name)
            .finish()
    }
}

/// Internal feature registry for a definition
pub struct FeatureRegistry {
    features: Vec<Feature>,
    by_code: HashMap<FeatureCode, usize>,
    by_name: HashMap<&'static str, usize>,
}

impl FeatureRegistry {
    /// Create a new registry from a feature list
    pub fn new(features: Vec<Feature>) -> Self {
        let by_code: HashMap<_, _> = features
            .iter()
            .enumerate()
            .map(|(idx, f)| (f.code, idx))
            .collect();

        let by_name: HashMap<_, _> = features
            .iter()
            .enumerate()
            .map(|(idx, f)| (f.name, idx))
            .collect();

        Self {
            features,
            by_code,
            by_name,
        }
    }

    /// Get feature by code
    pub fn get(&self, code: &FeatureCode) -> Option<&Feature> {
        self.by_code.get(code).map(|&idx| &self.features[idx])
    }

    /// Get feature by name
    pub fn get_by_name(&self, name: &str) -> Option<&Feature> {
        self.by_name.get(name).map(|&idx| &self.features[idx])
    }

    /// Get all features
    pub fn all(&self) -> &[Feature] {
        &self.features
    }

    /// Get features by category
    pub fn by_category(&self, category: Category) -> Vec<&Feature> {
        self.features
            .iter()
            .filter(|f| f.category == category)
            .collect()
    }

    /// Get all writable features
    pub fn writable(&self) -> Vec<&Feature> {
        self.features.iter().filter(|f| !f.read_only).collect()
    }

    /// Get all read-only features
    pub fn read_only(&self) -> Vec<&Feature> {
        self.features.iter().filter(|f| f.read_only).collect()
    }

    /// Filter features by category and/or search query
    pub fn filter(&self, category: Option<Category>, search: &str) -> Vec<&Feature> {
        let mut features: Vec<&Feature> = if let Some(cat) = category {
            self.by_category(cat)
        } else {
            self.features.iter().collect()
        };

        if !search.is_empty() {
            let query = search.to_lowercase();
            features.retain(|f| {
                f.name.to_lowercase().contains(&query)
                    || f.description.to_lowercase().contains(&query)
            });
        }

        features
    }
}

/// Look up a monitor definition by USB Product ID
///
/// Returns `None` if the product ID is not recognized.
pub fn lookup(pid: ProductId) -> Option<&'static Definition> {
    match *pid {
        0x3FA4 => Some(&mpg_491cqp::DEFINITION),
        _ => None,
    }
}

/// All supported monitor definitions
static ALL_DEFINITIONS: &[&Definition] = &[&mpg_491cqp::DEFINITION];

/// Get all supported monitor definitions
pub fn all_definitions() -> &'static [&'static Definition] {
    ALL_DEFINITIONS
}

/// Enumerate all connected monitors that have a known definition
///
/// Returns the raw HID device info for each supported monitor found.
/// Use this to discover available monitors before opening them.
///
/// # Example
/// ```no_run
/// # use msi_core::catalog;
/// let monitors = catalog::enumerate_monitors().unwrap();
/// for (idx, device) in monitors.iter().enumerate() {
///     println!("Monitor {}: VID={:04x} PID={:04x}",
///         idx, device.vendor_id(), device.product_id());
/// }
/// ```
pub fn enumerate_monitors() -> Result<Vec<hidapi::DeviceInfo>> {
    let all_devices = HidDevice::enumerate_all()?;
    let definitions = all_definitions();

    let monitors: Vec<_> = all_devices
        .into_iter()
        .filter(|d| {
            definitions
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

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_lookup_known_pid() {
        let def = lookup(ProductId::new(0x3FA4));
        assert!(def.is_some());
        let def = def.unwrap();
        assert_eq!(def.name, "MSI MPG 491CQP");
        assert_eq!(*def.vid, 0x1462);
        assert_eq!(*def.pid, 0x3FA4);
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
    fn test_definition_features() {
        let def = lookup(ProductId::new(0x3FA4)).unwrap();
        let features = def.features();
        assert!(!features.is_empty());

        // Check we can look up by name
        let brightness = def.get_feature_by_name("brightness");
        assert!(brightness.is_some());

        // Check we can look up by code
        let brightness_code = brightness.unwrap().code;
        let brightness2 = def.get_feature(&brightness_code);
        assert!(brightness2.is_some());
        assert_eq!(brightness2.unwrap().name, "brightness");
    }

    #[test]
    fn test_definition_groups() {
        let def = lookup(ProductId::new(0x3FA4)).unwrap();
        let groups = def.groups();
        assert!(!groups.is_empty());
    }
}
