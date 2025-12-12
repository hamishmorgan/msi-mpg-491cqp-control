//! Checksummed string rendering for GUI

use dioxus::prelude::*;
use msi_core::values::ChecksummedString;

/// Format a checksummed string for display
///
/// Shows: "FA8T034100037 [chk: 213 ✓]" or "FA8T034100037 [chk: 255 ✗]"
pub fn format_checksummed(cs: &ChecksummedString) -> String {
    let status = if cs.is_valid() { "✓" } else { "✗" };
    format!(
        "{} [chk: {} {}]",
        cs.as_str(),
        cs.received_checksum(),
        status
    )
}

/// Render a checksummed string as a Dioxus element
///
/// Displays the string content with a colored badge showing checksum status.
#[allow(dead_code)] // Available for future rich rendering
pub fn render_checksummed(cs: &ChecksummedString) -> Element {
    let content = cs.as_str().to_string();
    let checksum = cs.received_checksum();
    let is_valid = cs.is_valid();

    let badge_class = if is_valid {
        "bg-green-100 text-green-700 dark:bg-green-900 dark:text-green-300"
    } else {
        "bg-red-100 text-red-700 dark:bg-red-900 dark:text-red-300"
    };

    let icon = if is_valid { "✓" } else { "✗" };

    rsx! {
        div { class: "flex items-center gap-2 font-mono",
            span { "{content}" }
            span {
                class: "text-xs px-1.5 py-0.5 rounded {badge_class}",
                "chk: {checksum} {icon}"
            }
        }
    }
}

