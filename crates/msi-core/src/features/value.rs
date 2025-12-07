//! Feature value types and constraints

use crate::error::{MonitorError, Result};

/// Feature value
#[derive(Debug, Clone, PartialEq)]
pub enum FeatureValue {
    /// Integer value (raw)
    Integer(u16),

    /// Boolean (0 or 1)
    Boolean(bool),

    /// String (for read-only features like version)
    String(String),
}

impl FeatureValue {
    /// Convert to protocol value (u16)
    pub fn to_u16(&self) -> Result<u16> {
        match self {
            Self::Integer(v) => Ok(*v),
            Self::Boolean(b) => Ok(if *b { 1 } else { 0 }),
            Self::String(_) => Err(MonitorError::ParseError(
                "String value cannot be set".into(),
            )),
        }
    }

    /// Parse from u16 based on constraint hint
    pub fn from_u16(value: u16, hint: ValueHint) -> Self {
        match hint {
            ValueHint::Boolean => Self::Boolean(value != 0),
            ValueHint::Integer | ValueHint::Percentage => Self::Integer(value),
        }
    }

    /// Parse from string (for CLI input)
    pub fn parse(s: &str, hint: ValueHint) -> Result<Self> {
        match hint {
            ValueHint::Boolean => {
                match s.to_lowercase().as_str() {
                    "true" | "on" | "yes" | "1" => Ok(Self::Boolean(true)),
                    "false" | "off" | "no" | "0" => Ok(Self::Boolean(false)),
                    _ => Err(MonitorError::ParseError(format!(
                        "Invalid boolean: {}",
                        s
                    ))),
                }
            }
            ValueHint::Integer => {
                let v = s.parse::<u16>().map_err(|e| {
                    MonitorError::ParseError(format!("Invalid integer: {}", e))
                })?;
                Ok(Self::Integer(v))
            }
            ValueHint::Percentage => {
                let v = s.trim_end_matches('%').parse::<u16>().map_err(|e| {
                    MonitorError::ParseError(format!("Invalid percentage: {}", e))
                })?;
                if v > 100 {
                    return Err(MonitorError::ParseError(
                        "Percentage must be 0-100".into(),
                    ));
                }
                Ok(Self::Integer(v))
            }
        }
    }
}

impl std::fmt::Display for FeatureValue {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Integer(v) => write!(f, "{}", v),
            Self::Boolean(b) => write!(f, "{}", if *b { "on" } else { "off" }),
            Self::String(s) => write!(f, "{}", s),
        }
    }
}

/// Hint for parsing string input
#[derive(Debug, Copy, Clone, PartialEq)]
pub enum ValueHint {
    Boolean,
    Integer,
    Percentage,
}

/// Feature constraint for validation
#[derive(Debug, Clone, PartialEq)]
pub enum Constraint {
    /// Value must be in range [min, max]
    Range { min: u16, max: u16 },

    /// Value must be one of the enumerated values
    Enum {
        values: &'static [u16],
        names: &'static [&'static str],
    },

    /// Enum with some values disabled (shown but not selectable)
    EnumWithDisabled {
        values: &'static [u16],
        names: &'static [&'static str],
        /// Indices of values that should be shown but not selectable
        disabled_indices: &'static [usize],
    },

    /// Boolean constraint (0 or 1)
    Boolean,

    /// No constraint (any value accepted)
    Any,
}

impl Constraint {
    /// Validate a value against this constraint
    pub fn validate(&self, value: u16) -> Result<()> {
        match self {
            Self::Range { min, max } => {
                if value >= *min && value <= *max {
                    Ok(())
                } else {
                    Err(MonitorError::InvalidValue {
                        feature: String::from("unknown"), // Will be filled in by caller
                        value,
                        constraint: format!("{}..{}", min, max),
                    })
                }
            }
            Self::Enum { values, .. } => {
                if values.contains(&value) {
                    Ok(())
                } else {
                    Err(MonitorError::InvalidValue {
                        feature: String::from("unknown"),
                        value,
                        constraint: format!("one of {:?}", values),
                    })
                }
            }
            Self::EnumWithDisabled { values, disabled_indices, .. } => {
                if let Some(idx) = values.iter().position(|&v| v == value) {
                    if disabled_indices.contains(&idx) {
                        Err(MonitorError::InvalidValue {
                            feature: String::from("unknown"),
                            value,
                            constraint: "value is disabled".to_string(),
                        })
                    } else {
                        Ok(())
                    }
                } else {
                    Err(MonitorError::InvalidValue {
                        feature: String::from("unknown"),
                        value,
                        constraint: format!("one of {:?}", values),
                    })
                }
            }
            Self::Boolean => {
                if value <= 1 {
                    Ok(())
                } else {
                    Err(MonitorError::InvalidValue {
                        feature: String::from("unknown"),
                        value,
                        constraint: "0 or 1".to_string(),
                    })
                }
            }
            Self::Any => Ok(()),
        }
    }

