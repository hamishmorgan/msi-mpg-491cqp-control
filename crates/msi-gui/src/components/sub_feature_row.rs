//! Sub-feature row component for composite feature groups

use crate::controls::ControlType;
use crate::icons::{RefreshCw, RotateCcw};
use dioxus::prelude::*;

use super::crosshair_icons::{CrosshairStyleIcon, crosshair_style_name};
use super::feature_icons::feature_icon;

/// Check if this sub-feature should render crosshair style icons
fn is_crosshair_style(name: &str) -> bool {
    name == "crosshair_style"
}

/// A row displaying a sub-feature within a composite group
#[component]
pub fn SubFeatureRow(
    sub_feature_name: String,
    sub_feature_display_name: String,
    sub_feature_desc: String,
    is_disabled: bool,
    control_type: ControlType,
    min_val: u16,
    max_val: u16,
    enum_values: Vec<u16>,
    enum_names: Vec<String>,
    value: Option<u16>,
    is_loading: bool,
    error_message: Option<String>,
    formatted_value: String,
    /// Factory default value (None if unknown)
    default_value: Option<u16>,
    on_change: EventHandler<(String, u16)>,
    /// Called when the user clicks the reload button
    on_refresh: EventHandler<String>,
    /// Called when the user clicks the reset button
    on_reset: EventHandler<(String, u16)>,
) -> Element {
    let current = value.unwrap_or(0);
    let name = sub_feature_name.clone();
    let name2 = sub_feature_name.clone();
    let name3 = sub_feature_name.clone();
    let name_for_refresh = sub_feature_name.clone();
    let name_for_reset = sub_feature_name.clone();

    // Determine if reset button should be enabled
    // Disabled if: no default value, currently at default, loading, or control is disabled
    let is_at_default = default_value.map(|d| d == current).unwrap_or(true);
    let can_reset = default_value.is_some() && !is_at_default && !is_disabled;

    // Reload button class - spinning when loading
    let reload_class = if is_loading {
        "icon-btn loading"
    } else {
        "icon-btn"
    };

    // Check if this should render as crosshair style icons
    let use_crosshair_icons = is_crosshair_style(&sub_feature_name);

    // Color accent class for RGB gain sub-features
    let accent_class = if sub_feature_name.ends_with("_red") {
        " accent-red"
    } else if sub_feature_name.ends_with("_green") {
        " accent-green"
    } else if sub_feature_name.ends_with("_blue") {
        " accent-blue"
    } else {
        ""
    };
    let row_class = format!("sub-feature-row{}", accent_class);

    rsx! {
        div { class: "{row_class}",
            // Name and description
            div { class: "sub-feature-info",
                span {
                    class: if is_disabled { "sub-feature-name dependent" } else { "sub-feature-name" },
                    {feature_icon(&sub_feature_name)}
                    "{sub_feature_display_name}"
                }
                span { class: "sub-feature-desc", "{sub_feature_desc}" }
            }

            // Control
            div { class: "sub-feature-control",
                if use_crosshair_icons {
                    // Special crosshair style icon selector
                    div { class: "btn-group",
                        for style_val in enum_values.iter().copied() {
                            {
                                let name_clone = name.clone();
                                let is_selected = style_val == current;
                                let style_name = crosshair_style_name(style_val);
                                rsx! {
                                    button {
                                        class: if is_selected { "btn-group-item btn-icon selected" } else { "btn-group-item btn-icon" },
                                        disabled: is_disabled,
                                        title: "{style_name}",
                                        onclick: move |_| {
                                            on_change.call((name_clone.clone(), style_val));
                                        },
                                        CrosshairStyleIcon { style: style_val }
                                    }
                                }
                            }
                        }
                    }
                } else if control_type == ControlType::Slider {
                    // For discrete integer ranges (≤20 steps), show tick marks
                    {
                        let is_discrete = max_val <= 20;
                        let datalist_id = format!("ticks-{}", sub_feature_name);
                        // Calculate positions as percentages for the delta indicator
                        let range = (max_val - min_val) as f64;
                        let current_pct = if range > 0.0 {
                            ((current - min_val) as f64 / range) * 100.0
                        } else {
                            0.0
                        };
                        let default_pct = default_value.map(|d| {
                            if range > 0.0 {
                                ((d - min_val) as f64 / range) * 100.0
                            } else {
                                0.0
                            }
                        });
                        let style = match default_pct {
                            Some(def_pct) => format!(
                                "--current-pos: {}%; --default-pos: {}%",
                                current_pct, def_pct
                            ),
                            None => String::new(),
                        };
                        rsx! {
                            div {
                                class: "slider-container",
                                style: style,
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
                                        if let Ok(val) = evt.value().parse::<u16>() {
                                            on_change.call((name.clone(), val));
                                        }
                                    }
                                }
                                // Tick marks for discrete values
                                if is_discrete {
                                    datalist { id: "{datalist_id}",
                                        for tick in min_val..=max_val {
                                            option { value: "{tick}" }
                                        }
                                    }
                                }
                            }
                            span { class: "range-value", "{formatted_value}" }
                        }
                    }
                } else if control_type == ControlType::Combobox && enum_values.len() <= 5 {
                    // Short enum list - use button group
                    div { class: "btn-group",
                        for (idx, opt_name) in enum_names.iter().enumerate() {
                            {
                                let name_clone = name2.clone();
                                let val = enum_values[idx];
                                let is_selected = val == current;
                                let is_default = default_value == Some(val);
                                let class = match (is_selected, is_default) {
                                    (true, true) => "btn-group-item selected is-default",
                                    (true, false) => "btn-group-item selected",
                                    (false, true) => "btn-group-item is-default",
                                    (false, false) => "btn-group-item",
                                };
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
                } else if control_type == ControlType::Combobox {
                    // Longer enum list - use dropdown
                    select {
                        disabled: is_disabled,
                        onchange: move |evt| {
                            if let Ok(val) = evt.value().parse::<u16>() {
                                on_change.call((name2.clone(), val));
                            }
                        },
                        for (idx, opt_name) in enum_names.iter().enumerate() {
                            {
                                let val = enum_values[idx];
                                let is_default = default_value == Some(val);
                                let label = if is_default {
                                    format!("{} (default)", opt_name)
                                } else {
                                    opt_name.clone()
                                };
                                rsx! {
                                    option {
                                        value: "{val}",
                                        selected: val == current,
                                        {label}
                                    }
                                }
                            }
                        }
                    }
                } else if control_type == ControlType::Checkbox {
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

            // Status and action buttons
            div { class: "sub-feature-status",
                if let Some(err) = error_message {
                    span { class: "status-error", title: "{err}", "Error" }
                }

                div { class: "icon-btn-group",
                    // Reset to default button - only shown when default is known
                    if default_value.is_some() {
                        {
                            let default_val = default_value.unwrap();
                            rsx! {
                                button {
                                    class: if can_reset { "icon-btn" } else { "icon-btn disabled" },
                                    disabled: !can_reset || is_loading,
                                    title: if can_reset {
                                        format!("Reset to default ({})", default_val)
                                    } else if is_at_default {
                                        "Already at default".to_string()
                                    } else {
                                        "Reset unavailable".to_string()
                                    },
                                    onclick: move |_| {
                                        if can_reset && !is_loading {
                                            on_reset.call((name_for_reset.clone(), default_val));
                                        }
                                    },
                                    RotateCcw { stroke_width: 2 }
                                }
                            }
                        }
                    }

                    // Reload button - always visible, disabled and spinning when loading
                    button {
                        class: "{reload_class}",
                        disabled: is_loading,
                        title: if is_loading { "Loading..." } else { "Refresh value" },
                        onclick: move |_| {
                            if !is_loading {
                                on_refresh.call(name_for_refresh.clone());
                            }
                        },
                        RefreshCw { stroke_width: 2 }
                    }
                }
            }
        }
    }
}
