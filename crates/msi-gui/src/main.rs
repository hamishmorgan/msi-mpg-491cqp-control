//! MSI Monitor Control GUI - Dioxus version

mod components;
mod io_thread;
mod polling;
mod state;

use components::{Header, SearchBar, Sidebar, render_feature_list};
use dioxus::prelude::*;
use msi_core::features::{FEATURE_GROUPS, FEATURE_REGISTRY};
use polling::{Debouncer, apply_response, process_refresh_queue, try_dismiss_errors};
use state::{AppState, MonitorCommand, MonitorResponse};
use std::sync::mpsc::{self, Sender};
use std::time::{Duration, Instant};
use tokio::sync::mpsc as tokio_mpsc;

fn main() {
    msi_core::logging::init_file_logging();
    dioxus::launch(App);
}

#[component]
fn App() -> Element {
    let mut state = use_signal(AppState::default);
    let debouncer = use_signal(Debouncer::new);

    // I/O channels (created once, stored in a signal for the coroutine to access)
    // We store just the cmd_tx since the coroutine owns the resp_rx
    let cmd_tx = use_signal(|| {
        let (cmd_tx, cmd_rx) = mpsc::channel::<MonitorCommand>();
        let (resp_tx, resp_rx) = tokio_mpsc::unbounded_channel::<MonitorResponse>();

        // Spawn the I/O thread - it blocks on cmd_rx and sends to resp_tx
        std::thread::spawn(move || {
            io_thread::monitor_io_thread(cmd_rx, resp_tx);
        });

        // Spawn the response handler coroutine with access to cmd_tx for queue processing
        spawn_response_handler(resp_rx, state, debouncer, cmd_tx.clone());

        // Queue initial refresh of all features
        queue_all_features(&mut state.write(), &cmd_tx);

        cmd_tx
    });

    let current_state = state.read();
    let features =
        FEATURE_REGISTRY.filter(current_state.selected_category, &current_state.search_query);

    rsx! {
        style { {include_str!("style.css")} }

        div { class: "app",
            Header {
                monitor_info: current_state.monitor_info.clone(),
                is_refreshing: current_state.is_refreshing,
                on_refresh: {
                    let cmd_tx = cmd_tx.read().clone();
                    move |_| {
                        queue_all_features(&mut state.write(), &cmd_tx);
                    }
                },
            }

            if let Some(error) = &current_state.error_message {
                div { class: "error", {error.clone()} }
            }

            div { class: "main",
                Sidebar {
                    selected_category: current_state.selected_category,
                    on_select: move |category| {
                        state.write().selected_category = category;
                    },
                }

                div { class: "content",
                    SearchBar {
                        search_query: current_state.search_query.clone(),
                        on_change: move |query| {
                            state.write().search_query = query;
                        },
                        on_clear: move |_| {
                            state.write().search_query.clear();
                        },
                    }

                    div { class: "feature-list",
                        {render_feature_list(&features, &current_state, state, debouncer, cmd_tx)}
                    }
                }
            }
        }
    }
}

/// Queue all features for refresh and start processing
///
/// This populates the refresh queue with all registered features.
/// Composite groups are queued as groups (one read, all sub-features decoded).
/// Regular features are queued individually.
fn queue_all_features(state: &mut AppState, cmd_tx: &Sender<MonitorCommand>) {
    tracing::info!("queue_all_features: starting refresh of all features");
    state.start_refresh();

    let mut processed_groups = std::collections::HashSet::new();
    let mut feature_count = 0;
    let mut group_count = 0;

    for feature in FEATURE_REGISTRY.all() {
        // Check if feature belongs to a composite group with sub-features
        if let Some(group_id) = feature.group {
            if processed_groups.contains(&group_id) {
                continue;
            }

            if let Some(group) = FEATURE_GROUPS.get(&group_id)
                && !group.sub_features.is_empty()
            {
                processed_groups.insert(group_id);
                // Queue the GROUP (reads parent once, decodes all sub-features)
                let sub_feature_names: Vec<String> = group
                    .sub_features
                    .iter()
                    .map(|sf| format!("{}_{}", group.name, sf.name))
                    .collect();
                tracing::debug!(
                    "Queueing group {:?} with {} sub-features",
                    group_id,
                    sub_feature_names.len()
                );
                state.queue_group(group_id, sub_feature_names);
                group_count += 1;
                continue;
            }
        }

        // Regular feature
        tracing::trace!("Queueing feature: {}", feature.name);
        state.queue_feature(feature.code, feature.name.to_string());
        feature_count += 1;
    }

    tracing::info!(
        "queue_all_features: queued {} features and {} groups (total queue_len={}, loading_count={})",
        feature_count,
        group_count,
        state.refresh_queue.len(),
        state.loading_features.len()
    );

    // Start processing the queue
    tracing::debug!("queue_all_features: starting queue processing");
    let sent = process_refresh_queue(state, cmd_tx);
    tracing::debug!(
        "queue_all_features: process_refresh_queue returned {}",
        sent
    );
}

/// Spawn the async response handler
///
/// This runs as a coroutine that:
/// 1. Awaits responses from the I/O thread (no busy polling)
/// 2. Processes the refresh queue when items complete
/// 3. Periodically checks for error dismissal and debounce flushing
fn spawn_response_handler(
    mut resp_rx: tokio_mpsc::UnboundedReceiver<MonitorResponse>,
    mut state: Signal<AppState>,
    mut debouncer: Signal<Debouncer>,
    cmd_tx: Sender<MonitorCommand>,
) {
    spawn(async move {
        // Timer for periodic housekeeping (error dismissal, debounce flush)
        let mut housekeeping_interval = tokio::time::interval(Duration::from_millis(100));

        loop {
            tokio::select! {
                // Wait for response from I/O thread
                response = resp_rx.recv() => {
                    match response {
                        Some(resp) => {
                            tracing::debug!("Response handler received: {:?}", resp);
                            // Hold the write guard for both operations to prevent race conditions
                            let mut app_state = state.write();
                            tracing::debug!(
                                "Before apply_response: queue_len={}, loading_count={}, is_refreshing={}",
                                app_state.refresh_queue.len(),
                                app_state.loading_features.len(),
                                app_state.is_refreshing
                            );
                            let should_process_queue = apply_response(&mut app_state, resp);
                            tracing::debug!(
                                "After apply_response: should_process_queue={}, queue_len={}, loading_count={}, is_refreshing={}",
                                should_process_queue,
                                app_state.refresh_queue.len(),
                                app_state.loading_features.len(),
                                app_state.is_refreshing
                            );

                            // If a refresh completed, process the next item in queue
                            if should_process_queue {
                                tracing::debug!("Calling process_refresh_queue from response handler");
                                let sent = process_refresh_queue(&mut app_state, &cmd_tx);
                                tracing::debug!("process_refresh_queue returned: {}", sent);
                            }
                        }
                        None => {
                            // Channel closed, I/O thread exited
                            tracing::warn!("I/O thread channel closed");
                            break;
                        }
                    }
                }

                // Periodic housekeeping
                _ = housekeeping_interval.tick() => {
                    let now = Instant::now();

                    // Dismiss old error messages
                    try_dismiss_errors(&mut state.write(), now, Duration::from_secs(5));

                    // Flush any pending debounced feature sets
                    debouncer.write().flush(&mut state, now);
                }
            }
        }
    });
}
