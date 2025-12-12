//! Feature definitions and types

pub mod code;
pub mod encoding;
pub mod registry;
pub mod spec;
pub mod value;

pub use code::FeatureCode;
pub use encoding::{ChecksummedString, DecodedValue, Encoding};
pub use registry::{
    Category, EnableCondition, FEATURE_GROUPS, FEATURE_REGISTRY, Feature, FeatureGroup,
    FeatureGroupId, FeatureRegistry, SubFeature,
};
pub use spec::{ControlType as SpecControlType, ValueSpec};
pub use value::{Constraint, ControlMetadata, ControlType, FeatureValue, ValueHint};
