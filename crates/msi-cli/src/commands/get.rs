//! Get feature value command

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

    // Try to get as integer first
    match monitor.get_feature(feature.code) {
        Ok(value) => {
            if json {
                use serde_json::json;
                let value_json = json!({
                    "feature": feature_name,
                    "value": value,
                    "value_name": feature.constraint.enum_name(value),
                });
                let json_str = serde_json::to_string_pretty(&value_json)
                    .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
                println!("{}", json_str);
            } else {
                // Try to get enum name if applicable
                if let Some(name) = feature.constraint.enum_name(value) {
                    println!("{} = {} ({})", feature_name, value, name);
                } else {
                    println!("{} = {}", feature_name, value);
                }
            }
        }
        Err(msi_core::MonitorError::ProtocolError(ref msg))
            if msg.contains("non-numeric value") =>
        {
            // Extract string value from error message
            if let Some(start) = msg.find(": ") {
                let string_value = &msg[start + 2..];
                if json {
                    use serde_json::json;
                    let value_json = json!({
                        "feature": feature_name,
                        "value": string_value,
                    });
                    let json_str = serde_json::to_string_pretty(&value_json)
                        .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
                    println!("{}", json_str);
                } else {
                    println!("{} = {}", feature_name, string_value);
                }
            } else {
                return Err(msi_core::MonitorError::ProtocolError(msg.clone()));
            }
        }
        Err(e) => return Err(e),
    }

    Ok(())
}

