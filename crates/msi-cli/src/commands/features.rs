//! List features command

use comfy_table::{Attribute, Cell, Color, ContentArrangement, Table, TableComponent};
use msi_core::Result;
use msi_core::catalog::Catalog;
use msi_core::device::DeviceIndex;
use msi_core::features::{Category, ValueSpec};
use msi_core::monitor::Monitor;

use crate::output::{display_composite_group, output_features_json};

/// Format a ValueSpec as a constraint string for display
fn format_spec_constraint(spec: &ValueSpec, read_only: bool) -> String {
    match spec {
        ValueSpec::Percentage => "0..100".to_string(),
        ValueSpec::Bounded { min, max } => format!("{}..{}", min, max),
        ValueSpec::Enum { values, names } | ValueSpec::EnumWithDisabled { values, names, .. } => {
            let pairs: Vec<String> = values
                .iter()
                .zip(names.iter())
                .map(|(v, n)| format!("{}={}", v, n))
                .collect();
            // Truncate if too long
            let joined = pairs.join(", ");
            if joined.len() > 60 {
                format!("{}...", &joined[..57])
            } else {
                joined
            }
        }
        ValueSpec::Boolean => "0=off, 1=on".to_string(),
        ValueSpec::Raw | ValueSpec::Base208 => {
            if read_only {
                "(read-only)".to_string()
            } else {
                "any".to_string()
            }
        }
        ValueSpec::String | ValueSpec::ChecksummedString => "(string)".to_string(),
        ValueSpec::Triple { min, max } => format!("triple {}..{}", min, max),
    }
}

pub fn cmd_features(
    category_filter: Option<String>,
    writable_only: bool,
    readable_only: bool,
    no_color: bool,
    json_output: bool,
) -> Result<()> {
    let registry = Catalog::new().default_feature_registry();
    let mut features = if let Some(cat_str) = category_filter {
        let category = match cat_str.to_lowercase().as_str() {
            "display" => Category::Display,
            "input" => Category::Input,
            "gaming" => Category::Gaming,
            "kvm" => Category::KVM,
            "audio" => Category::Audio,
            "rgb" => Category::RGB,
            "oled" => Category::OLED,
            "power" => Category::Power,
            "system" => Category::System,
            "osd" => Category::OSD,
            _ => {
                return Err(msi_core::Error::ParseError(format!(
                    "Unknown category: {}",
                    cat_str
                )));
            }
        };
        registry.by_category(category)
    } else {
        registry.all().iter().collect()
    };

    // Filter by read/write status
    if writable_only && readable_only {
        return Err(msi_core::Error::ParseError(
            "Cannot specify both --writable and --readable".to_string(),
        ));
    }
    if writable_only {
        features.retain(|f| !f.read_only);
    }
    if readable_only {
        features.retain(|f| f.read_only);
    }

    if features.is_empty() {
        println!("No features found");
        return Ok(());
    }

    // Handle JSON output
    if json_output {
        return output_features_json(&features);
    }

    // Try to open monitor to get current values
    let monitor = Monitor::open(DeviceIndex::new(0)).ok();

    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);

    // Create minimal style: no vertical lines, only header separator
    table.load_preset(comfy_table::presets::NOTHING);
    table.set_style(TableComponent::HeaderLines, '─');

    table.set_header(vec![
        Cell::new("Feature").add_attribute(Attribute::Bold),
        Cell::new("Current").add_attribute(Attribute::Bold),
        Cell::new("Valid Values").add_attribute(Attribute::Bold),
        Cell::new("Description").add_attribute(Attribute::Bold),
    ]);

    let mut current_category = None;
    let mut processed_groups = std::collections::HashSet::new();

    for feature in &features {
        // Add category separator row
        if current_category != Some(feature.category) {
            current_category = Some(feature.category);
            if table.row_iter().count() > 0 {
                table.add_row(vec!["", "", "", ""]);
            }
        }

        // Check if this feature belongs to a group with sub-features
        if let Some(group_id) = feature.group {
            // Skip if we already processed this group
            if processed_groups.contains(&group_id) {
                continue;
            }
            processed_groups.insert(group_id);

            // Get the group from registry
            if let Some(group) = Catalog::new().default_feature_groups().get(&group_id)
                && !group.sub_features.is_empty()
            {
                // This is a composite feature group - show sub-features instead
                display_composite_group(&mut table, group, monitor.as_ref(), no_color);
                continue;
            }
        }

        // Get current value with color coding
        let (current_val, value_color) = if let Some(ref mon) = monitor {
            match mon.get_feature(feature.code) {
                Ok(val) => {
                    // Try to get enum name if applicable
                    let text = if let Some(name) = feature.spec.enum_name(val) {
                        format!("{} ({})", val, name)
                    } else {
                        format!("{}", val)
                    };
                    // Green for successfully read values
                    (text, Some(Color::Green))
                }
                Err(e) => {
                    // Show specific reason for N/A with yellow/dim colors
                    use msi_core::Error;
                    match e {
                        Error::UnsupportedFeature(_) => {
                            ("N/A (not supported)".to_string(), Some(Color::DarkYellow))
                        }
                        Error::DeviceDisconnected => {
                            ("N/A (disconnected)".to_string(), Some(Color::Yellow))
                        }
                        Error::CommandRejected { .. } => {
                            ("N/A (rejected)".to_string(), Some(Color::Yellow))
                        }
                        _ => ("N/A (error)".to_string(), Some(Color::Red)),
                    }
                }
            }
        } else {
            ("N/A".to_string(), Some(Color::Grey))
        };

        // Format constraint info from spec
        let constraint_str = format_spec_constraint(&feature.spec, feature.read_only);

        // Create cells with color coding (if not disabled)
        let mut value_cell = Cell::new(current_val);
        if !no_color && let Some(color) = value_color {
            value_cell = value_cell.fg(color);
        }

        // Dim read-only features (if color enabled)
        let name_cell = if !no_color && feature.read_only {
            Cell::new(feature.display_name).fg(Color::DarkCyan)
        } else {
            Cell::new(feature.display_name)
        };

        table.add_row(vec![
            name_cell,
            value_cell,
            Cell::new(constraint_str),
            Cell::new(feature.description),
        ]);
    }

    println!("{}", table);

    Ok(())
}
