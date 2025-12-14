//! Value specification for features
//!
//! This module defines [`ValueSpec`], which is the single source of truth
//! for how a feature's value is:
//! - Decoded from wire bytes
//! - Encoded to wire bytes
//! - Validated
//! - Presented in basic text form
//!
//! This replaces the previous split between `Constraint` and `Encoding`.

use super::values::{
    AnyValue, BoundedValue, ChecksummedString, DecodeError, EnumValue, RawBytes, Triple,
};
use crate::protocol::{ProtocolValue, WireEncoding};

use super::InputKind;

/// Specification for a feature's value type.
///
/// This is the single source of truth for:
/// - Wire encoding/decoding
/// - Value validation
/// - Basic text representation
///
/// UI-specific rendering is handled by each UI layer.
#[derive(Debug, Clone, PartialEq, Default)]
pub enum ValueSpec {
    /// Percentage 0-100, displayed as "X%"
    Percentage,

    /// Bounded integer with explicit range
    Bounded { min: u16, max: u16 },

    /// Named enumeration with values and human-readable names
    Enum {
        values: &'static [u16],
        names: &'static [&'static str],
    },

    // TODO. Disabledness should be handled in a different layer. Disabled doesn't change the value in any way. It just means it cannot currently be modified and/or is not applied in the current state.
    /// Enumeration with some values disabled (shown but not selectable in UI)
    EnumWithDisabled {
        values: &'static [u16],
        names: &'static [&'static str],
        /// Indices of values that should be shown but not selectable
        disabled_indices: &'static [usize],
    },

    /// Boolean on/off (wire: 0 or 1)
    Boolean,

    /// Plain ASCII string
    String,

    /// String with trailing checksum byte
    ChecksummedString,

    /// Triple comma-separated values (e.g., RGB)
    Triple { min: u16, max: u16 },

    /// Base-208 encoded value (for model IDs, versions)
    Base208,

    /// Raw bytes, no interpretation (fallback/unknown)
    #[default]
    Raw,
}

impl ValueSpec {
    /// Decode wire bytes according to this spec
    pub fn decode(&self, bytes: &[u8]) -> Result<AnyValue, DecodeError> {
        match self {
            Self::Percentage => {
                let b = BoundedValue::from_wire_ranged(bytes, 0, 100)?;
                Ok(AnyValue::Percentage(b))
            }

            Self::Bounded { min, max } => {
                let b = BoundedValue::from_wire_ranged(bytes, *min, *max)?;
                Ok(AnyValue::Bounded(b))
            }

            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => {
                let e = EnumValue::from_wire_enum(bytes, values, names)?;
                Ok(AnyValue::Enum(e))
            }

            Self::Boolean => {
                let s = std::str::from_utf8(bytes)?.trim_matches(['\0', '\r', ' ']);
                let v: u16 = s.parse()?;
                Ok(AnyValue::Boolean(v != 0))
            }

            Self::String => {
                let s: String = bytes
                    .iter()
                    .filter(|&&b| b != 0 && b != b'\r')
                    .filter_map(|&b| {
                        if b.is_ascii_graphic() || b == b' ' {
                            Some(b as char)
                        } else {
                            None
                        }
                    })
                    .collect();
                Ok(AnyValue::String(s))
            }

            Self::ChecksummedString => {
                let cs = ChecksummedString::from_wire_bytes(bytes);
                Ok(AnyValue::Checksummed(cs))
            }

            Self::Triple { min, max } => {
                let t = Triple::from_wire_bounded(bytes, *min, *max)?;
                Ok(AnyValue::Triple(t))
            }

            Self::Base208 => {
                // Decode using base208 encoding
                match crate::encoding::base208::decode(bytes) {
                    Ok(v) => Ok(AnyValue::Bounded(BoundedValue::new_clamped(
                        v.min(u16::MAX as u64) as u16,
                        0,
                        u16::MAX,
                    ))),
                    Err(_) => Ok(AnyValue::Raw(RawBytes::new(bytes.to_vec()))),
                }
            }

            Self::Raw => Ok(AnyValue::Raw(RawBytes::new(bytes.to_vec()))),
        }
    }

    /// Encode a value to wire bytes according to this spec
    pub fn encode(&self, value: &AnyValue) -> Option<Vec<u8>> {
        Some(value.to_wire())
    }

