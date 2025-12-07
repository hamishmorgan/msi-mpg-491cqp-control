//! MSI Monitor Control GUI - Iced version
//!
//! This demonstrates Iced's Elm-inspired architecture (Model-View-Update).

use iced::widget::{
    button, checkbox, column, container, horizontal_space, pick_list, row, scrollable, slider,
    text, text_input, Column, Row,
};
use iced::{Element, Length, Subscription, Task, Theme};
use msi_core::features::{Category, Constraint, Feature, FeatureCode, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::{self, Receiver, Sender};
use std::time::{Duration, Instant};

fn main() -> iced::Result {
    tracing_subscriber::fmt()
        .with_env_filter(
            tracing_subscriber::EnvFilter::try_from_default_env()
                .unwrap_or_else(|_| tracing_subscriber::EnvFilter::new("info")),
        )
        .with_target(false)
        .init();

    iced::application("MSI Monitor Control", App::update, App::view)
        .subscription(App::subscription)
        .theme(|_| Theme::Light)
        .window_size((1100.0, 700.0))
        .run_with(App::new)
}

// Messages (events that can happen)
#[derive(Debug, Clone)]
enum Message {
    // UI events
    RefreshAll,
    SelectCategory(Option<Category>),
    SearchChanged(String),
    FeatureChanged(String, u16),

    // I/O responses
    Connected(String),
    Disconnected(String),
    AllValuesReceived(HashMap<String, Option<u16>>),
    FeatureSet(String, u16),
    IoError(String),

    // Timer tick for processing
    Tick,
}

// Application state (Model)
struct App {
    // I/O communication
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

    // Debouncing
    pending_sets: HashMap<String, (u16, Instant)>,
}

impl App {
    fn new() -> (Self, Task<Message>) {
        let (cmd_tx, cmd_rx) = mpsc::channel();
        let (resp_tx, resp_rx) = mpsc::channel();

        // Spawn I/O thread
        std::thread::spawn(move || {
            monitor_io_thread(cmd_rx, resp_tx);
        });

        // Request initial refresh
        let _ = cmd_tx.send(MonitorCommand::RefreshAll);

        (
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
            },
            Task::none(),
        )
    }

    fn update(&mut self, message: Message) -> Task<Message> {
        match message {
            Message::RefreshAll => {
                if !self.is_refreshing {
                    self.is_refreshing = true;
                    let _ = self.cmd_tx.send(MonitorCommand::RefreshAll);
                }
            }
            Message::SelectCategory(category) => {
                self.selected_category = category;
            }
            Message::SearchChanged(query) => {
                self.search_query = query;
            }
            Message::FeatureChanged(name, value) => {
                // Debounce and send
                self.pending_sets
                    .insert(name.clone(), (value, Instant::now()));
                self.feature_values.insert(name, Some(value));
            }
            Message::Connected(info) => {
                self.monitor_info = Some(info);
                self.error_message = None;
            }
            Message::Disconnected(error) => {
                self.error_message = Some(error);
                self.monitor_info = None;
            }
            Message::AllValuesReceived(values) => {
                for (name, value) in values {
                    self.feature_values.insert(name, value);
                }
                self.is_refreshing = false;
            }
            Message::FeatureSet(name, value) => {
                self.feature_values.insert(name.clone(), Some(value));
                self.loading_features.remove(&name);
            }
            Message::IoError(msg) => {
                tracing::warn!("I/O error: {}", msg);
                self.is_refreshing = false;
            }
            Message::Tick => {
                // Process I/O responses
                while let Ok(response) = self.resp_rx.try_recv() {
                    match response {
                        MonitorResponse::Connected { info } => {
                            self.monitor_info = Some(info);
                            self.error_message = None;
                        }
                        MonitorResponse::Disconnected { error } => {
                            self.error_message = Some(error);
                        }
                        MonitorResponse::AllValues { values } => {
                            for (name, value) in values {
                                self.feature_values.insert(name, value);
                            }
                            self.is_refreshing = false;
                        }
                        MonitorResponse::FeatureSet { name, value } => {
                            self.feature_values.insert(name.clone(), Some(value));
                            self.loading_features.remove(&name);
                        }
                        MonitorResponse::Error { message } => {
                            tracing::warn!("I/O error: {}", message);
                        }
                    }
                }

                // Flush debounced sets
                let now = Instant::now();
                let debounce_delay = Duration::from_millis(300);
                let mut to_send = Vec::new();

                self.pending_sets.retain(|name, (value, timestamp)| {
                    if now.duration_since(*timestamp) >= debounce_delay {
                        to_send.push((name.clone(), *value));
                        false
                    } else {
                        true
                    }
                });

                for (name, value) in to_send {
                    if let Some(feature) = FEATURE_REGISTRY.get_by_name(&name) {
                        self.loading_features.insert(name.clone(), true);
                        let _ = self.cmd_tx.send(MonitorCommand::SetFeature {
                            code: feature.code,
                            name,
                            value,
                        });
                    }
                }
            }
        }
        Task::none()
    }

    fn view(&self) -> Element<Message> {
        // Header
        let header = row![
            column![
                text("MSI Monitor Control").size(20),
                text(self.monitor_info.as_deref().unwrap_or("Not connected"))
                    .size(12)
                    .color([0.5, 0.5, 0.5]),
            ],
            horizontal_space(),
            if self.is_refreshing {
                container(text("Refreshing..."))
            } else {
                container(button("Refresh All").on_press(Message::RefreshAll))
            }
        ]
        .spacing(16)
        .padding(16);

        // Error message
        let error: Element<Message> = if let Some(error) = &self.error_message {
            text(error).color([0.8, 0.0, 0.0]).into()
        } else {
            column![].into()
        };

        // Sidebar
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

        let mut sidebar = column![text("Categories").size(14)]
            .push(
                button(text("All Features"))
                    .on_press(Message::SelectCategory(None))
                    .width(Length::Fill),
            )
            .spacing(4)
            .padding(12)
            .width(160);

        for cat in categories {
            sidebar = sidebar.push(
                button(text(cat.as_str()))
                    .on_press(Message::SelectCategory(Some(cat)))
                    .width(Length::Fill),
            );
        }

        // Search
        let search = row![
            text("Search:"),
            text_input("Filter features...", &self.search_query)
                .on_input(Message::SearchChanged)
                .width(Length::Fill),
            button("Clear").on_press(Message::SearchChanged(String::new())),
        ]
        .spacing(8)
        .padding(12);

        // Feature list
        let features = self.filtered_features();
        let feature_list: Column<Message> = features.iter().fold(
            column![].spacing(8).padding(12),
            |col, feature| {
                col.push(self.view_feature(feature))
            },
        );

        let content = column![search, scrollable(feature_list).height(Length::Fill),];

        // Main layout
        let main = row![sidebar, content].spacing(0);

        column![header, error, main].into()
    }

    fn view_feature(&self, feature: &Feature) -> Element<Message> {
        let value = self
            .feature_values
            .get(feature.name)
            .and_then(|v| *v)
            .unwrap_or(0);
        let is_loading = self
            .loading_features
            .get(feature.name)
            .copied()
            .unwrap_or(false);

        let feature_name = feature.name.to_string();
        let feature_desc = feature.description.to_string();

        let name_col = column![
            text(feature_name.clone()).size(14),
            text(feature_desc).size(11).color([0.5, 0.5, 0.5]),
        ]
        .width(260);

        let control: Element<Message> = if feature.read_only {
            text(format!("{}", value)).into()
        } else {
            match &feature.constraint {
                Constraint::Range { min, max } => {
                    let name = feature_name.clone();
                    slider(*min..=*max, value, move |v| {
                        Message::FeatureChanged(name.clone(), v)
                    })
                    .width(300)
                    .into()
                }
                Constraint::Boolean => {
                    let name = feature_name.clone();
                    checkbox("", value != 0)
                        .on_toggle(move |checked| {
                            Message::FeatureChanged(
                                name.clone(),
                                if checked { 1 } else { 0 },
                            )
                        })
                        .into()
                }
                Constraint::Enum { values, names } => {
                    let options: Vec<String> = names.iter().map(|s| s.to_string()).collect();
                    let selected = values
                        .iter()
                        .position(|v| *v == value)
                        .and_then(|i| options.get(i).cloned());
                    let name = feature_name.clone();
                    let enum_values = values.clone();
                    let names_owned: Vec<String> = names.iter().map(|s| s.to_string()).collect();
                    pick_list(options, selected, move |s: String| {
                        let idx = names_owned.iter().position(|n| *n == s).unwrap_or(0);
                        Message::FeatureChanged(name.clone(), enum_values[idx])
                    })
                    .into()
                }
                Constraint::Any => text(format!("{}", value)).into(),
            }
        };

        let status = if is_loading {
            text("Saving...").size(11)
        } else {
            text("")
        };

        row![name_col, control, status]
            .spacing(20)
            .padding(8)
            .into()
    }

    fn filtered_features(&self) -> Vec<&Feature> {
        let mut features: Vec<_> = if let Some(category) = self.selected_category {
            FEATURE_REGISTRY.by_category(category)
        } else {
            FEATURE_REGISTRY.all().iter().collect()
        };

        if !self.search_query.is_empty() {
            let query = self.search_query.to_lowercase();
            features.retain(|f| {
                f.name.to_lowercase().contains(&query)
                    || f.description.to_lowercase().contains(&query)
            });
        }

        features
    }

    fn subscription(&self) -> Subscription<Message> {
        iced::time::every(Duration::from_millis(50)).map(|_| Message::Tick)
    }
}

// I/O types and thread
#[derive(Debug, Clone)]
enum MonitorCommand {
    SetFeature {
        code: FeatureCode,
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
