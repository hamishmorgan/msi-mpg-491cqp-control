//! MSI Monitor Control GUI - Tauri backend
//!
//! This demonstrates Tauri's architecture: Rust backend + Web frontend.
//! The frontend (HTML/CSS/JS) is completely separate from the Rust code.

use msi_core::features::{Category, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use serde::Serialize;
use std::sync::Mutex;
use tauri::State;

// Shared state
struct AppState {
    monitor: Option<Monitor>,
}

// Types for frontend communication
#[derive(Serialize, Clone)]
struct FeatureInfo {
    name: String,
    description: String,
    category: String,
    read_only: bool,
    control_type: String, // "slider", "checkbox", "combobox", "label"
    min: u16,
    max: u16,
    enum_options: Vec<String>,
    enum_values: Vec<u16>,
}

#[derive(Serialize, Clone)]
struct MonitorInfo {
    name: String,
    firmware: String,
    serial: String,
}

#[derive(Serialize, Clone)]
struct FeatureValue {
    name: String,
    value: Option<u16>,
    formatted: String,
}

#[derive(Serialize, Clone)]
struct CategoryInfo {
    id: String,
    name: String,
}

// Tauri commands (callable from JavaScript)
#[tauri::command]
fn get_monitor_info(state: State<Mutex<AppState>>) -> Result<MonitorInfo, String> {
    let app_state = state.lock().map_err(|e| e.to_string())?;
    let monitor = app_state
        .monitor
        .as_ref()
        .ok_or("Monitor not connected")?;

    let info = monitor.info();
    Ok(MonitorInfo {
        name: monitor.config().name.to_string(),
        firmware: info.firmware_version.to_string(),
        serial: info.serial_number.to_string(),
    })
}

#[tauri::command]
fn get_categories() -> Vec<CategoryInfo> {
    Category::all()
        .iter()
        .map(|c| CategoryInfo {
            id: c.as_str().to_lowercase().replace(" ", "_"),
            name: c.as_str().to_string(),
        })
        .collect()
}

#[tauri::command]
fn get_features() -> Vec<FeatureInfo> {
    FEATURE_REGISTRY
        .all()
        .iter()
        .map(|f| {
            let meta = f.constraint.to_control_metadata();
            let enum_options: Vec<String> = meta.enum_names.iter().map(|n| n.to_string()).collect();
            let enum_values: Vec<u16> = meta.enum_values.to_vec();

            FeatureInfo {
                name: f.name.to_string(),
                description: f.description.to_string(),
                category: f.category.as_str().to_string(),
                read_only: f.read_only,
                control_type: meta.control_type.as_str().to_string(),
                min: meta.min,
                max: meta.max,
                enum_options,
                enum_values,
            }
        })
        .collect()
}

#[tauri::command]
fn get_all_values(state: State<Mutex<AppState>>) -> Result<Vec<FeatureValue>, String> {
    let app_state = state.lock().map_err(|e| e.to_string())?;
    let monitor = app_state
        .monitor
        .as_ref()
        .ok_or("Monitor not connected")?;

    let values: Vec<FeatureValue> = FEATURE_REGISTRY
        .all()
        .iter()
        .map(|f| {
            let value = monitor.get_feature(f.code).ok();
            FeatureValue {
                name: f.name.to_string(),
                formatted: f.constraint.format_value(value.unwrap_or(0)),
                value,
            }
        })
        .collect();

    Ok(values)
}

#[tauri::command]
fn set_feature(state: State<Mutex<AppState>>, name: String, value: u16) -> Result<(), String> {
    let app_state = state.lock().map_err(|e| e.to_string())?;
    let monitor = app_state
        .monitor
        .as_ref()
        .ok_or("Monitor not connected")?;

    let feature = FEATURE_REGISTRY
        .get_by_name(&name)
        .ok_or_else(|| format!("Unknown feature: {}", name))?;

    monitor
        .set_feature(feature.code, value)
        .map_err(|e| e.to_string())
}

#[cfg_attr(mobile, tauri::mobile_entry_point)]
pub fn run() {
    msi_core::init_logging();

    // Try to open monitor
    let monitor = Monitor::open(DeviceIndex::new(0)).ok();
    if monitor.is_some() {
        tracing::info!("Monitor connected");
    } else {
        tracing::warn!("Failed to connect to monitor");
    }

    tauri::Builder::default()
        .manage(Mutex::new(AppState { monitor }))
        .invoke_handler(tauri::generate_handler![
            get_monitor_info,
            get_categories,
            get_features,
            get_all_values,
            set_feature,
        ])
        .run(tauri::generate_context!())
        .expect("error while running tauri application");
}
