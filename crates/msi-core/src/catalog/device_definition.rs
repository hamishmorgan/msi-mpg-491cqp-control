//! Monitor definition type

use crate::device::{ProductId, VendorId};
use crate::features::{
    Category, Feature, FeatureCode, FeatureGroup, FeatureGroupId, FeatureRegistry, SubFeature,
};
use std::collections::HashMap;

/// Definition of a supported monitor model
///
/// Contains all configuration for a specific monitor: USB IDs, name,
/// and the complete list of features and groups it supports.
pub struct DeviceDefinition {
    /// USB Vendor ID
    pub vid: VendorId,
    /// USB Product ID
    pub pid: ProductId,
    /// Human-readable monitor name
    pub name: &'static str,
    /// Feature registry (lookup by code or name)
    registry: FeatureRegistry,
    /// Feature groups
    groups: HashMap<FeatureGroupId, FeatureGroup>,
}

impl DeviceDefinition {
    /// Create a new monitor definition
    pub fn new(
        vid: VendorId,
        pid: ProductId,
        name: &'static str,
        registry: FeatureRegistry,
        groups: HashMap<FeatureGroupId, FeatureGroup>,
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
        &self.groups
    }

    /// Get a specific feature group by ID
    pub fn get_group(&self, id: FeatureGroupId) -> Option<&FeatureGroup> {
        self.groups.get(&id)
    }

    // =========================================================================
    // Composite group utilities
    // =========================================================================

    /// Check if a group is a composite group (has sub-features)
    ///
    /// Composite groups encode multiple sub-values in a single feature value.
    pub fn is_composite_group(&self, id: FeatureGroupId) -> bool {
        self.groups
            .get(&id)
            .is_some_and(|g| !g.sub_features.is_empty())
    }

    /// Get a group only if it's composite (has sub-features)
    ///
    /// Returns `None` if the group doesn't exist or has no sub-features.
    pub fn get_composite_group(&self, id: FeatureGroupId) -> Option<&FeatureGroup> {
        self.groups.get(&id).filter(|g| !g.sub_features.is_empty())
    }

    /// Check if a feature is the parent of a composite group
    ///
    /// A feature is a composite parent if:
    /// 1. It belongs to a group with sub-features
    /// 2. Those sub-features reference this feature's code as their parent
    pub fn is_composite_parent(&self, feature: &Feature) -> bool {
        feature.group.is_some_and(|group_id| {
            self.groups.get(&group_id).is_some_and(|g| {
                !g.sub_features.is_empty()
                    && g.sub_features
                        .iter()
                        .any(|sf| sf.parent_code == feature.code)
            })
        })
    }

    /// Get the group that a feature belongs to
    ///
    /// Convenience method that resolves feature.group to the actual FeatureGroup.
    pub fn get_feature_group(&self, feature: &Feature) -> Option<&FeatureGroup> {
        feature.group.and_then(|id| self.groups.get(&id))
    }

    /// Find a sub-feature by its full name (e.g., "crosshair_size")
    ///
    /// Sub-feature names are formatted as "{group_name}_{sub_feature_name}".
    /// Returns the containing group and the sub-feature if found.
    pub fn get_sub_feature_by_name(&self, name: &str) -> Option<(&FeatureGroup, &SubFeature)> {
        for group in self.groups.values() {
            if group.sub_features.is_empty() {
                continue;
            }
            for sub_feature in &group.sub_features {
                let full_name = format!("{}_{}", group.name, sub_feature.name);
                if full_name == name {
                    return Some((group, sub_feature));
                }
            }
        }
        None
    }
}

impl std::fmt::Debug for DeviceDefinition {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("Definition")
            .field("vid", &self.vid)
            .field("pid", &self.pid)
            .field("name", &self.name)
            .finish()
    }
}
