//! Feature types and definitions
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
mod error;
mod feature;
mod group;
mod input_kind;
mod parsed_input;
pub mod value_spec;
pub mod values;

// Re-export core types
pub use category::Category;
pub use code::FeatureCode;
pub use conditions::{EnableCondition, LockCondition, PRO_MODE_LOCKED_VALUES};
pub use error::{FeatureError, InputError};
pub use feature::Feature;
pub use group::{FeatureGroup, FeatureGroupId, SubFeature};
pub use input_kind::InputKind;
pub use parsed_input::ParsedInput;
pub use value_spec::ValueSpec;
pub use values::{AnyValue, DecodeError};
