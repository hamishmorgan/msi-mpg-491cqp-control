//! Monitor catalog - definitions of supported monitor models
//!
//! Each supported monitor model has a `Definition` containing:
//! - USB identification (VID/PID)
//! - Display name
//! - Feature list and groups (lazily cached)
//!
//! Use `lookup()` to find a definition by product ID.
//! Use `enumerate_monitors()` to find connected supported monitors.
//!
//! Global statics `FEATURE_REGISTRY` and `FEATURE_GROUPS` are provided here
//! for backward compatibility (they use the MPG 491CQP definition).

mod definition;
pub mod mpg_491cqp;
mod registry;

// Re-export types
pub use definition::Definition;

// Re-export registry functions and statics
pub use registry::{FEATURE_GROUPS, FEATURE_REGISTRY, all_definitions, enumerate_monitors, lookup};