    /// Encode a u16 value to wire bytes
    pub fn encode_u16(&self, value: u16) -> Option<Vec<u8>> {
        let mut buf = [0u8; 64];

        match self {
            Self::Percentage
            | Self::Bounded { .. }
            | Self::Enum { .. }
            | Self::EnumWithDisabled { .. }
            | Self::Boolean => {
                let wire_value = match self {
                    Self::Boolean => {
                        if value != 0 {
                            1
                        } else {
                            0
                        }
                    }
                    _ => value,
                };
                WireEncoding::Decimal
                    .encode(&ProtocolValue::Integer(wire_value), &mut buf)
                    .ok()
                    .map(|len| buf[..len].to_vec())
            }

            Self::Triple { .. } => None, // Can't encode single u16 as triple

            Self::Base208 => WireEncoding::Base208
                .encode(&ProtocolValue::Integer(value), &mut buf)
                .ok()
                .map(|len| buf[..len].to_vec()),

            Self::String | Self::ChecksummedString => None, // Can't encode u16 as string

            Self::Raw => None, // Can't encode u16 as raw
        }
    }

    /// Validate a u16 value according to this spec
    pub fn validate(&self, value: u16) -> Result<(), String> {
        match self {
            Self::Percentage => {
                if value > 100 {
                    Err(format!("value {} exceeds maximum 100", value))
                } else {
                    Ok(())
                }
            }

            Self::Bounded { min, max } => {
                if value < *min || value > *max {
                    Err(format!("value {} not in range [{}, {}]", value, min, max))
                } else {
                    Ok(())
                }
            }

            Self::Enum { values, names: _ } => {
                if values.contains(&value) {
                    Ok(())
                } else {
                    Err(format!(
                        "value {} not in allowed values {:?}",
                        value, values
                    ))
                }
            }

            Self::EnumWithDisabled {
                values,
                disabled_indices,
                ..
            } => {
                if let Some(idx) = values.iter().position(|&v| v == value) {
                    if disabled_indices.contains(&idx) {
                        Err(format!("value {} is disabled", value))
                    } else {
                        Ok(())
                    }
                } else {
                    Err(format!(
                        "value {} not in allowed values {:?}",
                        value, values
                    ))
                }
            }

            Self::Boolean => {
                if value > 1 {
                    Err(format!("boolean value must be 0 or 1, got {}", value))
                } else {
                    Ok(())
                }
            }

            Self::Triple { .. } => Err("cannot validate single value for triple".to_string()),

            Self::String | Self::ChecksummedString => {
                Err("cannot validate numeric value for string type".to_string())
            }

            Self::Base208 | Self::Raw => Ok(()), // Accept any value
        }
    }

    /// Check if this spec represents a numeric type
    pub fn is_numeric(&self) -> bool {
        matches!(
            self,
            Self::Percentage
                | Self::Bounded { .. }
                | Self::Enum { .. }
                | Self::EnumWithDisabled { .. }
                | Self::Boolean
                | Self::Base208
        )
    }

    /// Check if this spec represents an enumeration
    pub fn is_enum(&self) -> bool {
        matches!(self, Self::Enum { .. } | Self::EnumWithDisabled { .. })
    }

    /// Check if this spec represents a string type
    pub fn is_string(&self) -> bool {
        matches!(self, Self::String | Self::ChecksummedString)
    }

    /// Check if this spec represents a composite type
    pub fn is_composite(&self) -> bool {
        matches!(self, Self::Triple { .. })
    }

    /// Get the minimum value if applicable
    pub fn min(&self) -> Option<u16> {
        match self {
            Self::Percentage => Some(0),
            Self::Bounded { min, .. } => Some(*min),
            Self::Boolean => Some(0),
            Self::Triple { min, .. } => Some(*min),
            _ => None,
        }
    }

    /// Get the maximum value if applicable
    pub fn max(&self) -> Option<u16> {
        match self {
            Self::Percentage => Some(100),
            Self::Bounded { max, .. } => Some(*max),
            Self::Boolean => Some(1),
            Self::Triple { max, .. } => Some(*max),
            _ => None,
        }
    }

