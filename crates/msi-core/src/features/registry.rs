//! Feature registry for lookup and query
//!
//! This module provides `FeatureRegistry` - the runtime lookup table for features.
//!
//! Note: For new code, prefer using `catalog::Definition` which provides
//! the same lookup functionality but tied to a specific monitor model.
//! Global statics (`FEATURE_REGISTRY`, `FEATURE_GROUPS`) are in `catalog`
//! and re-exported here for backward compatibility.

use super::{Category, Feature, FeatureCode};
use std::collections::HashMap;

/// Feature registry for looking up features by code or name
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
    ///
    /// - If `category` is `Some`, only features in that category are returned
    /// - If `search` is non-empty, features are filtered by name or description containing the query (case-insensitive)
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

#[cfg(test)]
mod tests {
    use super::*;
    use crate::catalog::Catalog;
    use crate::device::ProductId;
    use crate::features::{FeatureGroupId, value_spec::ValueSpec};

    /// Get the test definition (MPG 491CQP)
    fn definition() -> &'static crate::catalog::DeviceDefinition {
        Catalog::new()
            .lookup(ProductId::new(0x3FA4))
            .expect("MPG 491CQP definition should exist")
    }

    #[test]
    fn test_get_feature() {
        let feature = definition().get_feature(&FeatureCode::BRIGHTNESS);
        assert!(feature.is_some());
        assert_eq!(feature.unwrap().name, "brightness");
    }

    #[test]
    fn test_get_feature_by_name() {
        let feature = definition().get_feature_by_name("brightness");
        assert!(feature.is_some());
        assert_eq!(feature.unwrap().code, FeatureCode::BRIGHTNESS);
    }

    #[test]
    fn test_features_by_category() {
        let display_features = definition().features_by_category(Category::Display);
        assert!(!display_features.is_empty());
        assert!(
            display_features
                .iter()
                .all(|f| f.category == Category::Display)
        );
    }

    #[test]
    fn test_writable_features() {
        let writable = definition().writable_features();
        assert!(!writable.is_empty());
        assert!(writable.iter().all(|f| !f.read_only));
    }

    #[test]
    fn test_read_only_features() {
        let read_only = definition().read_only_features();
        assert!(!read_only.is_empty());
        assert!(read_only.iter().all(|f| f.read_only));
    }

    #[test]
    fn test_feature_validate() {
        let brightness = definition().get_feature_by_name("brightness").unwrap();

        assert!(brightness.validate(0).is_ok());
        assert!(brightness.validate(50).is_ok());
        assert!(brightness.validate(100).is_ok());
        assert!(brightness.validate(101).is_err());
    }

    #[test]
    fn test_feature_validate_read_only() {
        let serial = definition().get_feature_by_name("serial_number").unwrap();
        assert!(serial.validate(0).is_err());
    }

    #[test]
    fn test_features() {
        let all_features = definition().features();
        assert!(!all_features.is_empty());
        assert!(all_features.len() > 30);
    }

    #[test]
    fn test_get_feature_nonexistent() {
        let invalid_code = FeatureCode::new(0xFFFFF);
        assert!(definition().get_feature(&invalid_code).is_none());
        assert!(
            definition()
                .get_feature_by_name("nonexistent_feature")
                .is_none()
        );
    }

    #[test]
    fn test_filter_features_by_category() {
        let gaming = definition().filter_features(Some(Category::Gaming), "");
        assert!(!gaming.is_empty());
        assert!(gaming.iter().all(|f| f.category == Category::Gaming));
    }

    #[test]
    fn test_filter_features_by_search() {
        let brightness_results = definition().filter_features(None, "brightness");
        assert!(!brightness_results.is_empty());
        assert!(brightness_results.iter().any(|f| f.name == "brightness"));

        let rgb_results = definition().filter_features(None, "RGB");
        assert!(!rgb_results.is_empty());
    }

    #[test]
    fn test_filter_features_by_both() {
        let gaming_timer = definition().filter_features(Some(Category::Gaming), "timer");
        assert!(!gaming_timer.is_empty());
        assert!(gaming_timer.iter().all(|f| f.category == Category::Gaming));
        assert!(gaming_timer
            .iter()
            .any(|f| f.name.contains("timer") || f.description.to_lowercase().contains("timer")));
    }

    #[test]
    fn test_filter_features_no_results() {
        let no_results = definition().filter_features(None, "xyznonexistent");
        assert!(no_results.is_empty());
    }

    #[test]
    fn test_groups_exist() {
        let groups = definition().groups();
        assert!(!groups.is_empty());
        assert!(groups.contains_key(&FeatureGroupId::ColorCalibration));
        assert!(groups.contains_key(&FeatureGroupId::FpsCounter));
        assert!(groups.contains_key(&FeatureGroupId::Crosshair));
        assert!(groups.contains_key(&FeatureGroupId::KvmRouting));
    }

    #[test]
    fn test_group_sub_features() {
        let color_group = definition()
            .get_group(FeatureGroupId::ColorCalibration)
            .unwrap();
        assert!(!color_group.sub_features.is_empty());

        let preset = color_group.sub_features.iter().find(|s| s.name == "preset");
        assert!(preset.is_some());
    }

    #[test]
    fn test_fps_counter_group() {
        let fps_group = definition().get_group(FeatureGroupId::FpsCounter).unwrap();
        assert_eq!(fps_group.name, "fps_counter_group");
        assert_eq!(fps_group.category, Category::Gaming);

        let enabled = fps_group.sub_features.iter().find(|s| s.name == "enabled");
        assert!(enabled.is_some());

        let position = fps_group.sub_features.iter().find(|s| s.name == "position");
        assert!(position.is_some());
    }

    #[test]
    fn test_multi_input_group() {
        let multi_input = definition().get_group(FeatureGroupId::MultiInput).unwrap();
        assert_eq!(multi_input.category, Category::Input);
        assert!(multi_input.sub_features.len() >= 3);
    }

    #[test]
    fn test_contrast_locked_by_professional_mode() {
        let contrast = definition().get_feature_by_name("contrast").unwrap();

        let lock_reason = contrast.check_locked(|name| {
            if name == "professional_mode" {
                Some(4) // sRGB
            } else {
                None
            }
        });
        assert!(lock_reason.is_some());

        let lock_reason = contrast.check_locked(|name| {
            if name == "professional_mode" {
                Some(0) // User
            } else {
                None
            }
        });
        assert!(lock_reason.is_none());
    }

    #[test]
    fn test_brightness_not_locked() {
        let brightness = definition().get_feature_by_name("brightness").unwrap();

        let lock_reason = brightness.check_locked(|name| {
            if name == "professional_mode" {
                Some(4) // sRGB
            } else {
                None
            }
        });
        assert!(lock_reason.is_none());
    }

    #[test]
    fn test_feature_spec_derivation() {
        let brightness = definition().get_feature_by_name("brightness").unwrap();
        let spec = brightness.spec();
        assert!(matches!(spec, ValueSpec::Percentage));
        assert_eq!(spec.min(), Some(0));
        assert_eq!(spec.max(), Some(100));

        let serial = definition().get_feature_by_name("serial_number").unwrap();
        assert!(matches!(serial.spec(), ValueSpec::String));

        let serial_chk = definition()
            .get_feature_by_name("serial_number_chk")
            .unwrap();
        assert!(matches!(serial_chk.spec(), ValueSpec::ChecksummedString));

        let fps = definition().get_feature_by_name("fps_counter").unwrap();
        assert!(matches!(fps.spec(), ValueSpec::Boolean));

        let kvm = definition().get_feature_by_name("kvm_mode").unwrap();
        assert!(matches!(kvm.spec(), ValueSpec::Enum { .. }));
    }
}
