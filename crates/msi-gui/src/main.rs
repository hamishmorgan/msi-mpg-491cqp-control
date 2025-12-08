//! MSI Monitor Control GUI - Dioxus version
//!
//! This demonstrates Dioxus's React-like architecture with RSX syntax.

use dioxus::prelude::*;
use msi_core::features::{Category, ControlType, FEATURE_REGISTRY, FeatureCode};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::sync::mpsc::{self, Receiver, Sender};
use std::time::{Duration, Instant};

fn main() {
    msi_core::logging::init_file_logging();
    dioxus::launch(App);
}

// Global state
#[derive(Clone)]
struct AppState {
    monitor_info: Option<String>,
    error_message: Option<String>,
    error_timestamp: Option<Instant>,
    feature_values: HashMap<String, Option<u16>>,
    selected_category: Option<Category>,
    search_query: String,
    loading_features: HashMap<String, bool>,
    /// Features that have errors (name -> error message)
    feature_errors: HashMap<String, String>,
    is_refreshing: bool,
}

impl Default for AppState {
    fn default() -> Self {
        Self {
            monitor_info: None,
            error_message: None,
            error_timestamp: None,
            feature_values: HashMap::new(),
            selected_category: None,
            search_query: String::new(),
            loading_features: HashMap::new(),
            feature_errors: HashMap::new(),
            is_refreshing: true,
        }
    }
}

// I/O command/response types
#[derive(Debug, Clone)]
enum MonitorCommand {
    SetFeature {
        code: FeatureCode,
        name: String,
        value: u16,
    },
    RefreshAll,
    RefreshGroup {
        group_id: msi_core::features::FeatureGroupId,
    },
}

#[derive(Debug, Clone)]
enum MonitorResponse {
    Connected {
        info: String,
    },
    Disconnected {
        error: String,
    },
    AllValues {
        values: HashMap<String, Option<u16>>,
    },
    FeatureSet {
        name: String,
        value: u16,
    },
    FeatureError {
        name: String,
        message: String,
    },
    Error {
        message: String,
    },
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

    // Poll for responses using a coroutine (runs async, doesn't block UI)
    let _poller = use_coroutine(move |_rx: UnboundedReceiver<()>| async move {
        loop {
            // Async sleep - doesn't block the UI thread
            tokio::time::sleep(Duration::from_millis(50)).await;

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
                        s.error_timestamp = Some(Instant::now());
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
                        s.feature_errors.remove(&name); // Clear any previous error
                    }
                    MonitorResponse::FeatureError { name, message } => {
                        tracing::warn!("Feature error for {}: {}", name, message);
                        s.loading_features.remove(&name);
                        s.feature_errors.insert(name.clone(), message.clone());
                        s.error_message = Some(format!("Failed to set {}: {}", name, message));
                        s.error_timestamp = Some(Instant::now());
                    }
                    MonitorResponse::Error { message } => {
                        tracing::warn!("I/O error: {}", message);
                        s.error_message = Some(message);
                        s.error_timestamp = Some(Instant::now());
                        s.is_refreshing = false;
                    }
                }
            }

