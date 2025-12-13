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
    use crate::features::{FeatureGroupId, value_spec::ValueSpec};

    fn registry() -> &'static FeatureRegistry {
        Catalog::new().default_feature_registry()
    }

    fn groups() -> &'static std::collections::HashMap<FeatureGroupId, crate::features::FeatureGroup>
    {
        Catalog::new().default_feature_groups()
    }

    #[test]
    fn test_registry_get_by_code() {
        let feature = registry().get(&FeatureCode::BRIGHTNESS);
        assert!(feature.is_some());
        assert_eq!(feature.unwrap().name, "brightness");
    }

    #[test]
    fn test_registry_get_by_name() {
        let feature = registry().get_by_name("brightness");
        assert!(feature.is_some());
        assert_eq!(feature.unwrap().code, FeatureCode::BRIGHTNESS);
    }

    #[test]
    fn test_registry_by_category() {
        let display_features = registry().by_category(Category::Display);
        assert!(!display_features.is_empty());
        assert!(
            display_features
                .iter()
                .all(|f| f.category == Category::Display)
        );
    }

    #[test]
    fn test_registry_writable() {
        let writable = registry().writable();
        assert!(!writable.is_empty());
        assert!(writable.iter().all(|f| !f.read_only));
    }

    #[test]
    fn test_registry_read_only() {
        let read_only = registry().read_only();
        assert!(!read_only.is_empty());
        assert!(read_only.iter().all(|f| f.read_only));
    }

    #[test]
    fn test_feature_validate() {
        let brightness = registry().get_by_name("brightness").unwrap();

        assert!(brightness.validate(0).is_ok());
        assert!(brightness.validate(50).is_ok());
        assert!(brightness.validate(100).is_ok());
        assert!(brightness.validate(101).is_err());
    }

    #[test]
    fn test_feature_validate_read_only() {
        let serial = registry().get_by_name("serial_number").unwrap();
        assert!(serial.validate(0).is_err());
    }

    #[test]
    fn test_registry_all() {
        let all_features = registry().all();
        assert!(!all_features.is_empty());
        assert!(all_features.len() > 30);
    }

    #[test]
    fn test_registry_get_nonexistent() {
        let invalid_code = FeatureCode::new(0xFFFFF);
        assert!(registry().get(&invalid_code).is_none());
        assert!(registry().get_by_name("nonexistent_feature").is_none());
    }

    #[test]
    fn test_registry_filter_by_category() {
        let gaming = registry().filter(Some(Category::Gaming), "");
        assert!(!gaming.is_empty());
        assert!(gaming.iter().all(|f| f.category == Category::Gaming));
    }

    #[test]
    fn test_registry_filter_by_search() {
        let brightness_results = registry().filter(None, "brightness");
        assert!(!brightness_results.is_empty());
        assert!(brightness_results.iter().any(|f| f.name == "brightness"));

        let rgb_results = registry().filter(None, "RGB");
        assert!(!rgb_results.is_empty());
    }

    #[test]
    fn test_registry_filter_by_both() {
        let gaming_timer = registry().filter(Some(Category::Gaming), "timer");
        assert!(!gaming_timer.is_empty());
        assert!(gaming_timer.iter().all(|f| f.category == Category::Gaming));
        assert!(gaming_timer
            .iter()
            .any(|f| f.name.contains("timer") || f.description.to_lowercase().contains("timer")));
    }

    #[test]
    fn test_registry_filter_no_results() {
        let no_results = registry().filter(None, "xyznonexistent");
        assert!(no_results.is_empty());
    }

    #[test]
    fn test_feature_groups_exist() {
        assert!(!groups().is_empty());
        assert!(groups().contains_key(&FeatureGroupId::ColorCalibration));
        assert!(groups().contains_key(&FeatureGroupId::FpsCounter));
        assert!(groups().contains_key(&FeatureGroupId::Crosshair));
        assert!(groups().contains_key(&FeatureGroupId::KvmRouting));
    }

    #[test]
    fn test_feature_group_sub_features() {
        let color_group = groups().get(&FeatureGroupId::ColorCalibration).unwrap();
        assert!(!color_group.sub_features.is_empty());

        let preset = color_group.sub_features.iter().find(|s| s.name == "preset");
        assert!(preset.is_some());
    }

    #[test]
    fn test_fps_counter_group() {
        let fps_group = groups().get(&FeatureGroupId::FpsCounter).unwrap();
        assert_eq!(fps_group.name, "fps_counter_group");
        assert_eq!(fps_group.category, Category::Gaming);

        let enabled = fps_group.sub_features.iter().find(|s| s.name == "enabled");
        assert!(enabled.is_some());

        let position = fps_group.sub_features.iter().find(|s| s.name == "position");
        assert!(position.is_some());
    }

    #[test]
    fn test_multi_input_group() {
        let multi_input = groups().get(&FeatureGroupId::MultiInput).unwrap();
        assert_eq!(multi_input.category, Category::Input);
        assert!(multi_input.sub_features.len() >= 3);
    }

    #[test]
    fn test_contrast_locked_by_professional_mode() {
        let contrast = registry().get_by_name("contrast").unwrap();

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
        let brightness = registry().get_by_name("brightness").unwrap();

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
        let brightness = registry().get_by_name("brightness").unwrap();
        let spec = brightness.spec();
        assert!(matches!(spec, ValueSpec::Percentage));
        assert_eq!(spec.min(), Some(0));
        assert_eq!(spec.max(), Some(100));

        let serial = registry().get_by_name("serial_number").unwrap();
        assert!(matches!(serial.spec(), ValueSpec::String));

        let serial_chk = registry().get_by_name("serial_number_chk").unwrap();
        assert!(matches!(serial_chk.spec(), ValueSpec::ChecksummedString));

        let fps = registry().get_by_name("fps_counter").unwrap();
        assert!(matches!(fps.spec(), ValueSpec::Boolean));

        let kvm = registry().get_by_name("kvm_mode").unwrap();
        assert!(matches!(kvm.spec(), ValueSpec::Enum { .. }));
    }
}
