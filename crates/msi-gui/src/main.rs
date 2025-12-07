//! MSI Monitor Control GUI with Async I/O

use eframe::egui;
use msi_core::features::{Category, Constraint, Feature, FeatureCode, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::{self, Receiver, Sender};
use std::time::{Duration, Instant};

fn main() -> Result<(), eframe::Error> {
    // Setup logging
    tracing_subscriber::fmt()
        .with_env_filter(
            tracing_subscriber::EnvFilter::try_from_default_env()
                .unwrap_or_else(|_| tracing_subscriber::EnvFilter::new("info")),
        )
        .with_target(false)
        .init();

    let options = eframe::NativeOptions {
        viewport: egui::ViewportBuilder::default()
            .with_inner_size([1200.0, 750.0])
            .with_min_inner_size([900.0, 600.0]),
        ..Default::default()
    };

    eframe::run_native(
        "MSI Monitor Control",
        options,
        Box::new(|_cc| Ok(Box::new(MonitorApp::new()))),
    )
}

// Commands sent from UI thread to I/O thread
#[derive(Debug, Clone)]
enum MonitorCommand {
    SetFeature { code: FeatureCode, name: String, value: u16 },
    RefreshAll,
}

// Responses sent from I/O thread to UI thread
#[derive(Debug, Clone)]
enum MonitorResponse {
    Connected { info: String },
    Disconnected { error: String },
    AllValues { values: HashMap<String, Option<u16>> },
    FeatureSet { name: String, value: u16 },
    Error { message: String },
}

struct MonitorApp {
    // Communication channels
    cmd_tx: Sender<MonitorCommand>,
    resp_rx: Receiver<MonitorResponse>,

    // UI state
    monitor_info: Option<String>,
    error_message: Option<String>,
    feature_values: HashMap<String, Option<u16>>,
    selected_category: Option<Category>,
    search_query: String,

    // Loading states
    loading_features: HashMap<String, bool>,
    is_refreshing: bool,

    // Debouncing for sliders
    pending_sets: HashMap<String, (u16, Instant)>,
}

impl MonitorApp {
    fn new() -> Self {
        let (cmd_tx, cmd_rx) = mpsc::channel();
        let (resp_tx, resp_rx) = mpsc::channel();

        // Spawn I/O thread
        std::thread::spawn(move || {
            monitor_io_thread(cmd_rx, resp_tx);
        });

        // Request initial full refresh
        let _ = cmd_tx.send(MonitorCommand::RefreshAll);

        Self {
            cmd_tx,
            resp_rx,
            monitor_info: None,
            error_message: None,
            feature_values: HashMap::new(),
            selected_category: None,
            search_query: String::new(),
            loading_features: HashMap::new(),
            is_refreshing: true,
            pending_sets: HashMap::new(),
        }
    }

    fn process_responses(&mut self, ctx: &egui::Context) {
        // Process all available responses without blocking
        while let Ok(response) = self.resp_rx.try_recv() {
            match response {
                MonitorResponse::Connected { info } => {
                    self.monitor_info = Some(info);
                    self.error_message = None;
                    tracing::info!("Monitor connected");
                }
                MonitorResponse::Disconnected { error } => {
                    self.error_message = Some(error);
                    self.monitor_info = None;
                    tracing::error!("Monitor disconnected");
                }
                MonitorResponse::AllValues { values } => {
                    // Update all values from manual refresh
                    for (name, value) in values {
                        self.feature_values.insert(name, value);
                    }
                    self.is_refreshing = false;
                    ctx.request_repaint();
                }
                MonitorResponse::FeatureSet { name, value } => {
                    self.feature_values.insert(name.clone(), Some(value));
                    self.loading_features.remove(&name);
                    tracing::info!("Set {} = {}", name, value);
                    ctx.request_repaint();
                }
                MonitorResponse::Error { message } => {
                    tracing::warn!("I/O error: {}", message);
                    self.is_refreshing = false;
                }
            }
        }
    }

    fn flush_pending_sets(&mut self) {
        let now = Instant::now();
        // Increased from 150ms to 300ms for smoother slider dragging
        // Gives users more time to finish adjusting before SET fires
        let debounce_delay = Duration::from_millis(300);

        let mut to_send = Vec::new();
        self.pending_sets.retain(|name, (value, timestamp)| {
            if now.duration_since(*timestamp) >= debounce_delay {
                to_send.push((name.clone(), *value));
                false // Remove from pending
            } else {
                true // Keep pending
            }
        });

        for (name, value) in to_send {
            if let Some(feature) = FEATURE_REGISTRY.get_by_name(&name) {
                self.loading_features.insert(name.clone(), true);
                let _ = self.cmd_tx.send(MonitorCommand::SetFeature {
                    code: feature.code,
                    name: name.clone(),
                    value,
                });
            }
        }
    }

    fn set_feature_debounced(&mut self, feature_name: &str, value: u16) {
        // Update pending sets with latest value and timestamp
        self.pending_sets.insert(feature_name.to_string(), (value, Instant::now()));

        // Optimistically update UI
        self.feature_values.insert(feature_name.to_string(), Some(value));
    }

    fn refresh_all(&mut self) {
        if !self.is_refreshing {
            self.is_refreshing = true;
            let _ = self.cmd_tx.send(MonitorCommand::RefreshAll);
        }
    }
}

impl eframe::App for MonitorApp {
    fn update(&mut self, ctx: &egui::Context, _frame: &mut eframe::Frame) {
        // Process responses from I/O thread
        self.process_responses(ctx);

        // Flush debounced sets
        self.flush_pending_sets();

        // NO AUTOMATIC POLLING - Manual refresh only
        // This eliminates all polling-related UI glitches
        // User has full control via "Refresh All" button

        // Request repaint if we have pending operations
        if self.is_refreshing || !self.pending_sets.is_empty() || !self.loading_features.is_empty() {
            ctx.request_repaint_after(Duration::from_millis(50));
        }

        // Top panel with title and refresh button
        egui::TopBottomPanel::top("header")
            .exact_height(70.0)
            .show(ctx, |ui| {
                ui.add_space(12.0);
                ui.horizontal(|ui| {
                    ui.add_space(8.0);
                    ui.vertical(|ui| {
                        ui.heading(egui::RichText::new("🖥️ MSI Monitor Control").size(20.0));
                        if let Some(info) = &self.monitor_info {
                            ui.label(egui::RichText::new(info).size(12.0).color(egui::Color32::GRAY));
                        }
                    });

                    ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                        ui.add_space(8.0);
                        if self.is_refreshing {
                            ui.spinner();
                            ui.label("Refreshing...");
                        } else {
                            if ui.button(egui::RichText::new("🔄 Refresh All").size(14.0)).clicked() {
                                self.refresh_all();
                            }
                        }
                    });
                });

                if let Some(error) = &self.error_message {
                    ui.add_space(4.0);
                    ui.colored_label(egui::Color32::RED, error);
                }
            });

        // Left sidebar for categories
        egui::SidePanel::left("categories")
            .exact_width(160.0)
            .resizable(false)
            .show(ctx, |ui| {
                ui.add_space(8.0);
                ui.heading("Categories");
                ui.add_space(8.0);
                ui.separator();
                ui.add_space(4.0);

                if ui
                    .selectable_label(
                        self.selected_category.is_none(),
                        egui::RichText::new("All Features").size(13.0),
                    )
                    .clicked()
                {
                    self.selected_category = None;
                }

                ui.add_space(8.0);

                for category in [
                    Category::Display,
                    Category::Gaming,
                    Category::KVM,
                    Category::Audio,
                    Category::RGB,
                    Category::OLED,
                    Category::Power,
                    Category::System,
                ] {
                    if ui
                        .selectable_label(
                            self.selected_category == Some(category),
                            egui::RichText::new(category.as_str()).size(13.0),
                        )
                        .clicked()
                    {
                        self.selected_category = Some(category);
                    }
                }
            });

        // Main content area
        egui::CentralPanel::default().show(ctx, |ui| {
            // Search box with fixed height
            egui::Frame::none()
                .inner_margin(egui::Margin::symmetric(12.0, 8.0))
                .show(ui, |ui| {
                    ui.horizontal(|ui| {
                        ui.label("🔍");
                        let search_response = ui.add(
                            egui::TextEdit::singleline(&mut self.search_query)
                                .desired_width(ui.available_width() - 60.0)
                                .hint_text("Search features..."),
                        );
                        if ui.button("✖").clicked() {
                            self.search_query.clear();
                            search_response.request_focus();
                        }
                    });
                });

            ui.separator();

            // Scrollable content with always-visible scrollbar
            egui::ScrollArea::vertical()
                .auto_shrink([false; 2])
                .scroll_bar_visibility(egui::scroll_area::ScrollBarVisibility::AlwaysVisible)
                .show(ui, |ui| {
                    ui.add_space(8.0);

                    // Get filtered features
                    let mut features: Vec<_> = if let Some(category) = self.selected_category {
                        FEATURE_REGISTRY.by_category(category)
                    } else {
                        FEATURE_REGISTRY.all().iter().collect()
                    };

                    // Apply search filter
                    if !self.search_query.is_empty() {
                        let query = self.search_query.to_lowercase();
                        features.retain(|f| {
                            f.name.to_lowercase().contains(&query)
                                || f.description.to_lowercase().contains(&query)
                        });
                    }

                    // Group by category
                    let mut current_category = None;
                    for feature in features {
                        // Category header with better styling
                        if current_category != Some(feature.category) {
                            current_category = Some(feature.category);
                            if ui.available_width() > 0.0 {
                                ui.add_space(16.0);
                                ui.horizontal(|ui| {
                                    ui.add_space(8.0);
                                    ui.heading(
                                        egui::RichText::new(feature.category.as_str())
                                            .size(16.0)
                                            .color(egui::Color32::from_rgb(100, 149, 237)),
                                    );
                                });
                                ui.add_space(8.0);
                            }
                        }

                        // Feature row with fixed layout
                        self.render_feature(ui, feature);
                    }

                    ui.add_space(16.0);
                });
        });
    }
}

