//! Feature registry with metadata and validation

use crate::error::{MonitorError, Result};
use crate::features::{Constraint, Encoding, FeatureCode, ValueSpec};
use once_cell::sync::Lazy;
use std::collections::HashMap;

/// Feature category
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum Category {
    Display,
    Input,
    Gaming,
    KVM,
    RGB,
    OLED,
    Audio,
    Power,
    OSD,
    System,
}

/// Feature group identifier for related features
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum FeatureGroupId {
    ColorCalibration,
    InputSource,
    MultiInput, // Combined PIP/PBP configuration
    FpsCounter,
    GameTimer,
    Crosshair,
    OptixScope,
    KvmRouting,
    MultiLogoDetection,
    LogoProtection,
    BoundaryProtection,
    TaskbarProtection,
}

impl Category {
    /// Returns all categories in display order
    pub fn all() -> &'static [Category] {
        &[
            Self::Display,
            Self::Input,
            Self::Gaming,
            Self::KVM,
            Self::Audio,
            Self::RGB,
            Self::OLED,
            Self::Power,
            Self::OSD,
            Self::System,
        ]
    }

    pub fn as_str(&self) -> &'static str {
        match self {
            Self::Display => "Display",
            Self::Input => "Video Inputs",
            Self::Gaming => "Gaming",
            Self::KVM => "KVM",
            Self::RGB => "RGB",
            Self::OLED => "OLED",
            Self::Audio => "Audio",
            Self::Power => "Power",
            Self::OSD => "OSD",
            Self::System => "System",
        }
    }
}

/// Condition for when a sub-feature should be enabled (within a feature group)
#[derive(Debug, Clone, PartialEq)]
pub enum EnableCondition {
    /// Always enabled
    Always,
    /// Enabled when the group's primary toggle is non-zero (for boolean enable toggles)
    WhenGroupEnabled,
    /// Enabled when a specific sub-feature has a specific value (e.g., preset == Customization)
    WhenValueEquals {
        sub_feature_name: &'static str,
        value: u16,
    },
}

/// Condition for when a feature is locked due to another feature's value
///
/// This allows expressing cross-feature dependencies where certain monitor
/// modes disable control of other features (e.g., Professional Mode color
/// profiles lock contrast/color temperature settings).
#[derive(Debug, Clone, PartialEq, Default)]
pub enum LockCondition {
    /// Never locked - always editable
    #[default]
    Never,
    /// Locked when another feature has any of the specified values
    WhenFeatureIn {
        /// Name of the feature that controls the lock
        feature_name: &'static str,
        /// Values of that feature that cause this feature to be locked
        values: &'static [u16],
        /// Human-readable explanation shown in the UI
        reason: &'static str,
    },
}

/// Professional mode values that lock color settings (sRGB=4, Adobe RGB=5, Display P3=6)
pub const PRO_MODE_LOCKED_VALUES: &[u16] = &[4, 5, 6];

impl LockCondition {
    /// Check if this condition results in a lock given current feature values
    ///
    /// Returns `Some(reason)` if locked, `None` if editable
    pub fn check(&self, get_value: impl Fn(&str) -> Option<u16>) -> Option<&'static str> {
        match self {
            LockCondition::Never => None,
            LockCondition::WhenFeatureIn {
                feature_name,
                values,
                reason,
            } => {
                if let Some(current_value) = get_value(feature_name) {
                    if values.contains(&current_value) {
                        return Some(reason);
                    }
                }
                None
            }
        }
    }
}

/// Virtual sub-feature for composite HID features
#[derive(Debug, Clone, PartialEq)]
pub struct SubFeature {
    pub name: &'static str,
    pub display_name: &'static str,
    pub description: &'static str,
    pub parent_code: FeatureCode,
    pub value_offset: u16,
    pub constraint: Constraint,
    /// When this sub-feature should be enabled in the UI
    pub enabled_when: EnableCondition,
}

/// Feature group definition
#[derive(Debug, Clone, PartialEq)]
pub struct FeatureGroup {
    pub id: FeatureGroupId,
    pub name: &'static str,
    pub display_name: &'static str,
    pub description: &'static str,
    pub category: Category,
    pub sub_features: Vec<SubFeature>,
}

/// Feature definition with metadata
#[derive(Debug, Clone, PartialEq)]
pub struct Feature {
    pub code: FeatureCode,
    pub name: &'static str,
    pub display_name: &'static str,
    pub category: Category,
    pub description: &'static str,
    pub constraint: Constraint,
    pub read_only: bool,
    pub group: Option<FeatureGroupId>,
    /// Condition under which this feature becomes locked (read-only due to another setting)
    pub locked_when: LockCondition,
    /// How this feature's value is encoded on the wire
    pub encoding: Encoding,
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

