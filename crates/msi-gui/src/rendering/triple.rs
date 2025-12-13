//! Triple value rendering for GUI

use msi_core::features::values::Triple;

/// Format a triple for display
///
/// Shows: "50, 50, 50"
pub fn format_triple(t: &Triple) -> String {
    let (a, b, c) = t.components();
    format!("{}, {}, {}", a, b, c)
}
