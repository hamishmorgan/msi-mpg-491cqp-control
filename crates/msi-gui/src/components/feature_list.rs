//! Feature list rendering

use crate::components::{CompositeFeatureGroup, FeatureRow};
use crate::controls::control_metadata_from_spec;
use crate::polling::{Debouncer, process_refresh_queue};
use crate::state::{AppState, IoCommand};
use dioxus::prelude::*;
use msi_core::features::values::AnyValue;
use msi_core::features::{Category, Feature};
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
    cmd_tx: Signal<Sender<IoCommand>>,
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
            if let Some(group_id) = feature.group
                && !processed_groups.contains(&group_id)
                && let Some(definition) = current_state.definition
                && let Some(group) = definition.get_composite_group(group_id)
            {
                processed_groups.insert(group_id);
                rows.push(render_composite_group(
                    group, group_id, state, debouncer, cmd_tx,
                ));
                continue;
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
    cmd_tx: Signal<Sender<IoCommand>>,
) -> Element {
    let mut processed_groups = HashSet::new();
    let mut rows = vec![];

    for feature in features.iter() {
        // Check if feature belongs to a composite group
        if let Some(group_id) = feature.group
            && !processed_groups.contains(&group_id)
            && let Some(definition) = current_state.definition
            && let Some(group) = definition.get_composite_group(group_id)
        {
            processed_groups.insert(group_id);
            rows.push(render_composite_group(
                group, group_id, state, debouncer, cmd_tx,
            ));
            continue;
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
    let key = category.as_str();
    rsx! {
        h3 { key: "{key}", class: "category-heading",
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
    cmd_tx: Signal<Sender<IoCommand>>,
) -> Element {
    let group_name = group.name.to_string();
    let group_display = group.display_name.to_string();
    let group_desc = group.description.to_string();
    let sub_features = group.sub_features.clone();

    rsx! {
        CompositeFeatureGroup {
            key: "{group_name}",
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
    cmd_tx: Signal<Sender<IoCommand>>,
) -> Element {
    let meta = control_metadata_from_spec(&feature.spec);
    let fname = feature.name.to_string();
    let fdisplay = feature.display_name.to_string();
    let fdesc = feature.description.to_string();
    let freadonly = feature.read_only;
    let fdefault = feature.default_value;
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
        Some(dv) => format_any_value(dv, feature),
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
            key: "{fname}",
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
            default_value: fdefault,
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
                state.write().feature_values.insert(
                    name,
                    Some(AnyValue::Bounded(msi_core::features::values::BoundedValue::new_clamped(
                        value, 0, 100,
                    ))),
                );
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
            on_reset: move |(name, value): (String, u16)| {
                tracing::debug!("Reset feature to default: {} = {}", name, value);

                // Queue the reset through debouncer (same as on_change)
                {
                    let mut db = debouncer.write();
                    if !db.has_cmd_tx() {
                        db.set_cmd_tx(cmd_tx.read().clone());
                    }
                    db.queue(name.clone(), value);
                }

                // Update local state immediately for responsive UI
                state.write().feature_values.insert(
                    name,
                    Some(AnyValue::Bounded(msi_core::features::values::BoundedValue::new_clamped(
                        value, 0, 100,
                    ))),
                );
            },
        }
    }
}

/// Format an AnyValue for display using the rendering module
fn format_any_value(value: &AnyValue, feature: &Feature) -> String {
    use crate::rendering;

    match value {
        AnyValue::Percentage(p) => format!("{}%", p.value()),
        AnyValue::Bounded(b) => feature.spec().format_value(b.value()),
        AnyValue::Enum(e) => e.as_text(),
        AnyValue::Boolean(b) => if *b { "On" } else { "Off" }.to_string(),
        AnyValue::String(s) => s.clone(),
        AnyValue::Checksummed(cs) => rendering::checksummed::format_checksummed(cs),
        AnyValue::Triple(t) => rendering::triple::format_triple(t),
        AnyValue::Raw(r) => r.as_text(),
    }
}
