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

use crate::state::{AppState, IoCommand, IoResponse};
use dioxus::prelude::*;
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
    pub(crate) cmd_tx: Option<Sender<IoCommand>>,
}

impl Debouncer {
    pub fn new() -> Self {
        Self::default()
    }

    /// Set the command sender
    ///
    /// Must be called before `queue` or `flush` can send commands.
    pub fn set_cmd_tx(&mut self, tx: Sender<IoCommand>) {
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
}

/// Send a feature set command, resolving sub-features to their parent codes
fn send_feature_command(
    state: &mut Signal<AppState>,
    cmd_tx: &Sender<IoCommand>,
    name: &str,
    value: u16,
) {
    let current = state.read();
    let Some(definition) = current.definition else {
        tracing::warn!("Cannot send feature command: no monitor connected");
        return;
    };

    // First, check if this is a sub-feature by searching all groups
    for group in definition.groups().values() {
        if !group.sub_features.is_empty() {
            for sub_feature in &group.sub_features {
                let sub_name = format!("{}_{}", group.name, sub_feature.name);
                if sub_name == name {
                    drop(current); // Release the read borrow before write
                    state.write().set_loading(name.to_string());
                    let _ = cmd_tx.send(IoCommand::SetFeature {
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
    if let Some(feature) = definition.get_feature_by_name(name) {
        drop(current); // Release the read borrow before write
        state.write().set_loading(name.to_string());
        let _ = cmd_tx.send(IoCommand::SetFeature {
            code: feature.code,
            name: name.to_string(),
            value,
        });
    } else {
        tracing::warn!("Unknown feature name: {}", name);
    }
}

/// Apply a response to the app state (pure logic, no Dioxus types)
///
/// Returns true if a refresh completed and the queue should be processed.
pub fn apply_response(state: &mut AppState, response: IoResponse) -> bool {
    match response {
        IoResponse::Connected { info, definition } => {
            state.monitor_info = Some(info);
            state.definition = Some(definition);
            state.error_message = None;
            false
        }
        IoResponse::Disconnected { error } => {
            state.error_message = Some(error);
            state.error_timestamp = Some(Instant::now());
            state.reset_refresh();
            state.is_refreshing = false;
            false
        }
        IoResponse::AllValues { values } => {
            let names: Vec<String> = values.keys().cloned().collect();
            for (name, value) in values {
                state.feature_values.insert(name.clone(), value);
            }
            state.complete_group_refresh(&names);
            true
        }
        IoResponse::FeatureValue { name, value } => {
            state.feature_values.insert(name.clone(), value);
            state.complete_refresh(&name);
            true
        }
        IoResponse::FeatureSet { name, value } => {
            state.feature_values.insert(name.clone(), Some(value));
            state.loading_features.remove(&name);
            state.feature_errors.remove(&name);
            false
        }
        IoResponse::FeatureError { name, message } => {
            tracing::warn!("Feature error for {}: {}", name, message);
            state.complete_refresh(&name);
            state.feature_errors.insert(name.clone(), message.clone());
            state.error_message = Some(format!("Failed to set {}: {}", name, message));
            state.error_timestamp = Some(Instant::now());
            true
        }
    }
}

/// Process the refresh queue, sending the next command if available
///
/// Returns true if a command was sent.
pub fn process_refresh_queue(state: &mut AppState, cmd_tx: &Sender<IoCommand>) -> bool {
    use crate::state::RefreshRequest;

    if let Some(request) = state.next_refresh() {
        let result = match request {
            RefreshRequest::Feature { code, name } => {
                cmd_tx.send(IoCommand::RefreshFeature { code, name })
            }
            RefreshRequest::Group { group_id } => cmd_tx.send(IoCommand::RefreshGroup { group_id }),
        };
        if let Err(e) = result {
            tracing::error!("Failed to send refresh command: {}", e);
            return false;
        }
        true
    } else {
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

#[cfg(test)]
mod tests {
    use super::*;
    use msi_core::values::{AnyValue, BoundedValue};

    mod apply_response {
        use super::*;

        #[test]
        fn connected_sets_monitor_info_and_clears_error() {
            use msi_core::catalog::Catalog;
            use msi_core::device::ProductId;

            let mut state = AppState {
                error_message: Some("old error".to_string()),
                ..Default::default()
            };

            let definition = Catalog::new()
                .lookup(ProductId::new(0x3FA4))
                .expect("MPG 491CQP definition should exist");

            apply_response(
                &mut state,
                IoResponse::Connected {
                    info: "MSI MPG 491CQP".to_string(),
                    definition,
                },
            );

            assert_eq!(state.monitor_info, Some("MSI MPG 491CQP".to_string()));
            assert!(state.definition.is_some());
            assert!(state.error_message.is_none());
        }

        #[test]
        fn disconnected_sets_error_and_timestamp() {
            let mut state = AppState::default();

            apply_response(
                &mut state,
                IoResponse::Disconnected {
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
            values.insert(
                "brightness".to_string(),
                Some(AnyValue::Bounded(BoundedValue::new_clamped(50, 0, 100))),
            );
            values.insert(
                "contrast".to_string(),
                Some(AnyValue::Bounded(BoundedValue::new_clamped(75, 0, 100))),
            );
            values.insert("unknown_feature".to_string(), None);

            apply_response(&mut state, IoResponse::AllValues { values });

            assert_eq!(
                state.feature_values.get("brightness"),
                Some(&Some(AnyValue::Bounded(BoundedValue::new_clamped(
                    50, 0, 100
                ))))
            );
            assert_eq!(
                state.feature_values.get("contrast"),
                Some(&Some(AnyValue::Bounded(BoundedValue::new_clamped(
                    75, 0, 100
                ))))
            );
            assert_eq!(state.feature_values.get("unknown_feature"), Some(&None));
            assert!(!state.is_refreshing);
        }

        #[test]
        fn feature_set_updates_value_and_clears_loading() {
            let mut state = AppState::default();
            state.loading_features.insert("brightness".to_string());
            state
                .feature_errors
                .insert("brightness".to_string(), "old error".to_string());

            apply_response(
                &mut state,
                IoResponse::FeatureSet {
                    name: "brightness".to_string(),
                    value: AnyValue::Bounded(BoundedValue::new_clamped(80, 0, 100)),
                },
            );

            assert_eq!(
                state.feature_values.get("brightness"),
                Some(&Some(AnyValue::Bounded(BoundedValue::new_clamped(
                    80, 0, 100
                ))))
            );
            assert!(!state.loading_features.contains("brightness"));
            assert!(!state.feature_errors.contains_key("brightness"));
        }

        #[test]
        fn feature_error_sets_error_and_clears_loading() {
            let mut state = AppState::default();
            state.loading_features.insert("brightness".to_string());

            apply_response(
                &mut state,
                IoResponse::FeatureError {
                    name: "brightness".to_string(),
                    message: "Invalid value".to_string(),
                },
            );

            assert!(!state.loading_features.contains("brightness"));
            assert_eq!(
                state.feature_errors.get("brightness"),
                Some(&"Invalid value".to_string())
            );
            assert!(state.error_message.as_ref().unwrap().contains("brightness"));
            assert!(state.error_timestamp.is_some());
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

    mod debouncer {
        use super::*;

        #[test]
        fn queue_stores_value_with_timestamp() {
            let mut debouncer = Debouncer::new();
            debouncer.queue("brightness".to_string(), 50);

            assert!(!debouncer.pending.is_empty());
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
