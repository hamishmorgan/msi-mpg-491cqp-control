//! Response handling and debounce logic
//!
//! # Debouncing
//!
//! When users drag sliders or rapidly change values, we don't want to send
//! a USB command for every intermediate value. The `Debouncer` accumulates
//! pending changes and only sends them after 300ms of inactivity.
//!
//! ```text
//! User drags slider:  [10] [20] [30] [40] [50]
//!                       |    |    |    |    |
//!                       v    v    v    v    v
//! Debouncer receives: 10   20   30   40   50  (each resets the timer)
//!                                             |
//!                                             | 300ms passes
//!                                             v
//! HID command sent:                          50  (only final value sent)
//! ```
//!
//! This prevents USB spam and provides a smoother user experience.

use crate::state::{AppState, MonitorCommand, MonitorResponse};
use dioxus::prelude::*;
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY, FeatureCode};
use std::collections::HashMap;
use std::sync::mpsc::Sender;
use std::time::{Duration, Instant};

/// Debounce delay before sending pending feature changes
const DEBOUNCE_DELAY: Duration = Duration::from_millis(300);

/// Debouncer for feature value changes
///
/// Accumulates rapid value changes and sends only the final value
/// after the debounce delay expires.
#[derive(Clone, Default)]
pub struct Debouncer {
    /// Pending feature changes: name -> (value, timestamp)
    pending: HashMap<String, (u16, Instant)>,
    /// Command sender (set once on first use)
    pub(crate) cmd_tx: Option<Sender<MonitorCommand>>,
}

impl Debouncer {
    pub fn new() -> Self {
        Self::default()
    }

    /// Set the command sender
    ///
    /// Must be called before `queue` or `flush` can send commands.
    pub fn set_cmd_tx(&mut self, tx: Sender<MonitorCommand>) {
        self.cmd_tx = Some(tx);
    }

    /// Check if the command sender has been set
    pub fn has_cmd_tx(&self) -> bool {
        self.cmd_tx.is_some()
    }

    /// Queue a feature value change
    ///
    /// The value is stored with a timestamp. If this feature already has
    /// a pending change, it's replaced (restarting the debounce timer).
    pub fn queue(&mut self, name: String, value: u16) {
        tracing::debug!("Debouncer queued: {} = {}", name, value);
        self.pending.insert(name, (value, Instant::now()));
    }

    /// Flush any pending changes that have exceeded the debounce delay
    ///
    /// Called periodically from the response handler coroutine.
    pub fn flush(&mut self, state: &mut Signal<AppState>, now: Instant) {
        let Some(ref cmd_tx) = self.cmd_tx else {
            return;
        };

        // Collect items to send (can't borrow self.pending mutably while iterating)
        let to_send: Vec<_> = self
            .pending
            .iter()
            .filter(|(_, (_, timestamp))| now.duration_since(*timestamp) >= DEBOUNCE_DELAY)
            .map(|(name, (value, _))| (name.clone(), *value))
            .collect();

        // Remove sent items and send commands
        for (name, value) in to_send {
            self.pending.remove(&name);
            tracing::debug!("Debouncer sending: {} = {}", name, value);
            send_feature_command(state, cmd_tx, &name, value);
        }
    }

    /// Check if there are any pending changes
    #[allow(dead_code)]
    pub fn has_pending(&self) -> bool {
        !self.pending.is_empty()
    }
}

/// Send a feature set command, resolving sub-features to their parent codes
fn send_feature_command(
    state: &mut Signal<AppState>,
    cmd_tx: &Sender<MonitorCommand>,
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
                    state
                        .write()
                        .loading_features
                        .insert(name.to_string(), true);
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
        state
            .write()
            .loading_features
            .insert(name.to_string(), true);
        let _ = cmd_tx.send(MonitorCommand::SetFeature {
            code: feature.code,
            name: name.to_string(),
            value,
        });
    } else {
        tracing::warn!("Unknown feature name: {}", name);
    }
}

/// Resolve a feature name to its FeatureCode
///
/// Handles both regular features and sub-features.
#[allow(dead_code)]
pub fn resolve_feature_code(name: &str) -> Option<FeatureCode> {
    // Check sub-features first
    for group in FEATURE_GROUPS.values() {
        if !group.sub_features.is_empty() {
            for sub_feature in &group.sub_features {
                let sub_name = format!("{}_{}", group.name, sub_feature.name);
                if sub_name == name {
                    return Some(sub_feature.parent_code);
                }
            }
        }
    }

    // Then regular features
    FEATURE_REGISTRY.get_by_name(name).map(|f| f.code)
}

