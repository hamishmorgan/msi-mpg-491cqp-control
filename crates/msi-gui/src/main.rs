//! MSI Monitor Control GUI - Dioxus version

mod components;
mod controls;
mod icons;
mod io_thread;
mod polling;
mod rendering;
mod state;

use components::{Header, SearchBar, Sidebar, render_feature_list};
use dioxus::prelude::*;
use msi_core::catalog::Catalog;
use polling::{Debouncer, ResponseBatcher, process_refresh_queue, try_dismiss_errors};
use state::{AppState, IoCommand, IoResponse};
use std::sync::mpsc::{self, Sender};
use std::time::{Duration, Instant};
use tokio::sync::mpsc as tokio_mpsc;

fn main() {
    msi_core::logging::init_file_logging();
    dioxus::LaunchBuilder::desktop()
        .with_cfg(
            dioxus::desktop::Config::new().with_window(
                dioxus::desktop::WindowBuilder::new()
                    .with_title("MSI Monitor Control")
                    .with_inner_size(dioxus::desktop::LogicalSize::new(1024, 768)),
            ),
        )
        .launch(App);
}

#[component]
fn App() -> Element {
    let mut state = use_signal(AppState::default);
    let debouncer = use_signal(Debouncer::new);
    let mut hue_primary = use_signal(|| 70u16); // Default primary hue (accent will be 250 blue)
    let mut dark_mode = use_signal(|| false);

    // Create the catalog once for the lifetime of the app
    let catalog = use_hook(Catalog::new);

    // I/O channels (created once, stored in a signal for the coroutine to access)
    // We store just the cmd_tx since the coroutine owns the resp_rx
    let cmd_tx = use_signal(|| {
        let (cmd_tx, cmd_rx) = mpsc::channel::<IoCommand>();
        let (resp_tx, resp_rx) = tokio_mpsc::unbounded_channel::<IoResponse>();

        // Spawn the I/O thread - it blocks on cmd_rx and sends to resp_tx
        // Catalog is Copy so we can move it into the thread
        std::thread::spawn(move || {
            io_thread::monitor_io_thread(&catalog, cmd_rx, resp_tx);
        });

        // Spawn the response handler coroutine with access to cmd_tx for queue processing
        // It will queue initial refresh when the monitor connects
        spawn_response_handler(resp_rx, state, debouncer, cmd_tx.clone());

        cmd_tx
    });

    let current_state = state.read();
    // Get features from the connected monitor's definition (if connected)
    let features: Vec<_> = current_state
        .definition
        .map(|def| {
            def.filter_features(current_state.selected_category, &current_state.search_query)
        })
        .unwrap_or_default();

    let primary_hue = *hue_primary.read();
    let accent_hue = (primary_hue + 180) % 360; // Inverse on color wheel
    let is_dark = *dark_mode.read();
    let app_class = if is_dark { "app dark" } else { "app" };
    let app_style = format!(
        "--hue-primary: {}; --hue-accent: {}",
        primary_hue, accent_hue
    );

    rsx! {
        style { {include_str!("style.css")} }

        div { class: "{app_class}", style: "{app_style}",
            Header {
                monitor_info: current_state.monitor_info.clone(),
                is_refreshing: current_state.is_refreshing,
                hue_primary: primary_hue,
                is_dark: is_dark,
                on_refresh: {
                    let cmd_tx = cmd_tx.read().clone();
                    move |_| {
                        queue_all_features(&mut state.write(), &cmd_tx);
                    }
                },
                on_hue_change: move |hue: u16| {
                    hue_primary.set(hue);
                },
                on_dark_mode_toggle: move |_| {
                    dark_mode.set(!dark_mode());
                },
            }

            if let Some(error) = &current_state.error_message {
                div {
                    class: "error",
                    role: "alert",
                    aria_live: "polite",
                    {error.clone()}
                }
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
fn queue_all_features(state: &mut AppState, cmd_tx: &Sender<IoCommand>) {
    // Only queue if we have a connected monitor with a definition
    let Some(definition) = state.definition else {
        tracing::debug!("Cannot queue features: no monitor connected yet");
        return;
    };

    tracing::info!("Refreshing all features");
    state.reset_refresh();

    let mut processed_groups = std::collections::HashSet::new();
    let mut feature_count = 0;
    let mut group_count = 0;

    for feature in definition.features() {
        // Check if feature belongs to a composite group with sub-features
        if let Some(group_id) = feature.group
            && !processed_groups.contains(&group_id)
            && let Some(group) = definition.get_composite_group(group_id)
        {
            processed_groups.insert(group_id);
            // Queue the GROUP (reads parent once, decodes all sub-features)
            let sub_feature_names: Vec<String> = group
                .sub_features
                .iter()
                .map(|sf| format!("{}_{}", group.name, sf.name))
                .collect();
            state.queue_group(group_id, sub_feature_names);
            group_count += 1;
            continue;
        }

        // Regular feature
        state.queue_feature(feature.code, feature.name.to_string());
        feature_count += 1;
    }

    tracing::debug!(
        "Queued {} features and {} groups",
        feature_count,
        group_count
    );

    // Start processing the queue
    process_refresh_queue(state, cmd_tx);
}

/// Spawn the async response handler
///
/// This runs as a coroutine that:
/// 1. Awaits responses from the I/O thread (no busy polling)
/// 2. Batches multiple responses arriving together to reduce re-renders
/// 3. Processes the refresh queue when items complete
/// 4. Periodically checks for error dismissal and debounce flushing
fn spawn_response_handler(
    mut resp_rx: tokio_mpsc::UnboundedReceiver<IoResponse>,
    mut state: Signal<AppState>,
    mut debouncer: Signal<Debouncer>,
    cmd_tx: Sender<IoCommand>,
) {
    // Housekeeping interval for error dismissal and debounce flushing
    const HOUSEKEEPING_INTERVAL_MS: u64 = 100;

    spawn(async move {
        let mut housekeeping_interval =
            tokio::time::interval(Duration::from_millis(HOUSEKEEPING_INTERVAL_MS));

        loop {
            tokio::select! {
                response = resp_rx.recv() => {
                    match response {
                        Some(first_resp) => {
                            // Batch this response with any others immediately available
                            let mut batcher = ResponseBatcher::new();
                            batcher.add(first_resp);

                            // Drain all immediately available responses
                            while let Ok(resp) = resp_rx.try_recv() {
                                batcher.add(resp);
                            }

                            // Apply all batched responses in a single state update
                            let has_connected = batcher.has_connected();
                            let should_process_queue = batcher.should_process_queue();
                            let count = {
                                let mut app_state = state.write();
                                let count = batcher.apply(&mut app_state);

                                // When newly connected, queue all features for refresh
                                if has_connected {
                                    queue_all_features(&mut app_state, &cmd_tx);
                                } else if should_process_queue {
                                    process_refresh_queue(&mut app_state, &cmd_tx);
                                }
                                count
                            };

                            if count > 1 {
                                tracing::debug!("Batched {} responses into single state update", count);
                            }
                        }
                        None => {
                            tracing::warn!("I/O thread channel closed");
                            break;
                        }
                    }
                }

                _ = housekeeping_interval.tick() => {
                    let now = Instant::now();
                    try_dismiss_errors(&mut state.write(), now, Duration::from_secs(5));
                    debouncer.write().flush(&mut state, now);
                }
            }
        }
    });
}
