//! Feature group types for composite features

use super::FeatureCode;
use super::category::Category;
use super::conditions::EnableCondition;
use super::value_spec::ValueSpec;

/// Feature group identifier for related features
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum FeatureGroupId {
    ColorCalibration,
    InputSource,
    MultiInput, // Combined PIP/PBP configuration
    FpsCounter,
    GameTimer,
    Crosshair,
    OptixScope,
    KvmRouting,
    MultiLogoDetection,
    LogoProtection,
    BoundaryProtection,
    TaskbarProtection,
}

/// Virtual sub-feature for composite HID features
#[derive(Debug, Clone, PartialEq)]
pub struct SubFeature {
    pub name: &'static str,
    pub display_name: &'static str,
    pub description: &'static str,
    pub parent_code: FeatureCode,
    pub value_offset: u16,
    /// Value specification for encoding/decoding, validation, and display
    pub spec: ValueSpec,
    /// When this sub-feature should be enabled in the UI
    pub enabled_when: EnableCondition,
    /// Factory default value (None if unknown)
    pub default_value: Option<u16>,
}

/// Feature group definition
#[derive(Debug, Clone, PartialEq)]
pub struct FeatureGroup {
    pub id: FeatureGroupId,
    pub name: &'static str,
    pub display_name: &'static str,
    pub description: &'static str,
    pub category: Category,
    pub sub_features: Vec<SubFeature>,
}
