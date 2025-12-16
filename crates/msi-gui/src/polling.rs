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
//!
//! # Response Batching
//!
//! When loading features, many responses arrive in quick succession. To avoid
//! triggering a re-render for each response, we batch them together:
//!
//! ```text
//! Responses arrive:  [R1] [R2] [R3] [R4] [R5]  (within same frame)
//!                      |    |    |    |    |
//!                      v    v    v    v    v
//! Batcher collects:  R1   R2   R3   R4   R5
//!                                          |
//!                                          | channel drained
//!                                          v
//! Single state.write():                   [all 5 applied at once]
//! ```
//!
//! This reduces re-renders from N to 1 for N responses arriving together.

use crate::state::{AppState, IoCommand, IoResponse};
use dioxus::prelude::*;
use msi_core::features::values::AnyValue;
use std::collections::HashMap;
use std::sync::mpsc::Sender;
use std::time::{Duration, Instant};

/// Debounce delay before sending pending feature changes
const DEBOUNCE_DELAY: Duration = Duration::from_millis(300);

/// Number of refresh commands to send in parallel (pipeline depth)
///
/// Higher values reduce total refresh time but may overwhelm USB.
/// The I/O thread processes these sequentially, but we avoid the
/// round-trip delay back to the GUI between each read.
const PIPELINE_DEPTH: usize = 8;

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

/// Batches multiple responses to apply them in a single state update
///
/// This reduces the number of re-renders when many responses arrive quickly.
#[derive(Default)]
pub struct ResponseBatcher {
    /// Accumulated feature values to insert
    feature_values: HashMap<String, Option<AnyValue>>,
    /// Features to mark as no longer loading
    completed_loading: Vec<String>,
    /// Features to clear errors for
    cleared_errors: Vec<String>,
    /// Feature errors to set
    feature_errors: HashMap<String, String>,
    /// Names for group refresh completion
    group_names: Vec<String>,
    /// Whether a Connected response was received
    connected: Option<(String, &'static msi_core::catalog::DeviceDefinition)>,
    /// Whether a Disconnected response was received
    disconnected: Option<String>,
    /// Global error to set
    error_message: Option<String>,
    /// Whether to process the refresh queue after applying
    should_process_queue: bool,
}

impl ResponseBatcher {
    pub fn new() -> Self {
        Self::default()
    }

    /// Add a response to the batch
    pub fn add(&mut self, response: IoResponse) {
        match response {
            IoResponse::Connected { info, definition } => {
                self.connected = Some((info, definition));
            }
            IoResponse::Disconnected { error } => {
                self.disconnected = Some(error);
            }
            IoResponse::AllValues { values } => {
                self.group_names.extend(values.keys().cloned());
                self.feature_values.extend(values);
                self.should_process_queue = true;
            }
            IoResponse::FeatureValue { name, value } => {
                self.completed_loading.push(name.clone());
                self.feature_values.insert(name, value);
                self.should_process_queue = true;
            }
            IoResponse::FeatureSet { name, value } => {
                self.completed_loading.push(name.clone());
                self.cleared_errors.push(name.clone());
                self.feature_values.insert(name, Some(value));
            }
            IoResponse::FeatureError { name, message } => {
                self.completed_loading.push(name.clone());
                self.error_message = Some(format!("Failed to set {}: {}", name, message));
                self.feature_errors.insert(name, message);
                self.should_process_queue = true;
            }
        }
    }

    /// Check if the batch is empty
    #[allow(dead_code)]
    pub fn is_empty(&self) -> bool {
        self.feature_values.is_empty()
            && self.completed_loading.is_empty()
            && self.feature_errors.is_empty()
            && self.connected.is_none()
            && self.disconnected.is_none()
    }

    /// Check if a Connected response was batched
    pub fn has_connected(&self) -> bool {
        self.connected.is_some()
    }

    /// Check if the refresh queue should be processed after applying
    pub fn should_process_queue(&self) -> bool {
        self.should_process_queue
    }

    /// Apply all batched responses to the app state in a single update
    ///
    /// Returns the number of responses that were applied.
    pub fn apply(self, state: &mut AppState) -> usize {
        let mut count = 0;

        // Handle connection state changes first
        if let Some((info, definition)) = self.connected {
            state.monitor_info = Some(info);
            state.definition = Some(definition);
            state.error_message = None;
            count += 1;
        }

        if let Some(error) = self.disconnected {
            state.error_message = Some(error);
            state.error_timestamp = Some(Instant::now());
            state.reset_refresh();
            state.is_refreshing = false;
            count += 1;
        }

        // Apply feature values in bulk
        if !self.feature_values.is_empty() {
            count += self.feature_values.len();
            state.feature_values.extend(self.feature_values);
        }

        // Mark loading complete
        for name in &self.completed_loading {
            state.loading_features.remove(name);
        }

        // Clear errors
        for name in self.cleared_errors {
            state.feature_errors.remove(&name);
        }

        // Set feature errors
        if !self.feature_errors.is_empty() {
            count += self.feature_errors.len();
            state.feature_errors.extend(self.feature_errors);
        }

        // Complete group refresh if we had group names
        if !self.group_names.is_empty() {
            state.complete_group_refresh(&self.group_names);
        } else {
            // Complete individual refreshes
            for name in &self.completed_loading {
                state.complete_refresh(name);
            }
        }

        // Set global error
        if let Some(error) = self.error_message {
            state.error_message = Some(error);
            state.error_timestamp = Some(Instant::now());
        }

        count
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

    // First, check if this is a sub-feature
    if let Some((_group, sub_feature)) = definition.get_sub_feature_by_name(name) {
        drop(current); // Release the read borrow before write
        state.write().set_loading(name.to_string());
        let _ = cmd_tx.send(IoCommand::SetFeature {
            code: sub_feature.parent_code,
            name: name.to_string(),
            value,
        });
        return;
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
#[allow(dead_code)] // Used in tests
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

/// Process the refresh queue, sending up to PIPELINE_DEPTH commands
///
/// Returns the number of commands sent.
pub fn process_refresh_queue(state: &mut AppState, cmd_tx: &Sender<IoCommand>) -> usize {
    use crate::state::RefreshRequest;

    let mut sent = 0;

    // Send up to PIPELINE_DEPTH commands to keep the I/O thread busy
    while sent < PIPELINE_DEPTH {
        let Some(request) = state.next_refresh() else {
            break;
        };

        let result = match request {
            RefreshRequest::Feature { code, name } => {
                cmd_tx.send(IoCommand::RefreshFeature { code, name })
            }
            RefreshRequest::Group { group_id } => cmd_tx.send(IoCommand::RefreshGroup { group_id }),
        };

        if let Err(e) = result {
            tracing::error!("Failed to send refresh command: {}", e);
            break;
        }

        sent += 1;
    }

    if sent > 1 {
        tracing::debug!("Pipelined {} refresh commands", sent);
    }

    sent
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
    use msi_core::features::values::{AnyValue, BoundedValue};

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
