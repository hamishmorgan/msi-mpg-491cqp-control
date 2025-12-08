//! Monitor I/O thread - handles all USB HID communication

use crate::state::{MonitorCommand, MonitorResponse};
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::{Receiver, Sender};

/// Run the monitor I/O thread
///
/// This thread handles all USB HID communication with the monitor,
/// receiving commands and sending responses via channels.
pub fn monitor_io_thread(cmd_rx: Receiver<MonitorCommand>, resp_tx: Sender<MonitorResponse>) {
    let monitor = match Monitor::open(DeviceIndex::new(0)) {
        Ok(monitor) => {
            let info = monitor.info();
            let info_str = format!(
                "{} - Firmware: {} - Serial: {}",
                monitor.config().name,
                info.firmware_version,
                info.serial_number
            );
            let _ = resp_tx.send(MonitorResponse::Connected { info: info_str });
            monitor
        }
        Err(e) => {
            let _ = resp_tx.send(MonitorResponse::Disconnected {
                error: format!("Failed to open monitor: {}", e),
            });
            return;
        }
    };

    loop {
        match cmd_rx.recv() {
            Ok(MonitorCommand::SetFeature { code, name, value }) => {
                handle_set_feature(&monitor, &resp_tx, code, name, value);
            }
            Ok(MonitorCommand::RefreshAll) => {
                handle_refresh_all(&monitor, &resp_tx);
            }
            Ok(MonitorCommand::RefreshGroup { group_id }) => {
                handle_refresh_group(&monitor, &resp_tx, group_id);
            }
            Err(_) => {
                tracing::info!("I/O thread shutting down");
                break;
            }
        }
    }
}

fn handle_set_feature(
    monitor: &Monitor,
    resp_tx: &Sender<MonitorResponse>,
    code: msi_core::features::FeatureCode,
    name: String,
    value: u16,
) {
    match monitor.set_feature(code, value) {
        Ok(_) => {
            // Determine the UI value to report back
            // For sub-features, we need to decode the value
            let ui_value = decode_ui_value(&name, value);

            let _ = resp_tx.send(MonitorResponse::FeatureSet {
                name: name.clone(),
                value: ui_value,
            });

            // After setting, refresh the group this feature belongs to
            if let Some(feature) = FEATURE_REGISTRY.get(&code)
                && let Some(group_id) = feature.group
            {
                let values = refresh_group_values(monitor, group_id);
                if !values.is_empty() {
                    let _ = resp_tx.send(MonitorResponse::AllValues { values });
                }
            }
        }
        Err(e) => {
            let _ = resp_tx.send(MonitorResponse::FeatureError {
                name: name.clone(),
                message: e.to_string(),
            });
        }
    }
}

fn handle_refresh_all(monitor: &Monitor, resp_tx: &Sender<MonitorResponse>) {
    let mut values = HashMap::new();
    let mut processed_groups = std::collections::HashSet::new();

    for feature in FEATURE_REGISTRY.all() {
        // Check if feature belongs to a composite group
        if let Some(group_id) = feature.group {
            if processed_groups.contains(&group_id) {
                continue; // Already processed this group
            }

            // Check if this is a composite group with sub-features
            if let Some(group) = FEATURE_GROUPS.get(&group_id)
                && !group.sub_features.is_empty()
            {
                processed_groups.insert(group_id);

                // Decode sub-features from parent
                for sub_feature in &group.sub_features {
                    if let Ok(sub_val) = monitor.get_sub_feature(sub_feature) {
                        let sub_name = format!("{}_{}", group.name, sub_feature.name);
                        values.insert(sub_name, Some(sub_val));
                    }
                }
                continue;
            }
        }

        // Regular feature
        let value = monitor.get_feature(feature.code).ok();
        values.insert(feature.name.to_string(), value);
    }
    let _ = resp_tx.send(MonitorResponse::AllValues { values });
}

fn handle_refresh_group(
    monitor: &Monitor,
    resp_tx: &Sender<MonitorResponse>,
    group_id: msi_core::features::FeatureGroupId,
) {
    let values = refresh_group_values(monitor, group_id);
    let _ = resp_tx.send(MonitorResponse::AllValues { values });
}

/// Refresh all values for a specific group
fn refresh_group_values(
    monitor: &Monitor,
    group_id: msi_core::features::FeatureGroupId,
) -> HashMap<String, Option<u16>> {
    let mut values = HashMap::new();

    // Check if this is a composite group with sub-features
    if let Some(group) = FEATURE_GROUPS.get(&group_id)
        && !group.sub_features.is_empty()
    {
        // Composite group - decode sub-features from parent
        for sub_feature in &group.sub_features {
            if let Ok(sub_val) = monitor.get_sub_feature(sub_feature) {
                let sub_name = format!("{}_{}", group.name, sub_feature.name);
                values.insert(sub_name, Some(sub_val));
            }
        }
    } else if let Some(_group) = FEATURE_GROUPS.get(&group_id) {
        // Simple group - refresh all features with this group_id
        for feature in FEATURE_REGISTRY.all() {
            if feature.group == Some(group_id) {
                let value = monitor.get_feature(feature.code).ok();
                values.insert(feature.name.to_string(), value);
            }
        }
    }

    values
}

/// Decode the UI value from the raw HID value for sub-features
fn decode_ui_value(name: &str, value: u16) -> u16 {
    if name.contains('_') && name.split('_').count() > 2 {
        // Check if this is a sub-feature
        for group in FEATURE_GROUPS.values() {
            if !group.sub_features.is_empty() {
                for sub_feature in &group.sub_features {
                    let sub_name = format!("{}_{}", group.name, sub_feature.name);
                    if sub_name == name {
                        // Decode the value
                        if sub_feature.value_offset == 0 {
                            return value; // Boolean, no decoding needed
                        } else if value >= sub_feature.value_offset {
                            return value - sub_feature.value_offset;
                        } else {
                            return 0;
                        }
                    }
                }
            }
        }
    }
    value
}
