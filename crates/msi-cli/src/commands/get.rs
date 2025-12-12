//! Get feature value command

use crate::output::{format_value, format_value_for_json};
use msi_core::features::FEATURE_REGISTRY;
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;

pub fn cmd_get(device_index: DeviceIndex, feature_name: &str, json: bool) -> Result<()> {
    let monitor = Monitor::open(device_index)?;

    // Get feature info from registry
    let feature = FEATURE_REGISTRY.get_by_name(feature_name).ok_or_else(|| {
        msi_core::MonitorError::ParseError(format!("Unknown feature: {}", feature_name))
    })?;

    // Use spec-aware decoding for proper value handling
    match monitor.get_feature_decoded(feature.code) {
        Ok((value, _raw)) => {
            if json {
                use serde_json::json;
                let value_json = json!({
                    "feature": feature_name,
                    "value": format_value_for_json(&value),
                });
                let json_str = serde_json::to_string_pretty(&value_json)
                    .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
                println!("{}", json_str);
            } else {
                println!("{} = {}", feature_name, format_value(&value));
            }
        }
        Err(e) => return Err(e),
    }

    Ok(())
}

