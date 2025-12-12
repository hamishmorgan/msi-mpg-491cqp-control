//! Feature icons - maps feature names to appropriate Lucide icons
//!
//! This module provides visual icons for each feature in the MSI monitor control app.

use dioxus::prelude::*;
use lucide_dioxus::{
    AlarmClock, Battery, CircleDot, Clock, Contrast, Cpu, Crosshair, Droplet, Eye, FileText, Focus,
    Gauge, Image, Info, Layers, Lightbulb, Maximize, Menu, Moon, PanelBottom, Power, Ratio, Scan,
    Search, Shield, SlidersHorizontal, Sparkles, Speaker, Split, Sun, Thermometer, Timer, Volume2,
    Wind, ZoomIn,
};

/// Icon size for feature icons (matches text size via CSS, but base size for SVG)
const ICON_SIZE: usize = 14;
const STROKE_WIDTH: usize = 2;

/// Render an icon for a feature by name
#[component]
pub fn FeatureIcon(name: String) -> Element {
    feature_icon(&name)
}

/// Get the icon element for a feature name
pub fn feature_icon(name: &str) -> Element {
    let size = ICON_SIZE;
    let stroke_width = STROKE_WIDTH;

    match name {
        // === Power Features ===
        "power_status" => rsx! { Power { size, stroke_width } },
        // === System Features ===
        "uart_version" => rsx! { Info { size, stroke_width } },
        "fw_version" => rsx! { FileText { size, stroke_width } },
        "cur_mode" => rsx! { SlidersHorizontal { size, stroke_width } },
        "display_controller" => rsx! { Cpu { size, stroke_width } },
        "freesync_status" => rsx! { Gauge { size, stroke_width } },
        "hdr_status" => rsx! { Sun { size, stroke_width } },
        // === OSD Features ===
        "display_info" => rsx! { Menu { size, stroke_width } },
        "osd_transparency" => rsx! { Layers { size, stroke_width } },
        "osd_timeout" => rsx! { Clock { size, stroke_width } },

        // === Display Features ===
        "brightness" => rsx! { Sun { size, stroke_width } },
        "contrast" => rsx! { Contrast { size, stroke_width } },
        "sharpness" => rsx! { Focus { size, stroke_width } },
        "color_temperature" => rsx! { Thermometer { size, stroke_width } },
        "color_red" => rsx! { Droplet { size, stroke_width } },
        "color_green" => rsx! { Droplet { size, stroke_width } },
        "color_blue" => rsx! { Droplet { size, stroke_width } },
        "professional_mode" => rsx! { SlidersHorizontal { size, stroke_width } },
        "eye_care" => rsx! { Eye { size, stroke_width } },
        "contrast_enhance" => rsx! { Contrast { size, stroke_width } },
        "display_hdr" => rsx! { Sun { size, stroke_width } },
        "hdmi_21_features" => rsx! { Sparkles { size, stroke_width } },
        "local_dimming" => rsx! { Layers { size, stroke_width } },
        "unknown_66" => rsx! { CircleDot { size, stroke_width } },
        "unknown_6e" => rsx! { CircleDot { size, stroke_width } },

        // === Gaming Features ===
        "gaming_mode" => rsx! { SlidersHorizontal { size, stroke_width } },
        "black_equalizer" => rsx! { Moon { size, stroke_width } },
        "response_time" => rsx! { Gauge { size, stroke_width } },
        "motion_blur_free" => rsx! { Wind { size, stroke_width } },
        "hdcr" => rsx! { Contrast { size, stroke_width } },
        "fps_counter" => rsx! { Gauge { size, stroke_width } },
        "fps_counter_position" => rsx! { Maximize { size, stroke_width } },
        "game_timer" => rsx! { Timer { size, stroke_width } },
        "crosshair" => rsx! { Crosshair { size, stroke_width } },
        "crosshair_color" => rsx! { Droplet { size, stroke_width } },
        "adaptive_sync" => rsx! { Gauge { size, stroke_width } },
        "optix_scope" => rsx! { ZoomIn { size, stroke_width } },
        "night_vision" => rsx! { Moon { size, stroke_width } },
        "alarm_clock" => rsx! { AlarmClock { size, stroke_width } },

        // === Input Features ===
        "input_source" => rsx! { Split { size, stroke_width } },
        "auto_scan" => rsx! { Search { size, stroke_width } },
        "pip_pbp_mode" => rsx! { Split { size, stroke_width } },
        "pip_source" => rsx! { Split { size, stroke_width } },
        "pip_size" => rsx! { Maximize { size, stroke_width } },
        "pip_location" => rsx! { Maximize { size, stroke_width } },
        "pbp_source_assignment" => rsx! { Split { size, stroke_width } },
        "pbp_split" => rsx! { Ratio { size, stroke_width } },
        "aspect_ratio" => rsx! { Ratio { size, stroke_width } },

        // === KVM Features ===
        "kvm_mode" => rsx! { Split { size, stroke_width } },
        "hdmi1_kvm" => rsx! { Split { size, stroke_width } },
        "hdmi2_kvm" => rsx! { Split { size, stroke_width } },
        "dp_kvm" => rsx! { Split { size, stroke_width } },

        // === Audio Features ===
        "audio_select" => rsx! { Speaker { size, stroke_width } },
        "audio_volume" => rsx! { Volume2 { size, stroke_width } },
        "audio_picture_mode" => rsx! { SlidersHorizontal { size, stroke_width } },

        // === RGB Features ===
        "mystic_light" => rsx! { Lightbulb { size, stroke_width } },
        "mystic_light_mode" => rsx! { Sparkles { size, stroke_width } },
        "rgb_brightness" => rsx! { Sun { size, stroke_width } },
        "unknown_93" => rsx! { CircleDot { size, stroke_width } },

        // === OLED Features ===
        "unknown_96" => rsx! { CircleDot { size, stroke_width } },
        "pixel_shift" => rsx! { Maximize { size, stroke_width } },
        "multi_logo_detection" => rsx! { Scan { size, stroke_width } },
        "multi_logo_reducing_level" => rsx! { Shield { size, stroke_width } },
        "logo_detection" => rsx! { Image { size, stroke_width } },
        "boundary_detection" => rsx! { Ratio { size, stroke_width } },
        "taskbar_detection" => rsx! { PanelBottom { size, stroke_width } },

        // === Power Features ===
        "deep_sleep" => rsx! { Moon { size, stroke_width } },
        "hdmi_cec" => rsx! { Power { size, stroke_width } },
        "typec_pd_charge" => rsx! { Battery { size, stroke_width } },

        // === Composite Group Sub-features ===
        // Color calibration
        "color_calibration_preset" => rsx! { SlidersHorizontal { size, stroke_width } },
        "color_calibration_red" => rsx! { Droplet { size, stroke_width } },
        "color_calibration_green" => rsx! { Droplet { size, stroke_width } },
        "color_calibration_blue" => rsx! { Droplet { size, stroke_width } },

        // FPS Counter group
        "fps_counter_enabled" => rsx! { Gauge { size, stroke_width } },
        // Note: fps_counter_position already defined above

        // Game Timer group
        "game_timer_enabled" => rsx! { Timer { size, stroke_width } },
        "game_timer_position" => rsx! { Maximize { size, stroke_width } },
        "game_timer_mode" => rsx! { Clock { size, stroke_width } },

        // Crosshair group
        "crosshair_enabled" => rsx! { Crosshair { size, stroke_width } },
        "crosshair_style" => rsx! { Crosshair { size, stroke_width } },
        // Note: crosshair_color already defined above

        // Optix Scope group
        "optix_scope_enabled" => rsx! { ZoomIn { size, stroke_width } },
        "optix_scope_size" => rsx! { Maximize { size, stroke_width } },
        "optix_scope_aspect" => rsx! { Ratio { size, stroke_width } },

        // KVM Routing group
        "kvm_routing_mode" => rsx! { Split { size, stroke_width } },
        "kvm_routing_hdmi1" => rsx! { Split { size, stroke_width } },
        "kvm_routing_hdmi2" => rsx! { Split { size, stroke_width } },
        "kvm_routing_dp" => rsx! { Split { size, stroke_width } },

        // Multi-Input group
        "multi_input_mode" => rsx! { Split { size, stroke_width } },
        "multi_input_main_source" => rsx! { Split { size, stroke_width } },
        "multi_input_pip_size" => rsx! { Maximize { size, stroke_width } },
        "multi_input_pip_position" => rsx! { Maximize { size, stroke_width } },
        "multi_input_sub_source" => rsx! { Split { size, stroke_width } },
        "multi_input_pbp_ratio" => rsx! { Ratio { size, stroke_width } },

        // Multi Logo Detection group
        "multi_logo_detection_enabled" => rsx! { Scan { size, stroke_width } },
        "multi_logo_detection_level" => rsx! { Shield { size, stroke_width } },

        // Logo Protection group
        "logo_protection_enabled" => rsx! { Image { size, stroke_width } },
        "logo_protection_timeout" => rsx! { Clock { size, stroke_width } },

        // Boundary Protection group
        "boundary_protection_enabled" => rsx! { Ratio { size, stroke_width } },
        "boundary_protection_timeout" => rsx! { Clock { size, stroke_width } },

        // Taskbar Protection group
        "taskbar_protection_enabled" => rsx! { PanelBottom { size, stroke_width } },

        // Default fallback - use info icon
        _ => rsx! { Info { size, stroke_width } },
    }
}
