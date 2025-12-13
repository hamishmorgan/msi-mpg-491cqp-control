//! Feature definitions and types

pub mod code;
pub mod encoding;
pub mod registry;
pub mod spec;
pub mod value;

pub use code::FeatureCode;
pub use encoding::Encoding;
pub use registry::{
    Category, EnableCondition, FEATURE_GROUPS, FEATURE_REGISTRY, Feature, FeatureGroup,
    FeatureGroupId, FeatureRegistry, SubFeature,
};
pub use spec::ValueSpec;
pub use value::{Constraint, FeatureValue, ValueHint};
