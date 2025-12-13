//! Feature value types for CLI/API input parsing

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
    fn test_value_parse_percentage_invalid_format() {
        // Non-numeric percentage should fail
        let err = FeatureValue::parse("abc%", ValueHint::Percentage).unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ParseError(_)));

        // Non-numeric without %
        let err2 = FeatureValue::parse("xyz", ValueHint::Percentage).unwrap_err();
        assert!(matches!(err2, crate::error::MonitorError::ParseError(_)));
    }
}
