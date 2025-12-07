//! MSI Monitor Control GUI - Slint version
//!
//! This demonstrates Slint's separation of UI (.slint files) from business logic (Rust).

use msi_core::features::{Category, Constraint, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::{self, Receiver, Sender};
use std::time::{Duration, Instant};

slint::include_modules!();

fn main() {
    // Setup logging
    tracing_subscriber::fmt()
        .with_env_filter(
            tracing_subscriber::EnvFilter::try_from_default_env()
                .unwrap_or_else(|_| tracing_subscriber::EnvFilter::new("info")),
        )
        .with_target(false)
        .init();

    let app = MainWindow::new().unwrap();

    // Setup I/O thread communication
    let (cmd_tx, cmd_rx) = mpsc::channel::<MonitorCommand>();
    let (resp_tx, resp_rx) = mpsc::channel::<MonitorResponse>();

    // Spawn I/O thread
    std::thread::spawn(move || {
        monitor_io_thread(cmd_rx, resp_tx);
    });

    // Initial refresh
    let _ = cmd_tx.send(MonitorCommand::RefreshAll);

    // Setup categories
    let categories: Vec<CategoryData> = [
        Category::Display,
        Category::Gaming,
        Category::KVM,
        Category::Audio,
        Category::RGB,
        Category::OLED,
        Category::Power,
        Category::System,
    ]
    .iter()
    .map(|c| CategoryData {
        name: c.as_str().into(),
        selected: false,
    })
    .collect();
    app.set_categories(categories.as_slice().into());

    // State
    let mut feature_values: HashMap<String, Option<u16>> = HashMap::new();
    let mut loading_features: HashMap<String, bool> = HashMap::new();
    let mut pending_sets: HashMap<String, (u16, Instant)> = HashMap::new();
    let mut selected_category: Option<Category> = None;
    let mut search_query = String::new();

    // Callbacks
    let cmd_tx_refresh = cmd_tx.clone();
    app.on_refresh_all(move || {
        let _ = cmd_tx_refresh.send(MonitorCommand::RefreshAll);
    });

    let cmd_tx_set = cmd_tx.clone();
    let app_weak = app.as_weak();
    app.on_set_feature(move |name, value| {
        let name_str = name.to_string();
        if let Some(feature) = FEATURE_REGISTRY.get_by_name(&name_str) {
            let _ = cmd_tx_set.send(MonitorCommand::SetFeature {
                code: feature.code,
                name: name_str,
                value: value as u16,
            });
        }
    });

    let app_weak_cat = app.as_weak();
    app.on_select_category(move |category| {
        // This would need to trigger a re-render with filtered features
        // For now, we'll handle this in the main loop
        tracing::info!("Category selected: {}", category);
    });

    app.on_search_changed(move |query| {
        tracing::info!("Search: {}", query);
    });

    // Helper to build feature list
    fn build_features(
        values: &HashMap<String, Option<u16>>,
        loading: &HashMap<String, bool>,
        category: Option<Category>,
        search: &str,
    ) -> Vec<FeatureData> {
        let mut features: Vec<_> = if let Some(cat) = category {
            FEATURE_REGISTRY.by_category(cat)
        } else {
            FEATURE_REGISTRY.all().iter().collect()
        };

        // Apply search filter
        if !search.is_empty() {
            let query = search.to_lowercase();
            features.retain(|f| {
                f.name.to_lowercase().contains(&query)
                    || f.description.to_lowercase().contains(&query)
            });
        }

        features
            .iter()
            .map(|f| {
                let value = values.get(f.name).and_then(|v| *v).unwrap_or(0);
                let (control_type, min, max, enum_options) = match &f.constraint {
                    Constraint::Range { min, max } => {
                        ("slider".into(), *min as i32, *max as i32, Vec::new())
                    }
                    Constraint::Boolean => ("checkbox".into(), 0, 1, Vec::new()),
                    Constraint::Enum { values: _, names } => {
                        let opts: Vec<slint::SharedString> =
                            names.iter().map(|n| (*n).into()).collect();
                        ("combobox".into(), 0, names.len() as i32 - 1, opts)
                    }
                    Constraint::Any => ("label".into(), 0, 65535, Vec::new()),
                };

                FeatureData {
                    name: f.name.into(),
                    description: f.description.into(),
                    value: value as i32,
                    min,
                    max,
                    read_only: f.read_only,
                    control_type,
                    enum_options: enum_options.as_slice().into(),
                    is_loading: *loading.get(f.name).unwrap_or(&false),
                    category: f.category.as_str().into(),
                }
            })
            .collect()
    }

    // Main event loop
    let app_weak = app.as_weak();
    let timer = slint::Timer::default();
    timer.start(
        slint::TimerMode::Repeated,
        Duration::from_millis(50),
        move || {
            let app = app_weak.unwrap();

            // Process responses
            while let Ok(response) = resp_rx.try_recv() {
                match response {
                    MonitorResponse::Connected { info } => {
                        app.set_monitor_info(info.into());
                        app.set_error_message("".into());
                    }
                    MonitorResponse::Disconnected { error } => {
                        app.set_error_message(error.into());
                    }
                    MonitorResponse::AllValues { values } => {
                        for (name, value) in values {
                            feature_values.insert(name, value);
                        }
                        app.set_is_refreshing(false);

                        // Update feature list
                        let features =
                            build_features(&feature_values, &loading_features, selected_category, &search_query);
                        app.set_features(features.as_slice().into());
                    }
                    MonitorResponse::FeatureSet { name, value } => {
                        feature_values.insert(name.clone(), Some(value));
                        loading_features.remove(&name);

                        // Update feature list
                        let features =
                            build_features(&feature_values, &loading_features, selected_category, &search_query);
                        app.set_features(features.as_slice().into());
                    }
                    MonitorResponse::Error { message } => {
                        tracing::warn!("I/O error: {}", message);
                        app.set_is_refreshing(false);
                    }
                }
            }
        },
    );

    app.run().unwrap();
}

// I/O types and thread (same as egui version)
#[derive(Debug, Clone)]
enum MonitorCommand {
    SetFeature {
        code: msi_core::features::FeatureCode,
        name: String,
        value: u16,
    },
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
