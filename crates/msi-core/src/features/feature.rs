//! Feature definition with metadata

use crate::error::{Error, Result};

use super::FeatureCode;
use super::category::Category;
use super::conditions::LockCondition;
use super::group::FeatureGroupId;
use super::value_spec::ValueSpec;

/// Feature definition with metadata
#[derive(Debug, Clone, PartialEq)]
pub struct Feature {
    pub code: FeatureCode,
    pub name: &'static str,
    pub display_name: &'static str,
    pub category: Category,
    pub description: &'static str,
    pub read_only: bool,
    pub group: Option<FeatureGroupId>,
    /// Condition under which this feature becomes locked (read-only due to another setting)
    pub locked_when: LockCondition,
    /// Value specification for encoding/decoding, validation, and display
    pub spec: ValueSpec,
}

impl Feature {
    /// Validate a value against this feature's spec
    pub fn validate(&self, value: u16) -> Result<()> {
        if self.read_only {
            return Err(Error::InvalidValue {
                feature: self.name.to_string(),
                value,
                constraint: "read-only".to_string(),
            });
        }

        self.spec
            .validate(value)
            .map_err(|constraint| Error::InvalidValue {
                feature: self.name.to_string(),
                value,
                constraint,
            })
    }

    /// Check if this feature is currently locked due to another feature's value
    ///
    /// Returns `Some(reason)` if locked, `None` if editable
    pub fn check_locked(&self, get_value: impl Fn(&str) -> Option<u16>) -> Option<&'static str> {
        self.locked_when.check(get_value)
    }

    /// Get the value specification for this feature
    ///
    /// Returns the feature's [`ValueSpec`], which defines how the value
    /// is encoded/decoded on the wire and its type constraints.
    pub fn spec(&self) -> &ValueSpec {
        &self.spec
    }
}
