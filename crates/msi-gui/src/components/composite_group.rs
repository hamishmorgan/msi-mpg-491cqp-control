//! Composite feature group component

use crate::components::sub_feature_row::SubFeatureRow;
use crate::state::AppState;
use dioxus::prelude::*;
use msi_core::features::{Constraint, EnableCondition, SubFeature};
use std::collections::HashMap;
use std::time::Instant;

/// A group of related sub-features that share a parent HID feature
#[component]
pub fn CompositeFeatureGroup(
    group_name: String,
    group_display_name: String,
    group_description: String,
    sub_features: Vec<SubFeature>,
    state: Signal<AppState>,
    pending_sets: Signal<HashMap<String, (u16, Instant)>>,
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
                    let sub_feature_values: HashMap<String, u16> = sub_features.iter()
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
                        let enabled_when = sub_feature.enabled_when.clone();
                        let meta = sub_feature.constraint.to_control_metadata();

                        // Determine if this sub-feature should be disabled based on EnableCondition
                        let is_disabled = compute_disabled_state(&enabled_when, &sub_features, &sub_feature_values);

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
                                    let encoded_value = encode_sub_feature_value(&sf, value, &enabled_when_clone);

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

/// Determine if a sub-feature should be disabled based on its enable condition
fn compute_disabled_state(
    enabled_when: &EnableCondition,
    sub_features: &[SubFeature],
    sub_feature_values: &HashMap<String, u16>,
) -> bool {
    match enabled_when {
        EnableCondition::Always => false,
        EnableCondition::WhenGroupEnabled => {
            // Find the boolean enable toggle and check if it's on
            !sub_features
                .iter()
                .find(|sf| matches!(sf.constraint, Constraint::Boolean) && sf.value_offset == 0)
                .and_then(|enable_sf| sub_feature_values.get(enable_sf.name))
                .map(|&v| v != 0)
                .unwrap_or(false)
        }
        EnableCondition::WhenValueEquals {
            sub_feature_name,
            value,
        } => {
            // Check if the specified sub-feature has the required value
            sub_feature_values
                .get(*sub_feature_name)
                .map(|&v| v != *value)
                .unwrap_or(true) // Disabled if we can't find the value
        }
    }
}

/// Encode the UI value to the HID value for a sub-feature
fn encode_sub_feature_value(sf: &SubFeature, value: u16, enabled_when: &EnableCondition) -> u16 {
    if sf.value_offset == 0 {
        value // Boolean toggle
    } else if value == 0 && matches!(enabled_when, EnableCondition::WhenGroupEnabled) {
        0 // Disable parent
    } else if sf.value_offset >= 1000 {
        // Large offsets (1000+) are true offsets to add
        sf.value_offset + value
    } else {
        // Small offsets (1-999): the enum value IS the correct value
        // (value_offset just documents the starting value)
        value
    }
}
