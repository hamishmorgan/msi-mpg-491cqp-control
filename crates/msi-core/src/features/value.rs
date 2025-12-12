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
            ValueHint::Boolean => match s.to_lowercase().as_str() {
                "true" | "on" | "yes" | "1" => Ok(Self::Boolean(true)),
                "false" | "off" | "no" | "0" => Ok(Self::Boolean(false)),
                _ => Err(MonitorError::ParseError(format!("Invalid boolean: {}", s))),
            },
            ValueHint::Integer => {
                let v = s
                    .parse::<u16>()
                    .map_err(|e| MonitorError::ParseError(format!("Invalid integer: {}", e)))?;
                Ok(Self::Integer(v))
            }
            ValueHint::Percentage => {
                let v = s
                    .trim_end_matches('%')
                    .parse::<u16>()
                    .map_err(|e| MonitorError::ParseError(format!("Invalid percentage: {}", e)))?;
                if v > 100 {
                    return Err(MonitorError::ParseError("Percentage must be 0-100".into()));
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

/// Wire encoding for feature values on the USB HID protocol.
///
/// Specifies how a feature's value is encoded/decoded on the wire.
/// Different features use different encodings - most use decimal ASCII,
/// but some use base-208, strings, or specialized formats.
///
/// # Default
///
/// The default is [`RawBytes`](Self::RawBytes) to fail-safe: if a feature
/// doesn't have an explicit encoding, we preserve the raw bytes rather than
/// potentially misinterpreting them.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash, Default)]
pub enum WireEncoding {
    /// Raw bytes, returned as-is without interpretation.
    ///
    /// This is the default - unknown features preserve their raw wire data
    /// for debugging rather than being silently misparsed.
    ///
    /// Used by: LED data, unknown binary responses, features without explicit encoding.
    #[default]
    RawBytes,

    /// Decimal ASCII: "070" → 70, "3001" → 3001
    ///
    /// Most common encoding. Values are ASCII decimal digits:
    /// - 3 digits for values 0-999 (e.g., "075")
    /// - 4 digits for values 1000+ (e.g., "3001")
    ///
    /// Used by: brightness, contrast, sharpness, most numeric features.
    Decimal,

    /// Base-208 positional encoding.
    ///
    /// Each byte encodes a digit 0-207 by adding 0x30 ('0').
    /// `value = d[0] * 208^(n-1) + d[1] * 208^(n-2) + ... + d[n-1]`
    ///
    /// Example: bytes `[0x30, 0x30, 0x9b]` → digits [0, 0, 107] → value 107
    ///
    /// Used by: UART version (0x140), model identifiers, some timer values.
    Base208,

    /// Raw ASCII string (variable length).
    ///
    /// Response is ASCII characters, not interpreted as a number.
    /// Typically null-terminated or \r-terminated.
    ///
    /// Used by: serial (0x130), controller ID (0x150), panel model (0x1F0).
    String,

    /// ASCII string followed by 1-byte checksum.
    ///
    /// Checksum = sum of ASCII bytes mod 256.
    ///
    /// Used by: serial_with_checksum (0x131).
    StringWithChecksum,

    /// Triple comma-separated values: "50,50,50" → (50, 50, 50)
    ///
    /// Format: "v1,v2,v3" where each value is typically 0-100.
    /// Used for RGB color adjustments.
    ///
    /// Used by: color_rgb (0x434), hue_rgb, saturation_rgb.
    Triple,

    /// Alarm time encoding (base 60 for mm:ss).
    ///
    /// Encodes time as minutes:seconds using mixed radix.
    /// Range: 0 to 5999 (representing 00:00 to 99:59).
    ///
    /// Used by: alarm_clock_time (0x262).
    AlarmTime,

    /// Quad alarm format: "a1,a2,a3,a4,n" (write-only).
    ///
    /// Four alarm time values plus current alarm index.
    /// This is a write-only command format.
    ///
    /// Used by: alarm4x (0x01F).
    Alarm4x,
}

impl WireEncoding {
    /// Returns true if this encoding produces a numeric value
    pub fn is_numeric(&self) -> bool {
        matches!(self, Self::Decimal | Self::Base208 | Self::AlarmTime)
    }

    /// Returns true if this encoding produces a string value
    pub fn is_string(&self) -> bool {
        matches!(self, Self::String | Self::StringWithChecksum)
    }

    /// Returns true if this encoding produces multiple values
    pub fn is_composite(&self) -> bool {
        matches!(self, Self::Triple | Self::Alarm4x)
    }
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
            Self::EnumWithDisabled {
                values,
                disabled_indices,
                ..
            } => {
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
            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => values
                .iter()
                .position(|&v| v == value)
                .and_then(|i| names.get(i).copied()),
            _ => None,
        }
    }

    /// Format a value for display, including enum name if applicable
    pub fn format_value(&self, value: u16) -> String {
        match self {
            Self::Boolean => {
                if value != 0 {
                    "On".to_string()
                } else {
                    "Off".to_string()
                }
            }
            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => {
                if let Some(idx) = values.iter().position(|&v| v == value)
                    && let Some(name) = names.get(idx)
                {
                    return format!("{} ({})", name, value);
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
            Self::EnumWithDisabled {
                values,
                names,
                disabled_indices,
            } => ControlMetadata {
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
            Self::EnumWithDisabled {
                disabled_indices, ..
            } => disabled_indices.contains(&index),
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

    #[test]
    fn test_constraint_enum_with_disabled() {
        let constraint = Constraint::EnumWithDisabled {
            values: &[0, 1, 2, 3],
            names: &["Auto", "4:3", "16:9", "1:1"],
            disabled_indices: &[3], // 1:1 is disabled
        };

        // Valid enabled values
        assert!(constraint.validate(0).is_ok());
        assert!(constraint.validate(1).is_ok());
        assert!(constraint.validate(2).is_ok());

        // Disabled value should fail validation
        let err = constraint.validate(3).unwrap_err();
        assert!(matches!(
            err,
            crate::error::MonitorError::InvalidValue { .. }
        ));

        // Invalid value not in list
        assert!(constraint.validate(4).is_err());

        // enum_name should work for all values including disabled
        assert_eq!(constraint.enum_name(0), Some("Auto"));
        assert_eq!(constraint.enum_name(3), Some("1:1"));
        assert_eq!(constraint.enum_name(4), None);
    }

    #[test]
    fn test_constraint_any() {
        let constraint = Constraint::Any;

        assert!(constraint.validate(0).is_ok());
        assert!(constraint.validate(65535).is_ok());
        assert_eq!(constraint.value_hint(), ValueHint::Integer);
    }

    #[test]
    fn test_constraint_is_enum() {
        assert!(!Constraint::Boolean.is_enum());
        assert!(!Constraint::Range { min: 0, max: 100 }.is_enum());
        assert!(!Constraint::Any.is_enum());

        assert!(
            Constraint::Enum {
                values: &[0, 1],
                names: &["A", "B"],
            }
            .is_enum()
        );

        assert!(
            Constraint::EnumWithDisabled {
                values: &[0, 1],
                names: &["A", "B"],
                disabled_indices: &[],
            }
            .is_enum()
        );
    }

    #[test]
    fn test_constraint_enum_values_and_names() {
        let enum_constraint = Constraint::Enum {
            values: &[0, 1, 2],
            names: &["A", "B", "C"],
        };
        assert_eq!(enum_constraint.enum_values(), Some(&[0, 1, 2][..]));
        assert_eq!(enum_constraint.enum_names(), Some(&["A", "B", "C"][..]));

        let disabled_constraint = Constraint::EnumWithDisabled {
            values: &[10, 20],
            names: &["X", "Y"],
            disabled_indices: &[1],
        };
        assert_eq!(disabled_constraint.enum_values(), Some(&[10, 20][..]));
        assert_eq!(disabled_constraint.enum_names(), Some(&["X", "Y"][..]));

        // Non-enum constraints return None
        assert_eq!(Constraint::Boolean.enum_values(), None);
        assert_eq!(Constraint::Boolean.enum_names(), None);
        assert_eq!(Constraint::Range { min: 0, max: 100 }.enum_values(), None);
        assert_eq!(Constraint::Any.enum_values(), None);
    }

    #[test]
    fn test_constraint_is_index_disabled() {
        let constraint = Constraint::EnumWithDisabled {
            values: &[0, 1, 2, 3],
            names: &["A", "B", "C", "D"],
            disabled_indices: &[1, 3],
        };

        assert!(!constraint.is_index_disabled(0));
        assert!(constraint.is_index_disabled(1));
        assert!(!constraint.is_index_disabled(2));
        assert!(constraint.is_index_disabled(3));

        // Non-EnumWithDisabled constraints always return false
        assert!(!Constraint::Boolean.is_index_disabled(0));
        assert!(
            !Constraint::Enum {
                values: &[0],
                names: &["A"],
            }
            .is_index_disabled(0)
        );
    }

    #[test]
    fn test_format_value_boolean() {
        let constraint = Constraint::Boolean;
        assert_eq!(constraint.format_value(0), "Off");
        assert_eq!(constraint.format_value(1), "On");
        assert_eq!(constraint.format_value(2), "On"); // Any non-zero is On
    }

    #[test]
    fn test_format_value_enum() {
        let constraint = Constraint::Enum {
            values: &[0, 1, 2],
            names: &["Auto", "Manual", "Custom"],
        };
        assert_eq!(constraint.format_value(0), "Auto (0)");
        assert_eq!(constraint.format_value(1), "Manual (1)");
        assert_eq!(constraint.format_value(2), "Custom (2)");
        assert_eq!(constraint.format_value(99), "99"); // Unknown value
    }

    #[test]
    fn test_format_value_enum_with_disabled() {
        let constraint = Constraint::EnumWithDisabled {
            values: &[0, 1, 2],
            names: &["A", "B", "C"],
            disabled_indices: &[2],
        };
        assert_eq!(constraint.format_value(0), "A (0)");
        assert_eq!(constraint.format_value(2), "C (2)"); // Still formats even if disabled
        assert_eq!(constraint.format_value(5), "5"); // Unknown value
    }

    #[test]
    fn test_format_value_percentage_range() {
        let constraint = Constraint::Range { min: 0, max: 100 };
        assert_eq!(constraint.format_value(0), "0%");
        assert_eq!(constraint.format_value(50), "50%");
        assert_eq!(constraint.format_value(100), "100%");
    }

    #[test]
    fn test_format_value_non_percentage_range() {
        let constraint = Constraint::Range { min: 0, max: 255 };
        assert_eq!(constraint.format_value(0), "0");
        assert_eq!(constraint.format_value(128), "128");
        assert_eq!(constraint.format_value(255), "255");
    }

    #[test]
    fn test_format_value_any() {
        let constraint = Constraint::Any;
        assert_eq!(constraint.format_value(42), "42");
        assert_eq!(constraint.format_value(0), "0");
    }

    #[test]
    fn test_to_control_metadata_range() {
        let constraint = Constraint::Range { min: 10, max: 90 };
        let meta = constraint.to_control_metadata();

        assert_eq!(meta.control_type, ControlType::Slider);
        assert_eq!(meta.min, 10);
        assert_eq!(meta.max, 90);
        assert!(meta.enum_values.is_empty());
        assert!(meta.enum_names.is_empty());
        assert!(meta.disabled_indices.is_empty());
    }

    #[test]
    fn test_to_control_metadata_boolean() {
        let meta = Constraint::Boolean.to_control_metadata();

        assert_eq!(meta.control_type, ControlType::Checkbox);
        assert_eq!(meta.min, 0);
        assert_eq!(meta.max, 1);
    }

    #[test]
    fn test_to_control_metadata_enum() {
        let constraint = Constraint::Enum {
            values: &[0, 1, 2],
            names: &["A", "B", "C"],
        };
        let meta = constraint.to_control_metadata();

        assert_eq!(meta.control_type, ControlType::Combobox);
        assert_eq!(meta.enum_values, &[0, 1, 2]);
        assert_eq!(meta.enum_names, &["A", "B", "C"]);
        assert!(meta.disabled_indices.is_empty());
    }

    #[test]
    fn test_to_control_metadata_enum_with_disabled() {
        let constraint = Constraint::EnumWithDisabled {
            values: &[0, 1, 2],
            names: &["A", "B", "C"],
            disabled_indices: &[1],
        };
        let meta = constraint.to_control_metadata();

        assert_eq!(meta.control_type, ControlType::Combobox);
        assert_eq!(meta.enum_values, &[0, 1, 2]);
        assert_eq!(meta.enum_names, &["A", "B", "C"]);
        assert_eq!(meta.disabled_indices, &[1]);
    }

    #[test]
    fn test_to_control_metadata_any() {
        let meta = Constraint::Any.to_control_metadata();

        assert_eq!(meta.control_type, ControlType::Label);
        assert_eq!(meta.min, 0);
        assert_eq!(meta.max, 65535);
    }

    #[test]
    fn test_control_type_as_str() {
        assert_eq!(ControlType::Slider.as_str(), "slider");
        assert_eq!(ControlType::Checkbox.as_str(), "checkbox");
        assert_eq!(ControlType::Combobox.as_str(), "combobox");
        assert_eq!(ControlType::Label.as_str(), "label");
    }

    #[test]
    fn test_feature_value_display() {
        assert_eq!(format!("{}", FeatureValue::Integer(42)), "42");
        assert_eq!(format!("{}", FeatureValue::Boolean(true)), "on");
        assert_eq!(format!("{}", FeatureValue::Boolean(false)), "off");
        assert_eq!(format!("{}", FeatureValue::String("test".into())), "test");
    }

    #[test]
    fn test_feature_value_from_u16() {
        assert_eq!(
            FeatureValue::from_u16(1, ValueHint::Boolean),
            FeatureValue::Boolean(true)
        );
        assert_eq!(
            FeatureValue::from_u16(0, ValueHint::Boolean),
            FeatureValue::Boolean(false)
        );
        assert_eq!(
            FeatureValue::from_u16(42, ValueHint::Integer),
            FeatureValue::Integer(42)
        );
        assert_eq!(
            FeatureValue::from_u16(75, ValueHint::Percentage),
            FeatureValue::Integer(75)
        );
    }

    #[test]
    fn test_value_parse_boolean_invalid() {
        let err = FeatureValue::parse("maybe", ValueHint::Boolean).unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ParseError(_)));
    }

    #[test]
    fn test_constraint_range_below_min() {
        let constraint = Constraint::Range { min: 10, max: 100 };
        assert!(constraint.validate(9).is_err());
        assert!(constraint.validate(10).is_ok());
    }

    #[test]
    fn test_enum_value_hint() {
        let constraint = Constraint::Enum {
            values: &[0, 1],
            names: &["A", "B"],
        };
        assert_eq!(constraint.value_hint(), ValueHint::Integer);

        let disabled_constraint = Constraint::EnumWithDisabled {
            values: &[0, 1],
            names: &["A", "B"],
            disabled_indices: &[],
        };
        assert_eq!(disabled_constraint.value_hint(), ValueHint::Integer);
    }

    #[test]
    fn test_value_parse_percentage_invalid_format() {
        // Non-numeric percentage should fail
        let err = FeatureValue::parse("abc%", ValueHint::Percentage).unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ParseError(_)));

        // Non-numeric without %
        let err2 = FeatureValue::parse("xyz", ValueHint::Percentage).unwrap_err();
        assert!(matches!(err2, crate::error::MonitorError::ParseError(_)));
    }

    #[test]
    fn test_enum_with_disabled_enum_name_not_found() {
        let constraint = Constraint::EnumWithDisabled {
            values: &[0, 1, 2],
            names: &["A", "B", "C"],
            disabled_indices: &[1],
        };

        // Value not in list should return None
        assert_eq!(constraint.enum_name(99), None);
        assert_eq!(constraint.enum_name(5), None);

        // Values in list should return name (even disabled ones)
        assert_eq!(constraint.enum_name(0), Some("A"));
        assert_eq!(constraint.enum_name(1), Some("B")); // Even disabled has a name
    }

    #[test]
    fn test_enum_name_non_enum_constraints() {
        // Non-enum constraints should return None for any value
        assert_eq!(Constraint::Boolean.enum_name(0), None);
        assert_eq!(Constraint::Boolean.enum_name(1), None);
        assert_eq!(Constraint::Range { min: 0, max: 100 }.enum_name(50), None);
        assert_eq!(Constraint::Any.enum_name(999), None);
    }
}