    /// Get enum values if applicable
    pub fn enum_values(&self) -> Option<&'static [u16]> {
        match self {
            Self::Enum { values, .. } | Self::EnumWithDisabled { values, .. } => Some(values),
            _ => None,
        }
    }

    /// Get enum names if applicable
    pub fn enum_names(&self) -> Option<&'static [&'static str]> {
        match self {
            Self::Enum { names, .. } | Self::EnumWithDisabled { names, .. } => Some(names),
            _ => None,
        }
    }

    /// Get the name for an enum value
    pub fn enum_name(&self, value: u16) -> Option<&'static str> {
        match self {
            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => values
                .iter()
                .position(|&v| v == value)
                .and_then(|i| names.get(i).copied()),
            Self::Boolean => match value {
                0 => Some("Off"),
                1 => Some("On"),
                _ => None,
            },
            _ => None,
        }
    }

    /// Format a value for display
    pub fn format_value(&self, value: u16) -> String {
        match self {
            Self::Percentage => format!("{}%", value),
            Self::Boolean => if value != 0 { "On" } else { "Off" }.to_string(),
            Self::Enum { values, names } | Self::EnumWithDisabled { values, names, .. } => values
                .iter()
                .position(|&v| v == value)
                .and_then(|i| names.get(i))
                .map(|s| s.to_string())
                .unwrap_or_else(|| format!("Unknown({})", value)),
            _ => value.to_string(),
        }
    }

    /// Get the input kind for parsing user input
    pub fn input_kind(&self) -> InputKind {
        match self {
            Self::Boolean => InputKind::Boolean,
            Self::Percentage => InputKind::Percentage,
            _ => InputKind::Integer,
        }
    }

    /// Check if a specific enum index is disabled (for UI)
    pub fn is_index_disabled(&self, index: usize) -> bool {
        match self {
            Self::EnumWithDisabled {
                disabled_indices, ..
            } => disabled_indices.contains(&index),
            _ => false,
        }
    }

    /// Check if a specific enum value is disabled (for UI)
    pub fn is_value_disabled(&self, value: u16) -> bool {
        match self {
            Self::EnumWithDisabled {
                values,
                disabled_indices,
                ..
            } => values
                .iter()
                .position(|&v| v == value)
                .map(|idx| disabled_indices.contains(&idx))
                .unwrap_or(false),
            _ => false,
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn decode_percentage() {
        let spec = ValueSpec::Percentage;
        let result = spec.decode(b"075").unwrap();
        assert_eq!(result.as_u16(), Some(75));
    }

    #[test]
    fn decode_bounded() {
        let spec = ValueSpec::Bounded { min: 0, max: 5 };
        let result = spec.decode(b"003").unwrap();
        assert_eq!(result.as_u16(), Some(3));
    }

    #[test]
    fn decode_enum() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        let result = spec.decode(b"001").unwrap();
        assert_eq!(result.as_text(), "On");
    }

    #[test]
    fn decode_boolean() {
        let spec = ValueSpec::Boolean;

        let result = spec.decode(b"001").unwrap();
        assert!(matches!(result, AnyValue::Boolean(true)));

        let result = spec.decode(b"000").unwrap();
        assert!(matches!(result, AnyValue::Boolean(false)));
    }

    #[test]
    fn decode_string() {
        let spec = ValueSpec::String;
        let result = spec.decode(b"Hello\r\0").unwrap();
        assert_eq!(result.as_string(), Some("Hello"));
    }

    #[test]
    fn decode_checksummed() {
        let spec = ValueSpec::ChecksummedString;
        let result = spec.decode(b"hello\x14").unwrap();
        let cs = result.as_checksummed().unwrap();
        assert_eq!(cs.as_str(), "hello");
        assert!(cs.is_valid());
    }

    #[test]
    fn decode_triple() {
        let spec = ValueSpec::Triple { min: 0, max: 100 };
        let result = spec.decode(b"50,50,50").unwrap();
        let t = result.as_triple().unwrap();
        assert_eq!(t.components(), (50, 50, 50));
    }

    #[test]
    fn encode_u16() {
        assert_eq!(ValueSpec::Percentage.encode_u16(75), Some(b"075".to_vec()));
        assert_eq!(ValueSpec::Boolean.encode_u16(1), Some(b"001".to_vec()));
        assert_eq!(ValueSpec::Boolean.encode_u16(0), Some(b"000".to_vec()));
    }

    #[test]
    fn validate() {
        assert!(ValueSpec::Percentage.validate(50).is_ok());
        assert!(ValueSpec::Percentage.validate(101).is_err());

        assert!(ValueSpec::Boolean.validate(0).is_ok());
        assert!(ValueSpec::Boolean.validate(1).is_ok());
        assert!(ValueSpec::Boolean.validate(2).is_err());

        let spec = ValueSpec::Bounded { min: 10, max: 20 };
        assert!(spec.validate(15).is_ok());
        assert!(spec.validate(5).is_err());
        assert!(spec.validate(25).is_err());
    }

    #[test]
    fn min_max() {
        assert_eq!(ValueSpec::Percentage.min(), Some(0));
        assert_eq!(ValueSpec::Percentage.max(), Some(100));

        let spec = ValueSpec::Bounded { min: 10, max: 50 };
        assert_eq!(spec.min(), Some(10));
        assert_eq!(spec.max(), Some(50));

        assert_eq!(ValueSpec::String.min(), None);
        assert_eq!(ValueSpec::String.max(), None);
    }

    #[test]
    fn default_is_raw() {
        assert_eq!(ValueSpec::default(), ValueSpec::Raw);
    }

    // Additional tests for full coverage

    #[test]
    fn decode_base208() {
        let spec = ValueSpec::Base208;
        // Base208 encodes as bytes >= 0x30
        // Simple value: 0x30, 0x30, 0x31 = digits 0, 0, 1 = 1
        let result = spec.decode(&[0x30, 0x30, 0x31]);
        assert!(result.is_ok());
    }

    #[test]
    fn decode_base208_invalid_fallback() {
        let spec = ValueSpec::Base208;
        // Invalid base208 bytes (< 0x30) should fallback to Raw
        let result = spec.decode(&[0x10, 0x20]).unwrap();
        assert!(matches!(result, AnyValue::Raw(_)));
    }

    #[test]
    fn decode_raw() {
        let spec = ValueSpec::Raw;
        let result = spec.decode(b"\x01\x02\x03").unwrap();
        assert!(matches!(result, AnyValue::Raw(_)));
    }

    #[test]
    fn decode_enum_with_disabled() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::EnumWithDisabled {
            values: VALUES,
            names: NAMES,
            disabled_indices: &[2],
        };
        let result = spec.decode(b"001").unwrap();
        assert_eq!(result.as_text(), "On");
    }

    #[test]
    fn encode_u16_bounded() {
        let spec = ValueSpec::Bounded { min: 10, max: 100 };
        assert!(spec.encode_u16(50).is_some());
    }

    #[test]
    fn encode_u16_enum() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        assert!(spec.encode_u16(1).is_some());
    }

    #[test]
    fn encode_u16_base208() {
        let spec = ValueSpec::Base208;
        assert!(spec.encode_u16(42).is_some());
    }

    #[test]
    fn encode_u16_triple_returns_none() {
        let spec = ValueSpec::Triple { min: 0, max: 100 };
        assert!(spec.encode_u16(50).is_none());
    }

    #[test]
    fn encode_u16_string_returns_none() {
        assert!(ValueSpec::String.encode_u16(1).is_none());
        assert!(ValueSpec::ChecksummedString.encode_u16(1).is_none());
    }

    #[test]
    fn encode_u16_raw_returns_none() {
        assert!(ValueSpec::Raw.encode_u16(1).is_none());
    }

    #[test]
    fn encode_value() {
        let spec = ValueSpec::Percentage;
        let value = AnyValue::Percentage(BoundedValue::percentage(75));
        assert!(spec.encode(&value).is_some());
    }

    #[test]
    fn validate_enum() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        assert!(spec.validate(1).is_ok());
        assert!(spec.validate(99).is_err());
    }

    #[test]
    fn validate_enum_with_disabled() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::EnumWithDisabled {
            values: VALUES,
            names: NAMES,
            disabled_indices: &[2],
        };
        assert!(spec.validate(1).is_ok());
        assert!(spec.validate(2).is_err()); // disabled
        assert!(spec.validate(99).is_err()); // not in values
    }

    #[test]
    fn validate_triple() {
        let spec = ValueSpec::Triple { min: 0, max: 100 };
        assert!(spec.validate(50).is_err()); // can't validate single value
    }

    #[test]
    fn validate_string() {
        assert!(ValueSpec::String.validate(1).is_err());
        assert!(ValueSpec::ChecksummedString.validate(1).is_err());
    }

    #[test]
    fn validate_base208() {
        assert!(ValueSpec::Base208.validate(1000).is_ok());
    }

    #[test]
    fn validate_raw() {
        assert!(ValueSpec::Raw.validate(999).is_ok());
    }

    #[test]
    fn is_numeric() {
        assert!(ValueSpec::Percentage.is_numeric());
        assert!(ValueSpec::Bounded { min: 0, max: 10 }.is_numeric());
        assert!(ValueSpec::Boolean.is_numeric());
        assert!(ValueSpec::Base208.is_numeric());
        assert!(!ValueSpec::String.is_numeric());
        assert!(!ValueSpec::Raw.is_numeric());
        assert!(!ValueSpec::Triple { min: 0, max: 100 }.is_numeric());
    }

    #[test]
    fn is_enum() {
        static VALUES: &[u16] = &[0, 1];
        static NAMES: &[&str] = &["A", "B"];
        assert!(
            ValueSpec::Enum {
                values: VALUES,
                names: NAMES
            }
            .is_enum()
        );
        assert!(
            ValueSpec::EnumWithDisabled {
                values: VALUES,
                names: NAMES,
                disabled_indices: &[]
            }
            .is_enum()
        );
        assert!(!ValueSpec::Percentage.is_enum());
    }

    #[test]
    fn is_string() {
        assert!(ValueSpec::String.is_string());
        assert!(ValueSpec::ChecksummedString.is_string());
        assert!(!ValueSpec::Percentage.is_string());
    }

    #[test]
    fn is_composite() {
        assert!(ValueSpec::Triple { min: 0, max: 100 }.is_composite());
        assert!(!ValueSpec::Percentage.is_composite());
    }

    #[test]
    fn min_max_boolean() {
        assert_eq!(ValueSpec::Boolean.min(), Some(0));
        assert_eq!(ValueSpec::Boolean.max(), Some(1));
    }

    #[test]
    fn min_max_triple() {
        let spec = ValueSpec::Triple { min: 10, max: 90 };
        assert_eq!(spec.min(), Some(10));
        assert_eq!(spec.max(), Some(90));
    }

    #[test]
    fn enum_values_and_names() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        assert_eq!(spec.enum_values(), Some(VALUES));
        assert_eq!(spec.enum_names(), Some(NAMES));
        assert!(ValueSpec::Percentage.enum_values().is_none());
        assert!(ValueSpec::Percentage.enum_names().is_none());
    }

    #[test]
    fn enum_name() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        assert_eq!(spec.enum_name(1), Some("On"));
        assert_eq!(spec.enum_name(99), None);

        // Boolean has special names
        assert_eq!(ValueSpec::Boolean.enum_name(0), Some("Off"));
        assert_eq!(ValueSpec::Boolean.enum_name(1), Some("On"));
        assert_eq!(ValueSpec::Boolean.enum_name(2), None);

        // Other specs return None
        assert_eq!(ValueSpec::Percentage.enum_name(50), None);
    }

    #[test]
    fn format_value() {
        assert_eq!(ValueSpec::Percentage.format_value(50), "50%");
        assert_eq!(ValueSpec::Boolean.format_value(1), "On");
        assert_eq!(ValueSpec::Boolean.format_value(0), "Off");

        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        assert_eq!(spec.format_value(2), "Auto");
        assert_eq!(spec.format_value(99), "Unknown(99)");

        assert_eq!(
            ValueSpec::Bounded { min: 0, max: 100 }.format_value(42),
            "42"
        );
    }

    #[test]
    fn input_kind() {
        assert!(matches!(
            ValueSpec::Boolean.input_kind(),
            InputKind::Boolean
        ));
        assert!(matches!(
            ValueSpec::Percentage.input_kind(),
            InputKind::Percentage
        ));
        assert!(matches!(
            ValueSpec::Bounded { min: 0, max: 10 }.input_kind(),
            InputKind::Integer
        ));
    }

    #[test]
    fn is_index_disabled() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::EnumWithDisabled {
            values: VALUES,
            names: NAMES,
            disabled_indices: &[2],
        };
        assert!(!spec.is_index_disabled(0));
        assert!(!spec.is_index_disabled(1));
        assert!(spec.is_index_disabled(2));

        // Non-disabled enum returns false
        let spec = ValueSpec::Enum {
            values: VALUES,
            names: NAMES,
        };
        assert!(!spec.is_index_disabled(2));
    }

    #[test]
    fn is_value_disabled() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let spec = ValueSpec::EnumWithDisabled {
            values: VALUES,
            names: NAMES,
            disabled_indices: &[2],
        };
        assert!(!spec.is_value_disabled(0));
        assert!(!spec.is_value_disabled(1));
        assert!(spec.is_value_disabled(2));
        assert!(!spec.is_value_disabled(99)); // not in values

        // Non-disabled enum returns false
        assert!(!ValueSpec::Percentage.is_value_disabled(50));
    }
}
