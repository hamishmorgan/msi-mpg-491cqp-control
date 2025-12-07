//! Feature definitions and types

pub mod code;
pub mod registry;
pub mod value;

pub use code::FeatureCode;
pub use registry::{
    Category, EnableCondition, Feature, FeatureGroup, FeatureGroupId, FeatureRegistry, SubFeature,
    FEATURE_GROUPS, FEATURE_REGISTRY,
};
pub use value::{Constraint, ControlMetadata, ControlType, FeatureValue, ValueHint};