/// Apply a response to the app state (pure logic, no Dioxus types)
///
/// Returns true if a refresh completed and the queue should be processed.
pub fn apply_response(state: &mut AppState, response: MonitorResponse) -> bool {
    match response {
        MonitorResponse::Connected { info } => {
            state.monitor_info = Some(info);
            state.error_message = None;
            false
        }
        MonitorResponse::Disconnected { error } => {
            state.error_message = Some(error);
            state.error_timestamp = Some(Instant::now());
            // Clear refresh state on disconnect
            state.refresh_queue.clear();
            state.loading_features.clear();
            state.is_refreshing = false;
            false
        }
        MonitorResponse::AllValues { values } => {
            // Group refresh response - update values and clear loading states
            let names: Vec<String> = values.keys().cloned().collect();
            tracing::debug!(
                "Received AllValues with {} values: {:?} (queue_len={}, loading_count={})",
                values.len(),
                names,
                state.refresh_queue.len(),
                state.loading_features.len()
            );
            for (name, value) in values {
                state.feature_values.insert(name.clone(), value);
            }
            state.complete_group_refresh(&names);
            tracing::debug!(
                "After complete_group_refresh: queue_len={}, loading_count={}, is_refreshing={}",
                state.refresh_queue.len(),
                state.loading_features.len(),
                state.is_refreshing
            );
            // Signal to process next item in queue
            true
        }
        MonitorResponse::FeatureValue { name, value } => {
            tracing::debug!(
                "Received FeatureValue: {} = {:?} (queue_len={}, loading_count={})",
                name,
                value,
                state.refresh_queue.len(),
                state.loading_features.len()
            );
            state.feature_values.insert(name.clone(), value);
            state.complete_refresh(&name);
            // Signal that we should process the next item in queue
            true
        }
        MonitorResponse::FeatureSet { name, value } => {
            state.feature_values.insert(name.clone(), Some(value));
            state.loading_features.remove(&name);
            state.feature_errors.remove(&name);
            false
        }
        MonitorResponse::FeatureError { name, message } => {
            tracing::warn!("Feature error for {}: {}", name, message);
            state.complete_refresh(&name);
            state.feature_errors.insert(name.clone(), message.clone());
            state.error_message = Some(format!("Failed to set {}: {}", name, message));
            state.error_timestamp = Some(Instant::now());
            // Continue processing queue even on error
            true
        }
        MonitorResponse::Error { message } => {
            tracing::warn!("I/O error: {}", message);
            state.error_message = Some(message);
            state.error_timestamp = Some(Instant::now());
            // Clear refresh state on general error
            state.refresh_queue.clear();
            state.loading_features.clear();
            state.is_refreshing = false;
            false
        }
    }
}

/// Process the refresh queue, sending the next command if available
///
/// Returns true if a command was sent.
pub fn process_refresh_queue(state: &mut AppState, cmd_tx: &Sender<MonitorCommand>) -> bool {
    use crate::state::RefreshRequest;

    if let Some(request) = state.next_refresh() {
        match request {
            RefreshRequest::Feature { code, name } => {
                tracing::debug!(
                    "Processing refresh queue: feature {} (queue_len={}, loading_count={})",
                    name,
                    state.refresh_queue.len(),
                    state.loading_features.len()
                );
                if let Err(e) = cmd_tx.send(MonitorCommand::RefreshFeature { code, name }) {
                    tracing::error!("Failed to send RefreshFeature command: {}", e);
                    return false;
                }
            }
            RefreshRequest::Group { group_id, .. } => {
                tracing::debug!(
                    "Processing refresh queue: group {:?} (queue_len={}, loading_count={})",
                    group_id,
                    state.refresh_queue.len(),
                    state.loading_features.len()
                );
                if let Err(e) = cmd_tx.send(MonitorCommand::RefreshGroup { group_id }) {
                    tracing::error!("Failed to send RefreshGroup command: {}", e);
                    return false;
                }
            }
        }
        true
    } else {
        tracing::trace!(
            "Refresh queue empty (loading_count={}, is_refreshing={})",
            state.loading_features.len(),
            state.is_refreshing
        );
        false
    }
}

/// Dismiss errors if they've been visible longer than the timeout
///
/// Returns true if an error was dismissed.
pub fn try_dismiss_errors(state: &mut AppState, now: Instant, timeout: Duration) -> bool {
    if let Some(timestamp) = state.error_timestamp
        && now.duration_since(timestamp) > timeout
    {
        state.error_message = None;
        state.error_timestamp = None;
        return true;
    }
    false
}

/// Decode the UI value from the raw HID value for sub-features
#[allow(dead_code)]
pub fn decode_ui_value(name: &str, value: u16) -> u16 {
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
            state
                .loading_features
                .insert("brightness".to_string(), true);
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
            state
                .loading_features
                .insert("brightness".to_string(), true);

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
            assert!(state.error_message.as_ref().unwrap().contains("brightness"));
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

    mod debouncer {
        use super::*;

        #[test]
        fn queue_stores_value_with_timestamp() {
            let mut debouncer = Debouncer::new();
            debouncer.queue("brightness".to_string(), 50);

            assert!(debouncer.has_pending());
            assert!(debouncer.pending.contains_key("brightness"));
        }

        #[test]
        fn queue_replaces_existing_value() {
            let mut debouncer = Debouncer::new();
            debouncer.queue("brightness".to_string(), 50);
            debouncer.queue("brightness".to_string(), 75);

            assert_eq!(debouncer.pending.len(), 1);
            assert_eq!(debouncer.pending.get("brightness").unwrap().0, 75);
        }
    }
}
