//! Feature definitions and types
//!
//! This module provides:
//! - `FeatureCode` - Type-safe feature code identifiers
//! - `Feature` - Complete feature definitions with metadata
//! - `FeatureGroup` - Groups of related features
//! - `FeatureRegistry` - Lookup and query features
//! - `Constraint` - Validation rules for feature values
//! - `ValueSpec` - Unified value specification (handles encoding/decoding)

pub mod code;
pub mod constraint;
pub mod definitions;
pub mod groups;
pub mod registry;
pub mod spec;
pub mod types;
pub mod value;

// Re-export core types
pub use code::FeatureCode;
pub use constraint::Constraint;
pub use registry::{FEATURE_GROUPS, FEATURE_REGISTRY, FeatureRegistry};
pub use spec::ValueSpec;
pub use types::{
    Category, EnableCondition, Feature, FeatureGroup, FeatureGroupId, LockCondition,
    PRO_MODE_LOCKED_VALUES, SubFeature,
};
pub use value::{FeatureValue, ValueHint};
