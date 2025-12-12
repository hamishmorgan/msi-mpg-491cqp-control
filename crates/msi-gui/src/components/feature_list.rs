//! Feature list rendering

use crate::components::{CompositeFeatureGroup, FeatureRow};
use crate::polling::{Debouncer, process_refresh_queue};
use crate::rendering;
use crate::state::{AppState, MonitorCommand};
use dioxus::prelude::*;
use msi_core::features::{Category, DecodedValue, FEATURE_GROUPS, Feature};
use msi_core::values::Value; // Import trait for as_text()
use std::collections::HashSet;
use std::sync::mpsc::Sender;

use super::sidebar::category_icon;

/// Render the feature list, grouping composite features
/// When no category is selected (All Features), displays category subheadings
pub fn render_feature_list(
    features: &[&Feature],
    current_state: &AppState,
    state: Signal<AppState>,
    debouncer: Signal<Debouncer>,
    cmd_tx: Signal<Sender<MonitorCommand>>,
) -> Element {
    // If a specific category is selected, render flat list
    if current_state.selected_category.is_some() {
        return render_flat_list(features, current_state, state, debouncer, cmd_tx);
    }

    // All Features mode - group by category with subheadings
    let mut rows = vec![];
    let mut processed_groups = HashSet::new();

    for category in Category::all() {
        let category_features: Vec<_> = features
            .iter()
            .filter(|f| f.category == *category)
            .collect();

        if category_features.is_empty() {
            continue;
        }

        // Add category subheading
        rows.push(render_category_heading(*category));

        // Render features in this category
        for feature in category_features {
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
    }

    rsx! { {rows.into_iter()} }
}

/// Render a flat list without category subheadings (when a specific category is selected)
fn render_flat_list(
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

/// Render a category subheading
fn render_category_heading(category: Category) -> Element {
    rsx! {
        div { class: "category-heading",
            {category_icon(category)}
            span { {category.as_str()} }
        }
    }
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
    let floading = current_state.is_loading(feature.name);

    // Get the decoded value and extract what we need for display
    let decoded = current_state
        .feature_values
        .get(feature.name)
        .and_then(|v| v.clone());

    // Extract u16 for numeric controls, None for non-numeric types
    let fvalue = decoded.as_ref().and_then(|d| d.as_u16());

    // Format value based on type using the new rendering module
    let formatted = match &decoded {
        Some(dv) => format_decoded_value(dv, feature),
        None => "—".to_string(),
    };

    // Check if this feature is locked due to another feature's value
    // Lock checking needs u16 values
    let lock_reason = feature
        .check_locked(|name| {
            current_state
                .feature_values
                .get(name)
                .and_then(|v| v.as_ref())
                .and_then(|d| d.as_u16())
        })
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
                state
                    .write()
                    .feature_values
                    .insert(name, Some(DecodedValue::Integer(value as u64)));
            },
            on_refresh: move |name: String| {
                let mut app_state = state.write();
                app_state.queue_feature(feature_code, name);
                // If this is the only item in queue, start processing
                if app_state.refresh_queue.len() == 1 {
                    app_state.is_refreshing = true;
                    process_refresh_queue(&mut app_state, &cmd_tx.read());
                }
            },
        }
    }
}

/// Format a DecodedValue for display using the feature's spec
///
/// Converts the legacy DecodedValue to the new rendering system.
fn format_decoded_value(dv: &DecodedValue, feature: &Feature) -> String {
    use msi_core::values::{ChecksummedString as NewCS, Triple, RawBytes};

    match dv {
        DecodedValue::Integer(v) => {
            // Use the feature's spec for formatting
            feature.spec().format_value(*v as u16)
        }
        DecodedValue::String(s) => s.clone(),
        DecodedValue::ChecksummedString(cs) => {
            // Convert old ChecksummedString to new and use rendering module
            let new_cs = NewCS::new(cs.as_str().to_string(), cs.received_checksum());
            rendering::checksummed::format_checksummed(&new_cs)
        }
        DecodedValue::Triple(a, b, c) => {
            // Convert to new Triple and use rendering module
            if let Some(t) = Triple::new_default(*a, *b, *c) {
                rendering::triple::format_triple(&t)
            } else {
                format!("{}, {}, {}", a, b, c)
            }
        }
        DecodedValue::Raw(bytes) => {
            let raw = RawBytes::new(bytes.clone());
            raw.as_text()
        }
    }
}
