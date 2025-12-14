//! Feature definitions for MSI MPG 491CQP
//!
//! This module contains all known monitor features for the MSI MPG 491CQP.
//! Features are organized by category for documentation purposes.

use crate::features::{
    Category, Feature, FeatureCode, FeatureGroupId, LockCondition, PRO_MODE_LOCKED_VALUES,
    ValueSpec,
};
use crate::protocol::WireEncoding;

/// Create the complete feature list for MSI MPG 491CQP
pub fn create_features() -> Vec<Feature> {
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
            group: None,
            read_only: false, // Write capability untested but likely supported
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(1), // On
        },
        Feature {
            code: FeatureCode::SERIAL_NUMBER,
            name: "serial_number",
            display_name: "Serial Number",
            category: Category::System,
            description: "Device serial number (matches label on back of monitor)",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::String,
            spec: ValueSpec::String,
            default_value: None, // Read-only string
        },
        Feature {
            code: FeatureCode::SERIAL_NUMBER_CHK,
            name: "serial_number_chk",
            display_name: "Serial Number (Checksummed)",
            category: Category::System,
            description: "Device serial number with checksum validation. Same content as serial_number but includes a trailing checksum byte (sum of ASCII bytes mod 256). Useful for verifying data integrity.",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::ChecksummedString,
            spec: ValueSpec::ChecksummedString,
            default_value: None, // Read-only string
        },
        Feature {
            code: FeatureCode::UART_VERSION,
            name: "uart_version",
            display_name: "UART Version (p140)",
            category: Category::System,
            description: "UART firmware identifier (p140). Used with display_controller (p150) as a two-part fingerprint to identify specific monitor models. Returns raw byte sequence (may include non-ASCII bytes). Example: MPG 491CQP returns 0x30 0x30 0x9B ('00' + high byte)",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Base208,
            spec: ValueSpec::Base208,
            default_value: None, // Read-only
        },
        Feature {
            code: FeatureCode::FW_VERSION,
            name: "fw_version",
            display_name: "Firmware Version",
            category: Category::System,
            description: "Main monitor firmware version number controlling display features and processing",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Raw,
            spec: ValueSpec::Raw,
            default_value: None, // Read-only
        },
        Feature {
            code: FeatureCode::CUR_MODE,
            name: "cur_mode",
            display_name: "Current Mode",
            category: Category::System,
            description: "Currently active picture mode ID combining gaming presets and professional color spaces",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Raw,
            spec: ValueSpec::Raw,
            default_value: None, // Read-only
        },
        Feature {
            code: FeatureCode::DISPLAY_CONTROLLER_ID,
            name: "display_controller",
            display_name: "Display Controller (p150)",
            category: Category::System,
            description: "Display controller board identifier (p150). Used with uart_version (p140) as a two-part fingerprint to identify specific monitor models. Returns 'VXX' format string (e.g., 'V59'). Example: MPG 491CQP returns 'V59'. NOTE: This does NOT report refresh rate - query OS for that.",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::String,
            spec: ValueSpec::String,
            default_value: None, // Read-only string
        },
        Feature {
            code: FeatureCode::FREESYNC_STATUS,
            name: "freesync_status",
            display_name: "FreeSync Status",
            category: Category::System,
            description: "Real-time status indicating whether AMD FreeSync or NVIDIA G-Sync Compatible VRR is currently active",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Raw,
            spec: ValueSpec::Raw,
            default_value: None, // Read-only
        },
        Feature {
            code: FeatureCode::HDR_STATUS,
            name: "hdr_status",
            display_name: "HDR Status",
            category: Category::System,
            description: "Current HDR mode status indicating SDR or active HDR processing level",
            group: None,
            read_only: true,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Raw,
            spec: ValueSpec::Raw,
            default_value: None, // Read-only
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(70),
        },
        Feature {
            code: FeatureCode::CONTRAST,
            name: "contrast",
            display_name: "Contrast",
            category: Category::Display,
            description: "Contrast ratio adjustment (locked when Professional Mode is set to sRGB, Adobe RGB, or Display P3 to maintain color accuracy)",
            group: None,
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(70),
        },
        Feature {
            code: FeatureCode::SHARPNESS,
            name: "sharpness",
            display_name: "Sharpness",
            category: Category::Display,
            description: "Image edge enhancement processing with 6 discrete levels to make text and details appear crisper (higher values may introduce artifacts)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Bounded { min: 0, max: 5 },
            default_value: Some(0),
        },
        Feature {
            code: FeatureCode::COLOR_TEMPERATURE,
            name: "color_temperature",
            display_name: "Color Temperature",
            category: Category::Display,
            description: "White point color temperature preset (locked when Professional Mode is set to sRGB, Adobe RGB, or Display P3)",
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["Cool", "Normal", "Warm", "Customization"],
            },
            default_value: Some(1), // Normal
        },
        Feature {
            code: FeatureCode::COLOR_R,
            name: "color_red",
            display_name: "Red Gain",
            category: Category::Display,
            description: "Red channel intensity adjustment for custom color temperature calibration and white point tuning",
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(50),
        },
        Feature {
            code: FeatureCode::COLOR_G,
            name: "color_green",
            display_name: "Green Gain",
            category: Category::Display,
            description: "Green channel intensity adjustment for custom color temperature calibration and white point tuning",
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(50),
        },
        Feature {
            code: FeatureCode::COLOR_B,
            name: "color_blue",
            display_name: "Blue Gain",
            category: Category::Display,
            description: "Blue channel intensity adjustment for custom color temperature calibration and white point tuning",
            group: Some(FeatureGroupId::ColorCalibration),
            read_only: false,
            locked_when: LockCondition::WhenFeatureIn {
                feature_name: "professional_mode",
                values: PRO_MODE_LOCKED_VALUES,
                reason: "Locked by Professional Mode (sRGB/Adobe RGB/Display P3)",
            },
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: Some(50),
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3, 4, 5],
                names: &["User", "FPS", "Racing", "RTS", "RPG", "Premium Color"],
            },
            default_value: Some(5), // User mode (mapped from factory default GAME_MODE=5)
        },
        Feature {
            code: FeatureCode::BLACK_EQUALIZER,
            name: "black_equalizer",
            display_name: "Black Equalizer",
            category: Category::Gaming,
            description: "Shadow detail enhancement that brightens dark areas without washing out the entire image, making enemies visible in shadows (higher values increase visibility in dark scenes)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Bounded { min: 0, max: 20 },
            default_value: Some(9),
        },
        Feature {
            code: FeatureCode::RESPONSE_TIME,
            name: "response_time",
            display_name: "Response Time",
            category: Category::Gaming,
            description: "Pixel response time overdrive setting controlling how fast pixels transition between colors (Faster reduces motion blur but may introduce overshoot ghosting artifacts)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Normal", "Fast", "Fastest"],
            },
            default_value: Some(0), // Normal
        },
        Feature {
            code: FeatureCode::MOTION_BLUR_FREE,
            name: "motion_blur_free",
            display_name: "Motion Blur Reduction",
            category: Category::Gaming,
            description: "Backlight strobing technology that reduces motion blur by turning off the backlight between frames for sharper motion (reduces brightness and may cause flicker sensitivity)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::HDCR,
            name: "hdcr",
            display_name: "Dynamic Contrast",
            category: Category::Gaming,
            description: "High Dynamic Contrast Ratio mode that dynamically adjusts backlight based on scene content for deeper blacks and brighter highlights (may cause brightness flickering in varied content)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::FPS_COUNTER,
            name: "fps_counter",
            display_name: "FPS Counter",
            category: Category::Gaming,
            description: "Toggle on-screen frames-per-second display overlay on or off",
            group: Some(FeatureGroupId::FpsCounter),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(1), // On
        },
        Feature {
            code: FeatureCode::FPS_COUNTER_POSITION,
            name: "fps_counter_position",
            display_name: "FPS Counter Position",
            category: Category::Gaming,
            description: "Screen position for the FPS counter overlay",
            group: Some(FeatureGroupId::FpsCounter),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
            },
            default_value: Some(0), // Top-Left
        },
        Feature {
            code: FeatureCode::GAME_TIMER,
            name: "game_timer",
            display_name: "Game Timer",
            category: Category::Gaming,
            description: "On-screen countdown or count-up timer overlay for tracking game sessions, speedruns, or managing break reminders with configurable screen position",
            group: Some(FeatureGroupId::GameTimer),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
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
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::CROSSHAIR,
            name: "crosshair",
            display_name: "Crosshair Overlay",
            category: Category::Gaming,
            description: "On-screen aiming reticle overlay with multiple style options for games without built-in crosshairs or for hip-fire aiming assistance",
            group: Some(FeatureGroupId::Crosshair),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3, 4, 5, 6],
                names: &[
                    "Off", "Style 1", "Style 2", "Style 3", "Style 4", "Style 5", "Style 6",
                ],
            },
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::CROSSHAIR_COLOR,
            name: "crosshair_color",
            display_name: "Crosshair Color",
            category: Category::Gaming,
            description: "Color selection for crosshair overlay (White/Red/Auto)",
            group: Some(FeatureGroupId::Crosshair),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["White", "Red", "Auto"],
            },
            default_value: Some(0), // White
        },
        Feature {
            code: FeatureCode::ADAPTIVE_SYNC,
            name: "adaptive_sync",
            display_name: "Adaptive Sync",
            category: Category::Gaming,
            description: "Variable Refresh Rate technology (AMD FreeSync / NVIDIA G-Sync Compatible) that synchronizes monitor refresh rate with GPU frame rate to eliminate screen tearing and reduce stuttering",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::ASPECT_RATIO,
            name: "aspect_ratio",
            display_name: "Aspect Ratio",
            category: Category::Input,
            description: "Display scaling and aspect ratio behavior for non-native resolutions (confirmed working, not OptixScope - that uses a different unknown code)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3, 6],
                names: &["Auto", "4:3", "16:9", "1:1", "32:9"],
            },
            default_value: Some(0), // Auto
        },
        Feature {
            code: FeatureCode::AI_VISION,
            name: "night_vision",
            display_name: "Night Vision",
            category: Category::Gaming,
            description: "Night vision mode with multiple intensity levels for enhanced visibility in dark scenes (off/normal/strong/strongest/ai-enhanced)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3, 4],
                names: &["Off", "Normal", "Strong", "Strongest", "AI"],
            },
            default_value: Some(0), // Off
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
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
            default_value: Some(0), // User
        },
        Feature {
            code: FeatureCode::EYE_CARE,
            name: "eye_care",
            display_name: "Blue Light Filter",
            category: Category::Display,
            description: "Low blue light mode that reduces eye strain during extended viewing by filtering high-energy blue wavelengths (may shift color temperature warmer)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::CONTRAST_ENHANCE,
            name: "contrast_enhance",
            display_name: "Contrast Enhancement",
            category: Category::Display,
            description: "Dynamic contrast processing with 5 levels of intensity to make images pop with deeper blacks and brighter highlights without clipping details",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Bounded { min: 0, max: 4 },
            default_value: None, // Unknown default (IMAGE_ENHANCEMENT=7 doesn't map to 0-4 range)
        },
        Feature {
            code: FeatureCode::DISPLAY_HDR,
            name: "display_hdr",
            display_name: "DisplayHDR Mode",
            category: Category::Display,
            description: "HDR processing toggle for High Dynamic Range content enabling wider color gamut and increased brightness range beyond SDR limits",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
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
            group: Some(FeatureGroupId::InputSource),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            default_value: Some(0), // HDMI1
        },
        Feature {
            code: FeatureCode::AUTO_SCAN,
            name: "auto_scan",
            display_name: "Auto Input Detection",
            category: Category::Input,
            description: "Automatic input source switching that detects and switches to active video signals when the current input loses signal",
            group: Some(FeatureGroupId::InputSource),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(1), // On
        },
        Feature {
            code: FeatureCode::PIP_PBP_MODE,
            name: "pip_pbp_mode",
            display_name: "Multi-Input Mode",
            category: Category::Input,
            description: "Multi-input display mode: PIP (Picture-in-Picture) shows small secondary window, PBP (Picture-by-Picture) splits screen between two sources side-by-side",
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Off", "PIP", "PBP"],
            },
            default_value: Some(2), // PBP (factory default PIP_MODE=2)
        },
        Feature {
            code: FeatureCode::PIP_SOURCE,
            name: "pip_source",
            display_name: "Main/Left Source",
            category: Category::Input,
            description: "Main source in PIP mode (background), or left source in PBP mode",
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            default_value: Some(0), // HDMI1
        },
        Feature {
            code: FeatureCode::PIP_SIZE,
            name: "pip_size",
            display_name: "PIP Window Size",
            category: Category::Input,
            description: "Size preset for the Picture-in-Picture secondary window (Small, Medium, or Large relative to main display)",
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Small", "Medium", "Large"],
            },
            default_value: None, // Factory default 20 doesn't map to enum
        },
        Feature {
            code: FeatureCode::PIP_LOCATION,
            name: "pip_location",
            display_name: "PIP Window Position",
            category: Category::Input,
            description: "Screen corner position for the Picture-in-Picture secondary window overlay",
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 4],
                names: &["Top-Left", "Top-Right", "Bottom-Left", "Bottom-Right"],
            },
            default_value: Some(0), // Top-Left
        },
        Feature {
            code: FeatureCode::PBP_SOURCE_ASSIGNMENT,
            name: "pbp_source_assignment",
            display_name: "PIP/Right Source",
            category: Category::Input,
            description: "PIP window source in PIP mode, or right source in PBP mode",
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DisplayPort", "Type-C"],
            },
            default_value: Some(0), // HDMI1
        },
        Feature {
            code: FeatureCode::PBP_SPLIT,
            name: "pbp_split",
            display_name: "PBP Split Ratio",
            category: Category::Input,
            description: "Horizontal split ratio for Picture-by-Picture mode (currently only 50/50 equal split supported)",
            group: Some(FeatureGroupId::MultiInput),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[1],
                names: &["50/50"],
            },
            default_value: Some(1), // 50/50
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::DEEP_SLEEP,
            name: "deep_sleep",
            display_name: "Deep Sleep Mode",
            category: Category::Power,
            description: "Ultra-low power consumption mode that powers down most monitor electronics when no signal is detected (slower wake-up time)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::HDMI_CEC,
            name: "hdmi_cec",
            display_name: "HDMI CEC Control",
            category: Category::Power,
            description: "HDMI Consumer Electronics Control enabling device control commands over HDMI cable (power on/off synchronization with connected devices)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::HDMI_21_FEATURES,
            name: "hdmi_21_features",
            display_name: "HDMI 2.1 Features",
            category: Category::Display,
            description: "HDMI 2.1 advanced features including Variable Refresh Rate (VRR), Auto Low Latency Mode (ALLM), and Quick Frame Transport (QFT)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(1), // On (factory default HDMI_21_FEATURES=3, treating as on)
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Bounded { min: 0, max: 5 },
            default_value: Some(3),
        },
        Feature {
            code: FeatureCode::OSD_TIMEOUT,
            name: "osd_timeout",
            display_name: "OSD Timeout",
            category: Category::OSD,
            description: "On-screen display menu auto-hide timeout in seconds (5-30s) before menus automatically disappear when inactive",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[5, 10, 15, 20, 25, 30],
                names: &["5s", "10s", "15s", "20s", "25s", "30s"],
            },
            default_value: Some(20), // 20 seconds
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
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            default_value: Some(0), // Auto
        },
        Feature {
            code: FeatureCode::HDMI1_KVM,
            name: "hdmi1_kvm",
            display_name: "HDMI 1 KVM Routing",
            category: Category::KVM,
            description: "USB hub routing preference when HDMI 1 input is active (Auto, Upstream, or Type-C)",
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::HDMI2_KVM,
            name: "hdmi2_kvm",
            display_name: "HDMI 2 KVM Routing",
            category: Category::KVM,
            description: "USB hub routing preference when HDMI 2 input is active (Auto, Upstream, or Type-C)",
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::DP_KVM,
            name: "dp_kvm",
            display_name: "DisplayPort KVM Routing",
            category: Category::KVM,
            description: "USB hub routing preference when DisplayPort input is active (Auto, Upstream, or Type-C)",
            group: Some(FeatureGroupId::KvmRouting),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Auto", "Upstream", "Type-C"],
            },
            default_value: None, // Unknown default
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["HDMI1", "HDMI2", "DP", "Type-C"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::AUDIO_VOLUME,
            name: "audio_volume",
            display_name: "Speaker Volume",
            category: Category::Audio,
            description: "Built-in speaker volume level from 0 (mute) to 100 (maximum)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Percentage,
            default_value: None, // Unknown default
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
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::MYSTIC_LIGHT_MODE,
            name: "mystic_light_mode",
            display_name: "RGB Effect Mode",
            category: Category::RGB,
            description: "MSI Mystic Light effect selection with 12 different RGB animation patterns (Rainbow, Meteor, Planet, Breathing, etc.)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Bounded { min: 0, max: 11 },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::RGB_BRIGHTNESS,
            name: "rgb_brightness",
            display_name: "RGB LED Brightness",
            category: Category::RGB,
            description: "RGB ambient backlight intensity level with 12 steps from off to maximum LED brightness",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Bounded { min: 0, max: 11 },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::LOCAL_DIMMING,
            name: "local_dimming",
            display_name: "Local Dimming Zones",
            category: Category::Display,
            description: "Zone-based backlight dimming for OLED burn-in protection (Off disables, On enables automatic dimming, Custom allows manual configuration)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 11],
                names: &["Off", "On", "Custom"],
            },
            default_value: None, // Unknown default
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
            group: None,
            read_only: true, // Mark read-only to prevent accidental access
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Raw,
            spec: ValueSpec::Raw,
            default_value: None, // Read-only
        },
        Feature {
            code: FeatureCode::PIXEL_SHIFT,
            name: "pixel_shift",
            display_name: "Pixel Shift",
            category: Category::OLED,
            description: "OLED burn-in prevention that periodically shifts the entire image by a few pixels to prevent static UI elements from causing permanent image retention",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Slow", "Normal", "Fast"],
            },
            default_value: Some(1), // Normal
        },
        Feature {
            code: FeatureCode::MULTI_LOGO_DETECTION,
            name: "multi_logo_detection",
            display_name: "Multi Logo Detection",
            category: Category::OLED,
            description: "Enable OLED protection that detects multiple static logos on screen",
            group: Some(FeatureGroupId::MultiLogoDetection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::MULTI_LOGO_REDUCING_LEVEL,
            name: "multi_logo_reducing_level",
            display_name: "Multi Logo Reducing Level",
            category: Category::OLED,
            description: "Intensity of the reducing effect applied to detected logos. Level 1 is lighter, Level 2 is stronger.",
            group: Some(FeatureGroupId::MultiLogoDetection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1],
                names: &["Level 1", "Level 2"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::LOGO_DETECTION,
            name: "logo_detection",
            display_name: "Logo Burn-in Protection",
            category: Category::OLED,
            description: "Detects static channel logos or app icons and automatically dims those regions with 3 sensitivity levels to prevent OLED burn-in",
            group: Some(FeatureGroupId::LogoProtection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 1000, 1001, 1002],
                names: &["Off", "On", "Low", "Medium", "High"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::BOUNDARY_DETECTION,
            name: "boundary_detection",
            display_name: "Letterbox Protection",
            category: Category::OLED,
            description: "Detects static black bars from ultrawide or letterboxed content and dims those regions with 3 sensitivity levels to prevent OLED burn-in",
            group: Some(FeatureGroupId::BoundaryProtection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 1000, 1001, 1002],
                names: &["Off", "On", "Low", "Medium", "High"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::TASKBAR_DETECTION,
            name: "taskbar_detection",
            display_name: "Taskbar Protection",
            category: Category::OLED,
            description: "Windows taskbar-specific burn-in protection that detects and dims the taskbar region to prevent OLED image retention",
            group: Some(FeatureGroupId::TaskbarProtection),
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: None, // Unknown default
        },
        // ====================================================================
        // Additional validated features from Windows capture
        // ====================================================================
        Feature {
            code: FeatureCode::AUDIO_PICTURE_MODE,
            name: "audio_picture_mode",
            display_name: "Audio/Picture Preset",
            category: Category::Audio,
            description: "Combined audio and picture mode selection preset (purpose unclear from capture data)",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2],
                names: &["Mode0", "Mode1", "Mode2"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::ALARM_CLOCK,
            name: "alarm_clock",
            display_name: "Alarm Timer System",
            category: Category::Gaming,
            description: "Multi-timer alarm system with 3 independent countdown timers for break reminders or scheduled shutdowns",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[
                    0, 1000, 1001, 2000, 2001, 3000, 3001, 3002, 3003, 3004, 3005, 3006,
                ],
                names: &[
                    "Off", "Timer1-0", "Timer1-1", "Timer2-0", "Timer2-1", "Timer3-0", "Timer3-1",
                    "Timer3-2", "Timer3-3", "Timer3-4", "Timer3-5", "Timer3-6",
                ],
            },
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::UNKNOWN_66,
            name: "unknown_66",
            display_name: "Unknown Feature 66",
            category: Category::Display,
            description: "Undocumented display feature captured from Windows software, possibly related to PBP configuration",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[1],
                names: &["Value1"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::UNKNOWN_6E,
            name: "unknown_6e",
            display_name: "Unknown Feature 6E",
            category: Category::Display,
            description: "Undocumented display feature captured from Windows software with 4 possible values",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 1, 2, 3],
                names: &["Value0", "Value1", "Value2", "Value3"],
            },
            default_value: None, // Unknown default
        },
        Feature {
            code: FeatureCode::TYPEC_PD_CHARGE,
            name: "typec_pd_charge",
            display_name: "USB-C Power Delivery",
            category: Category::Power,
            description: "USB Type-C Power Delivery charging control enabling laptop charging through the monitor's USB-C port",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Boolean,
            default_value: Some(0), // Off
        },
        Feature {
            code: FeatureCode::UNKNOWN_93,
            name: "unknown_93",
            display_name: "Unknown Feature 93",
            category: Category::RGB,
            description: "Undocumented RGB/HDR feature captured from Windows software, possibly related to local dimming or HDR tone mapping",
            group: None,
            read_only: false,
            locked_when: LockCondition::Never,
            encoding: WireEncoding::Decimal,
            spec: ValueSpec::Enum {
                values: &[0, 5, 11],
                names: &["Mode0", "Mode5", "Mode11"],
            },
            default_value: None, // Unknown default
        },
    ]
}
