//! Type definitions for feature metadata
//!
//! This module contains the core types used to describe monitor features:
//! - `Category` - Feature categories for organization
//! - `FeatureGroupId` - Identifiers for related feature groups
//! - `EnableCondition` - When a sub-feature is enabled
//! - `LockCondition` - When a feature is locked by another feature's value
//! - `SubFeature` - Virtual sub-features within a group
//! - `FeatureGroup` - Group of related features
//! - `Feature` - Complete feature definition with metadata

use crate::error::{MonitorError, Result};
use crate::features::{Constraint, Encoding, FeatureCode, ValueSpec};

/// Feature category for organization and display grouping
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum Category {
    Display,
    Input,
    Gaming,
    KVM,
    RGB,
    OLED,
    Audio,
    Power,
    OSD,
    System,
}

impl Category {
    /// Returns all categories in display order
    pub fn all() -> &'static [Category] {
        &[
            Self::Display,
            Self::Input,
            Self::Gaming,
            Self::KVM,
            Self::Audio,
            Self::RGB,
            Self::OLED,
            Self::Power,
            Self::OSD,
            Self::System,
        ]
    }

    pub fn as_str(&self) -> &'static str {
        match self {
            Self::Display => "Display",
            Self::Input => "Video Inputs",
            Self::Gaming => "Gaming",
            Self::KVM => "KVM",
            Self::RGB => "RGB",
            Self::OLED => "OLED",
            Self::Audio => "Audio",
            Self::Power => "Power",
            Self::OSD => "OSD",
            Self::System => "System",
        }
    }
}

/// Feature group identifier for related features
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum FeatureGroupId {
    ColorCalibration,
    InputSource,
    MultiInput, // Combined PIP/PBP configuration
    FpsCounter,
    GameTimer,
    Crosshair,
    OptixScope,
    KvmRouting,
    MultiLogoDetection,
    LogoProtection,
    BoundaryProtection,
    TaskbarProtection,
}

/// Condition for when a sub-feature should be enabled (within a feature group)
#[derive(Debug, Clone, PartialEq)]
pub enum EnableCondition {
    /// Always enabled
    Always,
    /// Enabled when the group's primary toggle is non-zero (for boolean enable toggles)
    WhenGroupEnabled,
    /// Enabled when a specific sub-feature has a specific value (e.g., preset == Customization)
    WhenValueEquals {
        sub_feature_name: &'static str,
        value: u16,
    },
}

/// Condition for when a feature is locked due to another feature's value
///
/// This allows expressing cross-feature dependencies where certain monitor
/// modes disable control of other features (e.g., Professional Mode color
/// profiles lock contrast/color temperature settings).
#[derive(Debug, Clone, PartialEq, Default)]
pub enum LockCondition {
    /// Never locked - always editable
    #[default]
    Never,
    /// Locked when another feature has any of the specified values
    WhenFeatureIn {
        /// Name of the feature that controls the lock
        feature_name: &'static str,
        /// Values of that feature that cause this feature to be locked
        values: &'static [u16],
        /// Human-readable explanation shown in the UI
        reason: &'static str,
    },
}

/// Professional mode values that lock color settings (sRGB=4, Adobe RGB=5, Display P3=6)
pub const PRO_MODE_LOCKED_VALUES: &[u16] = &[4, 5, 6];

impl LockCondition {
    /// Check if this condition results in a lock given current feature values
    ///
    /// Returns `Some(reason)` if locked, `None` if editable
    pub fn check(&self, get_value: impl Fn(&str) -> Option<u16>) -> Option<&'static str> {
        match self {
            LockCondition::Never => None,
            LockCondition::WhenFeatureIn {
                feature_name,
                values,
                reason,
            } => {
                if let Some(current_value) = get_value(feature_name) {
                    if values.contains(&current_value) {
                        return Some(reason);
                    }
                }
                None
            }
        }
    }
}

/// Virtual sub-feature for composite HID features
#[derive(Debug, Clone, PartialEq)]
pub struct SubFeature {
    pub name: &'static str,
    pub display_name: &'static str,
    pub description: &'static str,
    pub parent_code: FeatureCode,
    pub value_offset: u16,
    pub constraint: Constraint,
    /// When this sub-feature should be enabled in the UI
    pub enabled_when: EnableCondition,
}

/// Feature group definition
#[derive(Debug, Clone, PartialEq)]
pub struct FeatureGroup {
    pub id: FeatureGroupId,
    pub name: &'static str,
    pub display_name: &'static str,
    pub description: &'static str,
    pub category: Category,
    pub sub_features: Vec<SubFeature>,
}

