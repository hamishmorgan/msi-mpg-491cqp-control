//! Feature registry with metadata and validation

use crate::error::{MonitorError, Result};
use crate::features::{Constraint, FeatureCode};
use once_cell::sync::Lazy;
use std::collections::HashMap;

/// Feature category
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum Category {
    Display,
    Gaming,
    KVM,
    RGB,
    OLED,
    Audio,
    Power,
    System,
}

impl Category {
    /// Returns all categories in display order
    pub fn all() -> &'static [Category] {
        &[
            Self::Display,
            Self::Gaming,
            Self::KVM,
            Self::Audio,
            Self::RGB,
            Self::OLED,
            Self::Power,
            Self::System,
        ]
    }

    pub fn as_str(&self) -> &'static str {
        match self {
            Self::Display => "Display",
            Self::Gaming => "Gaming",
            Self::KVM => "KVM",
            Self::RGB => "RGB",
            Self::OLED => "OLED",
            Self::Audio => "Audio",
            Self::Power => "Power",
            Self::System => "System",
        }
    }
}

/// Feature definition with metadata
#[derive(Debug, Clone, PartialEq)]
pub struct Feature {
    pub code: FeatureCode,
    pub name: &'static str,
    pub category: Category,
    pub description: &'static str,
    pub constraint: Constraint,
    pub read_only: bool,
}

impl Feature {
    /// Validate a value against this feature's constraint
    pub fn validate(&self, value: u16) -> Result<()> {
        if self.read_only {
            return Err(MonitorError::InvalidValue {
                feature: self.name.to_string(),
                value,
                constraint: "read-only".to_string(),
            });
        }

        self.constraint.validate(value).map_err(|e| match e {
            MonitorError::InvalidValue { constraint, .. } => MonitorError::InvalidValue {
                feature: self.name.to_string(),
                value,
                constraint,
            },
            other => other,
        })
    }
}

/// Global feature registry
pub struct FeatureRegistry {
    features: Vec<Feature>,
    by_code: HashMap<FeatureCode, usize>,
    by_name: HashMap<&'static str, usize>,
}

impl FeatureRegistry {
    /// Get feature by code
    pub fn get(&self, code: &FeatureCode) -> Option<&Feature> {
        self.by_code.get(code).map(|&idx| &self.features[idx])
    }

    /// Get feature by name
    pub fn get_by_name(&self, name: &str) -> Option<&Feature> {
        self.by_name.get(name).map(|&idx| &self.features[idx])
    }

    /// Get all features
    pub fn all(&self) -> &[Feature] {
        &self.features
    }

    /// Get features by category
    pub fn by_category(&self, category: Category) -> Vec<&Feature> {
        self.features
            .iter()
            .filter(|f| f.category == category)
            .collect()
    }

    /// Get all writable features
    pub fn writable(&self) -> Vec<&Feature> {
        self.features.iter().filter(|f| !f.read_only).collect()
    }

    /// Get all read-only features
    pub fn read_only(&self) -> Vec<&Feature> {
        self.features.iter().filter(|f| f.read_only).collect()
    }

    /// Filter features by category and/or search query
    ///
    /// - If `category` is `Some`, only features in that category are returned
    /// - If `search` is non-empty, features are filtered by name or description containing the query (case-insensitive)
    pub fn filter(&self, category: Option<Category>, search: &str) -> Vec<&Feature> {
        let mut features: Vec<&Feature> = if let Some(cat) = category {
            self.by_category(cat)
        } else {
            self.features.iter().collect()
        };

        if !search.is_empty() {
            let query = search.to_lowercase();
            features.retain(|f| {
                f.name.to_lowercase().contains(&query)
                    || f.description.to_lowercase().contains(&query)
            });
        }

        features
    }
}

/// Global feature registry instance
pub static FEATURE_REGISTRY: Lazy<FeatureRegistry> = Lazy::new(|| {
    let features = create_feature_list();

    let by_code: HashMap<_, _> = features
        .iter()
        .enumerate()
        .map(|(idx, f)| (f.code, idx))
        .collect();

    let by_name: HashMap<_, _> = features
        .iter()
        .enumerate()
        .map(|(idx, f)| (f.name, idx))
        .collect();

    FeatureRegistry {
        features,
        by_code,
        by_name,
    }
});

