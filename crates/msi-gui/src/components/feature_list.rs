//! Feature list rendering

use crate::components::{CompositeFeatureGroup, FeatureRow};
use crate::polling::{Debouncer, process_refresh_queue};
use crate::state::{AppState, MonitorCommand};
use dioxus::prelude::*;
use msi_core::features::{FEATURE_GROUPS, Feature};
use std::collections::HashSet;
use std::sync::mpsc::Sender;

/// Render the feature list, grouping composite features
pub fn render_feature_list(
    features: &[&Feature],
    current_state: &AppState,
    state: Signal<AppState>,
    debouncer: Signal<Debouncer>,
    cmd_tx: Signal<Sender<MonitorCommand>>,
) -> Element {
    let mut processed_groups = HashSet::new();
    let mut rows = vec![];

    for feature in features.iter() {
        // Check if feature belongs to a composite group
        if let Some(group_id) = feature.group {
            if processed_groups.contains(&group_id) {
                continue;
            }

            // Check if this group has sub-features
            if let Some(group) = FEATURE_GROUPS.get(&group_id)
                && !group.sub_features.is_empty()
            {
                processed_groups.insert(group_id);
                rows.push(render_composite_group(
                    group, group_id, state, debouncer, cmd_tx,
                ));
                continue;
            }
        }

        // Regular feature rendering
        rows.push(render_regular_feature(
            feature,
            current_state,
            state,
            debouncer,
            cmd_tx,
        ));
    }

    rsx! { {rows.into_iter()} }
}

fn render_composite_group(
    group: &msi_core::features::FeatureGroup,
    group_id: msi_core::features::FeatureGroupId,
    state: Signal<AppState>,
    debouncer: Signal<Debouncer>,
    cmd_tx: Signal<Sender<MonitorCommand>>,
) -> Element {
    let group_name = group.name.to_string();
    let group_display = group.display_name.to_string();
    let group_desc = group.description.to_string();
    let sub_features = group.sub_features.clone();

    rsx! {
        CompositeFeatureGroup {
            group_name: group_name,
            group_display_name: group_display,
            group_description: group_desc,
            group_id: group_id,
            sub_features: sub_features,
            state: state,
            debouncer: debouncer,
            cmd_tx: cmd_tx,
        }
    }
}

fn render_regular_feature(
    feature: &Feature,
    current_state: &AppState,
    mut state: Signal<AppState>,
    mut debouncer: Signal<Debouncer>,
    cmd_tx: Signal<Sender<MonitorCommand>>,
) -> Element {
    let meta = feature.constraint.to_control_metadata();
    let fname = feature.name.to_string();
    let fdisplay = feature.display_name.to_string();
    let fdesc = feature.description.to_string();
    let freadonly = feature.read_only;
    let ferror = current_state.feature_errors.get(feature.name).cloned();
    let fvalue = current_state
        .feature_values
        .get(feature.name)
        .and_then(|v| *v);
    let floading = current_state
        .loading_features
        .get(feature.name)
        .copied()
        .unwrap_or(false);
    let formatted = feature.constraint.format_value(fvalue.unwrap_or(0));

    // Check if this feature is locked due to another feature's value
    let lock_reason = feature
        .check_locked(|name| current_state.feature_values.get(name).and_then(|v| *v))
        .map(|s| s.to_string());

    // Capture feature code for refresh handler
    let feature_code = feature.code;

    rsx! {
        FeatureRow {
            feature_name: fname,
            feature_display_name: fdisplay,
            feature_desc: fdesc,
            read_only: freadonly,
            lock_reason: lock_reason,
            control_type: meta.control_type,
            min_val: meta.min,
            max_val: meta.max,
            enum_values: meta.enum_values.to_vec(),
            enum_names: meta.enum_names.iter().map(|s| s.to_string()).collect(),
            value: fvalue,
            is_loading: floading,
            error_message: ferror,
            formatted_value: formatted,
            on_change: move |(name, value): (String, u16)| {
                tracing::debug!("Regular feature onChange: {} = {}", name, value);

                // Ensure debouncer has the command sender
                {
                    let mut db = debouncer.write();
                    if !db.has_cmd_tx() {
                        db.set_cmd_tx(cmd_tx.read().clone());
                    }
                    db.queue(name.clone(), value);
                }

                // Update local state immediately for responsive UI
                state.write().feature_values.insert(name, Some(value));
            },
            on_refresh: move |name: String| {
                tracing::debug!(
                    "Feature refresh button clicked: {} (code={:?})",
                    name,
                    feature_code
                );
                let mut app_state = state.write();
                let queue_len_before = app_state.refresh_queue.len();
                // Queue this feature for refresh
                app_state.queue_feature(feature_code, name.clone());
                let queue_len_after = app_state.refresh_queue.len();
                tracing::debug!(
                    "After queue_feature: queue_len {} -> {}, is_refreshing={}",
                    queue_len_before,
                    queue_len_after,
                    app_state.is_refreshing
                );
                // If this is the only item in queue, we need to start processing
                // (otherwise response handler will process it when current item completes)
                if queue_len_after == 1 {
                    tracing::debug!("Starting queue processing for {}", name);
                    app_state.is_refreshing = true;
                    process_refresh_queue(&mut app_state, &cmd_tx.read());
                } else {
                    tracing::debug!(
                        "Queue has {} items, response handler will process",
                        queue_len_after
                    );
                }
            },
        }
    }
}
