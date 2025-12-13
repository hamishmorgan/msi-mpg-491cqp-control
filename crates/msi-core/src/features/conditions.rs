//! Conditions for feature enabling and locking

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
                if let Some(current_value) = get_value(feature_name)
                    && values.contains(&current_value)
                {
                    return Some(reason);
                }
                None
            }
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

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
