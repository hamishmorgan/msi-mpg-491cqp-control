//! JSON output formatting

use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;
use serde_json::json;

pub fn output_features_json(features: &[&msi_core::features::Feature]) -> Result<()> {
    let monitor = Monitor::open(DeviceIndex::new(0)).ok();

    let features_json: Vec<serde_json::Value> = features
        .iter()
        .map(|feature| {
            let current_value = if let Some(ref mon) = monitor {
                mon.get_feature(feature.code).ok()
            } else {
                None
            };

            json!({
                "name": feature.name,
                "display_name": feature.display_name,
                "code": format!("{}", feature.code),
                "category": feature.category.as_str(),
                "description": feature.description,
                "read_only": feature.read_only,
                "current_value": current_value,
                "constraint": match &feature.constraint {
                    msi_core::features::Constraint::Range { min, max } => {
                        json!({"type": "range", "min": min, "max": max})
                    }
                    msi_core::features::Constraint::Boolean => {
                        json!({"type": "boolean"})
                    }
                    msi_core::features::Constraint::Enum { values, names } => {
                        json!({"type": "enum", "values": values, "names": names})
                    }
                    msi_core::features::Constraint::EnumWithDisabled { values, names, disabled_indices } => {
                        json!({"type": "enum", "values": values, "names": names, "disabled_indices": disabled_indices})
                    }
                    msi_core::features::Constraint::Any => {
                        json!({"type": "any"})
                    }
                }
            })
        })
        .collect();

    let json_str = serde_json::to_string_pretty(&features_json)
        .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
    println!("{}", json_str);
    Ok(())
}

