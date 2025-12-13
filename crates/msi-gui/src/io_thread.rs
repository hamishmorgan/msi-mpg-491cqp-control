//! Monitor I/O thread - handles all USB HID communication
//!
//! This module runs in a dedicated OS thread (not a tokio task) because
//! the `hidapi` library uses blocking I/O. The thread receives commands
//! via a sync channel and sends responses via a tokio channel.

use crate::state::{MonitorCommand, MonitorResponse};
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::values::AnyValue;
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

    tracing::debug!("I/O thread started");
    loop {
        match cmd_rx.recv() {
            Ok(MonitorCommand::SetFeature { code, name, value }) => {
                handle_set_feature(&monitor, &resp_tx, code, name, value);
            }
            Ok(MonitorCommand::RefreshFeature { code, name }) => {
                handle_refresh_feature(&monitor, &resp_tx, code, name);
            }
            Ok(MonitorCommand::RefreshGroup { group_id }) => {
                handle_refresh_group(&monitor, &resp_tx, group_id);
            }
            Err(_) => {
                tracing::debug!("I/O thread shutting down");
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
            // Re-read the feature to get the actual value after setting
            // This handles sub-feature value decoding automatically
            let decoded_value = match monitor.get_feature_decoded(code) {
                Ok((decoded, _raw)) => decoded,
                Err(_) => {
                    // Fallback: return the value we set as a bounded integer
                    AnyValue::Bounded(msi_core::values::BoundedValue::new_clamped(value, 0, 65535))
                }
            };

            let _ = resp_tx.send(MonitorResponse::FeatureSet {
                name: name.clone(),
                value: decoded_value,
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
    // Use spec-aware decoding - return full AnyValue
    let value = match monitor.get_feature_decoded(code) {
        Ok((decoded, _raw)) => Some(decoded),
        Err(e) => {
            tracing::debug!("Failed to get feature {}: {}", name, e);
            None
        }
    };
    let _ = resp_tx.send(MonitorResponse::FeatureValue { name, value });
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
) -> HashMap<String, Option<AnyValue>> {
    let mut values = HashMap::new();

    // Check if this is a composite group with sub-features
    if let Some(group) = FEATURE_GROUPS.get(&group_id)
        && !group.sub_features.is_empty()
    {
        // Composite group - decode sub-features from parent
        // IMPORTANT: Always add ALL sub-features to the response, even if read fails.
        // This ensures the loading state is cleared for all sub-features.
        // Sub-features are always integers (bounded values)
        for sub_feature in &group.sub_features {
            let sub_name = format!("{}_{}", group.name, sub_feature.name);
            let value = monitor
                .get_sub_feature(sub_feature)
                .ok()
                .map(|v| AnyValue::Bounded(msi_core::values::BoundedValue::new_clamped(v, 0, 100)));
            values.insert(sub_name, value);
        }
    } else if let Some(_group) = FEATURE_GROUPS.get(&group_id) {
        // Simple group - refresh all features with this group_id using spec-aware decoding
        for feature in FEATURE_REGISTRY.all() {
            if feature.group == Some(group_id) {
                let value = monitor
                    .get_feature_decoded(feature.code)
                    .ok()
                    .map(|(d, _)| d);
                values.insert(feature.name.to_string(), value);
            }
        }
    }

    values
}
