//! Composite feature group component

use crate::components::sub_feature_row::SubFeatureRow;
use crate::polling::{Debouncer, process_refresh_queue};
use crate::state::AppState;
use crate::state::MonitorCommand;
use dioxus::prelude::*;
use msi_core::features::{Constraint, EnableCondition, FeatureGroupId, SubFeature};
use std::collections::HashMap;
use std::sync::mpsc::Sender;

/// A group of related sub-features that share a parent HID feature
#[component]
pub fn CompositeFeatureGroup(
    group_name: String,
    group_display_name: String,
    group_description: String,
    group_id: FeatureGroupId,
    sub_features: Vec<SubFeature>,
    state: Signal<AppState>,
    debouncer: Signal<Debouncer>,
    cmd_tx: Signal<Sender<MonitorCommand>>,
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
                        let group_id_for_refresh = group_id;
                        // Collect all sub-feature names for group refresh
                        let all_sub_names: Vec<String> = sub_features.iter()
                            .map(|sf| format!("{}_{}", group_name, sf.name))
                            .collect();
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
                                on_change: {
                                    let mut state = state;
                                    let mut debouncer = debouncer;
                                    let cmd_tx = cmd_tx;
                                    move |(name, value): (String, u16)| {
                                        tracing::debug!("Sub-feature onChange: {} = {} (UI value)", name, value);

                                        // Encode the value with offset for the parent feature
                                        let encoded_value = encode_sub_feature_value(&sf, value, &enabled_when_clone);

                                        tracing::debug!("Encoded value for {}: {} (UI value: {}, offset: {})", name, encoded_value, value, sf.value_offset);

                                        // Queue the encoded value in debouncer (to send to HID)
                                        {
                                            let mut db = debouncer.write();
                                            if !db.has_cmd_tx() {
                                                db.set_cmd_tx(cmd_tx.read().clone());
                                            }
                                            db.queue(name.clone(), encoded_value);
                                        }

                                        // Store the UI value in feature_values (for display)
                                        state.write().feature_values.insert(name, Some(value));
                                    }
                                },
                                on_refresh: {
                                    let mut state = state;
                                    let cmd_tx = cmd_tx;
                                    move |_name: String| {
                                        tracing::debug!(
                                            "Sub-feature refresh button clicked: group {:?}, sub_features={:?}",
                                            group_id_for_refresh,
                                            all_sub_names
                                        );
                                        let mut app_state = state.write();
                                        let queue_len_before = app_state.refresh_queue.len();
                                        // Queue the group refresh (marks all sub-features as loading)
                                        app_state.queue_group(group_id_for_refresh, all_sub_names.clone());
                                        let queue_len_after = app_state.refresh_queue.len();
                                        tracing::debug!(
                                            "After queue_group: queue_len {} -> {}, is_refreshing={}",
                                            queue_len_before,
                                            queue_len_after,
                                            app_state.is_refreshing
                                        );
                                        // If this is the only item in queue, we need to start processing
                                        if queue_len_after == 1 {
                                            tracing::debug!("Starting queue processing for group {:?}", group_id_for_refresh);
                                            app_state.is_refreshing = true;
                                            process_refresh_queue(&mut app_state, &cmd_tx.read());
                                        } else {
                                            tracing::debug!(
                                                "Queue has {} items, response handler will process",
                                                queue_len_after
                                            );
                                        }
                                    }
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

#[cfg(test)]
mod tests {
    use super::*;
    use msi_core::features::FeatureCode;

    fn make_sub_feature(name: &'static str, constraint: Constraint, offset: u16) -> SubFeature {
        SubFeature {
            name,
            display_name: name,
            description: "",
            parent_code: FeatureCode::from_bytes([0x10, 0x00, 0x00, 0x00, 0x00]),
            value_offset: offset,
            constraint,
            enabled_when: EnableCondition::Always,
        }
    }

    mod compute_disabled_state {
        use super::*;

        #[test]
        fn always_enabled_returns_false() {
            let disabled = compute_disabled_state(&EnableCondition::Always, &[], &HashMap::new());
            assert!(!disabled);
        }

        #[test]
        fn when_group_enabled_with_toggle_on() {
            let sub_features = vec![
                make_sub_feature("enable", Constraint::Boolean, 0),
                make_sub_feature("level", Constraint::Range { min: 0, max: 100 }, 1),
            ];
            let mut values = HashMap::new();
            values.insert("enable".to_string(), 1);

            let disabled = super::compute_disabled_state(
                &EnableCondition::WhenGroupEnabled,
                &sub_features,
                &values,
            );
            assert!(!disabled);
        }

        #[test]
        fn when_group_enabled_with_toggle_off() {
            let sub_features = vec![
                make_sub_feature("enable", Constraint::Boolean, 0),
                make_sub_feature("level", Constraint::Range { min: 0, max: 100 }, 1),
            ];
            let mut values = HashMap::new();
            values.insert("enable".to_string(), 0);

            let disabled = super::compute_disabled_state(
                &EnableCondition::WhenGroupEnabled,
                &sub_features,
                &values,
            );
            assert!(disabled);
        }

        #[test]
        fn when_group_enabled_with_toggle_missing() {
            let sub_features = vec![make_sub_feature("enable", Constraint::Boolean, 0)];

            let disabled = super::compute_disabled_state(
                &EnableCondition::WhenGroupEnabled,
                &sub_features,
                &HashMap::new(),
            );
            assert!(disabled);
        }

        #[test]
        fn when_value_equals_condition_met() {
            let mut values = HashMap::new();
            values.insert("mode".to_string(), 2);

            let disabled = super::compute_disabled_state(
                &EnableCondition::WhenValueEquals {
                    sub_feature_name: "mode",
                    value: 2,
                },
                &[],
                &values,
            );
            assert!(!disabled);
        }

        #[test]
        fn when_value_equals_condition_not_met() {
            let mut values = HashMap::new();
            values.insert("mode".to_string(), 1);

            let disabled = super::compute_disabled_state(
                &EnableCondition::WhenValueEquals {
                    sub_feature_name: "mode",
                    value: 2,
                },
                &[],
                &values,
            );
            assert!(disabled);
        }

        #[test]
        fn when_value_equals_value_missing() {
            let disabled = super::compute_disabled_state(
                &EnableCondition::WhenValueEquals {
                    sub_feature_name: "mode",
                    value: 2,
                },
                &[],
                &HashMap::new(),
            );
            assert!(disabled);
        }
    }

    mod encode_sub_feature_value {
        use super::*;

        #[test]
        fn boolean_toggle_passes_through() {
            let sf = make_sub_feature("enable", Constraint::Boolean, 0);

            assert_eq!(
                super::encode_sub_feature_value(&sf, 0, &EnableCondition::Always),
                0
            );
            assert_eq!(
                super::encode_sub_feature_value(&sf, 1, &EnableCondition::Always),
                1
            );
        }

        #[test]
        fn when_group_enabled_zero_disables_parent() {
            let sf = make_sub_feature("level", Constraint::Range { min: 0, max: 100 }, 100);

            let encoded =
                super::encode_sub_feature_value(&sf, 0, &EnableCondition::WhenGroupEnabled);
            assert_eq!(encoded, 0);
        }

        #[test]
        fn large_offset_adds_to_value() {
            let sf = make_sub_feature("level", Constraint::Range { min: 0, max: 100 }, 1000);

            let encoded = super::encode_sub_feature_value(&sf, 50, &EnableCondition::Always);
            assert_eq!(encoded, 1050);
        }

        #[test]
        fn small_offset_returns_value_directly() {
            let sf = make_sub_feature("level", Constraint::Range { min: 0, max: 100 }, 100);

            let encoded = super::encode_sub_feature_value(&sf, 50, &EnableCondition::Always);
            assert_eq!(encoded, 50);
        }

        #[test]
        fn small_offset_nonzero_when_group_enabled() {
            let sf = make_sub_feature("level", Constraint::Range { min: 0, max: 100 }, 100);

            let encoded =
                super::encode_sub_feature_value(&sf, 50, &EnableCondition::WhenGroupEnabled);
            assert_eq!(encoded, 50);
        }
    }
}
