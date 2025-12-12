//! Triple value rendering for GUI

use dioxus::prelude::*;
use msi_core::values::Triple;

/// Format a triple for display
///
/// Shows: "50, 50, 50"
pub fn format_triple(t: &Triple) -> String {
    let (a, b, c) = t.components();
    format!("{}, {}, {}", a, b, c)
}

/// Render a triple as a Dioxus element
///
/// Displays the three values with subtle separators and optional color coding.
#[allow(dead_code)] // Available for future rich rendering
pub fn render_triple(t: &Triple) -> Element {
    let (a, b, c) = t.components();

    rsx! {
        div { class: "flex items-center gap-1 font-mono",
            // Red component
            span {
                class: "text-red-600 dark:text-red-400",
                "{a}"
            }
            span { class: "text-gray-400", "," }
            // Green component
            span {
                class: "text-green-600 dark:text-green-400",
                "{b}"
            }
            span { class: "text-gray-400", "," }
            // Blue component
            span {
                class: "text-blue-600 dark:text-blue-400",
                "{c}"
            }
        }
    }
}

