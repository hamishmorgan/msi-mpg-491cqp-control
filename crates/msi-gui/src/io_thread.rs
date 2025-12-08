//! Monitor I/O thread - handles all USB HID communication
//!
//! This module runs in a dedicated OS thread (not a tokio task) because
//! the `hidapi` library uses blocking I/O. The thread receives commands
//! via a sync channel and sends responses via a tokio channel.

use crate::state::{MonitorCommand, MonitorResponse};
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::Receiver;
use tokio::sync::mpsc::UnboundedSender;

/// Run the monitor I/O thread
///
/// This thread handles all USB HID communication with the monitor.
/// It blocks on `cmd_rx.recv()` waiting for commands, and sends
/// responses via the async `resp_tx` channel.
///
/// # Arguments
/// - `cmd_rx`: Sync receiver for commands (blocking recv)
/// - `resp_tx`: Async sender for responses (tokio unbounded channel)
pub fn monitor_io_thread(
    cmd_rx: Receiver<MonitorCommand>,
    resp_tx: UnboundedSender<MonitorResponse>,
) {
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
        // Block waiting for the next command
        match cmd_rx.recv() {
            Ok(MonitorCommand::SetFeature { code, name, value }) => {
                handle_set_feature(&monitor, &resp_tx, code, name, value);
            }
            Ok(MonitorCommand::RefreshAll) => {
                handle_refresh_all(&monitor, &resp_tx);
            }
            Ok(MonitorCommand::RefreshFeature { code, name }) => {
                handle_refresh_feature(&monitor, &resp_tx, code, name);
            }
            Ok(MonitorCommand::RefreshGroup { group_id }) => {
                handle_refresh_group(&monitor, &resp_tx, group_id);
            }
            Err(_) => {
                // Channel closed - GUI shutdown
                tracing::info!("I/O thread shutting down");
                break;
            }
        }
    }
}

fn handle_set_feature(
    monitor: &Monitor,
    resp_tx: &UnboundedSender<MonitorResponse>,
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

fn handle_refresh_feature(
    monitor: &Monitor,
    resp_tx: &UnboundedSender<MonitorResponse>,
    code: msi_core::features::FeatureCode,
    name: String,
) {
    let value = monitor.get_feature(code).ok();
    let _ = resp_tx.send(MonitorResponse::FeatureValue { name, value });
}

fn handle_refresh_all(monitor: &Monitor, resp_tx: &UnboundedSender<MonitorResponse>) {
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
    resp_tx: &UnboundedSender<MonitorResponse>,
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

#[cfg(test)]
mod tests {
    use super::*;

    mod decode_ui_value {
        use super::*;

        #[test]
        fn regular_feature_returns_value_unchanged() {
            // No underscores - definitely not a sub-feature
            assert_eq!(decode_ui_value("brightness", 50), 50);
            assert_eq!(decode_ui_value("contrast", 100), 100);
        }

        #[test]
        fn single_underscore_returns_value_unchanged() {
            // Only 2 parts - not enough to be a sub-feature
            assert_eq!(decode_ui_value("some_feature", 42), 42);
        }

        #[test]
        fn unknown_sub_feature_returns_value_unchanged() {
            // Has enough underscores but doesn't match any registered group
            assert_eq!(decode_ui_value("unknown_group_name_feature", 99), 99);
        }

        #[test]
        fn sub_feature_with_zero_offset_returns_value_unchanged() {
            // fps_counter_group has sub-feature "enabled" with offset 0
            assert_eq!(decode_ui_value("fps_counter_group_enabled", 1), 1);
            assert_eq!(decode_ui_value("fps_counter_group_enabled", 0), 0);
        }

        #[test]
        fn sub_feature_with_offset_subtracts_offset() {
            // optix_scope has sub-feature "size" with offset 1000
            // HID value 1001 should decode to UI value 1
            assert_eq!(decode_ui_value("optix_scope_size", 1000), 0);
            assert_eq!(decode_ui_value("optix_scope_size", 1001), 1);
            assert_eq!(decode_ui_value("optix_scope_size", 1002), 2);
        }

        #[test]
        fn sub_feature_value_below_offset_returns_zero() {
            // optix_scope "size" has offset 1000
            // If HID value is somehow below offset, return 0 (underflow protection)
            assert_eq!(decode_ui_value("optix_scope_size", 500), 0);
            assert_eq!(decode_ui_value("optix_scope_size", 0), 0);
        }

        #[test]
        fn sub_feature_with_large_offset() {
            // game_timer has sub-feature "position" with offset 3000
            assert_eq!(decode_ui_value("game_timer_position", 3000), 0);
            assert_eq!(decode_ui_value("game_timer_position", 3002), 2);
        }
    }
}
