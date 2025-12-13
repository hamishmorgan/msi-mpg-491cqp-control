//! Type-erased value wrapper

use super::{BoundedValue, ChecksummedString, EnumValue, RawBytes, Triple, WireCodec};

/// Type-erased value for dynamic dispatch at API boundaries.
///
/// This enum wraps all concrete value types, allowing the registry
/// and monitor API to work with values without knowing their specific types.
///
/// Each variant delegates to its inner type's methods.
#[derive(Debug, Clone, PartialEq)]
pub enum AnyValue {
    /// Percentage 0-100 (displays with % suffix)
    Percentage(BoundedValue),
    /// Bounded integer with range (no special display)
    Bounded(BoundedValue),
    /// Named enumeration
    Enum(EnumValue),
    /// Boolean on/off
    Boolean(bool),
    /// Plain string
    String(String),
    /// Checksummed string with validation
    Checksummed(ChecksummedString),
    /// Triple (RGB-style)
    Triple(Triple),
    /// Raw bytes (fallback)
    Raw(RawBytes),
}

impl AnyValue {
    /// Get the simple text representation (delegates to inner type)
    pub fn as_text(&self) -> String {
        match self {
            Self::Percentage(v) => format!("{}%", v.value()),
            Self::Bounded(v) => v.as_text(),
            Self::Enum(v) => v.as_text(),
            Self::Boolean(v) => if *v { "On" } else { "Off" }.to_string(),
            Self::String(v) => v.clone(),
            Self::Checksummed(v) => v.as_text(),
            Self::Triple(v) => v.as_text(),
            Self::Raw(v) => v.as_text(),
        }
    }

    /// Get numeric representation if applicable
    pub fn as_number(&self) -> Option<i64> {
        match self {
            Self::Percentage(v) | Self::Bounded(v) => v.as_number(),
            Self::Enum(v) => v.as_number(),
            Self::Boolean(v) => Some(if *v { 1 } else { 0 }),
            Self::String(_) => None,
            Self::Checksummed(_) => None,
            Self::Triple(_) => None,
            Self::Raw(_) => None,
        }
    }

    /// Get as u16 if possible
    pub fn as_u16(&self) -> Option<u16> {
        self.as_number()
            .filter(|&n| n >= 0 && n <= u16::MAX as i64)
            .map(|n| n as u16)
    }

    /// Get as string content if this is a string type
    pub fn as_string(&self) -> Option<&str> {
        match self {
            Self::String(s) => Some(s.as_str()),
            Self::Checksummed(cs) => Some(cs.as_str()),
            _ => None,
        }
    }

    /// Get as checksummed string if applicable
    pub fn as_checksummed(&self) -> Option<&ChecksummedString> {
        match self {
            Self::Checksummed(cs) => Some(cs),
            _ => None,
        }
    }

    /// Get as triple if applicable
    pub fn as_triple(&self) -> Option<&Triple> {
        match self {
            Self::Triple(t) => Some(t),
            _ => None,
        }
    }

    /// Get as raw bytes if applicable
    pub fn as_raw(&self) -> Option<&RawBytes> {
        match self {
            Self::Raw(r) => Some(r),
            _ => None,
        }
    }

    /// Check if this is a numeric type
    pub fn is_numeric(&self) -> bool {
        matches!(
            self,
            Self::Percentage(_) | Self::Bounded(_) | Self::Enum(_) | Self::Boolean(_)
        )
    }

    /// Check if this is a string type
    pub fn is_string(&self) -> bool {
        matches!(self, Self::String(_) | Self::Checksummed(_))
    }

    /// Encode to wire bytes
    pub fn to_wire(&self) -> Vec<u8> {
        match self {
            Self::Percentage(v) | Self::Bounded(v) => v.to_wire(),
            Self::Enum(v) => v.to_wire(),
            Self::Boolean(v) => format!("{:03}", if *v { 1 } else { 0 }).into_bytes(),
            Self::String(v) => v.as_bytes().to_vec(),
            Self::Checksummed(v) => v.to_wire(),
            Self::Triple(v) => v.to_wire(),
            Self::Raw(v) => v.to_wire(),
        }
    }

    /// Create a percentage value (0-100)
    pub fn percentage(value: u8) -> Self {
        Self::Percentage(BoundedValue::percentage(value))
    }
}

// Convenience From impls
impl From<BoundedValue> for AnyValue {
    fn from(v: BoundedValue) -> Self {
        // Use Percentage variant if this is a 0-100 range
        if v.is_percentage() {
            Self::Percentage(v)
        } else {
            Self::Bounded(v)
        }
    }
}

impl From<EnumValue> for AnyValue {
    fn from(v: EnumValue) -> Self {
        Self::Enum(v)
    }
}

impl From<bool> for AnyValue {
    fn from(v: bool) -> Self {
        Self::Boolean(v)
    }
}

impl From<String> for AnyValue {
    fn from(v: String) -> Self {
        Self::String(v)
    }
}

impl From<ChecksummedString> for AnyValue {
    fn from(v: ChecksummedString) -> Self {
        Self::Checksummed(v)
    }
}

impl From<Triple> for AnyValue {
    fn from(v: Triple) -> Self {
        Self::Triple(v)
    }
}

impl From<RawBytes> for AnyValue {
    fn from(v: RawBytes) -> Self {
        Self::Raw(v)
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn as_text_delegates() {
        let v = AnyValue::percentage(75);
        assert_eq!(v.as_text(), "75%");

        let v = AnyValue::Boolean(true);
        assert_eq!(v.as_text(), "On");

        let v = AnyValue::String("hello".to_string());
        assert_eq!(v.as_text(), "hello");
    }

    #[test]
    fn as_number() {
        let v = AnyValue::percentage(75);
        assert_eq!(v.as_number(), Some(75));

        let v = AnyValue::Boolean(true);
        assert_eq!(v.as_number(), Some(1));

        let v = AnyValue::String("hello".to_string());
        assert_eq!(v.as_number(), None);
    }

    #[test]
    fn as_u16() {
        let v = AnyValue::percentage(75);
        assert_eq!(v.as_u16(), Some(75));
    }

    #[test]
    fn as_string() {
        let v = AnyValue::String("test".to_string());
        assert_eq!(v.as_string(), Some("test"));

        let v = AnyValue::Checksummed(ChecksummedString::from_content("test".to_string()));
        assert_eq!(v.as_string(), Some("test"));

        let v = AnyValue::percentage(75);
        assert_eq!(v.as_string(), None);
    }

    #[test]
    fn from_impls() {
        let _: AnyValue = BoundedValue::percentage(50).into();
        let _: AnyValue = true.into();
        let _: AnyValue = "test".to_string().into();
    }

    #[test]
    fn to_wire() {
        let v = AnyValue::percentage(75);
        assert_eq!(v.to_wire(), b"075");

        let v = AnyValue::Boolean(true);
        assert_eq!(v.to_wire(), b"001");

        let v = AnyValue::Boolean(false);
        assert_eq!(v.to_wire(), b"000");
    }

    #[test]
    fn bounded_auto_detects_percentage() {
        // 0-100 range should become Percentage variant
        let v: AnyValue = BoundedValue::new(75, 0, 100).unwrap().into();
        assert!(matches!(v, AnyValue::Percentage(_)));
        assert_eq!(v.as_text(), "75%");

        // Other ranges should become Bounded variant
        let v: AnyValue = BoundedValue::new(3, 0, 5).unwrap().into();
        assert!(matches!(v, AnyValue::Bounded(_)));
        assert_eq!(v.as_text(), "3");
    }
}
