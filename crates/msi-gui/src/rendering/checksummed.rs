//! Checksummed string rendering for GUI

use msi_core::features::values::ChecksummedString;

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
