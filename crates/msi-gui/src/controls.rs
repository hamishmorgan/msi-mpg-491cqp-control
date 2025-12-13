//! UI control type mapping
//!
//! This module contains presentation logic for mapping feature constraints
//! to UI control types. This is GUI-specific - the CLI and other UIs can
//! have their own mappings.

use msi_core::features::{Constraint, ValueSpec};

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

impl ControlType {
    #[allow(dead_code)]
    pub fn as_str(&self) -> &'static str {
        match self {
            Self::Slider => "slider",
            Self::Checkbox => "checkbox",
            Self::Combobox => "combobox",
            Self::Label => "label",
        }
    }
}

/// Metadata for rendering a UI control
///
/// This bundles all the information the GUI needs to render a control,
/// derived from semantic constraint data.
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

/// Derive UI control metadata from a semantic constraint
pub fn control_metadata_from_constraint(constraint: &Constraint) -> ControlMetadata {
    match constraint {
        Constraint::Range { min, max } => ControlMetadata {
            control_type: ControlType::Slider,
            min: *min,
            max: *max,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
        Constraint::Boolean => ControlMetadata {
            control_type: ControlType::Checkbox,
            min: 0,
            max: 1,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
        Constraint::Enum { values, names } => ControlMetadata {
            control_type: ControlType::Combobox,
            min: 0,
            max: values.len() as u16,
            enum_values: values,
            enum_names: names,
            disabled_indices: &[],
        },
        Constraint::EnumWithDisabled {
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
        Constraint::Any => ControlMetadata {
            control_type: ControlType::Label,
            min: 0,
            max: 65535,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
    }
}

/// Derive UI control metadata from a ValueSpec
///
/// This is the newer API that should be preferred when available.
#[allow(dead_code)]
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
        ValueSpec::String | ValueSpec::ChecksummedString | ValueSpec::Base208 | ValueSpec::Raw => {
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
            // Triple values show as label (rendered specially)
            control_type: ControlType::Label,
            min: *min,
            max: *max,
            enum_values: &[],
            enum_names: &[],
            disabled_indices: &[],
        },
    }
}

