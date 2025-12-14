//! Feature definition with metadata

use super::FeatureCode;
use super::category::Category;
use super::conditions::LockCondition;
use super::error::FeatureError;
use super::group::FeatureGroupId;
use super::value_spec::ValueSpec;
use crate::protocol::WireEncoding;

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
    /// Wire encoding strategy for protocol-level communication.
    ///
    /// This determines how values are serialized to/from the USB HID wire format.
    /// Decoupled from `spec` which handles validation and semantic interpretation.
    pub encoding: WireEncoding,
    /// Value specification for validation and display.
    ///
    /// This defines the value's semantic type (percentage, enum, etc.) and constraints.
    /// Wire encoding is now handled by the `encoding` field.
    pub spec: ValueSpec,
    /// Factory default value for this feature (None for read-only or unknown defaults)
    pub default_value: Option<u16>,
}

impl Feature {
    /// Validate a value against this feature's spec
    pub fn validate(&self, value: u16) -> Result<(), FeatureError> {
        if self.read_only {
            return Err(FeatureError::ReadOnly(self.name.to_string()));
        }

        self.spec
            .validate(value)
            .map_err(|constraint| FeatureError::InvalidValue {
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
    /// Returns the feature's [`ValueSpec`], which defines the value's
    /// semantic type and validation constraints.
    pub fn spec(&self) -> &ValueSpec {
        &self.spec
    }

    /// Get the wire encoding for this feature
    ///
    /// Returns the protocol-level encoding strategy used for USB HID communication.
    pub fn encoding(&self) -> WireEncoding {
        self.encoding
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    fn test_feature() -> Feature {
        Feature {
            code: FeatureCode::BRIGHTNESS,
            name: "brightness",
            display_name: "Brightness",
            category: Category::Display,
            description: "Screen brightness",
            read_only: false,
            group: None,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(70),
        }
    }

    fn readonly_feature() -> Feature {
        Feature {
            code: FeatureCode::POWER_STATUS,
            name: "power_status",
            display_name: "Power Status",
            category: Category::Display,
            description: "Power state",
            read_only: true,
            group: None,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: None,
        }
    }

    #[test]
    fn test_validate_success() {
        let f = test_feature();
        assert!(f.validate(50).is_ok());
        assert!(f.validate(0).is_ok());
        assert!(f.validate(100).is_ok());
    }

    #[test]
    fn test_validate_out_of_range() {
        let f = test_feature();
        assert!(f.validate(101).is_err());
    }

    #[test]
    fn test_validate_read_only() {
        let f = readonly_feature();
        let err = f.validate(1).unwrap_err();
        assert!(matches!(err, FeatureError::ReadOnly(_)));
    }

    #[test]
    fn test_check_locked_never() {
        let f = test_feature();
        assert!(f.check_locked(|_| None).is_none());
    }

    #[test]
    fn test_check_locked_when_condition() {
        let f = Feature {
            code: FeatureCode::BRIGHTNESS,
            name: "brightness",
            display_name: "Brightness",
            category: Category::Display,
            description: "Locked when eco mode",
            read_only: false,
            group: None,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "eco_mode",
                values: &[1],
                reason: "Eco mode controls brightness",
            },
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(70),
        };

        // Not locked when eco_mode != 1
        assert!(
            f.check_locked(|name| { if name == "eco_mode" { Some(0) } else { None } })
                .is_none()
        );

        // Locked when eco_mode == 1
        assert!(
            f.check_locked(|name| { if name == "eco_mode" { Some(1) } else { None } })
                .is_some()
        );
    }

    #[test]
    fn test_spec_accessor() {
        let f = test_feature();
        assert!(matches!(f.spec(), ValueSpec::Percentage));
    }
}
