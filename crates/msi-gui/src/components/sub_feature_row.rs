//! Sub-feature row component for composite feature groups

use dioxus::prelude::*;
use lucide_dioxus::RefreshCw;
use msi_core::features::ControlType;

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
    on_change: EventHandler<(String, u16)>,
    /// Called when the user clicks the reload button
    on_refresh: EventHandler<String>,
) -> Element {
    let current = value.unwrap_or(0);
    let name = sub_feature_name.clone();
    let name2 = sub_feature_name.clone();
    let name3 = sub_feature_name.clone();
    let name_for_refresh = sub_feature_name.clone();

    // Reload button class - spinning when loading
    let reload_class = if is_loading {
        "reload-btn loading"
    } else {
        "reload-btn"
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
                    div { class: "crosshair-style-selector",
                        for style_val in enum_values.iter().copied() {
                            {
                                let name_clone = name.clone();
                                let is_selected = style_val == current;
                                let style_name = crosshair_style_name(style_val);
                                rsx! {
                                    button {
                                        class: if is_selected { "crosshair-style-btn selected" } else { "crosshair-style-btn" },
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
                        rsx! {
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
                                rsx! {
                                    button {
                                        class: if is_selected { "btn-group-item selected" } else { "btn-group-item" },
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
                            option {
                                value: "{enum_values[idx]}",
                                selected: idx < enum_values.len() && enum_values[idx] == current,
                                {opt_name.clone()}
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

            // Status and reload button
            div { class: "sub-feature-status",
                if let Some(err) = error_message {
                    span { class: "status-error", title: "{err}", "Error" }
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
                    RefreshCw { size: 14, stroke_width: 2 }
                }
            }
        }
    }
}