    /// Get value hint for parsing
    pub fn value_hint(&self) -> ValueHint {
        match self {
            Self::Boolean => ValueHint::Boolean,
            Self::Range { max, .. } if *max == 100 => ValueHint::Percentage,
            _ => ValueHint::Integer,
        }
    }

    /// Get enum name for a value
    pub fn enum_name(&self, value: u16) -> Option<&'static str> {
        match self {
            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => {
                values.iter().position(|&v| v == value).and_then(|i| names.get(i).copied())
            }
            _ => None,
        }
    }

    /// Format a value for display, including enum name if applicable
    pub fn format_value(&self, value: u16) -> String {
        match self {
            Self::Boolean => {
                if value != 0 { "On".to_string() } else { "Off".to_string() }
            }
            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => {
                if let Some(idx) = values.iter().position(|&v| v == value) {
                    if let Some(name) = names.get(idx) {
                        return format!("{} ({})", name, value);
                    }
                }
                value.to_string()
            }
            Self::Range { max, .. } if *max == 100 => {
                format!("{}%", value)
            }
            _ => value.to_string(),
        }
    }

    /// Extract UI control metadata from this constraint
    pub fn to_control_metadata(&self) -> ControlMetadata {
        match self {
            Self::Range { min, max } => ControlMetadata {
                control_type: ControlType::Slider,
                min: *min,
                max: *max,
                enum_values: &[],
                enum_names: &[],
                disabled_indices: &[],
            },
            Self::Boolean => ControlMetadata {
                control_type: ControlType::Checkbox,
                min: 0,
                max: 1,
                enum_values: &[],
                enum_names: &[],
                disabled_indices: &[],
            },
            Self::Enum { values, names } => ControlMetadata {
                control_type: ControlType::Combobox,
                min: 0,
                max: values.len() as u16,
                enum_values: values,
                enum_names: names,
                disabled_indices: &[],
            },
            Self::EnumWithDisabled { values, names, disabled_indices } => ControlMetadata {
                control_type: ControlType::Combobox,
                min: 0,
                max: values.len() as u16,
                enum_values: values,
                enum_names: names,
                disabled_indices,
            },
            Self::Any => ControlMetadata {
                control_type: ControlType::Label,
                min: 0,
                max: 65535,
                enum_values: &[],
                enum_names: &[],
                disabled_indices: &[],
            },
        }
    }

    /// Check if this is an enum-like constraint (for UI purposes)
    pub fn is_enum(&self) -> bool {
        matches!(self, Self::Enum { .. } | Self::EnumWithDisabled { .. })
    }

    /// Get enum values if this is an enum constraint
    pub fn enum_values(&self) -> Option<&'static [u16]> {
        match self {
            Self::Enum { values, .. } | Self::EnumWithDisabled { values, .. } => Some(values),
            _ => None,
        }
    }

    /// Get enum names if this is an enum constraint
    pub fn enum_names(&self) -> Option<&'static [&'static str]> {
        match self {
            Self::Enum { names, .. } | Self::EnumWithDisabled { names, .. } => Some(names),
            _ => None,
        }
    }

    /// Check if a specific index is disabled
    pub fn is_index_disabled(&self, index: usize) -> bool {
        match self {
            Self::EnumWithDisabled { disabled_indices, .. } => disabled_indices.contains(&index),
            _ => false,
        }
    }
}

/// UI control type for rendering
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum ControlType {
    Slider,
    Checkbox,
    Combobox,
    Label,
}

