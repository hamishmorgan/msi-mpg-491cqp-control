//! Composite feature group component

use crate::components::sub_feature_row::SubFeatureRow;
use crate::controls::control_metadata_from_spec;
use crate::polling::{Debouncer, process_refresh_queue};
use crate::state::AppState;
use crate::state::IoCommand;
use dioxus::prelude::*;
use msi_core::features::values::AnyValue;
use msi_core::features::{EnableCondition, FeatureGroupId, SubFeature, ValueSpec};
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
    cmd_tx: Signal<Sender<IoCommand>>,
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
                    // Sub-features are always integers
                    let current_state = state.read();
                    let sub_feature_values: HashMap<String, u16> = sub_features.iter()
                        .filter_map(|sf| {
                            let key = format!("{}_{}", group_name, sf.name);
                            current_state.feature_values.get(&key)
                                .and_then(|v| v.as_ref())
                                .and_then(|d| d.as_u16())
                                .map(|v| (sf.name.to_string(), v))
                        })
                        .collect();
                    drop(current_state);

                    let rows = sub_features.iter().map(|sub_feature| {
                        let sub_name = sub_feature.name.to_string();
                        let sub_display = sub_feature.display_name.to_string();
                        let sub_desc = sub_feature.description.to_string();
                        let enabled_when = sub_feature.enabled_when.clone();
                        let meta = control_metadata_from_spec(&sub_feature.spec);
                        let sub_default = sub_feature.default_value;

                        // Determine if this sub-feature should be disabled based on EnableCondition
                        let is_disabled = compute_disabled_state(&enabled_when, &sub_features, &sub_feature_values);

                        // Get current value for this sub-feature (always integer for sub-features)
                        let current_state = state.read();
                        let full_name = format!("{}_{}", group_name, sub_name);
                        let value = current_state.feature_values
                            .get(&full_name)
                            .and_then(|v| v.as_ref())
                            .and_then(|d| d.as_u16());
                        let is_loading = current_state.is_loading(&full_name);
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
                                key: "{full_name}",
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
                                formatted_value: sub_feature.spec.format_value(value.unwrap_or(0)),
                                default_value: sub_default,
                                on_change: {
                                    let mut state = state;
                                    let mut debouncer = debouncer;
                                    let cmd_tx = cmd_tx;
                                    let sf_for_change = sf.clone();
                                    let enabled_when_for_change = enabled_when_clone.clone();
                                    move |(name, value): (String, u16)| {
                                        tracing::debug!("Sub-feature onChange: {} = {} (UI value)", name, value);

                                        // Encode the value with offset for the parent feature
                                        let encoded_value = encode_sub_feature_value(&sf_for_change, value, &enabled_when_for_change);

                                        tracing::debug!("Encoded value for {}: {} (UI value: {}, offset: {})", name, encoded_value, value, sf_for_change.value_offset);

                                        // Queue the encoded value in debouncer (to send to HID)
                                        {
                                            let mut db = debouncer.write();
                                            if !db.has_cmd_tx() {
                                                db.set_cmd_tx(cmd_tx.read().clone());
                                            }
                                            db.queue(name.clone(), encoded_value);
                                        }

                                        // Store the UI value as AnyValue::Bounded
                                        state.write().feature_values.insert(
                                            name,
                                            Some(AnyValue::Bounded(
                                                msi_core::features::values::BoundedValue::new_clamped(value, 0, 100),
                                            )),
                                        );
                                    }
                                },
                                on_refresh: {
                                    let mut state = state;
                                    let cmd_tx = cmd_tx;
                                    move |_name: String| {
                                        let mut app_state = state.write();
                                        app_state.queue_group(group_id_for_refresh, all_sub_names.clone());
                                        // If this is the only item in queue, start processing
                                        if app_state.refresh_queue.len() == 1 {
                                            app_state.is_refreshing = true;
                                            process_refresh_queue(&mut app_state, &cmd_tx.read());
                                        }
                                    }
                                },
                                on_reset: {
                                    let mut state = state;
                                    let mut debouncer = debouncer;
                                    let cmd_tx = cmd_tx;
                                    move |(name, value): (String, u16)| {
                                        tracing::debug!("Reset sub-feature to default: {} = {}", name, value);

                                        // Encode the value with offset for the parent feature
                                        let encoded_value = encode_sub_feature_value(&sf, value, &enabled_when_clone);

                                        // Queue the encoded value in debouncer (to send to HID)
                                        {
                                            let mut db = debouncer.write();
                                            if !db.has_cmd_tx() {
                                                db.set_cmd_tx(cmd_tx.read().clone());
                                            }
                                            db.queue(name.clone(), encoded_value);
                                        }

                                        // Store the UI value as AnyValue::Bounded
                                        state.write().feature_values.insert(
                                            name,
                                            Some(AnyValue::Bounded(
                                                msi_core::features::values::BoundedValue::new_clamped(value, 0, 100),
                                            )),
                                        );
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
                .find(|sf| matches!(sf.spec, ValueSpec::Boolean) && sf.value_offset == 0)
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

    fn make_sub_feature(name: &'static str, spec: ValueSpec, offset: u16) -> SubFeature {
        SubFeature {
            name,
            display_name: name,
            description: "",
            parent_code: FeatureCode::new(0x100), // Arbitrary test value
            value_offset: offset,
            spec,
            enabled_when: EnableCondition::Always,
            default_value: None,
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
                make_sub_feature("enable", ValueSpec::Boolean, 0),
                make_sub_feature("level", ValueSpec::Percentage, 1),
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
                make_sub_feature("enable", ValueSpec::Boolean, 0),
                make_sub_feature("level", ValueSpec::Percentage, 1),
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
            let sub_features = vec![make_sub_feature("enable", ValueSpec::Boolean, 0)];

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
            let sf = make_sub_feature("enable", ValueSpec::Boolean, 0);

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
            let sf = make_sub_feature("level", ValueSpec::Percentage, 100);

            let encoded =
                super::encode_sub_feature_value(&sf, 0, &EnableCondition::WhenGroupEnabled);
            assert_eq!(encoded, 0);
        }

        #[test]
        fn large_offset_adds_to_value() {
            let sf = make_sub_feature("level", ValueSpec::Percentage, 1000);

            let encoded = super::encode_sub_feature_value(&sf, 50, &EnableCondition::Always);
            assert_eq!(encoded, 1050);
        }

        #[test]
        fn small_offset_returns_value_directly() {
            let sf = make_sub_feature("level", ValueSpec::Percentage, 100);

            let encoded = super::encode_sub_feature_value(&sf, 50, &EnableCondition::Always);
            assert_eq!(encoded, 50);
        }

        #[test]
        fn small_offset_nonzero_when_group_enabled() {
            let sf = make_sub_feature("level", ValueSpec::Percentage, 100);

            let encoded =
                super::encode_sub_feature_value(&sf, 50, &EnableCondition::WhenGroupEnabled);
            assert_eq!(encoded, 50);
        }
    }
}
