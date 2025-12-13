//! Feature types and registry
//!
//! This module provides:
//! - `FeatureCode` - Type-safe feature code identifiers
//! - `Feature` - Feature metadata structure
//! - `FeatureGroup` - Groups of related features
//! - `ValueSpec` - Value specification (encoding/decoding/validation)
//!
//! Feature data for specific monitors is in the `catalog` module.
//! Use `Catalog::new().lookup(pid)` to get monitor-specific features.

mod category;
pub mod code;
mod conditions;
mod feature;
mod group;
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
pub use registry::FeatureRegistry;
pub use value_spec::ValueSpec;

// Re-export global statics from catalog for backward compatibility
pub use crate::catalog::{FEATURE_GROUPS, FEATURE_REGISTRY};
