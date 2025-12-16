//! Sub-feature row component for composite feature groups

use crate::controls::ControlType;
use crate::icons::{RefreshCw, RotateCcw};
use dioxus::prelude::*;

use super::control_renderer::ControlRenderer;
use super::crosshair_icons::{CrosshairStyleIcon, crosshair_style_name};
use super::feature_icons::feature_icon;
use super::get_color_accent;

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
    let name_for_crosshair = sub_feature_name.clone();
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
    let accent = get_color_accent(&sub_feature_name);
    let row_class = if accent.is_empty() {
        "sub-feature-row".to_string()
    } else {
        format!("sub-feature-row {}", accent)
    };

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
                                let name_clone = name_for_crosshair.clone();
                                let is_selected = style_val == current;
                                let style_name = crosshair_style_name(style_val);
                                rsx! {
                                    button {
                                        key: "{style_val}",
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
                } else {
                    ControlRenderer {
                        control_type: control_type,
                        min_val: min_val,
                        max_val: max_val,
                        enum_values: enum_values.clone(),
                        enum_names: enum_names.clone(),
                        value: value,
                        is_disabled: is_disabled,
                        feature_name: sub_feature_name.clone(),
                        formatted_value: formatted_value.clone(),
                        on_change: on_change,
                    }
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
                            let reset_label = if can_reset {
                                format!("Reset to default ({})", default_val)
                            } else if is_at_default {
                                "Already at default".to_string()
                            } else {
                                "Reset unavailable".to_string()
                            };
                            rsx! {
                                button {
                                    class: if can_reset { "icon-btn" } else { "icon-btn disabled" },
                                    disabled: !can_reset || is_loading,
                                    aria_label: "{reset_label}",
                                    title: "{reset_label}",
                                    onclick: move |_| {
                                        if can_reset && !is_loading {
                                            on_reset.call((name_for_reset.clone(), default_val));
                                        }
                                    },
                                    RotateCcw {}
                                }
                            }
                        }
                    }

                    // Reload button - always visible, disabled and spinning when loading
                    {
                        let refresh_label = if is_loading { "Loading..." } else { "Refresh value" };
                        rsx! {
                            button {
                                class: "{reload_class}",
                                disabled: is_loading,
                                aria_label: "{refresh_label}",
                                aria_busy: is_loading,
                                title: "{refresh_label}",
                                onclick: move |_| {
                                    if !is_loading {
                                        on_refresh.call(name_for_refresh.clone());
                                    }
                                },
                                RefreshCw {}
                            }
                        }
                    }
                }
            }
        }
    }
}