impl ControlType {
    pub fn as_str(&self) -> &'static str {
        match self {
            Self::Slider => "slider",
            Self::Checkbox => "checkbox",
            Self::Combobox => "combobox",
            Self::Label => "label",
        }
    }
}

/// Metadata for rendering a UI control
#[derive(Debug, Clone, PartialEq)]
pub struct ControlMetadata {
    pub control_type: ControlType,
    pub min: u16,
    pub max: u16,
    pub enum_values: &'static [u16],
    pub enum_names: &'static [&'static str],
    /// Indices of enum values that should be shown but not selectable
    pub disabled_indices: &'static [usize],
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_value_to_u16() {
        assert_eq!(FeatureValue::Integer(42).to_u16().unwrap(), 42);
        assert_eq!(FeatureValue::Boolean(true).to_u16().unwrap(), 1);
        assert_eq!(FeatureValue::Boolean(false).to_u16().unwrap(), 0);
        assert!(FeatureValue::String("test".into()).to_u16().is_err());
    }

    #[test]
    fn test_value_parse_boolean() {
        assert_eq!(
            FeatureValue::parse("true", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(true)
        );
        assert_eq!(
            FeatureValue::parse("yes", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(true)
        );
        assert_eq!(
            FeatureValue::parse("on", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(true)
        );
        assert_eq!(
            FeatureValue::parse("1", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(true)
        );

        assert_eq!(
            FeatureValue::parse("false", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(false)
        );
        assert_eq!(
            FeatureValue::parse("no", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(false)
        );
        assert_eq!(
            FeatureValue::parse("off", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(false)
        );
        assert_eq!(
            FeatureValue::parse("0", ValueHint::Boolean).unwrap(),
            FeatureValue::Boolean(false)
        );
    }

    #[test]
    fn test_value_parse_integer() {
        assert_eq!(
            FeatureValue::parse("42", ValueHint::Integer).unwrap(),
            FeatureValue::Integer(42)
        );
        assert!(FeatureValue::parse("abc", ValueHint::Integer).is_err());
    }

    #[test]
    fn test_value_parse_percentage() {
        assert_eq!(
            FeatureValue::parse("50", ValueHint::Percentage).unwrap(),
            FeatureValue::Integer(50)
        );
        assert_eq!(
            FeatureValue::parse("50%", ValueHint::Percentage).unwrap(),
            FeatureValue::Integer(50)
        );
        assert!(FeatureValue::parse("150", ValueHint::Percentage).is_err());
    }

    #[test]
    fn test_constraint_range() {
        let constraint = Constraint::Range { min: 0, max: 100 };

        assert!(constraint.validate(0).is_ok());
        assert!(constraint.validate(50).is_ok());
        assert!(constraint.validate(100).is_ok());
        assert!(constraint.validate(101).is_err());
    }

    #[test]
    fn test_constraint_enum() {
        let constraint = Constraint::Enum {
            values: &[0, 1, 2],
            names: &["Auto", "Upstream", "Type-C"],
        };

        assert!(constraint.validate(0).is_ok());
        assert!(constraint.validate(1).is_ok());
        assert!(constraint.validate(2).is_ok());
        assert!(constraint.validate(3).is_err());

        assert_eq!(constraint.enum_name(0), Some("Auto"));
        assert_eq!(constraint.enum_name(1), Some("Upstream"));
        assert_eq!(constraint.enum_name(2), Some("Type-C"));
        assert_eq!(constraint.enum_name(3), None);
    }

    #[test]
    fn test_constraint_boolean() {
        let constraint = Constraint::Boolean;

        assert!(constraint.validate(0).is_ok());
        assert!(constraint.validate(1).is_ok());
        assert!(constraint.validate(2).is_err());
    }

    #[test]
    fn test_value_hint() {
        assert_eq!(Constraint::Boolean.value_hint(), ValueHint::Boolean);
        assert_eq!(
            Constraint::Range { min: 0, max: 100 }.value_hint(),
            ValueHint::Percentage
        );
        assert_eq!(
            Constraint::Range { min: 0, max: 255 }.value_hint(),
            ValueHint::Integer
        );
    }
}