            // Auto-dismiss error messages after 5 seconds
            {
                let mut s = state.write();
                if let Some(timestamp) = s.error_timestamp {
                    if Instant::now().duration_since(timestamp) > Duration::from_secs(5) {
                        s.error_message = None;
                        s.error_timestamp = None;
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
                tracing::debug!("Debouncer sending: {} = {}", name, value);

                // First, check if this is a sub-feature by searching all groups
                let mut found = false;
                for group in msi_core::features::FEATURE_GROUPS.values() {
                    if !group.sub_features.is_empty() {
                        for sub_feature in &group.sub_features {
                            let sub_name = format!("{}_{}", group.name, sub_feature.name);
                            if sub_name == name {
                                // Found it! Send with parent code
                                tracing::debug!(
                                    "Sub-feature {} maps to parent code {:?}",
                                    name,
                                    sub_feature.parent_code
                                );
                                state.write().loading_features.insert(name.clone(), true);
                                let (ref cmd_tx, _) = *channels.read();
                                let _ = cmd_tx.send(MonitorCommand::SetFeature {
                                    code: sub_feature.parent_code,
                                    name: name.clone(),
                                    value,
                                });
                                found = true;
                                break;
                            }
                        }
                        if found {
                            break;
                        }
                    }
                }

                if found {
                    continue;
                }

                // Not a sub-feature, try regular feature
                if let Some(feature) = FEATURE_REGISTRY.get_by_name(&name) {
                    tracing::debug!("Regular feature {} maps to code {:?}", name, feature.code);
                    state.write().loading_features.insert(name.clone(), true);
                    let (ref cmd_tx, _) = *channels.read();
                    let _ = cmd_tx.send(MonitorCommand::SetFeature {
                        code: feature.code,
                        name: name.clone(),
                        value,
                    });
                } else {
                    tracing::warn!("Unknown feature name: {}", name);
                }
            }
        }
    });

    let current_state = state.read();

    // Filter features
    let features =
        FEATURE_REGISTRY.filter(current_state.selected_category, &current_state.search_query);

    let categories = Category::all();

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
                            class: if current_state.selected_category == Some(*category) { "selected" } else { "" },
                            onclick: move |_| {
                                state.write().selected_category = Some(*category);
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
                        {
                            // Group features by their group ID
                            let mut processed_groups = std::collections::HashSet::new();
                            let mut rows = vec![];

                            for feature in features.iter() {
                                // Check if feature belongs to a composite group
                                if let Some(group_id) = feature.group {
                                    if processed_groups.contains(&group_id) {
                                        continue;  // Already rendered this group
                                    }

                                    // Check if this group has sub-features
                                    if let Some(group) = msi_core::features::FEATURE_GROUPS.get(&group_id) {
                                        if !group.sub_features.is_empty() {
                                            processed_groups.insert(group_id);

                                            // Render group with sub-features
                                            let group_name = group.name.to_string();
                                            let group_display = group.display_name.to_string();
                                            let group_desc = group.description.to_string();
                                            let sub_features = group.sub_features.clone();

                                            rows.push(rsx! {
                                                CompositeFeatureGroup {
                                                    group_name: group_name,
                                                    group_display_name: group_display,
                                                    group_description: group_desc,
                                                    sub_features: sub_features,
                                                    state: state,
                                                    pending_sets: pending_sets,
                                                }
                                            });
                                            continue;
                                        }
                                    }
                                }

                                // Regular feature rendering
                                let meta = feature.constraint.to_control_metadata();
                                let fname = feature.name.to_string();
                                let fdisplay = feature.display_name.to_string();
                                let fdesc = feature.description.to_string();
                                let freadonly = feature.read_only;

                                let ferror = current_state.feature_errors.get(feature.name).cloned();
                                rows.push(rsx! {
                                    FeatureRow {
                                        feature_name: fname,
                                        feature_display_name: fdisplay,
                                        feature_desc: fdesc,
                                        read_only: freadonly,
                                        control_type: meta.control_type,
                                        min_val: meta.min,
                                        max_val: meta.max,
                                        enum_values: meta.enum_values.to_vec(),
                                        enum_names: meta.enum_names.iter().map(|s| s.to_string()).collect(),
                                        value: current_state.feature_values.get(feature.name).and_then(|v| *v),
                                        is_loading: current_state.loading_features.get(feature.name).copied().unwrap_or(false),
                                        error_message: ferror,
                                        formatted_value: feature.constraint.format_value(
                                            current_state.feature_values.get(feature.name).and_then(|v| *v).unwrap_or(0)
                                        ),
                                        on_change: move |(name, value): (String, u16)| {
                                            tracing::debug!("Regular feature onChange: {} = {}", name, value);
                                            pending_sets.write().insert(name.clone(), (value, Instant::now()));
                                            state.write().feature_values.insert(name, Some(value));
                                        },
                                    }
                                });
                            }

                            rsx! { {rows.into_iter()} }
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
    feature_display_name: String,
    feature_desc: String,
    read_only: bool,
    control_type: ControlType,
    min_val: u16,
    max_val: u16,
    enum_values: Vec<u16>,
    enum_names: Vec<String>,
    value: Option<u16>,
    is_loading: bool,
    error_message: Option<String>,
    formatted_value: String,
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
                span { class: "feature-name", {feature_display_name} }
                span { class: "feature-desc", {feature_desc} }
            }

            // Control
            div { class: "feature-control",
                if read_only {
                    span { class: "readonly-value", {formatted_value.clone()} }
                } else if control_type == ControlType::Slider {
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
                } else if control_type == ControlType::Checkbox {
                    input {
                        r#type: "checkbox",
                        checked: current != 0,
                        disabled: is_loading,
                        onchange: move |evt| {
                            let v = if evt.checked() { 1 } else { 0 };
                            on_change.call((name2.clone(), v));
                        },
                    }
                } else if control_type == ControlType::Combobox {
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
                    span { class: "status-saving", "Saving..." }
                } else if let Some(err) = error_message {
                    span { class: "status-error", title: "{err}", "Error" }
                }
            }
        }
    }
}