/// Feature definition with metadata
#[derive(Debug, Clone, PartialEq)]
pub struct Feature {
    pub code: FeatureCode,
    pub name: &'static str,
    pub display_name: &'static str,
    pub category: Category,
    pub description: &'static str,
    pub constraint: Constraint,
    pub read_only: bool,
    pub group: Option<FeatureGroupId>,
    /// Condition under which this feature becomes locked (read-only due to another setting)
    pub locked_when: LockCondition,
    /// How this feature's value is encoded on the wire
    pub encoding: Encoding,
}

impl Feature {
    /// Validate a value against this feature's constraint
    pub fn validate(&self, value: u16) -> Result<()> {
        if self.read_only {
            return Err(MonitorError::InvalidValue {
                feature: self.name.to_string(),
                value,
                constraint: "read-only".to_string(),
            });
        }

        self.constraint.validate(value).map_err(|e| match e {
            MonitorError::InvalidValue { constraint, .. } => MonitorError::InvalidValue {
                feature: self.name.to_string(),
                value,
                constraint,
            },
            other => other,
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
    /// This derives a [`ValueSpec`] from the feature's constraint and encoding,
    /// providing a unified view of how the value should be handled.
    pub fn spec(&self) -> ValueSpec {
        // First check encoding for type hints
        match self.encoding {
            Encoding::String => return ValueSpec::String,
            Encoding::StringWithChecksum => return ValueSpec::ChecksummedString,
            Encoding::Base208 => return ValueSpec::Base208,
            Encoding::Triple => {
                // Get bounds from constraint if Range, otherwise default to 0-100
                let (min, max) = match &self.constraint {
                    Constraint::Range { min, max } => (*min, *max),
                    _ => (0, 100),
                };
                return ValueSpec::Triple { min, max };
            }
            Encoding::RawBytes => return ValueSpec::Raw,
            // For Decimal, AlarmTime, Alarm4x - fall through to constraint-based logic
            _ => {}
        }

        // Derive from constraint
        match &self.constraint {
            Constraint::Range { min: 0, max: 100 } => ValueSpec::Percentage,
            Constraint::Range { min, max } => ValueSpec::Bounded {
                min: *min,
                max: *max,
            },
            Constraint::Enum { values, names } => ValueSpec::Enum { values, names },
            Constraint::EnumWithDisabled { values, names, .. } => {
                // For now, treat as regular enum (UI can handle disabled separately)
                ValueSpec::Enum { values, names }
            }
            Constraint::Boolean => ValueSpec::Boolean,
            Constraint::Any => {
                // Check encoding for hints
                match self.encoding {
                    Encoding::Base208 => ValueSpec::Base208,
                    Encoding::String => ValueSpec::String,
                    Encoding::StringWithChecksum => ValueSpec::ChecksummedString,
                    _ => ValueSpec::Raw,
                }
            }
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_category_as_str() {
        assert_eq!(Category::Display.as_str(), "Display");
        assert_eq!(Category::Gaming.as_str(), "Gaming");
        assert_eq!(Category::KVM.as_str(), "KVM");
    }

    #[test]
    fn test_category_all() {
        let categories = Category::all();
        assert_eq!(categories.len(), 10);
        assert!(categories.contains(&Category::Display));
        assert!(categories.contains(&Category::System));
    }

    #[test]
    fn test_lock_condition_never() {
        let lock = LockCondition::Never;
        assert_eq!(lock.check(|_| Some(42)), None);
        assert_eq!(lock.check(|_| None), None);
    }

    #[test]
    fn test_lock_condition_when_feature_in() {
        let lock = LockCondition::WhenFeatureIn {
            feature_name: "professional_mode",
            values: &[4, 5, 6],
            reason: "Locked by Professional Mode",
        };

        // Should be locked when professional_mode is 4
        assert_eq!(
            lock.check(|name| {
                if name == "professional_mode" {
                    Some(4)
                } else {
                    None
                }
            }),
            Some("Locked by Professional Mode")
        );

        // Should NOT be locked when professional_mode is 0
        assert_eq!(
            lock.check(|name| {
                if name == "professional_mode" {
                    Some(0)
                } else {
                    None
                }
            }),
            None
        );
    }

    #[test]
    fn test_enable_condition_variants() {
        assert_eq!(EnableCondition::Always, EnableCondition::Always);
        assert_eq!(
            EnableCondition::WhenGroupEnabled,
            EnableCondition::WhenGroupEnabled
        );

        let cond1 = EnableCondition::WhenValueEquals {
            sub_feature_name: "preset",
            value: 3,
        };
        let cond2 = EnableCondition::WhenValueEquals {
            sub_feature_name: "preset",
            value: 3,
        };
        assert_eq!(cond1, cond2);
    }

    #[test]
    fn test_pro_mode_locked_values() {
        assert_eq!(PRO_MODE_LOCKED_VALUES, &[4, 5, 6]);
    }
}

