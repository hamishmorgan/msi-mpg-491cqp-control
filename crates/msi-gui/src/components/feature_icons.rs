//! Feature icons - maps feature names to appropriate Lucide icons
//!
//! This module provides visual icons for each feature in the MSI monitor control app.
//! Icon sizes are controlled via CSS, not component props.

use crate::icons::{
    AlarmClock, Battery, CircleDot, Clock, Contrast, Cpu, Crosshair, Droplet, Eye, FileText, Focus,
    Gauge, Image, Info, Layers, Lightbulb, Maximize, Menu, Moon, PanelBottom, Power, Ratio, Scan,
    Search, Shield, SlidersHorizontal, Sparkles, Speaker, Split, Sun, Thermometer, Timer, Volume2,
    Wind, ZoomIn,
};
use dioxus::prelude::*;

/// Render an icon for a feature by name
#[component]
pub fn FeatureIcon(name: String) -> Element {
    feature_icon(&name)
}

/// Get the icon element for a feature name
pub fn feature_icon(name: &str) -> Element {
    match name {
        // === Power Features ===
        "power_status" => rsx! { Power {} },
        // === System Features ===
        "uart_version" => rsx! { Info {} },
        "fw_version" => rsx! { FileText {} },
        "cur_mode" => rsx! { SlidersHorizontal {} },
        "display_controller" => rsx! { Cpu {} },
        "freesync_status" => rsx! { Gauge {} },
        "hdr_status" => rsx! { Sun {} },
        // === OSD Features ===
        "display_info" => rsx! { Menu {} },
        "osd_transparency" => rsx! { Layers {} },
        "osd_timeout" => rsx! { Clock {} },

        // === Display Features ===
        "brightness" => rsx! { Sun {} },
        "contrast" => rsx! { Contrast {} },
        "sharpness" => rsx! { Focus {} },
        "color_temperature" => rsx! { Thermometer {} },
        "color_red" => rsx! { Droplet {} },
        "color_green" => rsx! { Droplet {} },
        "color_blue" => rsx! { Droplet {} },
        "professional_mode" => rsx! { SlidersHorizontal {} },
        "eye_care" => rsx! { Eye {} },
        "contrast_enhance" => rsx! { Contrast {} },
        "display_hdr" => rsx! { Sun {} },
        "hdmi_21_features" => rsx! { Sparkles {} },
        "local_dimming" => rsx! { Layers {} },
        "unknown_66" => rsx! { CircleDot {} },
        "unknown_6e" => rsx! { CircleDot {} },

        // === Gaming Features ===
        "gaming_mode" => rsx! { SlidersHorizontal {} },
        "black_equalizer" => rsx! { Moon {} },
        "response_time" => rsx! { Gauge {} },
        "motion_blur_free" => rsx! { Wind {} },
        "hdcr" => rsx! { Contrast {} },
        "fps_counter" => rsx! { Gauge {} },
        "fps_counter_position" => rsx! { Maximize {} },
        "game_timer" => rsx! { Timer {} },
        "crosshair" => rsx! { Crosshair {} },
        "crosshair_color" => rsx! { Droplet {} },
        "adaptive_sync" => rsx! { Gauge {} },
        "optix_scope" => rsx! { ZoomIn {} },
        "night_vision" => rsx! { Moon {} },
        "alarm_clock" => rsx! { AlarmClock {} },

        // === Input Features ===
        "input_source" => rsx! { Split {} },
        "auto_scan" => rsx! { Search {} },
        "pip_pbp_mode" => rsx! { Split {} },
        "pip_source" => rsx! { Split {} },
        "pip_size" => rsx! { Maximize {} },
        "pip_location" => rsx! { Maximize {} },
        "pbp_source_assignment" => rsx! { Split {} },
        "pbp_split" => rsx! { Ratio {} },
        "aspect_ratio" => rsx! { Ratio {} },

        // === KVM Features ===
        "kvm_mode" => rsx! { Split {} },
        "hdmi1_kvm" => rsx! { Split {} },
        "hdmi2_kvm" => rsx! { Split {} },
        "dp_kvm" => rsx! { Split {} },

        // === Audio Features ===
        "audio_select" => rsx! { Speaker {} },
        "audio_volume" => rsx! { Volume2 {} },
        "audio_picture_mode" => rsx! { SlidersHorizontal {} },

        // === RGB Features ===
        "mystic_light" => rsx! { Lightbulb {} },
        "mystic_light_mode" => rsx! { Sparkles {} },
        "rgb_brightness" => rsx! { Sun {} },
        "unknown_93" => rsx! { CircleDot {} },

        // === OLED Features ===
        "unknown_96" => rsx! { CircleDot {} },
        "pixel_shift" => rsx! { Maximize {} },
        "multi_logo_detection" => rsx! { Scan {} },
        "multi_logo_reducing_level" => rsx! { Shield {} },
        "logo_detection" => rsx! { Image {} },
        "boundary_detection" => rsx! { Ratio {} },
        "taskbar_detection" => rsx! { PanelBottom {} },

        // === Power Features ===
        "deep_sleep" => rsx! { Moon {} },
        "hdmi_cec" => rsx! { Power {} },
        "typec_pd_charge" => rsx! { Battery {} },

        // === Composite Group Sub-features ===
        // Color calibration
        "color_calibration_preset" => rsx! { SlidersHorizontal {} },
        "color_calibration_red" => rsx! { Droplet {} },
        "color_calibration_green" => rsx! { Droplet {} },
        "color_calibration_blue" => rsx! { Droplet {} },

        // FPS Counter group
        "fps_counter_enabled" => rsx! { Gauge {} },
        // Note: fps_counter_position already defined above

        // Game Timer group
        "game_timer_enabled" => rsx! { Timer {} },
        "game_timer_position" => rsx! { Maximize {} },
        "game_timer_mode" => rsx! { Clock {} },

        // Crosshair group
        "crosshair_enabled" => rsx! { Crosshair {} },
        "crosshair_style" => rsx! { Crosshair {} },
        // Note: crosshair_color already defined above

        // Optix Scope group
        "optix_scope_enabled" => rsx! { ZoomIn {} },
        "optix_scope_size" => rsx! { Maximize {} },
        "optix_scope_aspect" => rsx! { Ratio {} },

        // KVM Routing group
        "kvm_routing_mode" => rsx! { Split {} },
        "kvm_routing_hdmi1" => rsx! { Split {} },
        "kvm_routing_hdmi2" => rsx! { Split {} },
        "kvm_routing_dp" => rsx! { Split {} },

        // Multi-Input group
        "multi_input_mode" => rsx! { Split {} },
        "multi_input_main_source" => rsx! { Split {} },
        "multi_input_pip_size" => rsx! { Maximize {} },
        "multi_input_pip_position" => rsx! { Maximize {} },
        "multi_input_sub_source" => rsx! { Split {} },
        "multi_input_pbp_ratio" => rsx! { Ratio {} },

        // Multi Logo Detection group
        "multi_logo_detection_enabled" => rsx! { Scan {} },
        "multi_logo_detection_level" => rsx! { Shield {} },

        // Logo Protection group
        "logo_protection_enabled" => rsx! { Image {} },
        "logo_protection_timeout" => rsx! { Clock {} },

        // Boundary Protection group
        "boundary_protection_enabled" => rsx! { Ratio {} },
        "boundary_protection_timeout" => rsx! { Clock {} },

        // Taskbar Protection group
        "taskbar_protection_enabled" => rsx! { PanelBottom {} },

        // Default fallback - use info icon
        _ => rsx! { Info {} },
    }
}