#[component]
fn CompositeFeatureGroup(
    group_name: String,
    group_display_name: String,
    group_description: String,
    sub_features: Vec<msi_core::features::SubFeature>,
    state: Signal<AppState>,
    pending_sets: Signal<std::collections::HashMap<String, (u16, Instant)>>,
) -> Element {
    rsx! {
        div { class: "feature-group",
            div { class: "group-header",
                "{group_display_name}"
            }
            div { class: "group-description",
                "{group_description}"
            }

            // Render each sub-feature
            div { class: "sub-features",
                {
                    // Build a map of sub-feature values for enable condition checking
                    let current_state = state.read();
                    let sub_feature_values: std::collections::HashMap<String, u16> = sub_features.iter()
                        .filter_map(|sf| {
                            let key = format!("{}_{}", group_name, sf.name);
                            current_state.feature_values.get(&key)
                                .and_then(|v| *v)
                                .map(|v| (sf.name.to_string(), v))
                        })
                        .collect();
                    drop(current_state);

                    let rows = sub_features.iter().map(|sub_feature| {
                        let sub_name = sub_feature.name.to_string();
                        let sub_display = sub_feature.display_name.to_string();
                        let sub_desc = sub_feature.description.to_string();
                        let parent_code = sub_feature.parent_code;
                        let enabled_when = sub_feature.enabled_when.clone();
                        let meta = sub_feature.constraint.to_control_metadata();

                        // Determine if this sub-feature should be disabled based on EnableCondition
                        let is_disabled = match &enabled_when {
                            msi_core::features::EnableCondition::Always => false,
                            msi_core::features::EnableCondition::WhenGroupEnabled => {
                                // Find the boolean enable toggle and check if it's on
                                !sub_features.iter()
                                    .find(|sf| matches!(sf.constraint, msi_core::features::Constraint::Boolean) && sf.value_offset == 0)
                                    .and_then(|enable_sf| sub_feature_values.get(enable_sf.name))
                                    .map(|&v| v != 0)
                                    .unwrap_or(false)
                            }
                            msi_core::features::EnableCondition::WhenValueEquals { sub_feature_name, value } => {
                                // Check if the specified sub-feature has the required value
                                sub_feature_values.get(*sub_feature_name)
                                    .map(|&v| v != *value)
                                    .unwrap_or(true)  // Disabled if we can't find the value
                            }
                        };

                        // Get current value for this sub-feature
                        let current_state = state.read();
                        let full_name = format!("{}_{}", group_name, sub_name);
                        let value = current_state.feature_values
                            .get(&full_name)
                            .and_then(|v| *v);
                        let is_loading = current_state.loading_features
                            .get(&full_name)
                            .copied()
                            .unwrap_or(false);
                        let error_msg = current_state.feature_errors.get(&full_name).cloned();
                        drop(current_state);

                        let sf = sub_feature.clone();
                        let enabled_when_clone = enabled_when.clone();
                        rsx! {
                            SubFeatureRow {
                                sub_feature_name: full_name.clone(),
                                sub_feature_display_name: sub_display,
                                sub_feature_desc: sub_desc,
                                parent_code: parent_code,
                                value_offset: sf.value_offset,
                                is_disabled: is_disabled,
                                control_type: meta.control_type,
                                min_val: meta.min,
                                max_val: meta.max,
                                enum_values: meta.enum_values.to_vec(),
                                enum_names: meta.enum_names.iter().map(|s| s.to_string()).collect(),
                                value: value,
                                is_loading: is_loading,
                                error_message: error_msg,
                                formatted_value: sub_feature.constraint.format_value(value.unwrap_or(0)),
                                on_change: move |(name, value): (String, u16)| {
                                    tracing::debug!("Sub-feature onChange: {} = {} (UI value)", name, value);

                                    // Encode the value with offset for the parent feature
                                    let encoded_value = if sf.value_offset == 0 {
                                        value  // Boolean toggle
                                    } else {
                                        if value == 0 && matches!(enabled_when_clone, msi_core::features::EnableCondition::WhenGroupEnabled) {
                                            0  // Disable parent
                                        } else if sf.value_offset >= 1000 {
                                            // Large offsets (1000+) are true offsets to add
                                            sf.value_offset + value
                                        } else {
                                            // Small offsets (1-999): the enum value IS the correct value
                                            // (value_offset just documents the starting value)
                                            value
                                        }
                                    };

                                    tracing::debug!("Encoded value for {}: {} (UI value: {}, offset: {})", name, encoded_value, value, sf.value_offset);

                                    // Store the encoded value in pending_sets (to send to HID)
                                    // But store the UI value in feature_values (for display)
                                    pending_sets.write().insert(name.clone(), (encoded_value, Instant::now()));
                                    state.write().feature_values.insert(name, Some(value));
                                },
                            }
                        }
                    }).collect::<Vec<_>>();

                    rsx! { {rows.into_iter()} }
                }
            }
        }
    }
}

