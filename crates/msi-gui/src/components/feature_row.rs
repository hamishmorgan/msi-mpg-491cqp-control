//! Feature row component for displaying and editing a single feature

use crate::controls::ControlType;
use crate::icons::{Lock, RefreshCw, RotateCcw};
use dioxus::prelude::*;

use super::control_renderer::ControlRenderer;
use super::feature_icons::feature_icon;
use super::get_color_accent;

/// A row displaying a single feature with its control
#[component]
pub fn FeatureRow(
    feature_name: String,
    feature_display_name: String,
    feature_desc: String,
    read_only: bool,
    /// If this feature is currently locked due to another setting, this contains the reason
    lock_reason: Option<String>,
    control_type: ControlType,
    min_val: u16,
    max_val: u16,
    enum_values: Vec<u16>,
    enum_names: Vec<String>,
    value: Option<u16>,
    is_loading: bool,
    error_message: Option<String>,
    formatted_value: String,
    /// Factory default value (None if unknown or read-only)
    default_value: Option<u16>,
    on_change: EventHandler<(String, u16)>,
    /// Called when the user clicks the reload button
    on_refresh: EventHandler<String>,
    /// Called when the user clicks the reset button
    on_reset: EventHandler<(String, u16)>,
) -> Element {
    let current = value.unwrap_or(0);
    let name_for_refresh = feature_name.clone();
    let name_for_reset = feature_name.clone();

    // Determine if reset button should be enabled
    // Disabled if: no default value, currently at default, loading, or read-only
    let is_at_default = default_value.map(|d| d == current).unwrap_or(true);
    let can_reset = default_value.is_some() && !is_at_default && !read_only;

    // Feature is disabled if read-only, locked, or loading
    let is_locked = lock_reason.is_some();
    let is_disabled = is_loading || is_locked;

    // CSS classes for row state
    let mut row_classes = vec!["feature-row"];
    if is_locked {
        row_classes.push("locked");
    }
    let accent = get_color_accent(&feature_name);
    if !accent.is_empty() {
        row_classes.push(accent);
    }
    let row_class = row_classes.join(" ");

    // Reload button class - spinning when loading
    let reload_class = if is_loading {
        "icon-btn loading"
    } else {
        "icon-btn"
    };

    rsx! {
        div { class: "{row_class}",
            // Name and description
            div { class: "feature-info",
                span { class: "feature-name",
                    {feature_icon(&feature_name)}
                    {feature_display_name}
                }
                span { class: "feature-desc", {feature_desc} }
                // Show lock reason if locked
                if let Some(reason) = &lock_reason {
                    span { class: "lock-reason", title: "{reason}", "{reason}" }
                }
            }

            // Control
            div { class: "feature-control",
                if read_only {
                    span { class: "readonly-value", {formatted_value.clone()} }
                } else {
                    ControlRenderer {
                        control_type: control_type,
                        min_val: min_val,
                        max_val: max_val,
                        enum_values: enum_values.clone(),
                        enum_names: enum_names.clone(),
                        value: value,
                        is_disabled: is_disabled,
                        feature_name: feature_name.clone(),
                        formatted_value: formatted_value.clone(),
                        on_change: on_change,
                    }
                }
            }

            // Status and action buttons
            div { class: "feature-status",
                if let Some(err) = error_message {
                    span { class: "status-error", title: "{err}", "Error" }
                }

                div { class: "icon-btn-group",
                    // Lock indicator - shown when feature is locked
                    if let Some(reason) = &lock_reason {
                        span {
                            class: "icon-btn lock-indicator",
                            role: "img",
                            aria_label: "Feature locked: {reason}",
                            title: "{reason}",
                            Lock {}
                        }
                    }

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
