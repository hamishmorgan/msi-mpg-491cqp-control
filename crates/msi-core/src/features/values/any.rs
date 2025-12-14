//! Type-erased value wrapper

use super::{BoundedValue, ChecksummedString, EnumValue, RawBytes, Triple};
use crate::protocol::{ProtocolValue, WireEncoding};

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
            Self::Checksummed(v) => v.as_text().to_string(),
            Self::Triple(v) => v.as_text(),
            Self::Raw(v) => v.as_text(),
        }
    }

    /// Get numeric representation if applicable
    pub fn as_number(&self) -> Option<i64> {
        match self {
            Self::Percentage(v) | Self::Bounded(v) => Some(v.value() as i64),
            Self::Enum(v) => Some(v.value() as i64),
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
        let mut buf = [0u8; 64];
        let result = match self {
            Self::Percentage(v) | Self::Bounded(v) => {
                WireEncoding::Decimal.encode(&ProtocolValue::Integer(v.value()), &mut buf)
            }
            Self::Enum(v) => {
                WireEncoding::Decimal.encode(&ProtocolValue::Integer(v.value()), &mut buf)
            }
            Self::Boolean(v) => {
                let val = if *v { 1 } else { 0 };
                WireEncoding::Decimal.encode(&ProtocolValue::Integer(val), &mut buf)
            }
            Self::String(v) => {
                let bytes = v.as_bytes();
                if bytes.len() <= buf.len() {
                    buf[..bytes.len()].copy_from_slice(bytes);
                    Ok(bytes.len())
                } else {
                    return v.as_bytes().to_vec();
                }
            }
            Self::Checksummed(v) => {
                let content = crate::protocol::ByteBuffer::new(v.as_text().as_bytes());
                WireEncoding::ChecksummedString.encode(&ProtocolValue::String(content), &mut buf)
            }
            Self::Triple(v) => {
                let (a, b, c) = v.components();
                WireEncoding::Triple.encode(&ProtocolValue::Triple([a, b, c]), &mut buf)
            }
            Self::Raw(v) => {
                // Raw passthrough
                return v.bytes().to_vec();
            }
        };

        match result {
            Ok(len) => buf[..len].to_vec(),
            Err(_) => Vec::new(),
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

    // Additional tests for full coverage

    #[test]
    fn as_text_bounded() {
        let v = AnyValue::Bounded(BoundedValue::new(42, 0, 100).unwrap());
        assert_eq!(v.as_text(), "42");
    }

    #[test]
    fn as_text_enum() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let e = EnumValue::new(1, VALUES, NAMES).unwrap();
        let v = AnyValue::Enum(e);
        assert_eq!(v.as_text(), "On");
    }

    #[test]
    fn as_text_checksummed() {
        let cs = ChecksummedString::from_content("hello".to_string());
        let v = AnyValue::Checksummed(cs);
        assert_eq!(v.as_text(), "hello");
    }

    #[test]
    fn as_text_triple() {
        let t = Triple::new(50, 60, 70, 0, 100).unwrap();
        let v = AnyValue::Triple(t);
        // Triple displays components separated by commas
        let text = v.as_text();
        assert!(text.contains("50") && text.contains("60") && text.contains("70"));
    }

    #[test]
    fn as_text_raw() {
        let r = RawBytes::new(vec![0x41, 0x42, 0x43]);
        let v = AnyValue::Raw(r);
        // RawBytes displays in some format - just check it's not empty
        assert!(!v.as_text().is_empty());
    }

    #[test]
    fn as_number_bounded() {
        let v = AnyValue::Bounded(BoundedValue::new(42, 0, 100).unwrap());
        assert_eq!(v.as_number(), Some(42));
    }

    #[test]
    fn as_number_enum() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let e = EnumValue::new(1, VALUES, NAMES).unwrap();
        let v = AnyValue::Enum(e);
        assert_eq!(v.as_number(), Some(1));
    }

    #[test]
    fn as_number_none_for_checksummed() {
        let cs = ChecksummedString::from_content("hello".to_string());
        let v = AnyValue::Checksummed(cs);
        assert_eq!(v.as_number(), None);
    }

    #[test]
    fn as_number_none_for_triple() {
        let t = Triple::new(50, 60, 70, 0, 100).unwrap();
        let v = AnyValue::Triple(t);
        assert_eq!(v.as_number(), None);
    }

    #[test]
    fn as_number_none_for_raw() {
        let r = RawBytes::new(vec![0x41]);
        let v = AnyValue::Raw(r);
        assert_eq!(v.as_number(), None);
    }

    #[test]
    fn as_checksummed() {
        let cs = ChecksummedString::from_content("hello".to_string());
        let v = AnyValue::Checksummed(cs.clone());
        assert!(v.as_checksummed().is_some());

        let v = AnyValue::percentage(50);
        assert!(v.as_checksummed().is_none());
    }

    #[test]
    fn as_triple() {
        let t = Triple::new(50, 60, 70, 0, 100).unwrap();
        let v = AnyValue::Triple(t);
        assert!(v.as_triple().is_some());

        let v = AnyValue::percentage(50);
        assert!(v.as_triple().is_none());
    }

    #[test]
    fn as_raw() {
        let r = RawBytes::new(vec![0x41]);
        let v = AnyValue::Raw(r);
        assert!(v.as_raw().is_some());

        let v = AnyValue::percentage(50);
        assert!(v.as_raw().is_none());
    }

    #[test]
    fn is_numeric() {
        assert!(AnyValue::percentage(50).is_numeric());
        assert!(AnyValue::Bounded(BoundedValue::new(5, 0, 10).unwrap()).is_numeric());
        assert!(AnyValue::Boolean(true).is_numeric());

        static VALUES: &[u16] = &[0, 1];
        static NAMES: &[&str] = &["A", "B"];
        let e = EnumValue::new(0, VALUES, NAMES).unwrap();
        assert!(AnyValue::Enum(e).is_numeric());

        assert!(!AnyValue::String("test".to_string()).is_numeric());
        assert!(
            !AnyValue::Checksummed(ChecksummedString::from_content("x".to_string())).is_numeric()
        );
        assert!(!AnyValue::Triple(Triple::new(1, 2, 3, 0, 10).unwrap()).is_numeric());
        assert!(!AnyValue::Raw(RawBytes::new(vec![1])).is_numeric());
    }

    #[test]
    fn is_string() {
        assert!(AnyValue::String("test".to_string()).is_string());
        assert!(
            AnyValue::Checksummed(ChecksummedString::from_content("x".to_string())).is_string()
        );

        assert!(!AnyValue::percentage(50).is_string());
        assert!(!AnyValue::Boolean(true).is_string());
    }

    #[test]
    fn to_wire_enum() {
        static VALUES: &[u16] = &[0, 1, 2];
        static NAMES: &[&str] = &["Off", "On", "Auto"];
        let e = EnumValue::new(1, VALUES, NAMES).unwrap();
        let v = AnyValue::Enum(e);
        assert_eq!(v.to_wire(), b"001");
    }

    #[test]
    fn to_wire_string() {
        let v = AnyValue::String("ABC".to_string());
        assert_eq!(v.to_wire(), b"ABC");
    }

    #[test]
    fn to_wire_checksummed() {
        let cs = ChecksummedString::from_content("hi".to_string());
        let v = AnyValue::Checksummed(cs);
        let wire = v.to_wire();
        assert!(wire.starts_with(b"hi"));
    }

    #[test]
    fn to_wire_triple() {
        let t = Triple::new(50, 60, 70, 0, 100).unwrap();
        let v = AnyValue::Triple(t);
        // Just verify we get bytes back containing the values
        let wire = v.to_wire();
        assert!(!wire.is_empty());
    }

    #[test]
    fn to_wire_raw() {
        let r = RawBytes::new(vec![0xAB, 0xCD]);
        let v = AnyValue::Raw(r);
        assert_eq!(v.to_wire(), vec![0xAB, 0xCD]);
    }

    #[test]
    fn from_enum_value() {
        static VALUES: &[u16] = &[0, 1];
        static NAMES: &[&str] = &["A", "B"];
        let e = EnumValue::new(0, VALUES, NAMES).unwrap();
        let v: AnyValue = e.into();
        assert!(matches!(v, AnyValue::Enum(_)));
    }

    #[test]
    fn from_checksummed_string() {
        let cs = ChecksummedString::from_content("test".to_string());
        let v: AnyValue = cs.into();
        assert!(matches!(v, AnyValue::Checksummed(_)));
    }

    #[test]
    fn from_triple() {
        let t = Triple::new(10, 20, 30, 0, 100).unwrap();
        let v: AnyValue = t.into();
        assert!(matches!(v, AnyValue::Triple(_)));
    }

    #[test]
    fn from_raw_bytes() {
        let r = RawBytes::new(vec![1, 2, 3]);
        let v: AnyValue = r.into();
        assert!(matches!(v, AnyValue::Raw(_)));
    }

    #[test]
    fn eq_and_clone() {
        let v1 = AnyValue::percentage(50);
        let v2 = v1.clone();
        assert_eq!(v1, v2);

        let v3 = AnyValue::percentage(60);
        assert_ne!(v1, v3);
    }

    #[test]
    fn debug_impl() {
        let v = AnyValue::percentage(50);
        let debug = format!("{:?}", v);
        assert!(debug.contains("Percentage"));
    }
}
