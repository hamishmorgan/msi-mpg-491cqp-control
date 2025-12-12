//! Value rendering for the GUI
//!
//! This module provides GUI-specific rendering for each value type.
//! The core library provides basic text representation via `as_text()`,
//! but the GUI can render values with richer formatting, icons, and colors.

pub mod checksummed;
pub mod triple;

use dioxus::prelude::*;
use msi_core::values::{AnyValue, Value};

/// Render any value as a formatted string for the GUI
///
/// This is the main entry point for value display in the GUI.
/// Returns a formatted string suitable for display in read-only contexts.
#[allow(dead_code)] // Available for future rich rendering
pub fn format_value(value: &AnyValue) -> String {
    match value {
        AnyValue::Percentage(p) => format!("{}%", p.value()),
        AnyValue::Bounded(b) => b.value().to_string(),
        AnyValue::Enum(e) => e.as_text(),
        AnyValue::Boolean(b) => if *b { "On" } else { "Off" }.to_string(),
        AnyValue::String(s) => s.clone(),
        AnyValue::Checksummed(cs) => checksummed::format_checksummed(cs),
        AnyValue::Triple(t) => triple::format_triple(t),
        AnyValue::Raw(r) => r.as_text(),
    }
}

/// Render a value as a Dioxus element (for rich display)
///
/// Use this when you need interactive or styled rendering.
#[allow(dead_code)] // Available for future rich rendering
pub fn render_value(value: &AnyValue) -> Element {
    match value {
        AnyValue::Checksummed(cs) => checksummed::render_checksummed(cs),
        AnyValue::Triple(t) => triple::render_triple(t),
        _ => {
            let text = format_value(value);
            rsx! { span { class: "font-mono", "{text}" } }
        }
    }
}