#[component]
fn SubFeatureRow(
    sub_feature_name: String,
    sub_feature_display_name: String,
    sub_feature_desc: String,
    parent_code: msi_core::features::FeatureCode,
    value_offset: u16,
    is_disabled: bool,
    control_type: msi_core::features::ControlType,
    min_val: u16,
    max_val: u16,
    enum_values: Vec<u16>,
    enum_names: Vec<String>,
    value: Option<u16>,
    is_loading: bool,
    error_message: Option<String>,
    formatted_value: String,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    let current = value.unwrap_or(0);
    let name = sub_feature_name.clone();
    let name2 = sub_feature_name.clone();
    let name3 = sub_feature_name.clone();

    rsx! {
        div { class: "sub-feature-row",
            // Name and description
            div { class: "sub-feature-info",
                span {
                    class: if is_disabled { "sub-feature-name dependent" } else { "sub-feature-name" },
                    "{sub_feature_display_name}"
                }
                span { class: "sub-feature-desc", "{sub_feature_desc}" }
            }

            // Control
            div { class: "sub-feature-control",
                if control_type == msi_core::features::ControlType::Slider {
                    input {
                        r#type: "range",
                        min: "{min_val}",
                        max: "{max_val}",
                        value: "{current}",
                        disabled: is_disabled,
                        oninput: move |evt| {
                            if let Ok(val) = evt.value().parse::<u16>() {
                                on_change.call((name.clone(), val));
                            }
                        }
                    }
                    span { class: "range-value", "{formatted_value}" }
                } else if control_type == msi_core::features::ControlType::Combobox {
                    select {
                        disabled: is_disabled,
                        onchange: move |evt| {
                            if let Ok(val) = evt.value().parse::<u16>() {
                                on_change.call((name2.clone(), val));
                            }
                        },
                        for (idx, opt_name) in enum_names.iter().enumerate() {
                            option {
                                value: "{enum_values[idx]}",
                                selected: idx < enum_values.len() && enum_values[idx] == current,
                                {opt_name.clone()}
                            }
                        }
                    }
                } else if control_type == msi_core::features::ControlType::Checkbox {
                    input {
                        r#type: "checkbox",
                        checked: current != 0,
                        disabled: is_disabled,
                        onchange: move |evt| {
                            let val = if evt.checked() { 1 } else { 0 };
                            on_change.call((name3.clone(), val));
                        }
                    }
                } else {
                    span { {format!("{}", current)} }
                }
            }

            // Status
            div { class: "sub-feature-status",
                if is_loading {
                    span { class: "status-saving", "Saving..." }
                } else if let Some(err) = error_message {
                    span { class: "status-error", title: "{err}", "Error" }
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
                        // Determine the UI value to report back
                        // For sub-features, we need to decode the value
                        let ui_value = if name.contains('_') && name.split('_').count() > 2 {
                            // Check if this is a sub-feature
                            let mut decoded_value = value;
                            'outer: for group in msi_core::features::FEATURE_GROUPS.values() {
                                if !group.sub_features.is_empty() {
                                    for sub_feature in &group.sub_features {
                                        let sub_name =
                                            format!("{}_{}", group.name, sub_feature.name);
                                        if sub_name == name {
                                            // Decode the value
                                            if sub_feature.value_offset == 0 {
                                                decoded_value = value; // Boolean, no decoding needed
                                            } else {
                                                if value >= sub_feature.value_offset {
                                                    decoded_value =
                                                        value - sub_feature.value_offset;
                                                } else {
                                                    decoded_value = 0;
                                                }
                                            }
                                            break 'outer;
                                        }
                                    }
                                }
                            }
                            decoded_value
                        } else {
                            value
                        };

                        let _ = resp_tx.send(MonitorResponse::FeatureSet {
                            name: name.clone(),
                            value: ui_value,
                        });

                        // After setting, refresh the group this feature belongs to
                        if let Some(feature) = FEATURE_REGISTRY.get(&code) {
                            if let Some(group_id) = feature.group {
                                // Refresh all features in this group
                                let mut values = HashMap::new();

                                // Check if this is a composite group with sub-features
                                if let Some(group) =
                                    msi_core::features::FEATURE_GROUPS.get(&group_id)
                                {
                                    if !group.sub_features.is_empty() {
                                        // Composite group - decode sub-features from parent
                                        for sub_feature in &group.sub_features {
                                            if let Ok(sub_val) =
                                                monitor.get_sub_feature(sub_feature)
                                            {
                                                let sub_name =
                                                    format!("{}_{}", group.name, sub_feature.name);
                                                values.insert(sub_name, Some(sub_val));
                                            }
                                        }
                                    } else {
                                        // Simple group - refresh all features with this group_id
                                        for feat in FEATURE_REGISTRY.all() {
                                            if feat.group == Some(group_id) {
                                                let value = monitor.get_feature(feat.code).ok();
                                                values.insert(feat.name.to_string(), value);
                                            }
                                        }
                                    }

                                    if !values.is_empty() {
                                        let _ = resp_tx.send(MonitorResponse::AllValues { values });
                                    }
                                }
                            }
                        }
                    }
                    Err(e) => {
                        let _ = resp_tx.send(MonitorResponse::FeatureError {
                            name: name.clone(),
                            message: e.to_string(),
                        });
                    }
                }
            }
            Ok(MonitorCommand::RefreshAll) => {
                let mut values = HashMap::new();
                let mut processed_groups = std::collections::HashSet::new();

                for feature in FEATURE_REGISTRY.all() {
                    // Check if this feature belongs to a composite group
                    if let Some(group_id) = feature.group {
                        if processed_groups.contains(&group_id) {
                            continue; // Already processed this group
                        }

                        // Check if this is a composite group with sub-features
                        if let Some(group) = msi_core::features::FEATURE_GROUPS.get(&group_id) {
                            if !group.sub_features.is_empty() {
                                processed_groups.insert(group_id);

                                // Decode sub-features from parent
                                for sub_feature in &group.sub_features {
                                    if let Ok(sub_val) = monitor.get_sub_feature(sub_feature) {
                                        let sub_name =
                                            format!("{}_{}", group.name, sub_feature.name);
                                        values.insert(sub_name, Some(sub_val));
                                    }
                                }
                                continue;
                            }
                        }
                    }

                    // Regular feature
                    let value = monitor.get_feature(feature.code).ok();
                    values.insert(feature.name.to_string(), value);
                }
                let _ = resp_tx.send(MonitorResponse::AllValues { values });
            }
            Ok(MonitorCommand::RefreshGroup { group_id }) => {
                let mut values = HashMap::new();

                // Check if this is a composite group with sub-features
                if let Some(group) = msi_core::features::FEATURE_GROUPS.get(&group_id) {
                    if !group.sub_features.is_empty() {
                        // Composite group - decode sub-features from parent
                        for sub_feature in &group.sub_features {
                            if let Ok(sub_val) = monitor.get_sub_feature(sub_feature) {
                                let sub_name = format!("{}_{}", group.name, sub_feature.name);
                                values.insert(sub_name, Some(sub_val));
                            }
                        }
                    } else {
                        // Simple group - refresh all features with this group_id
                        for feature in FEATURE_REGISTRY.all() {
                            if feature.group == Some(group_id) {
                                let value = monitor.get_feature(feature.code).ok();
                                values.insert(feature.name.to_string(), value);
                            }
                        }
                    }

                    let _ = resp_tx.send(MonitorResponse::AllValues { values });
                }
            }
            Err(_) => {
                tracing::info!("I/O thread shutting down");
                break;
            }
        }
    }
}
