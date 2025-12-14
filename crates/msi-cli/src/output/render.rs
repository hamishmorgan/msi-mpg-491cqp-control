//! Value rendering for CLI output
//!
//! This module provides CLI-specific formatting for each value type.
//! The core library provides basic text representation via `as_text()`,
//! but the CLI can render values with ANSI colors, checkmarks, etc.

use msi_core::features::values::AnyValue;
#[allow(deprecated)]
use msi_core::features::values::WireCodec;

/// Format an AnyValue for CLI display
///
/// Uses ANSI colors for rich terminal output when supported.
#[allow(deprecated)]
pub fn format_value(value: &AnyValue) -> String {
    match value {
        AnyValue::Percentage(p) => format!("{}%", p.value()),
        AnyValue::Bounded(b) => format!("{}", b.value()),
        AnyValue::Enum(e) => e.as_text(),
        AnyValue::Boolean(b) => if *b { "On" } else { "Off" }.to_string(),
        AnyValue::String(s) => s.clone(),
        AnyValue::Checksummed(cs) => format_checksummed(cs),
        AnyValue::Triple(t) => format_triple(t),
        AnyValue::Raw(r) => r.as_text(),
    }
}

/// Format a ChecksummedString for CLI display
///
/// Shows the string with a checksum status indicator (✓ or ✗)
fn format_checksummed(cs: &msi_core::features::values::ChecksummedString) -> String {
    let status = if cs.is_valid() { "✓" } else { "✗" };
    format!(
        "{} [chk: {} {}]",
        cs.as_str(),
        cs.received_checksum(),
        status
    )
}

/// Format a Triple for CLI display
///
/// Shows the three values separated by commas
fn format_triple(t: &msi_core::features::values::Triple) -> String {
    let (a, b, c) = t.components();
    format!("{}, {}, {}", a, b, c)
}

/// Format an AnyValue for JSON output
#[allow(deprecated)]
pub fn format_value_for_json(value: &AnyValue) -> serde_json::Value {
    use serde_json::json;

    match value {
        AnyValue::Percentage(p) => json!(p.value()),
        AnyValue::Bounded(b) => json!(b.value()),
        AnyValue::Enum(e) => json!({
            "value": e.value(),
            "name": e.as_text()
        }),
        AnyValue::Boolean(b) => json!(*b),
        AnyValue::String(s) => json!(s),
        AnyValue::Checksummed(cs) => json!({
            "value": cs.as_str(),
            "checksum": cs.received_checksum(),
            "valid": cs.is_valid()
        }),
        AnyValue::Triple(t) => {
            let (a, b, c) = t.components();
            json!([a, b, c])
        }
        AnyValue::Raw(r) => json!(r.as_text()),
    }
}
