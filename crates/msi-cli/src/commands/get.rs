//! Get feature value command

use crate::output::{format_value, format_value_for_json};
use msi_core::Result;
use msi_core::catalog::Catalog;
use msi_core::device::DeviceIndex;
use msi_core::monitor::MonitorSession;

pub fn cmd_get(
    catalog: &Catalog,
    device_index: DeviceIndex,
    feature_name: &str,
    json: bool,
) -> Result<()> {
    let monitor = MonitorSession::open(catalog, device_index)?;

    // Get feature info from this monitor's definition
    let feature = monitor
        .definition()
        .get_feature_by_name(feature_name)
        .ok_or_else(|| {
            msi_core::Error::Feature(msi_core::FeatureError::NotSupported(
                feature_name.to_string(),
            ))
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
                    .map_err(|e| msi_core::Error::Config(e.to_string()))?;
                println!("{}", json_str);
            } else {
                println!("{} = {}", feature_name, format_value(&value));
            }
        }
        Err(e) => return Err(e),
    }

    Ok(())
}