impl MonitorApp {
    fn render_feature(&mut self, ui: &mut egui::Ui, feature: &Feature) {
        let current_value = self.feature_values.get(feature.name).and_then(|v| *v);
        let is_loading = self.loading_features.get(feature.name).copied().unwrap_or(false);
        let is_pending = self.pending_sets.contains_key(feature.name);

        // Use Grid for perfect column alignment
        ui.push_id(feature.name, |ui| {
            egui::Grid::new("feature_grid")
                .num_columns(3)
                .spacing([20.0, 0.0])
                .min_col_width(260.0)
                .show(ui, |ui| {
                    // Column 1: Name and description
                    ui.vertical(|ui| {
                        ui.label(egui::RichText::new(feature.name).strong());
                        ui.label(
                            egui::RichText::new(feature.description)
                                .size(11.0)
                                .color(ui.visuals().weak_text_color()),
                        );
                    });

                    // Column 2: Control (Grid ensures alignment)
                    ui.horizontal(|ui| {
                    if feature.read_only {
                        // Read-only: just show value with consistent spacing
                        if let Some(value) = current_value {
                            let display = if let Some(name) = feature.constraint.enum_name(value) {
                                format!("{} ({})", value, name)
                            } else {
                                value.to_string()
                            };
                            ui.label(
                                egui::RichText::new(display)
                                    .color(egui::Color32::LIGHT_BLUE)
                                    .monospace(),
                            );
                        } else {
                            ui.label(egui::RichText::new("N/A").color(egui::Color32::GRAY));
                        }
                    } else {
                        // Writable: show control (Grid handles alignment)
                        match &feature.constraint {
                            Constraint::Range { min, max } => {
                                let mut value = current_value.unwrap_or(*min);
                                let changed = ui
                                    .add_enabled(
                                        !is_loading,
                                        egui::Slider::new(&mut value, *min..=*max)
                                            .show_value(true)
                                            .min_decimals(0)
                                            .max_decimals(0),
                                    )
                                    .changed();

                                if changed {
                                    self.set_feature_debounced(feature.name, value);
                                }
                            }
                            Constraint::Boolean => {
                                let mut checked = current_value.unwrap_or(0) != 0;
                                if ui
                                    .add_enabled(!is_loading, egui::Checkbox::new(&mut checked, ""))
                                    .changed()
                                {
                                    self.set_feature_debounced(
                                        feature.name,
                                        if checked { 1 } else { 0 },
                                    );
                                }
                            }
                            Constraint::Enum { values, names } => {
                                let current = current_value.unwrap_or(values[0]);
                                let current_name = feature
                                    .constraint
                                    .enum_name(current)
                                    .map(|s| s.to_string())
                                    .unwrap_or_else(|| current.to_string());

                                egui::ComboBox::new(feature.name, "")
                                    .selected_text(&current_name)
                                    .show_ui(ui, |ui| {
                                        ui.add_enabled_ui(!is_loading, |ui| {
                                            for (val, name) in values.iter().zip(names.iter()) {
                                                if ui
                                                    .selectable_label(current == *val, *name)
                                                    .clicked()
                                                {
                                                    self.set_feature_debounced(feature.name, *val);
                                                }
                                            }
                                        });
                                    });
                            }
                            Constraint::Any => {
                                if let Some(value) = current_value {
                                    ui.label(egui::RichText::new(value.to_string()).monospace());
                                } else {
                                    ui.label("N/A");
                                }
                            }
                        }
                    }
                    });

                    // Column 3: Status
                    ui.horizontal(|ui| {
                        if is_loading {
                            ui.spinner();
                            ui.label("Saving");
                        } else if is_pending {
                            ui.label("⏱ Pending");
                        }
                    });

                    ui.end_row();
                });
        });

        ui.add_space(6.0);
    }
}

// Background I/O thread - owns the Monitor and processes commands sequentially
fn monitor_io_thread(cmd_rx: Receiver<MonitorCommand>, resp_tx: Sender<MonitorResponse>) {
    // Try to open monitor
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

    // Process commands sequentially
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
                // Channel closed, exit thread
                tracing::info!("I/O thread shutting down");
                break;
            }
        }
    }
}
