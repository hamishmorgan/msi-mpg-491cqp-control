//! UI control type mapping
//!
//! This module contains presentation logic for mapping feature specs
//! to UI control types. This is GUI-specific - the CLI and other UIs can
//! have their own mappings.

use msi_core::features::ValueSpec;

/// UI control type for rendering features
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum ControlType {
    /// Slider for continuous numeric ranges (e.g., brightness 0-100)
    Slider,
    /// Checkbox for boolean values
    Checkbox,
    /// Dropdown/combobox for enum selections
    Combobox,
    /// Read-only label for display-only values
    Label,
}

/// Metadata for rendering a UI control
///
/// This bundles all the information the GUI needs to render a control,
/// derived from semantic spec data.
#[derive(Debug, Clone, PartialEq)]
pub struct ControlMetadata {
    pub control_type: ControlType,
    pub min: u16,
    pub max: u16,
    pub enum_values: &'static [u16],
    pub enum_names: &'static [&'static str],
    /// Indices of enum values that should be shown but not selectable
    pub disabled_indices: &'static [usize],
}

/// Derive UI control metadata from a ValueSpec
pub fn control_metadata_from_spec(spec: &ValueSpec) -> ControlMetadata {
    match spec {
        ValueSpec::Percentage => ControlMetadata {
            control_type: ControlType::Slider,
            min: 0,
            max: 100,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
        ValueSpec::Bounded { min, max } => ControlMetadata {
            control_type: ControlType::Slider,
            min: *min,
            max: *max,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
        ValueSpec::Boolean => ControlMetadata {
            control_type: ControlType::Checkbox,
            min: 0,
            max: 1,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
        ValueSpec::Enum { values, names } => ControlMetadata {
            control_type: ControlType::Combobox,
            min: 0,
            max: values.len() as u16,
            enum_values: values,
            enum_names: names,
            disabled_indices: &[],
        },
        ValueSpec::EnumWithDisabled {
            values,
            names,
            disabled_indices,
        } => ControlMetadata {
            control_type: ControlType::Combobox,
            min: 0,
            max: values.len() as u16,
            enum_values: values,
            enum_names: names,
            disabled_indices,
        },
        ValueSpec::Raw | ValueSpec::Base208 | ValueSpec::String | ValueSpec::ChecksummedString => {
            ControlMetadata {
                control_type: ControlType::Label,
                min: 0,
                max: 65535,
                enum_values: &[],
                enum_names: &[],
                disabled_indices: &[],
            }
        }
        ValueSpec::Triple { min, max } => ControlMetadata {
            control_type: ControlType::Slider, // Could be custom triple control
            min: *min,
            max: *max,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
    }
}

// Re-export for backwards compatibility during transition
pub use control_metadata_from_spec as control_metadata_from_constraint;
