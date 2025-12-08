//! Response polling and debounce logic

use crate::state::{AppState, MonitorCommand, MonitorResponse};
use dioxus::prelude::*;
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY};
use std::collections::HashMap;
use std::sync::mpsc;
use std::time::{Duration, Instant};

/// Process a response from the I/O thread (Signal wrapper)
pub fn process_response(state: &mut Signal<AppState>, response: MonitorResponse) {
    apply_response(&mut state.write(), response);
}

/// Apply a response to the app state (pure logic)
fn apply_response(state: &mut AppState, response: MonitorResponse) {
    match response {
        MonitorResponse::Connected { info } => {
            state.monitor_info = Some(info);
            state.error_message = None;
        }
        MonitorResponse::Disconnected { error } => {
            state.error_message = Some(error);
            state.error_timestamp = Some(Instant::now());
        }
        MonitorResponse::AllValues { values } => {
            for (name, value) in values {
                state.feature_values.insert(name, value);
            }
            state.is_refreshing = false;
        }
        MonitorResponse::FeatureSet { name, value } => {
            state.feature_values.insert(name.clone(), Some(value));
            state.loading_features.remove(&name);
            state.feature_errors.remove(&name);
        }
        MonitorResponse::FeatureError { name, message } => {
            tracing::warn!("Feature error for {}: {}", name, message);
            state.loading_features.remove(&name);
            state.feature_errors.insert(name.clone(), message.clone());
            state.error_message = Some(format!("Failed to set {}: {}", name, message));
            state.error_timestamp = Some(Instant::now());
        }
        MonitorResponse::Error { message } => {
            tracing::warn!("I/O error: {}", message);
            state.error_message = Some(message);
            state.error_timestamp = Some(Instant::now());
            state.is_refreshing = false;
        }
    }
}

/// Auto-dismiss error messages after a given duration (Signal wrapper)
pub fn auto_dismiss_errors(state: &mut Signal<AppState>) {
    try_dismiss_errors(&mut state.write(), Instant::now(), Duration::from_secs(5));
}

/// Dismiss errors if they've been visible longer than the timeout (pure logic)
fn try_dismiss_errors(state: &mut AppState, now: Instant, timeout: Duration) -> bool {
    if let Some(timestamp) = state.error_timestamp
        && now.duration_since(timestamp) > timeout
    {
        state.error_message = None;
        state.error_timestamp = None;
        return true;
    }
    false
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

#[cfg(test)]
mod tests {
    use super::*;

    mod apply_response {
        use super::*;

        #[test]
        fn connected_sets_monitor_info_and_clears_error() {
            let mut state = AppState {
                error_message: Some("old error".to_string()),
                ..Default::default()
            };

            apply_response(
                &mut state,
                MonitorResponse::Connected {
                    info: "MSI MPG 491CQP".to_string(),
                },
            );

            assert_eq!(state.monitor_info, Some("MSI MPG 491CQP".to_string()));
            assert!(state.error_message.is_none());
        }

        #[test]
        fn disconnected_sets_error_and_timestamp() {
            let mut state = AppState::default();

            apply_response(
                &mut state,
                MonitorResponse::Disconnected {
                    error: "Device not found".to_string(),
                },
            );

            assert_eq!(state.error_message, Some("Device not found".to_string()));
            assert!(state.error_timestamp.is_some());
        }

        #[test]
        fn all_values_populates_feature_map_and_clears_refreshing() {
            let mut state = AppState {
                is_refreshing: true,
                ..Default::default()
            };

            let mut values = HashMap::new();
            values.insert("brightness".to_string(), Some(50));
            values.insert("contrast".to_string(), Some(75));
            values.insert("unknown_feature".to_string(), None);

            apply_response(&mut state, MonitorResponse::AllValues { values });

            assert_eq!(state.feature_values.get("brightness"), Some(&Some(50)));
            assert_eq!(state.feature_values.get("contrast"), Some(&Some(75)));
            assert_eq!(state.feature_values.get("unknown_feature"), Some(&None));
            assert!(!state.is_refreshing);
        }

        #[test]
        fn feature_set_updates_value_and_clears_loading() {
            let mut state = AppState::default();
            state.loading_features.insert("brightness".to_string(), true);
            state
                .feature_errors
                .insert("brightness".to_string(), "old error".to_string());

            apply_response(
                &mut state,
                MonitorResponse::FeatureSet {
                    name: "brightness".to_string(),
                    value: 80,
                },
            );

            assert_eq!(state.feature_values.get("brightness"), Some(&Some(80)));
            assert!(!state.loading_features.contains_key("brightness"));
            assert!(!state.feature_errors.contains_key("brightness"));
        }

        #[test]
        fn feature_error_sets_error_and_clears_loading() {
            let mut state = AppState::default();
            state.loading_features.insert("brightness".to_string(), true);

            apply_response(
                &mut state,
                MonitorResponse::FeatureError {
                    name: "brightness".to_string(),
                    message: "Invalid value".to_string(),
                },
            );

            assert!(!state.loading_features.contains_key("brightness"));
            assert_eq!(
                state.feature_errors.get("brightness"),
                Some(&"Invalid value".to_string())
            );
            assert!(state
                .error_message
                .as_ref()
                .unwrap()
                .contains("brightness"));
            assert!(state.error_timestamp.is_some());
        }

        #[test]
        fn error_sets_message_and_clears_refreshing() {
            let mut state = AppState {
                is_refreshing: true,
                ..Default::default()
            };

            apply_response(
                &mut state,
                MonitorResponse::Error {
                    message: "I/O error".to_string(),
                },
            );

            assert_eq!(state.error_message, Some("I/O error".to_string()));
            assert!(state.error_timestamp.is_some());
            assert!(!state.is_refreshing);
        }
    }

    mod try_dismiss_errors {
        use super::*;

        #[test]
        fn does_nothing_when_no_error() {
            let mut state = AppState::default();
            let now = Instant::now();

            let dismissed = try_dismiss_errors(&mut state, now, Duration::from_secs(5));

            assert!(!dismissed);
            assert!(state.error_message.is_none());
        }

        #[test]
        fn does_not_dismiss_recent_error() {
            let now = Instant::now();
            let mut state = AppState {
                error_message: Some("error".to_string()),
                error_timestamp: Some(now),
                ..Default::default()
            };

            // Only 1 second has passed
            let later = now + Duration::from_secs(1);
            let dismissed = try_dismiss_errors(&mut state, later, Duration::from_secs(5));

            assert!(!dismissed);
            assert!(state.error_message.is_some());
        }

        #[test]
        fn dismisses_old_error() {
            let now = Instant::now();
            let mut state = AppState {
                error_message: Some("error".to_string()),
                error_timestamp: Some(now),
                ..Default::default()
            };

            // 6 seconds have passed
            let later = now + Duration::from_secs(6);
            let dismissed = try_dismiss_errors(&mut state, later, Duration::from_secs(5));

            assert!(dismissed);
            assert!(state.error_message.is_none());
            assert!(state.error_timestamp.is_none());
        }
    }
}
