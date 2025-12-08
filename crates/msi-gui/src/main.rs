//! MSI Monitor Control GUI - Dioxus version

mod components;
mod io_thread;
mod polling;
mod state;

use components::{render_feature_list, Header, SearchBar, Sidebar};
use dioxus::prelude::*;
use msi_core::features::FEATURE_REGISTRY;
use polling::{auto_dismiss_errors, flush_pending_sets, process_response};
use state::{AppState, MonitorCommand, MonitorResponse};
use std::collections::HashMap;
use std::sync::mpsc;
use std::time::{Duration, Instant};

fn main() {
    msi_core::logging::init_file_logging();
    dioxus::launch(App);
}

#[component]
fn App() -> Element {
    let mut state = use_signal(AppState::default);
    let mut pending_sets = use_signal(HashMap::<String, (u16, Instant)>::new);

    // I/O channels (created once)
    let channels = use_signal(|| {
        let (cmd_tx, cmd_rx) = mpsc::channel::<MonitorCommand>();
        let (resp_tx, resp_rx) = mpsc::channel::<MonitorResponse>();

        std::thread::spawn(move || {
            io_thread::monitor_io_thread(cmd_rx, resp_tx);
        });

        let _ = cmd_tx.send(MonitorCommand::RefreshAll);
        (cmd_tx, resp_rx)
    });

    let cmd_tx = channels.read().0.clone();

    // Poll for responses
    let _poller = use_coroutine(move |_rx: UnboundedReceiver<()>| async move {
        loop {
            tokio::time::sleep(Duration::from_millis(50)).await;

            let (_, ref resp_rx) = *channels.read();
            while let Ok(response) = resp_rx.try_recv() {
                process_response(&mut state, response);
            }

            auto_dismiss_errors(&mut state);
            flush_pending_sets(&mut state, &mut pending_sets, &channels);
        }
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
                on_refresh: move |_| {
                    state.write().is_refreshing = true;
                    let _ = cmd_tx.send(MonitorCommand::RefreshAll);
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
                        {render_feature_list(&features, &current_state, state, pending_sets)}
                    }
                }
            }
        }
    }
}
