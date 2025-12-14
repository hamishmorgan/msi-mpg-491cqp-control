//! Feature group definitions for MSI MPG 491CQP
//!
//! Feature groups are collections of related features that are displayed
//! together in the UI, often with sub-features that have dependencies
//! on each other (e.g., RGB gains only editable when preset is "Customization").

use crate::features::{
    Category, EnableCondition, FeatureCode, FeatureGroup, FeatureGroupId, SubFeature, ValueSpec,
};

/// Create the feature groups with virtual sub-features for MSI MPG 491CQP
pub fn create_groups() -> Vec<FeatureGroup> {
    vec![
        // ====================================================================
        // Color Calibration Group
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::ColorCalibration,
            name: "color_calibration",
            display_name: "Color Calibration",
            description: "Color temperature presets and custom RGB gains. Presets (Cool/Normal/Warm) are quick selections; adjusting R/G/B gains switches to Customization mode.",
            category: Category::Display,
            sub_features: vec![
                SubFeature {
                    name: "preset",
                    display_name: "Temperature Preset",
                    description: "Quick color temperature selection. Adjusting RGB gains changes this to Customization.",
                    parent_code: FeatureCode::COLOR_TEMPERATURE,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["Cool", "Normal", "Warm", "Customization"],
                    },
                    enabled_when: EnableCondition::Always,
                    default_value: Some(1), // Normal
                },
                SubFeature {
                    name: "red",
                    display_name: "Red Gain",
                    description: "Red channel intensity (0-100)",
                    parent_code: FeatureCode::COLOR_R,
                    value_offset: 0,
                    spec: ValueSpec::Percentage,
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "preset",
                        value: 3,
                    },
                    default_value: Some(50),
                },
                SubFeature {
                    name: "green",
                    display_name: "Green Gain",
                    description: "Green channel intensity (0-100)",
                    parent_code: FeatureCode::COLOR_G,
                    value_offset: 0,
                    spec: ValueSpec::Percentage,
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "preset",
                        value: 3,
                    },
                    default_value: Some(50),
                },
                SubFeature {
                    name: "blue",
                    display_name: "Blue Gain",
                    description: "Blue channel intensity (0-100)",
                    parent_code: FeatureCode::COLOR_B,
                    value_offset: 0,
                    spec: ValueSpec::Percentage,
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "preset",
                        value: 3,
                    },
                    default_value: Some(50),
                },
            ],
        },
        // ====================================================================
        // Input Source Group
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::InputSource,
            name: "input_source_group",
            display_name: "Video Input",
            description: "Video input source selection and automatic detection",
            category: Category::Input,
            sub_features: vec![
                SubFeature {
                    name: "source",
                    display_name: "Active Input",
                    description: "Select the video input source",
                    parent_code: FeatureCode::INPUT_SOURCE,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
                    },
                    enabled_when: EnableCondition::Always,
                    default_value: Some(0), // HDMI1
                },
                SubFeature {
                    name: "auto_detect",
                    display_name: "Auto Detect",
                    description: "Automatically switch to active input when current loses signal",
                    parent_code: FeatureCode::AUTO_SCAN,
                    value_offset: 0,
                    spec: ValueSpec::Boolean,
                    enabled_when: EnableCondition::Always,
                    default_value: Some(1), // On
                },
            ],
        },
        // ====================================================================
        // FPS Counter Group
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::FpsCounter,
            name: "fps_counter_group",
            display_name: "FPS Counter",
            description: "On-screen frames-per-second display with configurable position",
            category: Category::Gaming,
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable FPS Counter",
                    description: "Toggle on-screen FPS counter on or off",
                    parent_code: FeatureCode::FPS_COUNTER,
                    value_offset: 0,
                    spec: ValueSpec::Boolean,
                    enabled_when: EnableCondition::Always,
                    default_value: Some(1), // On
                },
                SubFeature {
                    name: "position",
                    display_name: "Position",
                    description: "Screen position for the FPS counter overlay",
                    parent_code: FeatureCode::FPS_COUNTER_POSITION,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: Some(0), // Top-Left
                },
            ],
        },
        // ====================================================================
        // Game Timer Group (Composite Feature)
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::GameTimer,
            name: "game_timer",
            display_name: "Game Timer",
            description: "On-screen countdown/count-up timer with configurable position",
            category: Category::Gaming,
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable Timer",
                    description: "Toggle on-screen game timer on or off",
                    parent_code: FeatureCode::GAME_TIMER,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 3000],
                        names: &["Off", "On"],
                    },
                    enabled_when: EnableCondition::Always,
                    default_value: Some(0), // Off
                },
                SubFeature {
                    name: "position",
                    display_name: "Position",
                    description: "Screen position for the timer overlay",
                    parent_code: FeatureCode::GAME_TIMER,
                    value_offset: 3000,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 3, 4],
                        names: &[
                            "Top-Left",
                            "Top-Right",
                            "Bottom-Left",
                            "Bottom-Right",
                            "Center",
                        ],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: Some(0), // Top-Left
                },
            ],
        },
        // ====================================================================
        // Crosshair Group (Composite Feature)
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::Crosshair,
            name: "crosshair",
            display_name: "Crosshair Overlay",
            description: "On-screen aiming reticle with style and color options",
            category: Category::Gaming,
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable Crosshair",
                    description: "Toggle crosshair overlay on or off",
                    parent_code: FeatureCode::CROSSHAIR,
                    value_offset: 0,
                    spec: ValueSpec::Boolean,
                    enabled_when: EnableCondition::Always,
                    default_value: Some(0), // Off
                },
                SubFeature {
                    name: "style",
                    display_name: "Style",
                    description: "Crosshair reticle style selection",
                    parent_code: FeatureCode::CROSSHAIR,
                    value_offset: 1,
                    spec: ValueSpec::Enum {
                        values: &[1, 2, 3, 4, 5, 6],
                        names: &[
                            "Style 1", "Style 2", "Style 3", "Style 4", "Style 5", "Style 6",
                        ],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: Some(1), // Style 1
                },
                SubFeature {
                    name: "color",
                    display_name: "Color",
                    description: "Crosshair color selection (White/Red/Auto)",
                    parent_code: FeatureCode::CROSSHAIR_COLOR,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2],
                        names: &["White", "Red", "Auto"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: Some(0), // White
                },
            ],
        },
        // ====================================================================
        // Multi-Input (PIP/PBP) Configuration Group
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::MultiInput,
            name: "multi_input",
            display_name: "Multi-Input Display",
            description: "PIP (Picture-in-Picture) and PBP (Picture-by-Picture) configuration",
            category: Category::Input,
            sub_features: vec![
                SubFeature {
                    name: "mode",
                    display_name: "Mode",
                    description: "Multi-input display mode",
                    parent_code: FeatureCode::PIP_PBP_MODE,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2],
                        names: &["Off", "PIP", "PBP"],
                    },
                    enabled_when: EnableCondition::Always,
                    default_value: Some(0), // Off
                },
                SubFeature {
                    name: "main_source",
                    display_name: "Main/Left Source",
                    description: "Main source (PIP background) or left source (PBP)",
                    parent_code: FeatureCode::PIP_SOURCE,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
                    },
                    enabled_when: EnableCondition::Always,
                    default_value: None, // Depends on connected inputs
                },
                SubFeature {
                    name: "secondary_source",
                    display_name: "PIP/Right Source",
                    description: "PIP window source or right source (PBP)",
                    parent_code: FeatureCode::PBP_SOURCE_ASSIGNMENT,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
                    },
                    enabled_when: EnableCondition::Always,
                    default_value: None, // Depends on connected inputs
                },
                SubFeature {
                    name: "pip_size",
                    display_name: "PIP Window Size",
                    description: "Size of the PIP window",
                    parent_code: FeatureCode::PIP_SIZE,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2],
                        names: &["Small", "Medium", "Large"],
                    },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "mode",
                        value: 1,
                    },
                    default_value: Some(1), // Medium
                },
                SubFeature {
                    name: "pip_position",
                    display_name: "PIP Window Position",
                    description: "Corner position for PIP window",
                    parent_code: FeatureCode::PIP_LOCATION,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2, 4],
                        names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
                    },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "mode",
                        value: 1,
                    },
                    default_value: Some(0), // Top-Left
                },
                SubFeature {
                    name: "pbp_split",
                    display_name: "PBP Split Ratio",
                    description: "Screen split ratio for PBP mode",
                    parent_code: FeatureCode::PBP_SPLIT,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2],
                        names: &["50:50", "70:30", "30:70"],
                    },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "mode",
                        value: 2,
                    },
                    default_value: Some(0), // 50:50
                },
            ],
        },
        // ====================================================================
        // KVM Routing Group
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::KvmRouting,
            name: "kvm_routing",
            display_name: "KVM USB Routing",
            description: "USB hub routing preferences for each video input",
            category: Category::KVM,
            sub_features: vec![], // Simple group - features listed directly
        },
        // ====================================================================
        // Multi Logo Detection Group
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::MultiLogoDetection,
            name: "multi_logo_detection_group",
            display_name: "Multi Logo Detection",
            description: "Detects multiple static logos and applies reducing effect to prevent burn-in",
            category: Category::OLED,
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable Detection",
                    description: "Toggle multi logo detection on or off",
                    parent_code: FeatureCode::MULTI_LOGO_DETECTION,
                    value_offset: 0,
                    spec: ValueSpec::Boolean,
                    enabled_when: EnableCondition::Always,
                    default_value: None, // Unknown factory default
                },
                SubFeature {
                    name: "reducing_level",
                    display_name: "Reducing Level",
                    description: "Intensity of the reducing effect (Level 1 lighter, Level 2 stronger)",
                    parent_code: FeatureCode::MULTI_LOGO_REDUCING_LEVEL,
                    value_offset: 0,
                    spec: ValueSpec::Enum {
                        values: &[0, 1],
                        names: &["Level 1", "Level 2"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: None, // Unknown factory default
                },
            ],
        },
        // ====================================================================
        // Logo Protection Group (Composite Feature)
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::LogoProtection,
            name: "logo_detection",
            display_name: "Logo Burn-in Protection",
            description: "Detect and dim static logos to prevent OLED burn-in",
            category: Category::OLED,
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable Detection",
                    description: "Toggle logo detection on or off",
                    parent_code: FeatureCode::LOGO_DETECTION,
                    value_offset: 0,
                    spec: ValueSpec::Boolean,
                    enabled_when: EnableCondition::Always,
                    default_value: None, // Unknown factory default
                },
                SubFeature {
                    name: "sensitivity",
                    display_name: "Sensitivity",
                    description: "Logo detection sensitivity level",
                    parent_code: FeatureCode::LOGO_DETECTION,
                    value_offset: 1000,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2],
                        names: &["Low", "Medium", "High"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: None, // Unknown factory default
                },
            ],
        },
        // ====================================================================
        // Boundary Protection Group (Composite Feature)
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::BoundaryProtection,
            name: "boundary_detection",
            display_name: "Letterbox Protection",
            description: "Detect and dim static borders to prevent OLED burn-in",
            category: Category::OLED,
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable Detection",
                    description: "Toggle boundary detection on or off",
                    parent_code: FeatureCode::BOUNDARY_DETECTION,
                    value_offset: 0,
                    spec: ValueSpec::Boolean,
                    enabled_when: EnableCondition::Always,
                    default_value: None, // Unknown factory default
                },
                SubFeature {
                    name: "sensitivity",
                    display_name: "Sensitivity",
                    description: "Boundary detection sensitivity level",
                    parent_code: FeatureCode::BOUNDARY_DETECTION,
                    value_offset: 1000,
                    spec: ValueSpec::Enum {
                        values: &[0, 1, 2],
                        names: &["Low", "Medium", "High"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                    default_value: None, // Unknown factory default
                },
            ],
        },
        // ====================================================================
        // Taskbar Protection Group (Composite Feature)
        // ====================================================================
        FeatureGroup {
            id: FeatureGroupId::TaskbarProtection,
            name: "taskbar_detection",
            display_name: "Taskbar Protection",
            description: "Windows taskbar-specific burn-in protection",
            category: Category::OLED,
            sub_features: vec![SubFeature {
                name: "enabled",
                display_name: "Enable Detection",
                description: "Toggle taskbar detection on or off",
                parent_code: FeatureCode::TASKBAR_DETECTION,
                value_offset: 0,
                spec: ValueSpec::Boolean,
                enabled_when: EnableCondition::Always,
                default_value: None, // Unknown factory default
            }],
        },
    ]
}