    /// Check if this feature is currently locked due to another feature's value
    ///
    /// Returns `Some(reason)` if locked, `None` if editable
    pub fn check_locked(&self, get_value: impl Fn(&str) -> Option<u16>) -> Option<&'static str> {
        self.locked_when.check(get_value)
    }

    /// Get the value specification for this feature
    ///
    /// This derives a [`ValueSpec`] from the feature's constraint and encoding,
    /// providing a unified view of how the value should be handled.
    pub fn spec(&self) -> ValueSpec {
        // First check encoding for type hints
        match self.encoding {
            Encoding::String => return ValueSpec::String,
            Encoding::StringWithChecksum => return ValueSpec::ChecksummedString,
            Encoding::Base208 => return ValueSpec::Base208,
            Encoding::Triple => {
                // Get bounds from constraint if Range, otherwise default to 0-100
                let (min, max) = match &self.constraint {
                    Constraint::Range { min, max } => (*min, *max),
                    _ => (0, 100),
                };
                return ValueSpec::Triple { min, max };
            }
            Encoding::RawBytes => return ValueSpec::Raw,
            // For Decimal, AlarmTime, Alarm4x - fall through to constraint-based logic
            _ => {}
        }

        // Derive from constraint
        match &self.constraint {
            Constraint::Range { min: 0, max: 100 } => ValueSpec::Percentage,
            Constraint::Range { min, max } => ValueSpec::Bounded {
                min: *min,
                max: *max,
            },
            Constraint::Enum { values, names } => ValueSpec::Enum { values, names },
            Constraint::EnumWithDisabled { values, names, .. } => {
                // For now, treat as regular enum (UI can handle disabled separately)
                ValueSpec::Enum { values, names }
            }
            Constraint::Boolean => ValueSpec::Boolean,
            Constraint::Any => {
                // Check encoding for hints
                match self.encoding {
                    Encoding::Base208 => ValueSpec::Base208,
                    Encoding::String => ValueSpec::String,
                    Encoding::StringWithChecksum => ValueSpec::ChecksummedString,
                    _ => ValueSpec::Raw,
                }
            }
        }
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
            code: FeatureCode::POWER_STATUS,
            name: "power_status",
            display_name: "Power Status",
            category: Category::Power,
            description: "Monitor power state. Returns 1 when on, presumably 0 in standby. Writing to control power has not been tested.",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false, // Write capability untested but likely supported
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::SERIAL_NUMBER,
            name: "serial_number",
            display_name: "Serial Number",
            category: Category::System,
            description: "Device serial number (matches label on back of monitor)",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::String,
        },
        Feature {
            code: FeatureCode::SERIAL_NUMBER_CHK,
            name: "serial_number_chk",
            display_name: "Serial Number (Checksummed)",
            category: Category::System,
            description: "Device serial number with checksum validation. Same content as serial_number but includes a trailing checksum byte (sum of ASCII bytes mod 256). Useful for verifying data integrity.",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::StringWithChecksum,
        },
        Feature {
            code: FeatureCode::UART_VERSION,
            name: "uart_version",
            display_name: "UART Version (p140)",
            category: Category::System,
            description: "UART firmware identifier (p140). Used with display_controller (p150) as a two-part fingerprint to identify specific monitor models. Returns raw byte sequence (may include non-ASCII bytes). Example: MPG 491CQP returns 0x30 0x30 0x9B ('00' + high byte)",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::Base208,
        },
        Feature {
            code: FeatureCode::FW_VERSION,
            name: "fw_version",
            display_name: "Firmware Version",
            category: Category::System,
            description: "Main monitor firmware version number controlling display features and processing",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::CUR_MODE,
            name: "cur_mode",
            display_name: "Current Mode",
            category: Category::System,
            description: "Currently active picture mode ID combining gaming presets and professional color spaces",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::DISPLAY_CONTROLLER_ID,
            name: "display_controller",
            display_name: "Display Controller (p150)",
            category: Category::System,
            description: "Display controller board identifier (p150). Used with uart_version (p140) as a two-part fingerprint to identify specific monitor models. Returns 'VXX' format string (e.g., 'V59'). Example: MPG 491CQP returns 'V59'. NOTE: This does NOT report refresh rate - query OS for that.",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::String,
        },
        Feature {
            code: FeatureCode::FREESYNC_STATUS,
            name: "freesync_status",
            display_name: "FreeSync Status",
            category: Category::System,
            description: "Real-time status indicating whether AMD FreeSync or NVIDIA G-Sync Compatible VRR is currently active",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::HDR_STATUS,
            name: "hdr_status",
            display_name: "HDR Status",
            category: Category::System,
            description: "Current HDR mode status indicating SDR or active HDR processing level",
            constraint: Constraint::Any,
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // Display Settings
        // ====================================================================
        Feature {
            code: FeatureCode::BRIGHTNESS,
            name: "brightness",
            display_name: "Brightness",
            category: Category::Display,
            description: "Panel brightness level controlling overall screen luminance",
            constraint: Constraint::Range { min: 0, max: 100 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::CONTRAST,
            name: "contrast",
            display_name: "Contrast",
            category: Category::Display,
            description: "Contrast ratio adjustment (locked when Professional Mode is set to sRGB, Adobe RGB, or Display P3 to maintain color accuracy)",
            constraint: Constraint::Range { min: 0, max: 100 },
            group: None,
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::SHARPNESS,
            name: "sharpness",
            display_name: "Sharpness",
            category: Category::Display,
            description: "Image edge enhancement processing with 6 discrete levels to make text and details appear crisper (higher values may introduce artifacts)",
            constraint: Constraint::Range { min: 0, max: 5 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::COLOR_TEMPERATURE,
            name: "color_temperature",
            display_name: "Color Temperature",
            category: Category::Display,
            description: "White point color temperature preset (locked when Professional Mode is set to sRGB, Adobe RGB, or Display P3)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["Cool", "Normal", "Warm", "Customization"],
            },
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::COLOR_R,
            name: "color_red",
            display_name: "Red Gain",
            category: Category::Display,
            description: "Red channel intensity adjustment for custom color temperature calibration and white point tuning",
            constraint: Constraint::Range { min: 0, max: 100 },
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::COLOR_G,
            name: "color_green",
            display_name: "Green Gain",
            category: Category::Display,
            description: "Green channel intensity adjustment for custom color temperature calibration and white point tuning",
            constraint: Constraint::Range { min: 0, max: 100 },
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::COLOR_B,
            name: "color_blue",
            display_name: "Blue Gain",
            category: Category::Display,
            description: "Blue channel intensity adjustment for custom color temperature calibration and white point tuning",
            constraint: Constraint::Range { min: 0, max: 100 },
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // Gaming Features
        // ====================================================================
        Feature {
            code: FeatureCode::GAMING_MODE,
            name: "gaming_mode",
            display_name: "Gaming Mode",
            category: Category::Gaming,
            description: "Picture preset optimized for different game genres with pre-configured brightness, contrast, and color settings (User allows full customization, Premium Color for accurate color reproduction)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4, 5],
                names: &["User", "FPS", "Racing", "RTS", "RPG", "Premium Color"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::BLACK_EQUALIZER,
            name: "black_equalizer",
            display_name: "Black Equalizer",
            category: Category::Gaming,
            description: "Shadow detail enhancement that brightens dark areas without washing out the entire image, making enemies visible in shadows (higher values increase visibility in dark scenes)",
            constraint: Constraint::Range { min: 0, max: 20 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::RESPONSE_TIME,
            name: "response_time",
            display_name: "Response Time",
            category: Category::Gaming,
            description: "Pixel response time overdrive setting controlling how fast pixels transition between colors (Faster reduces motion blur but may introduce overshoot ghosting artifacts)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Normal", "Fast", "Fastest"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::MOTION_BLUR_FREE,
            name: "motion_blur_free",
            display_name: "Motion Blur Reduction",
            category: Category::Gaming,
            description: "Backlight strobing technology that reduces motion blur by turning off the backlight between frames for sharper motion (reduces brightness and may cause flicker sensitivity)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::HDCR,
            name: "hdcr",
            display_name: "Dynamic Contrast",
            category: Category::Gaming,
            description: "High Dynamic Contrast Ratio mode that dynamically adjusts backlight based on scene content for deeper blacks and brighter highlights (may cause brightness flickering in varied content)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::FPS_COUNTER,
            name: "fps_counter",
            display_name: "FPS Counter",
            category: Category::Gaming,
            description: "Toggle on-screen frames-per-second display overlay on or off",
            constraint: Constraint::Boolean,
            group: Some(FeatureGroupId::FpsCounter),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::FPS_COUNTER_POSITION,
            name: "fps_counter_position",
            display_name: "FPS Counter Position",
            category: Category::Gaming,
            description: "Screen position for the FPS counter overlay",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
            },
            group: Some(FeatureGroupId::FpsCounter),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::GAME_TIMER,
            name: "game_timer",
            display_name: "Game Timer",
            category: Category::Gaming,
            description: "On-screen countdown or count-up timer overlay for tracking game sessions, speedruns, or managing break reminders with configurable screen position",
            constraint: Constraint::Enum {
                values: &[0, 3000, 3001, 3002, 3003, 3004],
                names: &[
                    "Off",
                    "Top-Left",
                    "Top-Right",
                    "Bottom-Left",
                    "Bottom-Right",
                    "Center",
                ],
            },
            group: Some(FeatureGroupId::GameTimer),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::CROSSHAIR,
            name: "crosshair",
            display_name: "Crosshair Overlay",
            category: Category::Gaming,
            description: "On-screen aiming reticle overlay with multiple style options for games without built-in crosshairs or for hip-fire aiming assistance",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4, 5, 6],
                names: &[
                    "Off", "Style 1", "Style 2", "Style 3", "Style 4", "Style 5", "Style 6",
                ],
            },
            group: Some(FeatureGroupId::Crosshair),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::CROSSHAIR_COLOR,
            name: "crosshair_color",
            display_name: "Crosshair Color",
            category: Category::Gaming,
            description: "Color selection for crosshair overlay (White/Red/Auto)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["White", "Red", "Auto"],
            },
            group: Some(FeatureGroupId::Crosshair),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::ADAPTIVE_SYNC,
            name: "adaptive_sync",
            display_name: "Adaptive Sync",
            category: Category::Gaming,
            description: "Variable Refresh Rate technology (AMD FreeSync / NVIDIA G-Sync Compatible) that synchronizes monitor refresh rate with GPU frame rate to eliminate screen tearing and reduce stuttering",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::ASPECT_RATIO,
            name: "aspect_ratio",
            display_name: "Aspect Ratio",
            category: Category::Input,
            description: "Display scaling and aspect ratio behavior for non-native resolutions (confirmed working, not OptixScope - that uses a different unknown code)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 6],
                names: &["Auto", "4:3", "16:9", "1:1", "32:9"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::AI_VISION,
            name: "night_vision",
            display_name: "Night Vision",
            category: Category::Gaming,
            description: "Night vision mode with multiple intensity levels for enhanced visibility in dark scenes (off/normal/strong/strongest/ai-enhanced)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4],
                names: &["Off", "Normal", "Strong", "Strongest", "AI"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // Professional Color & Display
        // ====================================================================
        Feature {
            code: FeatureCode::PROFESSIONAL_MODE,
            name: "professional_mode",
            display_name: "Professional Mode",
            category: Category::Display,
            description: "Color space preset (sRGB/Adobe RGB/Display P3 lock contrast and color temperature for calibrated accuracy; User mode allows full customization)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3, 4, 5, 6, 7],
                names: &[
                    "User",
                    "Anti-Blue",
                    "Movie",
                    "Office",
                    "sRGB",
                    "Adobe RGB",
                    "Display P3",
                    "Eco",
                ],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::EYE_CARE,
            name: "eye_care",
            display_name: "Blue Light Filter",
            category: Category::Display,
            description: "Low blue light mode that reduces eye strain during extended viewing by filtering high-energy blue wavelengths (may shift color temperature warmer)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::CONTRAST_ENHANCE,
            name: "contrast_enhance",
            display_name: "Contrast Enhancement",
            category: Category::Display,
            description: "Dynamic contrast processing with 5 levels of intensity to make images pop with deeper blacks and brighter highlights without clipping details",
            constraint: Constraint::Range { min: 0, max: 4 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::DISPLAY_HDR,
            name: "display_hdr",
            display_name: "DisplayHDR Mode",
            category: Category::Display,
            description: "HDR processing toggle for High Dynamic Range content enabling wider color gamut and increased brightness range beyond SDR limits",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // Video Input Features
        // ====================================================================
        Feature {
            code: FeatureCode::INPUT_SOURCE,
            name: "input_source",
            display_name: "Video Input",
            category: Category::Input,
            description: "Active video input source selection for switching between connected devices (HDMI 1/2, DisplayPort, or USB Type-C with DisplayPort Alt Mode)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            group: Some(FeatureGroupId::InputSource),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::AUTO_SCAN,
            name: "auto_scan",
            display_name: "Auto Input Detection",
            category: Category::Input,
            description: "Automatic input source switching that detects and switches to active video signals when the current input loses signal",
            constraint: Constraint::Boolean,
            group: Some(FeatureGroupId::InputSource),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PIP_PBP_MODE,
            name: "pip_pbp_mode",
            display_name: "Multi-Input Mode",
            category: Category::Input,
            description: "Multi-input display mode: PIP (Picture-in-Picture) shows small secondary window, PBP (Picture-by-Picture) splits screen between two sources side-by-side",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Off", "PIP", "PBP"],
            },
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PIP_SOURCE,
            name: "pip_source",
            display_name: "Main/Left Source",
            category: Category::Input,
            description: "Main source in PIP mode (background), or left source in PBP mode",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PIP_SIZE,
            name: "pip_size",
            display_name: "PIP Window Size",
            category: Category::Input,
            description: "Size preset for the Picture-in-Picture secondary window (Small, Medium, or Large relative to main display)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Small", "Medium", "Large"],
            },
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PIP_LOCATION,
            name: "pip_location",
            display_name: "PIP Window Position",
            category: Category::Input,
            description: "Screen corner position for the Picture-in-Picture secondary window overlay",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 4],
                names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
            },
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PBP_SOURCE_ASSIGNMENT,
            name: "pbp_source_assignment",
            display_name: "PIP/Right Source",
            category: Category::Input,
            description: "PIP window source in PIP mode, or right source in PBP mode",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PBP_SPLIT,
            name: "pbp_split",
            display_name: "PBP Split Ratio",
            category: Category::Input,
            description: "Horizontal split ratio for Picture-by-Picture mode (currently only 50/50 equal split supported)",
            constraint: Constraint::Enum {
                values: &[1],
                names: &["50/50"],
            },
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // Power & Connectivity
        // ====================================================================
        Feature {
            code: FeatureCode::DISPLAY_INFO,
            name: "display_info",
            display_name: "Display Info Overlay",
            category: Category::OSD,
            description: "Toggle on-screen info panel showing: input source, native/physical resolution, refresh rate, picture mode (e.g. Premium Color), HDR/SDR content type, and bit depth (e.g. 8-bit)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::DEEP_SLEEP,
            name: "deep_sleep",
            display_name: "Deep Sleep Mode",
            category: Category::Power,
            description: "Ultra-low power consumption mode that powers down most monitor electronics when no signal is detected (slower wake-up time)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::HDMI_CEC,
            name: "hdmi_cec",
            display_name: "HDMI CEC Control",
            category: Category::Power,
            description: "HDMI Consumer Electronics Control enabling device control commands over HDMI cable (power on/off synchronization with connected devices)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::HDMI_21_FEATURES,
            name: "hdmi_21_features",
            display_name: "HDMI 2.1 Features",
            category: Category::Display,
            description: "HDMI 2.1 advanced features including Variable Refresh Rate (VRR), Auto Low Latency Mode (ALLM), and Quick Frame Transport (QFT)",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // OSD Settings
        // ====================================================================
        Feature {
            code: FeatureCode::OSD_TRANSPARENCY,
            name: "osd_transparency",
            display_name: "OSD Transparency",
            category: Category::OSD,
            description: "On-screen display menu transparency level with 6 levels from opaque to semi-transparent for seeing content behind menus",
            constraint: Constraint::Range { min: 0, max: 5 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::OSD_TIMEOUT,
            name: "osd_timeout",
            display_name: "OSD Timeout",
            category: Category::OSD,
            description: "On-screen display menu auto-hide timeout in seconds (5-30s) before menus automatically disappear when inactive",
            constraint: Constraint::Enum {
                values: &[5, 10, 15, 20, 25, 30],
                names: &["5s", "10s", "15s", "20s", "25s", "30s"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // KVM Features
        // ====================================================================
        Feature {
            code: FeatureCode::KVM_MODE,
            name: "kvm_mode",
            display_name: "KVM USB Mode",
            category: Category::KVM,
            description: "Built-in KVM USB hub routing: Auto follows active video input, Upstream locks to upstream USB-B port, Type-C locks to USB-C port",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::HDMI1_KVM,
            name: "hdmi1_kvm",
            display_name: "HDMI 1 KVM Routing",
            category: Category::KVM,
            description: "USB hub routing preference when HDMI 1 input is active (Auto, Upstream, or Type-C)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::HDMI2_KVM,
            name: "hdmi2_kvm",
            display_name: "HDMI 2 KVM Routing",
            category: Category::KVM,
            description: "USB hub routing preference when HDMI 2 input is active (Auto, Upstream, or Type-C)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::DP_KVM,
            name: "dp_kvm",
            display_name: "DisplayPort KVM Routing",
            category: Category::KVM,
            description: "USB hub routing preference when DisplayPort input is active (Auto, Upstream, or Type-C)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // Audio Features
        // ====================================================================
        Feature {
            code: FeatureCode::AUDIO_SELECT,
            name: "audio_select",
            display_name: "Audio Source",
            category: Category::Audio,
            description: "Audio input source selection for monitor speakers independent of video source (allows listening to one device while viewing another)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DP", "Type-C"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::AUDIO_VOLUME,
            name: "audio_volume",
            display_name: "Speaker Volume",
            category: Category::Audio,
            description: "Built-in speaker volume level from 0 (mute) to 100 (maximum)",
            constraint: Constraint::Range { min: 0, max: 100 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // RGB/LED Features
        // ====================================================================
        Feature {
            code: FeatureCode::MYSTIC_LIGHT,
            name: "mystic_light",
            display_name: "Mystic Light RGB",
            category: Category::RGB,
            description: "MSI Mystic Light RGB LED toggle controlling ambient backlighting effects on monitor rear panel",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::MYSTIC_LIGHT_MODE,
            name: "mystic_light_mode",
            display_name: "RGB Effect Mode",
            category: Category::RGB,
            description: "MSI Mystic Light effect selection with 12 different RGB animation patterns (Rainbow, Meteor, Planet, Breathing, etc.)",
            constraint: Constraint::Range { min: 0, max: 11 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::RGB_BRIGHTNESS,
            name: "rgb_brightness",
            display_name: "RGB LED Brightness",
            category: Category::RGB,
            description: "RGB ambient backlight intensity level with 12 steps from off to maximum LED brightness",
            constraint: Constraint::Range { min: 0, max: 11 },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::LOCAL_DIMMING,
            name: "local_dimming",
            display_name: "Local Dimming Zones",
            category: Category::Display,
            description: "Zone-based backlight dimming for OLED burn-in protection (Off disables, On enables automatic dimming, Custom allows manual configuration)",
            constraint: Constraint::Enum {
                values: &[0, 1, 11],
                names: &["Off", "On", "Custom"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // ====================================================================
        // OLED Protection Features
        // ====================================================================
        Feature {
            code: FeatureCode::UNKNOWN_96,
            name: "unknown_96",
            display_name: "Unknown OLED Feature 96",
            category: Category::OLED,
            description: "Unknown OLED-related feature. WARNING: Accessing this feature via USB causes device disconnect.",
            constraint: Constraint::Any,
            group: None,
            read_only: true, // Mark read-only to prevent accidental access
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::PIXEL_SHIFT,
            name: "pixel_shift",
            display_name: "Pixel Shift",
            category: Category::OLED,
            description: "OLED burn-in prevention that periodically shifts the entire image by a few pixels to prevent static UI elements from causing permanent image retention",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Slow", "Normal", "Fast"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::MULTI_LOGO_DETECTION,
            name: "multi_logo_detection",
            display_name: "Multi Logo Detection",
            category: Category::OLED,
            description: "Enable OLED protection that detects multiple static logos on screen",
            constraint: Constraint::Boolean,
            group: Some(FeatureGroupId::MultiLogoDetection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::MULTI_LOGO_REDUCING_LEVEL,
            name: "multi_logo_reducing_level",
            display_name: "Multi Logo Reducing Level",
            category: Category::OLED,
            description: "Intensity of the reducing effect applied to detected logos. Level 1 is lighter, Level 2 is stronger.",
            constraint: Constraint::Enum {
                values: &[0, 1],
                names: &["Level 1", "Level 2"],
            },
            group: Some(FeatureGroupId::MultiLogoDetection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::LOGO_DETECTION,
            name: "logo_detection",
            display_name: "Logo Burn-in Protection",
            category: Category::OLED,
            description: "Detects static channel logos or app icons and automatically dims those regions with 3 sensitivity levels to prevent OLED burn-in",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001, 1002],
                names: &["Off", "On", "Low", "Medium", "High"],
            },
            group: Some(FeatureGroupId::LogoProtection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::BOUNDARY_DETECTION,
            name: "boundary_detection",
            display_name: "Letterbox Protection",
            category: Category::OLED,
            description: "Detects static black bars from ultrawide or letterboxed content and dims those regions with 3 sensitivity levels to prevent OLED burn-in",
            constraint: Constraint::Enum {
                values: &[0, 1, 1000, 1001, 1002],
                names: &["Off", "On", "Low", "Medium", "High"],
            },
            group: Some(FeatureGroupId::BoundaryProtection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::TASKBAR_DETECTION,
            name: "taskbar_detection",
            display_name: "Taskbar Protection",
            category: Category::OLED,
            description: "Windows taskbar-specific burn-in protection that detects and dims the taskbar region to prevent OLED image retention",
            constraint: Constraint::Boolean,
            group: Some(FeatureGroupId::TaskbarProtection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // Additional validated features from Windows capture
        Feature {
            code: FeatureCode::AUDIO_PICTURE_MODE,
            name: "audio_picture_mode",
            display_name: "Audio/Picture Preset",
            category: Category::Audio,
            description: "Combined audio and picture mode selection preset (purpose unclear from capture data)",
            constraint: Constraint::Enum {
                values: &[0, 1, 2],
                names: &["Mode0", "Mode1", "Mode2"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::ALARM_CLOCK,
            name: "alarm_clock",
            display_name: "Alarm Timer System",
            category: Category::Gaming,
            description: "Multi-timer alarm system with 3 independent countdown timers for break reminders or scheduled shutdowns",
            constraint: Constraint::Enum {
                values: &[
                    0, 1000, 1001, 2000, 2001, 3000, 3001, 3002, 3003, 3004, 3005, 3006,
                ],
                names: &[
                    "Off", "Timer1-0", "Timer1-1", "Timer2-0", "Timer2-1", "Timer3-0", "Timer3-1",
                    "Timer3-2", "Timer3-3", "Timer3-4", "Timer3-5", "Timer3-6",
                ],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::UNKNOWN_66,
            name: "unknown_66",
            display_name: "Unknown Feature 66",
            category: Category::Display,
            description: "Undocumented display feature captured from Windows software, possibly related to PBP configuration",
            constraint: Constraint::Enum {
                values: &[1],
                names: &["Value1"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::UNKNOWN_6E,
            name: "unknown_6e",
            display_name: "Unknown Feature 6E",
            category: Category::Display,
            description: "Undocumented display feature captured from Windows software with 4 possible values",
            constraint: Constraint::Enum {
                values: &[0, 1, 2, 3],
                names: &["Value0", "Value1", "Value2", "Value3"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::TYPEC_PD_CHARGE,
            name: "typec_pd_charge",
            display_name: "USB-C Power Delivery",
            category: Category::Power,
            description: "USB Type-C Power Delivery charging control enabling laptop charging through the monitor's USB-C port",
            constraint: Constraint::Boolean,
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        Feature {
            code: FeatureCode::UNKNOWN_93,
            name: "unknown_93",
            display_name: "Unknown Feature 93",
            category: Category::RGB,
            description: "Undocumented RGB/HDR feature captured from Windows software, possibly related to local dimming or HDR tone mapping",
            constraint: Constraint::Enum {
                values: &[0, 5, 11],
                names: &["Mode0", "Mode5", "Mode11"],
            },
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: Encoding::Decimal,
        },
        // More features can be added here...
    ]
}

/// Create the feature groups with virtual sub-features
fn create_feature_groups() -> Vec<FeatureGroup> {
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
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["Cool", "Normal", "Warm", "Customization"],
                    },
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "red",
                    display_name: "Red Gain",
                    description: "Red channel intensity (0-100)",
                    parent_code: FeatureCode::COLOR_R,
                    value_offset: 0,
                    constraint: Constraint::Range { min: 0, max: 100 },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "preset",
                        value: 3,
                    },
                },
                SubFeature {
                    name: "green",
                    display_name: "Green Gain",
                    description: "Green channel intensity (0-100)",
                    parent_code: FeatureCode::COLOR_G,
                    value_offset: 0,
                    constraint: Constraint::Range { min: 0, max: 100 },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "preset",
                        value: 3,
                    },
                },
                SubFeature {
                    name: "blue",
                    display_name: "Blue Gain",
                    description: "Blue channel intensity (0-100)",
                    parent_code: FeatureCode::COLOR_B,
                    value_offset: 0,
                    constraint: Constraint::Range { min: 0, max: 100 },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "preset",
                        value: 3,
                    },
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
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
                    },
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "auto_detect",
                    display_name: "Auto Detect",
                    description: "Automatically switch to active input when current loses signal",
                    parent_code: FeatureCode::AUTO_SCAN,
                    value_offset: 0,
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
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
                    value_offset: 0, // Direct boolean, no offset encoding
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "position",
                    display_name: "Position",
                    description: "Screen position for the FPS counter overlay",
                    parent_code: FeatureCode::FPS_COUNTER_POSITION,
                    value_offset: 0, // Separate feature code, values are direct
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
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
                    value_offset: 0, // 0=Off, 3000=On (default position)
                    constraint: Constraint::Enum {
                        values: &[0, 3000],
                        names: &["Off", "On"],
                    },
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "position",
                    display_name: "Position",
                    description: "Screen position for the timer overlay",
                    parent_code: FeatureCode::GAME_TIMER,
                    value_offset: 3000, // 3000-3004 for positions
                    constraint: Constraint::Enum {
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
                    value_offset: 0, // 0=Off, 1+=On
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "style",
                    display_name: "Style",
                    description: "Crosshair reticle style selection",
                    parent_code: FeatureCode::CROSSHAIR,
                    value_offset: 1, // 1-6 for styles
                    constraint: Constraint::Enum {
                        values: &[1, 2, 3, 4, 5, 6],
                        names: &[
                            "Style 1", "Style 2", "Style 3", "Style 4", "Style 5", "Style 6",
                        ],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                },
                SubFeature {
                    name: "color",
                    display_name: "Color",
                    description: "Crosshair color selection (White/Red/Auto)",
                    parent_code: FeatureCode::CROSSHAIR_COLOR,
                    value_offset: 0, // Separate feature code, values are direct
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2],
                        names: &["White", "Red", "Auto"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
                },
            ],
        },
        // ====================================================================
        // Optix Scope Group (Composite Feature) - COMMENTED OUT
        // ====================================================================
        // NOTE: OptixScope (0x2A0) appears to be same as ASPECT_RATIO
        // ASPECT_RATIO is confirmed working, so using that instead
        // Optix scope composite feature with size/ratio sub-features may not be accurate
        // FeatureGroup {
        //     id: FeatureGroupId::OptixScope,
        //     name: "optix_scope",
        //     display_name: "Optix Scope",
        //     description: "Magnified zoom window for precision aiming",
        //     category: Category::Gaming,
        //     sub_features: vec![
        //         SubFeature {
        //             name: "enabled",
        //             display_name: "Enable Scope",
        //             description: "Toggle zoom scope overlay on or off",
        //             parent_code: FeatureCode::OPTIX_SCOPE,
        //             value_offset: 0, // 0=Off, 1=On
        //             constraint: Constraint::Boolean,
        //             enabled_when: EnableCondition::Always,
        //         },
        //         SubFeature {
        //             name: "size",
        //             display_name: "Zoom Window Size",
        //             description: "Size of the magnified zoom window",
        //             parent_code: FeatureCode::OPTIX_SCOPE,
        //             value_offset: 1000, // 1000-1002 for sizes
        //             constraint: Constraint::Enum {
        //                 values: &[0, 1, 2],
        //                 names: &["Small", "Medium", "Large"],
        //             },
        //             enabled_when: EnableCondition::WhenGroupEnabled,
        //         },
        //         SubFeature {
        //             name: "aspect_ratio",
        //             display_name: "Aspect Ratio",
        //             description: "Aspect ratio of the zoom window",
        //             parent_code: FeatureCode::OPTIX_SCOPE,
        //             value_offset: 2000, // 2000-2002 for ratios
        //             constraint: Constraint::Enum {
        //                 values: &[0, 1, 2],
        //                 names: &["16:9", "4:3", "1:1"],
        //             },
        //             enabled_when: EnableCondition::WhenGroupEnabled,
        //         },
        //     ],
        // },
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
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2],
                        names: &["Off", "PIP", "PBP"],
                    },
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "main_source",
                    display_name: "Main/Left Source",
                    description: "Main source (PIP background) or left source (PBP)",
                    parent_code: FeatureCode::PIP_SOURCE,
                    value_offset: 0,
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
                    },
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "secondary_source",
                    display_name: "PIP/Right Source",
                    description: "PIP window source or right source (PBP)",
                    parent_code: FeatureCode::PBP_SOURCE_ASSIGNMENT,
                    value_offset: 0,
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2, 3],
                        names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
                    },
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "pip_size",
                    display_name: "PIP Window Size",
                    description: "Size of the PIP window",
                    parent_code: FeatureCode::PIP_SIZE,
                    value_offset: 0,
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2],
                        names: &["Small", "Medium", "Large"],
                    },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "mode",
                        value: 1,
                    },
                },
                SubFeature {
                    name: "pip_position",
                    display_name: "PIP Window Position",
                    description: "Corner position for PIP window",
                    parent_code: FeatureCode::PIP_LOCATION,
                    value_offset: 0,
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2, 4],
                        names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
                    },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "mode",
                        value: 1,
                    },
                },
                SubFeature {
                    name: "pbp_split",
                    display_name: "PBP Split Ratio",
                    description: "Screen split ratio for PBP mode",
                    parent_code: FeatureCode::PBP_SPLIT,
                    value_offset: 0,
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2],
                        names: &["50:50", "70:30", "30:70"],
                    },
                    enabled_when: EnableCondition::WhenValueEquals {
                        sub_feature_name: "mode",
                        value: 2,
                    },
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
            sub_features: vec![], // Simple group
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
                    value_offset: 0, // Direct boolean value
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "reducing_level",
                    display_name: "Reducing Level",
                    description: "Intensity of the reducing effect (Level 1 lighter, Level 2 stronger)",
                    parent_code: FeatureCode::MULTI_LOGO_REDUCING_LEVEL,
                    value_offset: 0, // Separate feature code, direct value
                    constraint: Constraint::Enum {
                        values: &[0, 1],
                        names: &["Level 1", "Level 2"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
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
                    value_offset: 0, // 0=Off, 1=On
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "sensitivity",
                    display_name: "Sensitivity",
                    description: "Logo detection sensitivity level",
                    parent_code: FeatureCode::LOGO_DETECTION,
                    value_offset: 1000, // 1000-1002 for sensitivity
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2],
                        names: &["Low", "Medium", "High"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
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
                    value_offset: 0, // 0=Off, 1=On
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
                },
                SubFeature {
                    name: "sensitivity",
                    display_name: "Sensitivity",
                    description: "Boundary detection sensitivity level",
                    parent_code: FeatureCode::BOUNDARY_DETECTION,
                    value_offset: 1000, // 1000-1002 for sensitivity
                    constraint: Constraint::Enum {
                        values: &[0, 1, 2],
                        names: &["Low", "Medium", "High"],
                    },
                    enabled_when: EnableCondition::WhenGroupEnabled,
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
            sub_features: vec![
                SubFeature {
                    name: "enabled",
                    display_name: "Enable Detection",
                    description: "Toggle taskbar detection on or off",
                    parent_code: FeatureCode::TASKBAR_DETECTION,
                    value_offset: 0, // 0=Off, 1=On
                    constraint: Constraint::Boolean,
                    enabled_when: EnableCondition::Always,
                },
                // Note: Taskbar detection might not have separate sensitivity in protocol
            ],
        },
    ]
}

/// Global feature groups registry
pub static FEATURE_GROUPS: Lazy<HashMap<FeatureGroupId, FeatureGroup>> = Lazy::new(|| {
    create_feature_groups()
        .into_iter()
        .map(|g| (g.id, g))
        .collect()
});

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
        assert!(
            display_features
                .iter()
                .all(|f| f.category == Category::Display)
        );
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
        // Use a known read-only feature for this test
        let serial = FEATURE_REGISTRY.get_by_name("serial_number").unwrap();
        assert!(serial.validate(0).is_err());
    }

    #[test]
    fn test_category_as_str() {
        assert_eq!(Category::Display.as_str(), "Display");
        assert_eq!(Category::Gaming.as_str(), "Gaming");
        assert_eq!(Category::KVM.as_str(), "KVM");
    }

    #[test]
    fn test_category_all() {
        let categories = Category::all();
        // Should have all 10 categories
        assert_eq!(categories.len(), 10);
        // Should include all expected variants
        assert!(categories.contains(&Category::Display));
        assert!(categories.contains(&Category::Input));
        assert!(categories.contains(&Category::Gaming));
        assert!(categories.contains(&Category::KVM));
        assert!(categories.contains(&Category::RGB));
        assert!(categories.contains(&Category::OLED));
        assert!(categories.contains(&Category::Audio));
        assert!(categories.contains(&Category::Power));
        assert!(categories.contains(&Category::OSD));
        assert!(categories.contains(&Category::System));
    }

    #[test]
    fn test_category_all_variants_as_str() {
        // Verify all categories have correct string representation
        assert_eq!(Category::Display.as_str(), "Display");
        assert_eq!(Category::Input.as_str(), "Video Inputs");
        assert_eq!(Category::Gaming.as_str(), "Gaming");
        assert_eq!(Category::KVM.as_str(), "KVM");
        assert_eq!(Category::RGB.as_str(), "RGB");
        assert_eq!(Category::OLED.as_str(), "OLED");
        assert_eq!(Category::Audio.as_str(), "Audio");
        assert_eq!(Category::Power.as_str(), "Power");
        assert_eq!(Category::OSD.as_str(), "OSD");
        assert_eq!(Category::System.as_str(), "System");
    }

    #[test]
    fn test_registry_all() {
        let all_features = FEATURE_REGISTRY.all();
        assert!(!all_features.is_empty());
        // Should have a reasonable number of features
        assert!(all_features.len() > 30);
    }

    #[test]
    fn test_registry_get_nonexistent() {
        // Create a feature code that doesn't exist
        let invalid_code = FeatureCode::new(0xFFFFF);
        assert!(FEATURE_REGISTRY.get(&invalid_code).is_none());
        assert!(
            FEATURE_REGISTRY
                .get_by_name("nonexistent_feature")
                .is_none()
        );
    }

    #[test]
    fn test_registry_filter_by_category() {
        let gaming = FEATURE_REGISTRY.filter(Some(Category::Gaming), "");
        assert!(!gaming.is_empty());
        assert!(gaming.iter().all(|f| f.category == Category::Gaming));
    }

    #[test]
    fn test_registry_filter_by_search() {
        // Search should match name
        let brightness_results = FEATURE_REGISTRY.filter(None, "brightness");
        assert!(!brightness_results.is_empty());
        assert!(brightness_results.iter().any(|f| f.name == "brightness"));

        // Search should match description (case-insensitive)
        let rgb_results = FEATURE_REGISTRY.filter(None, "RGB");
        assert!(!rgb_results.is_empty());
    }

    #[test]
    fn test_registry_filter_by_both() {
        // Filter by category AND search
        let gaming_timer = FEATURE_REGISTRY.filter(Some(Category::Gaming), "timer");
        assert!(!gaming_timer.is_empty());
        assert!(gaming_timer.iter().all(|f| f.category == Category::Gaming));
        assert!(gaming_timer.iter().any(|f| f.name.contains("timer") || f.description.to_lowercase().contains("timer")));
    }

    #[test]
    fn test_registry_filter_no_results() {
        let no_results = FEATURE_REGISTRY.filter(None, "xyznonexistent");
        assert!(no_results.is_empty());
    }

    #[test]
    fn test_feature_groups_exist() {
        // Verify feature groups are populated
        assert!(!FEATURE_GROUPS.is_empty());

        // Check specific groups exist
        assert!(FEATURE_GROUPS.contains_key(&FeatureGroupId::ColorCalibration));
        assert!(FEATURE_GROUPS.contains_key(&FeatureGroupId::FpsCounter));
        assert!(FEATURE_GROUPS.contains_key(&FeatureGroupId::Crosshair));
        assert!(FEATURE_GROUPS.contains_key(&FeatureGroupId::KvmRouting));
    }

    #[test]
    fn test_feature_group_sub_features() {
        let color_group = FEATURE_GROUPS
            .get(&FeatureGroupId::ColorCalibration)
            .unwrap();
        assert!(!color_group.sub_features.is_empty());

        // Check sub-feature structure
        let preset = color_group.sub_features.iter().find(|s| s.name == "preset");
        assert!(preset.is_some());
        let preset = preset.unwrap();
        assert_eq!(preset.enabled_when, EnableCondition::Always);

        // Check conditional sub-feature
        let red = color_group.sub_features.iter().find(|s| s.name == "red");
        assert!(red.is_some());
        let red = red.unwrap();
        assert!(matches!(
            red.enabled_when,
            EnableCondition::WhenValueEquals { .. }
        ));
    }

    #[test]
    fn test_enable_condition_variants() {
        // Test Always
        assert_eq!(EnableCondition::Always, EnableCondition::Always);

        // Test WhenGroupEnabled
        assert_eq!(
            EnableCondition::WhenGroupEnabled,
            EnableCondition::WhenGroupEnabled
        );

        // Test WhenValueEquals
        let cond1 = EnableCondition::WhenValueEquals {
            sub_feature_name: "preset",
            value: 3,
        };
        let cond2 = EnableCondition::WhenValueEquals {
            sub_feature_name: "preset",
            value: 3,
        };
        assert_eq!(cond1, cond2);

        // Different values should not be equal
        let cond3 = EnableCondition::WhenValueEquals {
            sub_feature_name: "preset",
            value: 1,
        };
        assert_ne!(cond1, cond3);
    }

    #[test]
    fn test_fps_counter_group() {
        let fps_group = FEATURE_GROUPS.get(&FeatureGroupId::FpsCounter).unwrap();
        assert_eq!(fps_group.name, "fps_counter_group");
        assert_eq!(fps_group.category, Category::Gaming);

        // Should have enabled and position sub-features
        let enabled = fps_group.sub_features.iter().find(|s| s.name == "enabled");
        assert!(enabled.is_some());
        assert_eq!(enabled.unwrap().enabled_when, EnableCondition::Always);

        let position = fps_group.sub_features.iter().find(|s| s.name == "position");
        assert!(position.is_some());
        assert_eq!(
            position.unwrap().enabled_when,
            EnableCondition::WhenGroupEnabled
        );
    }

    #[test]
    fn test_sub_feature_struct() {
        let sub = SubFeature {
            name: "test",
            display_name: "Test Feature",
            description: "A test sub-feature",
            parent_code: FeatureCode::BRIGHTNESS,
            value_offset: 100,
            constraint: Constraint::Boolean,
            enabled_when: EnableCondition::Always,
        };

        assert_eq!(sub.name, "test");
        assert_eq!(sub.value_offset, 100);
        assert_eq!(sub.constraint, Constraint::Boolean);
    }

    #[test]
    fn test_feature_group_struct() {
        let group = FeatureGroup {
            id: FeatureGroupId::ColorCalibration,
            name: "test_group",
            display_name: "Test Group",
            description: "A test group",
            category: Category::Display,
            sub_features: vec![],
        };

        assert_eq!(group.id, FeatureGroupId::ColorCalibration);
        assert_eq!(group.category, Category::Display);
        assert!(group.sub_features.is_empty());
    }

    #[test]
    fn test_feature_struct_with_group() {
        let feature = FEATURE_REGISTRY.get_by_name("fps_counter").unwrap();
        assert_eq!(feature.group, Some(FeatureGroupId::FpsCounter));

        let brightness = FEATURE_REGISTRY.get_by_name("brightness").unwrap();
        assert_eq!(brightness.group, None);
    }

    #[test]
    fn test_multi_input_group() {
        let multi_input = FEATURE_GROUPS.get(&FeatureGroupId::MultiInput).unwrap();
        assert_eq!(multi_input.category, Category::Input);

        // Should have mode, main_source, secondary_source, and conditional sub-features
        assert!(multi_input.sub_features.len() >= 3);

        // Check conditional sub-features for PIP mode
        let pip_size = multi_input
            .sub_features
            .iter()
            .find(|s| s.name == "pip_size");
        assert!(pip_size.is_some());
        assert!(matches!(
            pip_size.unwrap().enabled_when,
            EnableCondition::WhenValueEquals {
                sub_feature_name: "mode",
                value: 1
            }
        ));
    }

    #[test]
    fn test_lock_condition_never() {
        let lock = LockCondition::Never;
        // Should never be locked regardless of feature values
        assert_eq!(lock.check(|_| Some(42)), None);
        assert_eq!(lock.check(|_| None), None);
    }

    #[test]
    fn test_lock_condition_when_feature_in() {
        let lock = LockCondition::WhenFeatureIn {
            feature_name: "professional_mode",
            values: &[4, 5, 6], // sRGB, Adobe RGB, Display P3
            reason: "Locked by Professional Mode",
        };

        // Should be locked when professional_mode is 4 (sRGB)
        assert_eq!(
            lock.check(|name| {
                if name == "professional_mode" {
                    Some(4)
                } else {
                    None
                }
            }),
            Some("Locked by Professional Mode")
        );

        // Should be locked when professional_mode is 5 (Adobe RGB)
        assert_eq!(
            lock.check(|name| {
                if name == "professional_mode" {
                    Some(5)
                } else {
                    None
                }
            }),
            Some("Locked by Professional Mode")
        );

        // Should NOT be locked when professional_mode is 0 (User)
        assert_eq!(
            lock.check(|name| {
                if name == "professional_mode" {
                    Some(0)
                } else {
                    None
                }
            }),
            None
        );

        // Should NOT be locked when professional_mode is unknown
        assert_eq!(lock.check(|_| None), None);
    }

    #[test]
    fn test_contrast_locked_by_professional_mode() {
        let contrast = FEATURE_REGISTRY.get_by_name("contrast").unwrap();

        // Verify contrast has the professional mode lock
        assert!(matches!(
            &contrast.locked_when,
            LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                ..
            }
        ));

        // Test actual lock checking with sRGB (value 4)
        let lock_reason = contrast.check_locked(|name| {
            if name == "professional_mode" {
                Some(4) // sRGB
            } else {
                None
            }
        });
        assert!(lock_reason.is_some());

        // Test not locked with User mode (value 0)
        let lock_reason = contrast.check_locked(|name| {
            if name == "professional_mode" {
                Some(0) // User
            } else {
                None
            }
        });
        assert!(lock_reason.is_none());
    }

    #[test]
    fn test_brightness_not_locked() {
        let brightness = FEATURE_REGISTRY.get_by_name("brightness").unwrap();

        // Brightness should never be locked
        assert_eq!(brightness.locked_when, LockCondition::Never);

        // Even with professional mode set to sRGB
        let lock_reason = brightness.check_locked(|name| {
            if name == "professional_mode" {
                Some(4) // sRGB
            } else {
                None
            }
        });
        assert!(lock_reason.is_none());
    }

    #[test]
    fn test_color_temperature_locked_by_professional_mode() {
        let color_temp = FEATURE_REGISTRY.get_by_name("color_temperature").unwrap();

        // Color temperature should be locked by professional mode
        assert!(matches!(
            &color_temp.locked_when,
            LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                ..
            }
        ));
    }

    #[test]
    fn test_rgb_gains_locked_by_professional_mode() {
        // All RGB gain features should be locked by professional mode
        for name in &["color_red", "color_green", "color_blue"] {
            let feature = FEATURE_REGISTRY.get_by_name(name).unwrap();
            assert!(
                matches!(
                    &feature.locked_when,
                    LockCondition::WhenFeatureIn {
                        feature_name: "professional_mode",
                        ..
                    }
                ),
                "{} should be locked by professional mode",
                name
            );
        }
    }

    #[test]
    fn test_pro_mode_locked_values_constant() {
        // Verify the constant contains the expected values
        assert_eq!(PRO_MODE_LOCKED_VALUES, &[4, 5, 6]);
    }

    #[test]
    fn test_feature_spec_derivation() {
        // Brightness should derive to Percentage (0-100 range)
        let brightness = FEATURE_REGISTRY.get_by_name("brightness").unwrap();
        let spec = brightness.spec();
        assert!(matches!(spec, ValueSpec::Percentage));
        assert_eq!(spec.min(), Some(0));
        assert_eq!(spec.max(), Some(100));

        // Serial number should derive to String
        let serial = FEATURE_REGISTRY.get_by_name("serial_number").unwrap();
        assert!(matches!(serial.spec(), ValueSpec::String));

        // Serial with checksum should derive to ChecksummedString
        let serial_chk = FEATURE_REGISTRY.get_by_name("serial_number_chk").unwrap();
        assert!(matches!(serial_chk.spec(), ValueSpec::ChecksummedString));

        // FPS counter should derive to Boolean
        let fps = FEATURE_REGISTRY.get_by_name("fps_counter").unwrap();
        assert!(matches!(fps.spec(), ValueSpec::Boolean));

        // KVM mode should derive to Enum
        let kvm = FEATURE_REGISTRY.get_by_name("kvm_mode").unwrap();
        assert!(matches!(kvm.spec(), ValueSpec::Enum { .. }));
    }
}
