//! Reusable control renderer component
//!
//! Renders the appropriate control type (slider, checkbox, combobox) based on
//! the feature's value specification. This consolidates control rendering logic
//! that was previously duplicated across feature_row and sub_feature_row.

use crate::controls::ControlType;
use dioxus::prelude::*;

/// Renders a control for editing a feature value
///
/// Supports:
/// - Slider: for numeric ranges, with discrete tick marks for ranges ≤20
/// - Checkbox: for boolean values
/// - Combobox: button group for ≤5 options, dropdown for more
#[component]
pub fn ControlRenderer(
    control_type: ControlType,
    min_val: u16,
    max_val: u16,
    enum_values: Vec<u16>,
    enum_names: Vec<String>,
    /// Current value (defaults to 0 if None)
    value: Option<u16>,
    is_disabled: bool,
    /// Used for datalist id generation and in change events
    feature_name: String,
    /// Formatted display value for slider
    formatted_value: String,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    let current = value.unwrap_or(0);

    // Clone names for different event handlers
    let name_slider = feature_name.clone();
    let name_checkbox = feature_name.clone();
    let name_buttons = feature_name.clone();
    let name_dropdown = feature_name.clone();

    match control_type {
        ControlType::Slider => render_slider(
            &feature_name,
            min_val,
            max_val,
            current,
            is_disabled,
            &formatted_value,
            name_slider,
            on_change,
        ),
        ControlType::Checkbox => render_checkbox(current, is_disabled, name_checkbox, on_change),
        ControlType::Combobox if enum_values.len() <= 5 => render_button_group(
            &enum_values,
            &enum_names,
            current,
            is_disabled,
            name_buttons,
            on_change,
        ),
        ControlType::Combobox => render_dropdown(
            &enum_values,
            &enum_names,
            current,
            is_disabled,
            name_dropdown,
            on_change,
        ),
        ControlType::Label => {
            // Label is a read-only display, just show the current value
            rsx! { span { "{current}" } }
        }
    }
}

/// Render a slider control with optional tick marks for discrete ranges
#[allow(clippy::too_many_arguments)]
fn render_slider(
    feature_name: &str,
    min_val: u16,
    max_val: u16,
    current: u16,
    is_disabled: bool,
    formatted_value: &str,
    name_for_event: String,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    let is_discrete = max_val <= 20;
    let datalist_id = format!("ticks-{}", feature_name);
    let formatted = formatted_value.to_string();

    rsx! {
        div { class: "slider-container",
            input {
                r#type: "range",
                min: "{min_val}",
                max: "{max_val}",
                step: "1",
                value: "{current}",
                disabled: is_disabled,
                list: if is_discrete { datalist_id.clone() } else { String::new() },
                class: if is_discrete { "discrete" } else { "" },
                oninput: move |evt| {
                    if let Ok(v) = evt.value().parse::<u16>() {
                        on_change.call((name_for_event.clone(), v));
                    }
                },
            }
            if is_discrete {
                datalist { id: "{datalist_id}",
                    for tick in min_val..=max_val {
                        option { value: "{tick}" }
                    }
                }
            }
        }
        span { class: "slider-value", "{formatted}" }
    }
}

/// Render a checkbox control
fn render_checkbox(
    current: u16,
    is_disabled: bool,
    name_for_event: String,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    rsx! {
        input {
            r#type: "checkbox",
            checked: current != 0,
            disabled: is_disabled,
            onchange: move |evt| {
                let v = if evt.checked() { 1 } else { 0 };
                on_change.call((name_for_event.clone(), v));
            },
        }
    }
}

/// Render a button group for short enum lists (≤5 options)
fn render_button_group(
    enum_values: &[u16],
    enum_names: &[String],
    current: u16,
    is_disabled: bool,
    name_for_event: String,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    rsx! {
        div { class: "btn-group",
            for (idx, opt_name) in enum_names.iter().enumerate() {
                {
                    let name_clone = name_for_event.clone();
                    let val = enum_values[idx];
                    let is_selected = val == current;
                    let class = if is_selected { "btn-group-item selected" } else { "btn-group-item" };
                    rsx! {
                        button {
                            class: class,
                            disabled: is_disabled,
                            onclick: move |_| {
                                on_change.call((name_clone.clone(), val));
                            },
                            {opt_name.clone()}
                        }
                    }
                }
            }
        }
    }
}

/// Render a dropdown for longer enum lists (>5 options)
fn render_dropdown(
    enum_values: &[u16],
    enum_names: &[String],
    current: u16,
    is_disabled: bool,
    name_for_event: String,
    on_change: EventHandler<(String, u16)>,
) -> Element {
    // Clone enum_values for use in the event handler
    let values_for_handler = enum_values.to_vec();

    rsx! {
        select {
            disabled: is_disabled,
            onchange: move |evt| {
                // Parse as index and look up actual enum value
                // This handles non-sequential enum values correctly
                if let Ok(idx) = evt.value().parse::<usize>()
                    && idx < values_for_handler.len()
                {
                    on_change.call((name_for_event.clone(), values_for_handler[idx]));
                }
            },
            for (idx, opt_name) in enum_names.iter().enumerate() {
                {
                    let val = enum_values[idx];
                    rsx! {
                        option {
                            value: "{idx}",
                            selected: val == current,
                            {opt_name.clone()}
                        }
                    }
                }
            }
        }
    }
}
