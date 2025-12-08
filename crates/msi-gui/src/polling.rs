//! Response polling and debounce logic

use crate::state::{AppState, MonitorCommand, MonitorResponse};
use dioxus::prelude::*;
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY};
use std::collections::HashMap;
use std::sync::mpsc;
use std::time::{Duration, Instant};

/// Process a response from the I/O thread
pub fn process_response(state: &mut Signal<AppState>, response: MonitorResponse) {
    let mut s = state.write();
    match response {
        MonitorResponse::Connected { info } => {
            s.monitor_info = Some(info);
            s.error_message = None;
        }
        MonitorResponse::Disconnected { error } => {
            s.error_message = Some(error);
            s.error_timestamp = Some(Instant::now());
        }
        MonitorResponse::AllValues { values } => {
            for (name, value) in values {
                s.feature_values.insert(name, value);
            }
            s.is_refreshing = false;
        }
        MonitorResponse::FeatureSet { name, value } => {
            s.feature_values.insert(name.clone(), Some(value));
            s.loading_features.remove(&name);
            s.feature_errors.remove(&name);
        }
        MonitorResponse::FeatureError { name, message } => {
            tracing::warn!("Feature error for {}: {}", name, message);
            s.loading_features.remove(&name);
            s.feature_errors.insert(name.clone(), message.clone());
            s.error_message = Some(format!("Failed to set {}: {}", name, message));
            s.error_timestamp = Some(Instant::now());
        }
        MonitorResponse::Error { message } => {
            tracing::warn!("I/O error: {}", message);
            s.error_message = Some(message);
            s.error_timestamp = Some(Instant::now());
            s.is_refreshing = false;
        }
    }
}

/// Auto-dismiss error messages after 5 seconds
pub fn auto_dismiss_errors(state: &mut Signal<AppState>) {
    let mut s = state.write();
    if let Some(timestamp) = s.error_timestamp
        && Instant::now().duration_since(timestamp) > Duration::from_secs(5)
    {
        s.error_message = None;
        s.error_timestamp = None;
    }
}

/// Flush pending feature sets after debounce delay
pub fn flush_pending_sets(
    state: &mut Signal<AppState>,
    pending_sets: &mut Signal<HashMap<String, (u16, Instant)>>,
    channels: &Signal<(mpsc::Sender<MonitorCommand>, mpsc::Receiver<MonitorResponse>)>,
) {
    let now = Instant::now();
    let debounce_delay = Duration::from_millis(300);
    let mut to_send = Vec::new();

    pending_sets.write().retain(|name, (value, timestamp)| {
        if now.duration_since(*timestamp) >= debounce_delay {
            to_send.push((name.clone(), *value));
            false
        } else {
            true
        }
    });

    for (name, value) in to_send {
        tracing::debug!("Debouncer sending: {} = {}", name, value);
        send_feature_set(state, channels, &name, value);
    }
}

/// Send a feature set command, resolving sub-features to their parent codes
fn send_feature_set(
    state: &mut Signal<AppState>,
    channels: &Signal<(mpsc::Sender<MonitorCommand>, mpsc::Receiver<MonitorResponse>)>,
    name: &str,
    value: u16,
) {
    // First, check if this is a sub-feature by searching all groups
    for group in FEATURE_GROUPS.values() {
        if !group.sub_features.is_empty() {
            for sub_feature in &group.sub_features {
                let sub_name = format!("{}_{}", group.name, sub_feature.name);
                if sub_name == name {
                    tracing::debug!(
                        "Sub-feature {} maps to parent code {:?}",
                        name,
                        sub_feature.parent_code
                    );
                    state.write().loading_features.insert(name.to_string(), true);
                    let (ref cmd_tx, _) = *channels.read();
                    let _ = cmd_tx.send(MonitorCommand::SetFeature {
                        code: sub_feature.parent_code,
                        name: name.to_string(),
                        value,
                    });
                    return;
                }
            }
        }
    }

    // Not a sub-feature, try regular feature
    if let Some(feature) = FEATURE_REGISTRY.get_by_name(name) {
        tracing::debug!("Regular feature {} maps to code {:?}", name, feature.code);
        state.write().loading_features.insert(name.to_string(), true);
        let (ref cmd_tx, _) = *channels.read();
        let _ = cmd_tx.send(MonitorCommand::SetFeature {
            code: feature.code,
            name: name.to_string(),
            value,
        });
    } else {
        tracing::warn!("Unknown feature name: {}", name);
    }
}
