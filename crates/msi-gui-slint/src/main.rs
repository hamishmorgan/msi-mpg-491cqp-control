//! MSI Monitor Control GUI - Slint version
//!
//! This demonstrates Slint's separation of UI (.slint files) from business logic (Rust).

use msi_core::features::{Category, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::cell::RefCell;
use std::collections::HashMap;
use std::rc::Rc;
use std::sync::mpsc::{self, Receiver, Sender};
use std::time::Duration;

slint::include_modules!();

fn main() {
    msi_core::init_logging();

    // Initialize tokio runtime for zbus (used by Slint's desktop integration)
    let _rt = tokio::runtime::Runtime::new().expect("Failed to create Tokio runtime");
    let _guard = _rt.enter();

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

    // Shared state using Rc<RefCell<>> for interior mutability
    let state = Rc::new(RefCell::new(AppState {
        feature_values: HashMap::new(),
        loading_features: HashMap::new(),
        selected_category: None,
        search_query: String::new(),
    }));

    // Setup categories
    let categories: Vec<CategoryData> = Category::all()
        .iter()
        .map(|c| CategoryData {
            name: c.as_str().into(),
            selected: false,
        })
        .collect();
    app.set_categories(categories.as_slice().into());

    // Refresh callback
    let cmd_tx_refresh = cmd_tx.clone();
    app.on_refresh_all(move || {
        let _ = cmd_tx_refresh.send(MonitorCommand::RefreshAll);
    });

    // Set feature callback
    let cmd_tx_set = cmd_tx.clone();
    let state_set = state.clone();
    app.on_set_feature(move |name, value| {
        let name_str = name.to_string();
        if let Some(feature) = FEATURE_REGISTRY.get_by_name(&name_str) {
            state_set.borrow_mut().loading_features.insert(name_str.clone(), true);

            // For enum types, map index back to actual enum value
            let meta = feature.constraint.to_control_metadata();
            let actual_value = if !meta.enum_values.is_empty() {
                meta.enum_values.get(value as usize).copied().unwrap_or(value as u16)
            } else {
                value as u16
            };

            let _ = cmd_tx_set.send(MonitorCommand::SetFeature {
                code: feature.code,
                name: name_str,
                value: actual_value,
            });
        }
    });

    // Category selection callback
    let state_cat = state.clone();
    let app_weak_cat = app.as_weak();
    app.on_select_category(move |category| {
        let cat_str = category.to_string();
        let mut s = state_cat.borrow_mut();

        if cat_str.is_empty() {
            s.selected_category = None;
        } else {
            s.selected_category = Category::all()
                .iter()
                .find(|c| c.as_str() == cat_str)
                .copied();
        }

        // Update UI immediately
        if let Some(app) = app_weak_cat.upgrade() {
            app.set_selected_category(category);
            let features = build_features(&s.feature_values, &s.loading_features, s.selected_category, &s.search_query);
            app.set_features(features.as_slice().into());
        }
    });

    // Search callback
    let state_search = state.clone();
    let app_weak_search = app.as_weak();
    app.on_search_changed(move |query| {
        let mut s = state_search.borrow_mut();
        s.search_query = query.to_string();

        // Update UI immediately
        if let Some(app) = app_weak_search.upgrade() {
            let features = build_features(&s.feature_values, &s.loading_features, s.selected_category, &s.search_query);
            app.set_features(features.as_slice().into());
        }
    });

    // Main event loop - poll for I/O responses
    let app_weak = app.as_weak();
    let state_timer = state.clone();
    let timer = slint::Timer::default();
    timer.start(
        slint::TimerMode::Repeated,
        Duration::from_millis(50),
        move || {
            let app = match app_weak.upgrade() {
                Some(app) => app,
                None => return,
            };

            let mut s = state_timer.borrow_mut();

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
                            s.feature_values.insert(name, value);
                        }
                        app.set_is_refreshing(false);

                        // Update feature list
                        let features = build_features(&s.feature_values, &s.loading_features, s.selected_category, &s.search_query);
                        app.set_features(features.as_slice().into());
                    }
                    MonitorResponse::FeatureSet { name, value } => {
                        s.feature_values.insert(name.clone(), Some(value));
                        s.loading_features.remove(&name);

                        // Update feature list
                        let features = build_features(&s.feature_values, &s.loading_features, s.selected_category, &s.search_query);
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

struct AppState {
    feature_values: HashMap<String, Option<u16>>,
    loading_features: HashMap<String, bool>,
    selected_category: Option<Category>,
    search_query: String,
}

fn build_features(
    values: &HashMap<String, Option<u16>>,
    loading: &HashMap<String, bool>,
    category: Option<Category>,
    search: &str,
) -> Vec<FeatureData> {
    let features = FEATURE_REGISTRY.filter(category, search);

    features
        .iter()
        .map(|f| {
            let value = values.get(f.name).and_then(|v| *v).unwrap_or(0);
            let meta = f.constraint.to_control_metadata();
            let control_type: slint::SharedString = meta.control_type.as_str().into();
            let enum_options: Vec<slint::SharedString> =
                meta.enum_names.iter().map(|n| (*n).into()).collect();

            // For combobox, convert raw enum value to index position
            let display_value = if !meta.enum_values.is_empty() {
                meta.enum_values.iter().position(|&v| v == value).unwrap_or(0) as i32
            } else {
                value as i32
            };

            FeatureData {
                name: f.name.into(),
                description: f.description.into(),
                value: display_value,
                min: meta.min as i32,
                max: meta.max as i32,
                read_only: f.read_only,
                control_type,
                enum_options: enum_options.as_slice().into(),
                is_loading: *loading.get(f.name).unwrap_or(&false),
                category: f.category.as_str().into(),
                formatted_value: f.constraint.format_value(value).into(),
            }
        })
        .collect()
}

// I/O types and thread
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
