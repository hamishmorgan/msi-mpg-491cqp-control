//! JSON output formatting

use msi_core::Result;
use msi_core::features::ValueSpec;
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use serde_json::json;

/// Convert a ValueSpec to JSON representation
fn spec_to_json(spec: &ValueSpec) -> serde_json::Value {
    match spec {
        ValueSpec::Percentage => json!({"type": "percentage", "min": 0, "max": 100}),
        ValueSpec::Bounded { min, max } => json!({"type": "range", "min": min, "max": max}),
        ValueSpec::Boolean => json!({"type": "boolean"}),
        ValueSpec::Enum { values, names } => {
            json!({"type": "enum", "values": values, "names": names})
        }
        ValueSpec::EnumWithDisabled {
            values,
            names,
            disabled_indices,
        } => {
            json!({"type": "enum", "values": values, "names": names, "disabled_indices": disabled_indices})
        }
        ValueSpec::String => json!({"type": "string"}),
        ValueSpec::ChecksummedString => json!({"type": "checksummed_string"}),
        ValueSpec::Triple { min, max } => json!({"type": "triple", "min": min, "max": max}),
        ValueSpec::Base208 => json!({"type": "base208"}),
        ValueSpec::Raw => json!({"type": "any"}),
    }
}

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
                "constraint": spec_to_json(&feature.spec)
            })
        })
        .collect();

    let json_str = serde_json::to_string_pretty(&features_json)
        .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
    println!("{}", json_str);
    Ok(())
}