/// Create the complete feature list
fn create_feature_list() -> Vec<Feature> {
    vec![
        // ====================================================================
        // System Information (Read-Only)
        // ====================================================================
        Feature {
            code: FeatureCode::MODEL_ID,
            name: "model_id",
            category: Category::System,
            description: "Monitor model identifier",
            constraint: Constraint::Any,
            read_only: true,
        },
        Feature {
            code: FeatureCode::UART_VERSION,
            name: "uart_version",
            category: Category::System,
            description: "UART controller firmware version",
            constraint: Constraint::Any,
            read_only: true,
        },
        Feature {
            code: FeatureCode::FW_VERSION,
            name: "fw_version",
            category: Category::System,
            description: "Monitor firmware version",
            constraint: Constraint::Any,
            read_only: true,
        },
        Feature {
            code: FeatureCode::CUR_MODE,
            name: "cur_mode",
            category: Category::System,
            description: "Current picture mode",
            constraint: Constraint::Any,
            read_only: true,
        },
        Feature {
            code: FeatureCode::REFRESH_RATE,
            name: "refresh_rate",
            category: Category::System,
            description: "Current refresh rate (Hz)",
            constraint: Constraint::Any,
            read_only: true,
        },
        Feature {
            code: FeatureCode::FREESYNC_STATUS,
            name: "freesync_status",
            category: Category::System,
            description: "FreeSync enabled/disabled status",
            constraint: Constraint::Any,
            read_only: true,
        },
        Feature {
            code: FeatureCode::HDR_STATUS,
            name: "hdr_status",
            category: Category::System,
            description: "HDR status",
            constraint: Constraint::Any,
            read_only: true,
        },
        // ====================================================================
        // Display Settings
        // ====================================================================
        Feature {
            code: FeatureCode::BRIGHTNESS,
            name: "brightness",
            category: Category::Display,
            description: "Screen brightness level (0-100%)",
            constraint: Constraint::Range { min: 0, max: 100 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::CONTRAST,
            name: "contrast",
            category: Category::Display,
            description: "Screen contrast level (0-100%)",
            constraint: Constraint::Range { min: 0, max: 100 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::SHARPNESS,
            name: "sharpness",
            category: Category::Display,
            description: "Image sharpness (0-5)",
            constraint: Constraint::Range { min: 0, max: 5 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::COLOR_TEMPERATURE,
            name: "color_temperature",
            category: Category::Display,
            description: "Color temperature preset",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4, 5],
                names: &["Normal", "Warm", "Cool", "Custom", "sRGB", "Adobe RGB"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::COLOR_R,
            name: "color_red",
            category: Category::Display,
            description: "Red color gain (0-100%)",
            constraint: Constraint::Range { min: 0, max: 100 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::COLOR_G,
            name: "color_green",
            category: Category::Display,
            description: "Green color gain (0-100%)",
            constraint: Constraint::Range { min: 0, max: 100 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::COLOR_B,
            name: "color_blue",
            category: Category::Display,
            description: "Blue color gain (0-100%)",
            constraint: Constraint::Range { min: 0, max: 100 },
            read_only: false,
        },
        // ====================================================================
        // Gaming Features
        // ====================================================================
        Feature {
            code: FeatureCode::GAMING_MODE,
            name: "gaming_mode",
            category: Category::Gaming,
            description: "Gaming mode preset (0-5)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4, 5],
                names: &["User", "FPS", "Racing", "RTS", "RPG", "Reader"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::BLACK_EQUALIZER,
            name: "black_equalizer",
            category: Category::Gaming,
            description: "Black equalizer level (0-20)",
            constraint: Constraint::Range { min: 0, max: 20 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::RESPONSE_TIME,
            name: "response_time",
            category: Category::Gaming,
            description: "Response time / overdrive setting",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Normal", "Fast", "Fastest"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::MOTION_BLUR_FREE,
            name: "motion_blur_free",
            category: Category::Gaming,
            description: "Motion blur reduction",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::HDCR,
            name: "hdcr",
            category: Category::Gaming,
            description: "High Dynamic Contrast Ratio",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::FPS_COUNTER,
            name: "fps_counter",
            category: Category::Gaming,
            description: "FPS counter display and position (0-1=toggle, 1000-1004=positions)",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001, 1002, 1003, 1004],
                names: &["Off", "On", "Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right", "Center"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::GAME_TIMER,
            name: "game_timer",
            category: Category::Gaming,
            description: "Game timer display and position (0=off, 3000-3004=positions)",
            constraint: Constraint::Enum {
                values: &[0, 3000, 3001, 3002, 3003, 3004],
                names: &["Off", "Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right", "Center"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::CROSSHAIR,
            name: "crosshair",
            category: Category::Gaming,
            description: "Crosshair style and color (0-6=style, 1000-1002=color)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4, 5, 6, 1000, 1001, 1002],
                names: &["Off", "Style1", "Style2", "Style3", "Style4", "Style5", "Style6", "Red", "Green", "Blue"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::ADAPTIVE_SYNC,
            name: "adaptive_sync",
            category: Category::Gaming,
            description: "Adaptive sync / FreeSync / G-Sync compatible",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::OPTIX_SCOPE,
            name: "optix_scope",
            category: Category::Gaming,
            description: "Aiming scope overlay (0-1=toggle, 1000-1002=size, 2000-2002=ratio)",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001, 1002, 2000, 2001, 2002],
                names: &["Off", "On", "Small", "Medium", "Large", "16:9", "4:3", "1:1"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::AI_VISION,
            name: "ai_vision",
            category: Category::Gaming,
            description: "AI-powered image enhancement",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        // ====================================================================
        // Professional Color & Display
        // ====================================================================
        Feature {
            code: FeatureCode::PROFESSIONAL_MODE,
            name: "professional_mode",
            category: Category::Display,
            description: "Professional color space preset",
            constraint: Constraint::Enum {
                values: &[1, 2, 3, 4, 5, 6, 7],
                names: &["sRGB", "Adobe RGB", "DCI-P3", "Display P3", "REC.709", "REC.2020", "Custom"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::EYE_CARE,
            name: "eye_care",
            category: Category::Display,
            description: "Blue light filter / eye care mode",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::CONTRAST_ENHANCE,
            name: "contrast_enhance",
            category: Category::Display,
            description: "Dynamic contrast enhancement level",
            constraint: Constraint::Range { min: 0, max: 4 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::DISPLAY_HDR,
            name: "display_hdr",
            category: Category::Display,
            description: "DisplayHDR mode toggle",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        // ====================================================================
        // Input Source & PIP/PBP Configuration
        // ====================================================================
        Feature {
            code: FeatureCode::INPUT_SOURCE,
            name: "input_source",
            category: Category::Display,
            description: "Active video input source",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::AUTO_SCAN,
            name: "auto_scan",
            category: Category::Display,
            description: "Auto input detection",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::PIP_PBP_MODE,
            name: "pip_pbp_mode",
            category: Category::Display,
            description: "Multi-input display mode",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Off", "PIP", "PBP"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::PIP_SOURCE,
            name: "pip_source",
            category: Category::Display,
            description: "Picture-in-picture source selection",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::PIP_SIZE,
            name: "pip_size",
            category: Category::Display,
            description: "Picture-in-picture window size",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Small", "Medium", "Large"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::PIP_LOCATION,
            name: "pip_location",
            category: Category::Display,
            description: "Picture-in-picture window position",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 4],
                names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::PBP_SOURCE_ASSIGNMENT,
            name: "pbp_source_assignment",
            category: Category::Display,
            description: "PBP source assignment (1000/1003=left, 2000/2003=right)",
            constraint: Constraint::Enum {
                values: &[1000, 1003, 2000, 2003],
                names: &["Left-HDMI1", "Left-TypeC", "Right-HDMI1", "Right-TypeC"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::PBP_SPLIT,
            name: "pbp_split",
            category: Category::Display,
            description: "PBP split ratio configuration",
            constraint: Constraint::Enum {
                values: &[1],
                names: &["50/50"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::ASPECT_RATIO,
            name: "aspect_ratio",
            category: Category::Display,
            description: "Display aspect ratio mode",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 6],
                names: &["Mode0", "Mode1", "Mode2", "Mode3", "Auto"],
            },
            read_only: false,
        },
        // ====================================================================
        // Power & Connectivity
        // ====================================================================
        Feature {
            code: FeatureCode::TYPEC_PD_CHARGE,
            name: "typec_pd_charge",
            category: Category::Power,
            description: "USB Type-C Power Delivery charging",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::DEEP_SLEEP,
            name: "deep_sleep",
            category: Category::Power,
            description: "Deep sleep power saving mode",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::HDMI_CEC,
            name: "hdmi_cec",
            category: Category::Power,
            description: "HDMI CEC device control",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::HDMI_21_FEATURES,
            name: "hdmi_21_features",
            category: Category::Display,
            description: "HDMI 2.1 features (VRR, ALLM, etc.)",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        // ====================================================================
        // OSD Settings
        // ====================================================================
        Feature {
            code: FeatureCode::OSD_TRANSPARENCY,
            name: "osd_transparency",
            category: Category::System,
            description: "On-screen display transparency level",
            constraint: Constraint::Range { min: 0, max: 5 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::OSD_TIMEOUT,
            name: "osd_timeout",
            category: Category::System,
            description: "OSD timeout in seconds (5-30 in 5s increments)",
            constraint: Constraint::Enum {
                values: &[5, 10, 15, 20, 25, 30],
                names: &["5s", "10s", "15s", "20s", "25s", "30s"],
            },
            read_only: false,
        },
        // ====================================================================
        // KVM Features
        // ====================================================================
        Feature {
            code: FeatureCode::KVM_MODE,
            name: "kvm_mode",
            category: Category::KVM,
            description: "KVM USB switching mode",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::HDMI1_KVM,
            name: "hdmi1_kvm",
            category: Category::KVM,
            description: "HDMI 1 KVM setting",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::HDMI2_KVM,
            name: "hdmi2_kvm",
            category: Category::KVM,
            description: "HDMI 2 KVM setting",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::DP_KVM,
            name: "dp_kvm",
            category: Category::KVM,
            description: "DisplayPort KVM setting",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            read_only: false,
        },
        // ====================================================================
        // Audio Features
        // ====================================================================
        Feature {
            code: FeatureCode::AUDIO_SELECT,
            name: "audio_select",
            category: Category::Audio,
            description: "Audio input selection",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DP", "Type-C"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::AUDIO_VOLUME,
            name: "audio_volume",
            category: Category::Audio,
            description: "Audio volume (0-100%)",
            constraint: Constraint::Range { min: 0, max: 100 },
            read_only: false,
        },
        // ====================================================================
        // RGB/LED Features
        // ====================================================================
        Feature {
            code: FeatureCode::MYSTIC_LIGHT,
            name: "mystic_light",
            category: Category::RGB,
            description: "Mystic Light RGB on/off toggle",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::MYSTIC_LIGHT_MODE,
            name: "mystic_light_mode",
            category: Category::RGB,
            description: "Mystic Light RGB effect/mode (0-11)",
            constraint: Constraint::Range { min: 0, max: 11 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::RGB_BRIGHTNESS,
            name: "rgb_brightness",
            category: Category::RGB,
            description: "RGB LED brightness level (0-11)",
            constraint: Constraint::Range { min: 0, max: 11 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::LOCAL_DIMMING,
            name: "local_dimming",
            category: Category::Display,
            description: "Local dimming zones (0=off, 1=on, 11=custom)",
            constraint: Constraint::Enum {
                values: &[0, 1, 11],
                names: &["Off", "On", "Custom"],
            },
            read_only: false,
        },
        // ====================================================================
        // OLED Protection Features
        // ====================================================================
        Feature {
            code: FeatureCode::PIXEL_SHIFT,
            name: "pixel_shift",
            category: Category::OLED,
            description: "Pixel shift for OLED burn-in protection",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::AI_DETECTION,
            name: "ai_detection",
            category: Category::OLED,
            description: "AI-powered burn-in detection (0-2)",
            constraint: Constraint::Range { min: 0, max: 2 },
            read_only: false,
        },
        Feature {
            code: FeatureCode::SCREEN_SAVER,
            name: "screen_saver",
            category: Category::OLED,
            description: "Screen saver mode (0-1=toggle, 1000-1001=config)",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001],
                names: &["Off", "On", "Config0", "Config1"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::LOGO_DETECTION,
            name: "logo_detection",
            category: Category::OLED,
            description: "Static logo detection (0-1=toggle, 1000-1002=sensitivity)",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001, 1002],
                names: &["Off", "On", "Low", "Medium", "High"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::BOUNDARY_DETECTION,
            name: "boundary_detection",
            category: Category::OLED,
            description: "Static border/letterbox detection (0-1=toggle, 1000-1002=sensitivity)",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001, 1002],
                names: &["Off", "On", "Low", "Medium", "High"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::TASKBAR_DETECTION,
            name: "taskbar_detection",
            category: Category::OLED,
            description: "Windows taskbar burn-in protection",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        // Additional validated features from Windows capture
        Feature {
            code: FeatureCode::AUDIO_PICTURE_MODE,
            name: "audio_picture_mode",
            category: Category::Audio,
            description: "Audio/Picture mode selection",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Mode0", "Mode1", "Mode2"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::ALARM_CLOCK,
            name: "alarm_clock",
            category: Category::OLED,
            description: "Alarm clock/timer system (0=off, 1xxx=timer1, 2xxx=timer2, 3xxx=timer3)",
            constraint: Constraint::Enum {
                values: &[0, 1000, 1001, 2000, 2001, 3000, 3001, 3002, 3003, 3004, 3005, 3006],
                names: &["Off", "Timer1-0", "Timer1-1", "Timer2-0", "Timer2-1",
                         "Timer3-0", "Timer3-1", "Timer3-2", "Timer3-3", "Timer3-4", "Timer3-5", "Timer3-6"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::UNKNOWN_66,
            name: "unknown_66",
            category: Category::Display,
            description: "Unknown display feature (possibly PBP-related)",
            constraint: Constraint::Enum {
                values: &[1],
                names: &["Value1"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::UNKNOWN_6E,
            name: "unknown_6e",
            category: Category::Display,
            description: "Unknown display feature",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["Value0", "Value1", "Value2", "Value3"],
            },
            read_only: false,
        },
        Feature {
            code: FeatureCode::UNKNOWN_8A,
            name: "unknown_8a",
            category: Category::Power,
            description: "Unknown connectivity feature",
            constraint: Constraint::Boolean,
            read_only: false,
        },
        Feature {
            code: FeatureCode::UNKNOWN_93,
            name: "unknown_93",
            category: Category::RGB,
            description: "Unknown RGB/HDR feature (possibly dimming related)",
            constraint: Constraint::Enum {
                values: &[0, 5, 11],
                names: &["Mode0", "Mode5", "Mode11"],
            },
            read_only: false,
        },
        // More features can be added here...
    ]
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_registry_get_by_code() {
        let feature = FEATURE_REGISTRY.get(&FeatureCode::BRIGHTNESS);
        assert!(feature.is_some());
        assert_eq!(feature.unwrap().name, "brightness");
    }

    #[test]
    fn test_registry_get_by_name() {
        let feature = FEATURE_REGISTRY.get_by_name("brightness");
        assert!(feature.is_some());
        assert_eq!(feature.unwrap().code, FeatureCode::BRIGHTNESS);
    }

    #[test]
    fn test_registry_by_category() {
        let display_features = FEATURE_REGISTRY.by_category(Category::Display);
        assert!(!display_features.is_empty());
        assert!(display_features
            .iter()
            .all(|f| f.category == Category::Display));
    }

    #[test]
    fn test_registry_writable() {
        let writable = FEATURE_REGISTRY.writable();
        assert!(!writable.is_empty());
        assert!(writable.iter().all(|f| !f.read_only));
    }

    #[test]
    fn test_registry_read_only() {
        let read_only = FEATURE_REGISTRY.read_only();
        assert!(!read_only.is_empty());
        assert!(read_only.iter().all(|f| f.read_only));
    }

    #[test]
    fn test_feature_validate() {
        let brightness = FEATURE_REGISTRY.get_by_name("brightness").unwrap();

        assert!(brightness.validate(0).is_ok());
        assert!(brightness.validate(50).is_ok());
        assert!(brightness.validate(100).is_ok());
        assert!(brightness.validate(101).is_err());
    }

    #[test]
    fn test_feature_validate_read_only() {
        let model_id = FEATURE_REGISTRY.get_by_name("model_id").unwrap();
        assert!(model_id.validate(0).is_err());
    }

    #[test]
    fn test_category_as_str() {
        assert_eq!(Category::Display.as_str(), "Display");
        assert_eq!(Category::Gaming.as_str(), "Gaming");
        assert_eq!(Category::KVM.as_str(), "KVM");
    }
}
