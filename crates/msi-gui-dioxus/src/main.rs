//! MSI Monitor Control GUI - Dioxus version
//!
//! This demonstrates Dioxus's React-like architecture with RSX syntax.

use dioxus::prelude::*;
use msi_core::features::{Category, Constraint, Feature, FeatureCode, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::{self, Receiver, Sender};
use std::time::{Duration, Instant};

fn main() {
    tracing_subscriber::fmt()
        .with_env_filter(
            tracing_subscriber::EnvFilter::try_from_default_env()
                .unwrap_or_else(|_| tracing_subscriber::EnvFilter::new("info")),
        )
        .with_target(false)
        .init();

    dioxus::launch(App);
}

// Global state
#[derive(Clone)]
struct AppState {
    monitor_info: Option<String>,
    error_message: Option<String>,
    feature_values: HashMap<String, Option<u16>>,
    selected_category: Option<Category>,
    search_query: String,
    loading_features: HashMap<String, bool>,
    is_refreshing: bool,
}

impl Default for AppState {
    fn default() -> Self {
        Self {
            monitor_info: None,
            error_message: None,
            feature_values: HashMap::new(),
            selected_category: None,
            search_query: String::new(),
            loading_features: HashMap::new(),
            is_refreshing: true,
        }
    }
}

// I/O command/response types
#[derive(Debug, Clone)]
enum MonitorCommand {
    SetFeature { code: FeatureCode, name: String, value: u16 },
    RefreshAll,
}

#[derive(Debug, Clone)]
enum MonitorResponse {
    Connected { info: String },
    Disconnected { error: String },
    AllValues { values: HashMap<String, Option<u16>> },
    FeatureSet { name: String, value: u16 },
    Error { message: String },
}

#[component]
fn App() -> Element {
    // State signals
    let mut state = use_signal(AppState::default);
    let mut pending_sets = use_signal(HashMap::<String, (u16, Instant)>::new);

    // I/O channels (created once)
    let channels = use_signal(|| {
        let (cmd_tx, cmd_rx) = mpsc::channel::<MonitorCommand>();
        let (resp_tx, resp_rx) = mpsc::channel::<MonitorResponse>();

        // Spawn I/O thread
        std::thread::spawn(move || {
            monitor_io_thread(cmd_rx, resp_tx);
        });

        // Initial refresh
        let _ = cmd_tx.send(MonitorCommand::RefreshAll);

        (cmd_tx, resp_rx)
    });

    let cmd_tx = channels.read().0.clone();

    // Poll for responses
    use_effect(move || {
        let interval = std::time::Duration::from_millis(50);
        loop {
            std::thread::sleep(interval);

            let (_, ref resp_rx) = *channels.read();

            // Process responses
            while let Ok(response) = resp_rx.try_recv() {
                let mut s = state.write();
                match response {
                    MonitorResponse::Connected { info } => {
                        s.monitor_info = Some(info);
                        s.error_message = None;
                    }
                    MonitorResponse::Disconnected { error } => {
                        s.error_message = Some(error);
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
                    }
                    MonitorResponse::Error { message } => {
                        tracing::warn!("I/O error: {}", message);
                        s.is_refreshing = false;
                    }
                }
            }

            // Flush debounced sets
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
                if let Some(feature) = FEATURE_REGISTRY.get_by_name(&name) {
                    state.write().loading_features.insert(name.clone(), true);
                    let (ref cmd_tx, _) = *channels.read();
                    let _ = cmd_tx.send(MonitorCommand::SetFeature {
                        code: feature.code,
                        name,
                        value,
                    });
                }
            }
        }
    });

    let current_state = state.read();

    // Filter features
    let features: Vec<&Feature> = {
        let mut features: Vec<_> = if let Some(category) = current_state.selected_category {
            FEATURE_REGISTRY.by_category(category)
        } else {
            FEATURE_REGISTRY.all().iter().collect()
        };

        if !current_state.search_query.is_empty() {
            let query = current_state.search_query.to_lowercase();
            features.retain(|f| {
                f.name.to_lowercase().contains(&query)
                    || f.description.to_lowercase().contains(&query)
            });
        }

        features
    };

    let categories = [
        Category::Display,
        Category::Gaming,
        Category::KVM,
        Category::Audio,
        Category::RGB,
        Category::OLED,
        Category::Power,
        Category::System,
    ];

    rsx! {
        style { {include_str!("style.css")} }

        div { class: "app",
            // Header
            header { class: "header",
                div { class: "header-left",
                    h1 { "MSI Monitor Control" }
                    p { class: "monitor-info",
                        {current_state.monitor_info.as_deref().unwrap_or("Not connected")}
                    }
                }
                div { class: "header-right",
                    if current_state.is_refreshing {
                        span { "Refreshing..." }
                    } else {
                        button {
                            onclick: move |_| {
                                state.write().is_refreshing = true;
                                let _ = cmd_tx.send(MonitorCommand::RefreshAll);
                            },
                            "Refresh All"
                        }
                    }
                }
            }

            // Error message
            if let Some(error) = &current_state.error_message {
                div { class: "error", {error.clone()} }
            }

            div { class: "main",
                // Sidebar
                aside { class: "sidebar",
                    h3 { "Categories" }
                    button {
                        class: if current_state.selected_category.is_none() { "selected" } else { "" },
                        onclick: move |_| {
                            state.write().selected_category = None;
                        },
                        "All Features"
                    }
                    for category in categories {
                        button {
                            class: if current_state.selected_category == Some(category) { "selected" } else { "" },
                            onclick: move |_| {
                                state.write().selected_category = Some(category);
                            },
                            {category.as_str()}
                        }
                    }
                }

                // Content
                div { class: "content",
                    // Search
                    div { class: "search",
                        label { "Search:" }
                        input {
                            r#type: "text",
                            placeholder: "Filter features...",
                            value: "{current_state.search_query}",
                            oninput: move |evt| {
                                state.write().search_query = evt.value();
                            },
                        }
                        button {
                            onclick: move |_| {
                                state.write().search_query.clear();
                            },
                            "Clear"
                        }
                    }

                    // Feature list
                    div { class: "feature-list",
                        for feature in features {
                            {
                                let (control_type, min_val, max_val, enum_values, enum_names) = match &feature.constraint {
                                    Constraint::Range { min, max } => ("slider".to_string(), *min, *max, vec![], vec![]),
                                    Constraint::Boolean => ("checkbox".to_string(), 0, 1, vec![], vec![]),
                                    Constraint::Enum { values, names } => (
                                        "combobox".to_string(),
                                        0,
                                        values.len() as u16,
                                        values.to_vec(),
                                        names.iter().map(|s| s.to_string()).collect(),
                                    ),
                                    Constraint::Any => ("label".to_string(), 0, 65535, vec![], vec![]),
                                };
                                rsx! {
                                    FeatureRow {
                                        feature_name: feature.name.to_string(),
                                        feature_desc: feature.description.to_string(),
                                        read_only: feature.read_only,
                                        control_type: control_type,
                                        min_val: min_val,
                                        max_val: max_val,
                                        enum_values: enum_values,
                                        enum_names: enum_names,
                                        value: current_state.feature_values.get(feature.name).and_then(|v| *v),
                                        is_loading: current_state.loading_features.get(feature.name).copied().unwrap_or(false),
                                        on_change: move |(name, value): (String, u16)| {
                                            pending_sets.write().insert(name.clone(), (value, Instant::now()));
                                            state.write().feature_values.insert(name, Some(value));
                                        },
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

#[component]
fn FeatureRow(
    feature_name: String,
    feature_desc: String,
    read_only: bool,
    control_type: String,
    min_val: u16,
    max_val: u16,
    enum_values: Vec<u16>,
    enum_names: Vec<String>,
    value: Option<u16>,
    is_loading: bool,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    let current = value.unwrap_or(0);
    let name = feature_name.clone();
    let name2 = feature_name.clone();
    let name3 = feature_name.clone();

    rsx! {
        div { class: "feature-row",
            // Name and description
            div { class: "feature-info",
                span { class: "feature-name", {feature_name.clone()} }
                span { class: "feature-desc", {feature_desc} }
            }

            // Control
            div { class: "feature-control",
                if read_only {
                    span { class: "readonly-value", {format!("{}", current)} }
                } else if control_type == "slider" {
                    input {
                        r#type: "range",
                        min: "{min_val}",
                        max: "{max_val}",
                        value: "{current}",
                        disabled: is_loading,
                        oninput: move |evt| {
                            if let Ok(v) = evt.value().parse::<u16>() {
                                on_change.call((name.clone(), v));
                            }
                        },
                    }
                    span { class: "slider-value", {format!("{}", current)} }
                } else if control_type == "checkbox" {
                    input {
                        r#type: "checkbox",
                        checked: current != 0,
                        disabled: is_loading,
                        onchange: move |evt| {
                            let v = if evt.checked() { 1 } else { 0 };
                            on_change.call((name2.clone(), v));
                        },
                    }
                } else if control_type == "combobox" {
                    select {
                        disabled: is_loading,
                        onchange: move |evt| {
                            if let Ok(idx) = evt.value().parse::<usize>() {
                                if idx < enum_values.len() {
                                    on_change.call((name3.clone(), enum_values[idx]));
                                }
                            }
                        },
                        for (idx, opt_name) in enum_names.iter().enumerate() {
                            option {
                                value: "{idx}",
                                selected: idx < enum_values.len() && enum_values[idx] == current,
                                {opt_name.clone()}
                            }
                        }
                    }
                } else {
                    span { {format!("{}", current)} }
                }
            }

            // Status
            div { class: "feature-status",
                if is_loading {
                    span { "Saving..." }
                }
            }
        }
    }
}

fn monitor_io_thread(cmd_rx: Receiver<MonitorCommand>, resp_tx: Sender<MonitorResponse>) {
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
        match cmd_rx.recv() {
            Ok(MonitorCommand::SetFeature { code, name, value }) => {
                match monitor.set_feature(code, value) {
                    Ok(_) => {
                        let _ = resp_tx.send(MonitorResponse::FeatureSet { name, value });
                    }
                    Err(e) => {
                        let _ = resp_tx.send(MonitorResponse::Error {
                            message: format!("Failed to set {}: {}", name, e),
                        });
                    }
                }
            }
            Ok(MonitorCommand::RefreshAll) => {
                let mut values = HashMap::new();
                for feature in FEATURE_REGISTRY.all() {
                    let value = monitor.get_feature(feature.code).ok();
                    values.insert(feature.name.to_string(), value);
                }
                let _ = resp_tx.send(MonitorResponse::AllValues { values });
            }
            Err(_) => {
                tracing::info!("I/O thread shutting down");
                break;
            }
        }
    }
}
