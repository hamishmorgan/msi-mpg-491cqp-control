//! Feature definitions and types
//!
//! This module provides:
//! - `FeatureCode` - Type-safe feature code identifiers
//! - `Feature` - Complete feature definitions with metadata
//! - `FeatureGroup` - Groups of related features
//! - `FeatureRegistry` - Lookup and query features
//! - `ValueSpec` - Unified value specification (handles encoding/decoding/validation)

mod category;
pub mod code;
mod conditions;
pub mod definitions;
mod feature;
mod group;
pub mod group_definitions;
mod input_kind;
mod parsed_input;
pub mod registry;
pub mod value_spec;

// Re-export core types
pub use category::Category;
pub use code::FeatureCode;
pub use conditions::{EnableCondition, LockCondition, PRO_MODE_LOCKED_VALUES};
pub use feature::Feature;
pub use group::{FeatureGroup, FeatureGroupId, SubFeature};
pub use input_kind::InputKind;
pub use parsed_input::ParsedInput;
pub use registry::{FEATURE_GROUPS, FEATURE_REGISTRY, FeatureRegistry};
pub use value_spec::ValueSpec;
