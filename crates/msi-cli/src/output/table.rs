//! Table formatting utilities

use comfy_table::{Cell, Color};
use msi_core::features::ValueSpec;

/// Format a ValueSpec as a constraint string for display
fn format_spec(spec: &ValueSpec) -> String {
    match spec {
        ValueSpec::Percentage => "0..100".to_string(),
        ValueSpec::Bounded { min, max } => format!("{}..{}", min, max),
        ValueSpec::Enum { values, names } | ValueSpec::EnumWithDisabled { values, names, .. } => {
            let pairs: Vec<String> = values
                .iter()
                .zip(names.iter())
                .map(|(v, n)| format!("{}={}", v, n))
                .collect();
            let joined = pairs.join(", ");
            if joined.len() > 60 {
                format!("{}...", &joined[..57])
            } else {
                joined
            }
        }
        ValueSpec::Boolean => "0=off, 1=on".to_string(),
        ValueSpec::Raw | ValueSpec::Base208 => "any".to_string(),
        ValueSpec::String | ValueSpec::ChecksummedString => "(string)".to_string(),
        ValueSpec::Triple { min, max } => format!("triple {}..{}", min, max),
    }
}

/// Display a composite feature group with sub-features
pub fn display_composite_group(
    table: &mut comfy_table::Table,
    group: &msi_core::features::FeatureGroup,
    monitor: Option<&msi_core::MonitorSession>,
    no_color: bool,
) {
    // Add group header row
    let group_header = if no_color {
        Cell::new(format!("┌─ {} ─┐", group.display_name))
    } else {
        Cell::new(format!("┌─ {} ─┐", group.display_name)).fg(Color::Cyan)
    };
    table.add_row(vec![
        group_header,
        Cell::new(""),
        Cell::new(""),
        Cell::new(group.description),
    ]);

    // Display each sub-feature
    for sub_feature in &group.sub_features {
        // Get current value
        let (current_val, value_color) = if let Some(mon) = monitor {
            match mon.get_sub_feature(sub_feature) {
                Ok(val) => {
                    let text = if let Some(name) = sub_feature.spec.enum_name(val) {
                        format!("{} ({})", val, name)
                    } else {
                        format!("{}", val)
                    };
                    (text, Some(Color::Green))
                }
                Err(_) => ("N/A".to_string(), Some(Color::DarkYellow)),
            }
        } else {
            ("N/A".to_string(), Some(Color::Grey))
        };

        // Format constraint from spec
        let constraint_str = format_spec(&sub_feature.spec);

        // Create cells with indentation
        // If enabled_when is not Always, it's a dependent sub-feature
        let is_dependent = !matches!(
            sub_feature.enabled_when,
            msi_core::features::EnableCondition::Always
        );
        let name_prefix = if is_dependent {
            "  ├─ "
        } else {
            "  ┌─ "
        };
        let name_cell = if no_color {
            Cell::new(format!("{}{}", name_prefix, sub_feature.display_name))
        } else {
            Cell::new(format!("{}{}", name_prefix, sub_feature.display_name)).fg(if is_dependent {
                Color::DarkCyan
            } else {
                Color::White
            })
        };

        let mut value_cell = Cell::new(current_val);
        if !no_color && let Some(color) = value_color {
            value_cell = value_cell.fg(color);
        }

        table.add_row(vec![
            name_cell,
            value_cell,
            Cell::new(constraint_str),
            Cell::new(sub_feature.description),
        ]);
    }
}
