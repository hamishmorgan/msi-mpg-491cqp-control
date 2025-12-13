//! Parsed input types for CLI/API
//!
//! This module provides types for parsing user input from CLI or API.
//! These are distinct from wire-encoded values (`values::AnyValue`).

use crate::error::{MonitorError, Result};

/// Kind of input expected for parsing
#[derive(Debug, Copy, Clone, PartialEq)]
pub enum InputKind {
    /// Boolean: on/off, true/false, yes/no, 1/0
    Boolean,
    /// Integer: any u16 value
    Integer,
    /// Percentage: 0-100, accepts trailing %
    Percentage,
}

/// Parsed user input value
///
/// Represents a value parsed from CLI or API input. This is used for
/// setting feature values, not for wire encoding (use `AnyValue` for that).
#[derive(Debug, Clone, PartialEq)]
pub enum ParsedInput {
    /// Integer value
    Integer(u16),
    /// Boolean value (0 or 1 on wire)
    Boolean(bool),
    /// String value (for read-only features like version)
    String(String),
}

impl ParsedInput {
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

    /// Create from u16 based on input kind
    pub fn from_u16(value: u16, kind: InputKind) -> Self {
        match kind {
            InputKind::Boolean => Self::Boolean(value != 0),
            InputKind::Integer | InputKind::Percentage => Self::Integer(value),
        }
    }

    /// Parse from string (for CLI input)
    pub fn parse(s: &str, kind: InputKind) -> Result<Self> {
        match kind {
            InputKind::Boolean => match s.to_lowercase().as_str() {
                "true" | "on" | "yes" | "1" => Ok(Self::Boolean(true)),
                "false" | "off" | "no" | "0" => Ok(Self::Boolean(false)),
                _ => Err(MonitorError::ParseError(format!("Invalid boolean: {}", s))),
            },
            InputKind::Integer => {
                let v = s
                    .parse::<u16>()
                    .map_err(|e| MonitorError::ParseError(format!("Invalid integer: {}", e)))?;
                Ok(Self::Integer(v))
            }
            InputKind::Percentage => {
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

impl std::fmt::Display for ParsedInput {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Integer(v) => write!(f, "{}", v),
            Self::Boolean(b) => write!(f, "{}", if *b { "on" } else { "off" }),
            Self::String(s) => write!(f, "{}", s),
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_to_u16() {
        assert_eq!(ParsedInput::Integer(42).to_u16().unwrap(), 42);
        assert_eq!(ParsedInput::Boolean(true).to_u16().unwrap(), 1);
        assert_eq!(ParsedInput::Boolean(false).to_u16().unwrap(), 0);
        assert!(ParsedInput::String("test".into()).to_u16().is_err());
    }

    #[test]
    fn test_parse_boolean() {
        assert_eq!(
            ParsedInput::parse("true", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(true)
        );
        assert_eq!(
            ParsedInput::parse("yes", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(true)
        );
        assert_eq!(
            ParsedInput::parse("on", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(true)
        );
        assert_eq!(
            ParsedInput::parse("1", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(true)
        );

        assert_eq!(
            ParsedInput::parse("false", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(false)
        );
        assert_eq!(
            ParsedInput::parse("no", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(false)
        );
        assert_eq!(
            ParsedInput::parse("off", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(false)
        );
        assert_eq!(
            ParsedInput::parse("0", InputKind::Boolean).unwrap(),
            ParsedInput::Boolean(false)
        );
    }

    #[test]
    fn test_parse_integer() {
        assert_eq!(
            ParsedInput::parse("42", InputKind::Integer).unwrap(),
            ParsedInput::Integer(42)
        );
        assert!(ParsedInput::parse("abc", InputKind::Integer).is_err());
    }

    #[test]
    fn test_parse_percentage() {
        assert_eq!(
            ParsedInput::parse("50", InputKind::Percentage).unwrap(),
            ParsedInput::Integer(50)
        );
        assert_eq!(
            ParsedInput::parse("50%", InputKind::Percentage).unwrap(),
            ParsedInput::Integer(50)
        );
        assert!(ParsedInput::parse("150", InputKind::Percentage).is_err());
    }

    #[test]
    fn test_display() {
        assert_eq!(format!("{}", ParsedInput::Integer(42)), "42");
        assert_eq!(format!("{}", ParsedInput::Boolean(true)), "on");
        assert_eq!(format!("{}", ParsedInput::Boolean(false)), "off");
        assert_eq!(format!("{}", ParsedInput::String("test".into())), "test");
    }

    #[test]
    fn test_from_u16() {
        assert_eq!(
            ParsedInput::from_u16(1, InputKind::Boolean),
            ParsedInput::Boolean(true)
        );
        assert_eq!(
            ParsedInput::from_u16(0, InputKind::Boolean),
            ParsedInput::Boolean(false)
        );
        assert_eq!(
            ParsedInput::from_u16(42, InputKind::Integer),
            ParsedInput::Integer(42)
        );
        assert_eq!(
            ParsedInput::from_u16(75, InputKind::Percentage),
            ParsedInput::Integer(75)
        );
    }

    #[test]
    fn test_parse_boolean_invalid() {
        let err = ParsedInput::parse("maybe", InputKind::Boolean).unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ParseError(_)));
    }

    #[test]
    fn test_parse_percentage_invalid_format() {
        // Non-numeric percentage should fail
        let err = ParsedInput::parse("abc%", InputKind::Percentage).unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ParseError(_)));

        // Non-numeric without %
        let err2 = ParsedInput::parse("xyz", InputKind::Percentage).unwrap_err();
        assert!(matches!(err2, crate::error::MonitorError::ParseError(_)));
    }
}
