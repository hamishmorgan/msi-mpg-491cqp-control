//! Monitor definition type

use crate::device::{ProductId, VendorId};
use crate::features::{
    Category, Feature, FeatureCode, FeatureGroup, FeatureGroupId, FeatureRegistry,
};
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
