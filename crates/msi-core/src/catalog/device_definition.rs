//! Monitor definition type

use crate::device::{ProductId, VendorId};
use crate::features::{Category, Feature, FeatureCode, FeatureGroup, FeatureGroupId, SubFeature};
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
    /// All features for this monitor
    features: Vec<Feature>,
    /// Index: feature code -> position in features vec
    by_code: HashMap<FeatureCode, usize>,
    /// Index: feature name -> position in features vec
    by_name: HashMap<&'static str, usize>,
    /// Feature groups
    groups: HashMap<FeatureGroupId, FeatureGroup>,
}

impl DeviceDefinition {
    /// Create a new monitor definition
    pub fn new(
        vid: VendorId,
        pid: ProductId,
        name: &'static str,
        features: Vec<Feature>,
        groups: HashMap<FeatureGroupId, FeatureGroup>,
    ) -> Self {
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
            vid,
            pid,
            name,
            features,
            by_code,
            by_name,
            groups,
        }
    }

    /// Get feature by code
    pub fn get_feature(&self, code: &FeatureCode) -> Option<&Feature> {
        self.by_code.get(code).map(|&idx| &self.features[idx])
    }

    /// Get feature by name
    pub fn get_feature_by_name(&self, name: &str) -> Option<&Feature> {
        self.by_name.get(name).map(|&idx| &self.features[idx])
    }

    /// Get all features
    pub fn features(&self) -> &[Feature] {
        &self.features
    }

    /// Get features by category
    pub fn features_by_category(&self, category: Category) -> Vec<&Feature> {
        self.features
            .iter()
            .filter(|f| f.category == category)
            .collect()
    }

    /// Get all writable features
    pub fn writable_features(&self) -> Vec<&Feature> {
        self.features.iter().filter(|f| !f.read_only).collect()
    }

    /// Get all read-only features
    pub fn read_only_features(&self) -> Vec<&Feature> {
        self.features.iter().filter(|f| f.read_only).collect()
    }

    /// Filter features by category and/or search query
    ///
    /// - If `category` is `Some`, only features in that category are returned
    /// - If `search` is non-empty, features are filtered by name or description containing the query (case-insensitive)
    pub fn filter_features(&self, category: Option<Category>, search: &str) -> Vec<&Feature> {
        let mut features: Vec<&Feature> = if let Some(cat) = category {
            self.features_by_category(cat)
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

#[cfg(test)]
mod tests {
    use super::*;
    use crate::catalog::Catalog;

    fn test_definition() -> &'static DeviceDefinition {
        Catalog::new()
            .lookup(ProductId::new(0x3FA4))
            .expect("MPG 491CQP definition should exist")
    }

    mod basic_accessors {
        use super::*;

        #[test]
        fn get_feature_by_code() {
            let def = test_definition();
            let feature = def.get_feature(&FeatureCode::BRIGHTNESS);
            assert!(feature.is_some());
            assert_eq!(feature.unwrap().name, "brightness");
        }

        #[test]
        fn get_feature_by_code_unknown() {
            let def = test_definition();
            let feature = def.get_feature(&FeatureCode::new(0xFFFF));
            assert!(feature.is_none());
        }

        #[test]
        fn get_feature_by_name() {
            let def = test_definition();
            let feature = def.get_feature_by_name("brightness");
            assert!(feature.is_some());
            assert_eq!(feature.unwrap().code, FeatureCode::BRIGHTNESS);
        }

        #[test]
        fn get_feature_by_name_unknown() {
            let def = test_definition();
            let feature = def.get_feature_by_name("nonexistent_feature");
            assert!(feature.is_none());
        }

        #[test]
        fn features_returns_all() {
            let def = test_definition();
            let features = def.features();
            assert!(!features.is_empty());
            assert!(features.len() >= 60);
        }

        #[test]
        fn features_by_category() {
            let def = test_definition();
            let gaming = def.features_by_category(Category::Gaming);
            assert!(!gaming.is_empty());
            for f in &gaming {
                assert_eq!(f.category, Category::Gaming);
            }
        }

        #[test]
        fn writable_features() {
            let def = test_definition();
            let writable = def.writable_features();
            assert!(!writable.is_empty());
            for f in &writable {
                assert!(!f.read_only);
            }
        }

        #[test]
        fn read_only_features() {
            let def = test_definition();
            let readonly = def.read_only_features();
            assert!(!readonly.is_empty());
            for f in &readonly {
                assert!(f.read_only);
            }
        }

        #[test]
        fn filter_features_by_category() {
            let def = test_definition();
            let filtered = def.filter_features(Some(Category::Display), "");
            assert!(!filtered.is_empty());
            for f in &filtered {
                assert_eq!(f.category, Category::Display);
            }
        }

        #[test]
        fn filter_features_by_search() {
            let def = test_definition();
            let filtered = def.filter_features(None, "brightness");
            assert!(!filtered.is_empty());
            assert!(filtered.iter().any(|f| f.name == "brightness"));
        }

        #[test]
        fn groups_returns_all() {
            let def = test_definition();
            let groups = def.groups();
            assert!(!groups.is_empty());
        }

        #[test]
        fn get_group_known() {
            let def = test_definition();
            let group = def.get_group(FeatureGroupId::ColorCalibration);
            assert!(group.is_some());
            assert_eq!(group.unwrap().display_name, "Color Calibration");
        }

        #[test]
        fn get_group_all_known_ids() {
            let def = test_definition();
            // All FeatureGroupId variants should have corresponding groups
            let _ = def.get_group(FeatureGroupId::ColorCalibration);
            let _ = def.get_group(FeatureGroupId::InputSource);
            let _ = def.get_group(FeatureGroupId::Crosshair);
            // Just verify these don't panic
        }
    }

    mod composite_group_utilities {
        use super::*;

        #[test]
        fn is_composite_group_true() {
            let def = test_definition();
            // ColorCalibration has sub-features
            assert!(def.is_composite_group(FeatureGroupId::ColorCalibration));
        }

        #[test]
        fn is_composite_group_false_for_simple_group() {
            let def = test_definition();
            // Find groups without sub-features
            let simple_groups: Vec<_> = def
                .groups()
                .iter()
                .filter(|(_, g)| g.sub_features.is_empty())
                .collect();

            // Verify each simple group returns false
            for (id, _) in &simple_groups {
                assert!(!def.is_composite_group(**id));
            }
            // Note: if all groups have sub-features, this test passes vacuously
        }

        #[test]
        fn is_composite_group_for_known_groups() {
            let def = test_definition();
            // These groups should exist and some may be composite
            let _ = def.is_composite_group(FeatureGroupId::ColorCalibration);
            let _ = def.is_composite_group(FeatureGroupId::Crosshair);
            // Just verify it doesn't panic for valid IDs
        }

        #[test]
        fn get_composite_group_returns_group() {
            let def = test_definition();
            let group = def.get_composite_group(FeatureGroupId::ColorCalibration);
            assert!(group.is_some());
            assert!(!group.unwrap().sub_features.is_empty());
        }

        #[test]
        fn get_composite_group_none_for_simple() {
            let def = test_definition();
            // Find simple groups (no sub-features) and verify get_composite_group returns None
            let simple_groups: Vec<_> = def
                .groups()
                .iter()
                .filter(|(_, g)| g.sub_features.is_empty())
                .collect();

            for (id, _) in &simple_groups {
                assert!(
                    def.get_composite_group(**id).is_none(),
                    "Simple group should return None"
                );
            }
        }

        #[test]
        fn is_composite_parent_true() {
            let def = test_definition();
            // Find composite parent features
            let parent_features: Vec<_> = def
                .features()
                .iter()
                .filter(|f| def.is_composite_parent(f))
                .collect();

            assert!(
                !parent_features.is_empty(),
                "Expected at least one composite parent feature"
            );

            // Verify the first one has a group with sub-features referencing its code
            let feature = parent_features[0];
            let group = def.get_feature_group(feature).unwrap();
            assert!(
                group
                    .sub_features
                    .iter()
                    .any(|sf| sf.parent_code == feature.code)
            );
        }

        #[test]
        fn is_composite_parent_false_for_regular() {
            let def = test_definition();
            // brightness is not a composite parent
            let brightness = def.get_feature_by_name("brightness").unwrap();
            assert!(!def.is_composite_parent(brightness));
        }

        #[test]
        fn get_feature_group_returns_group() {
            let def = test_definition();
            // Find a feature with a group
            let grouped: Vec<_> = def
                .features()
                .iter()
                .filter(|f| f.group.is_some())
                .collect();
            assert!(!grouped.is_empty(), "Expected at least one grouped feature");

            let group = def.get_feature_group(grouped[0]);
            assert!(group.is_some());
        }

        #[test]
        fn get_feature_group_none_for_ungrouped() {
            let def = test_definition();
            // Find a feature without a group
            let ungrouped: Vec<_> = def
                .features()
                .iter()
                .filter(|f| f.group.is_none())
                .collect();
            assert!(
                !ungrouped.is_empty(),
                "Expected at least one ungrouped feature"
            );

            assert!(def.get_feature_group(ungrouped[0]).is_none());
        }

        #[test]
        fn get_sub_feature_by_name_found() {
            let def = test_definition();
            // Find a composite group (one with sub-features)
            let composite_groups: Vec<_> = def
                .groups()
                .values()
                .filter(|g| !g.sub_features.is_empty())
                .collect();
            assert!(
                !composite_groups.is_empty(),
                "Expected at least one composite group"
            );

            let group = composite_groups[0];
            let sf = &group.sub_features[0];
            let full_name = format!("{}_{}", group.name, sf.name);
            let result = def.get_sub_feature_by_name(&full_name);
            assert!(result.is_some());
            let (found_group, found_sf) = result.unwrap();
            assert_eq!(found_group.name, group.name);
            assert_eq!(found_sf.name, sf.name);
        }

        #[test]
        fn get_sub_feature_by_name_not_found() {
            let def = test_definition();
            let result = def.get_sub_feature_by_name("nonexistent_subfeature");
            assert!(result.is_none());
        }
    }

    mod debug_impl {
        use super::*;

        #[test]
        fn debug_format() {
            let def = test_definition();
            let debug_str = format!("{:?}", def);
            assert!(debug_str.contains("Definition"));
            assert!(debug_str.contains("vid"));
            assert!(debug_str.contains("pid"));
            assert!(debug_str.contains("name"));
        }
    }
}
