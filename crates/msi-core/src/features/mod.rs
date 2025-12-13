//! Feature definitions and types
//!
//! This module provides:
//! - `FeatureCode` - Type-safe feature code identifiers
//! - `Feature` - Complete feature definitions with metadata
//! - `FeatureGroup` - Groups of related features
//! - `FeatureRegistry` - Lookup and query features
//! - `Constraint` - Validation rules for feature values
//! - `Encoding` - Wire format encoding/decoding
//! - `ValueSpec` - Unified value specification

pub mod code;
pub mod definitions;
pub mod encoding;
pub mod groups;
pub mod registry;
pub mod spec;
pub mod types;
pub mod value;

// Re-export core types
pub use code::FeatureCode;
pub use encoding::Encoding;
pub use registry::{FeatureRegistry, FEATURE_GROUPS, FEATURE_REGISTRY};
pub use spec::ValueSpec;
pub use types::{
    Category, EnableCondition, Feature, FeatureGroup, FeatureGroupId, LockCondition,
    PRO_MODE_LOCKED_VALUES, SubFeature,
};
pub use value::{Constraint, FeatureValue, ValueHint};
