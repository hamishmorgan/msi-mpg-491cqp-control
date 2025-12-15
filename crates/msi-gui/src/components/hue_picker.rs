//! Hue picker component for changing the primary color

use crate::icons::Palette;
use dioxus::prelude::*;

/// A color hue picker that appears as a button with popover color wheel
#[component]
pub fn HuePicker(hue: u16, on_change: EventHandler<u16>) -> Element {
    let mut show_popover = use_signal(|| false);
    let mut is_dragging = use_signal(|| false);

    let wheel_radius = 60.0; // Half of wheel size
    let ring_radius = 48.0; // Where the indicators sit on the ring

    // User controls primary hue
    // Gradient shows hue N at CSS angle N degrees (hue 0/red at 3 o'clock)
    // cos/sin with angle 0 gives (1,0) = 3 o'clock position, matching the gradient
    let primary_hue = hue;
    let primary_angle_rad = (primary_hue as f64) * std::f64::consts::PI / 180.0;
    let primary_x = wheel_radius + ring_radius * primary_angle_rad.cos();
    let primary_y = wheel_radius + ring_radius * primary_angle_rad.sin();

    // Accent is 180° opposite
    let accent_hue = (hue + 180) % 360;
    let accent_angle_rad = (accent_hue as f64) * std::f64::consts::PI / 180.0;
    let accent_x = wheel_radius + ring_radius * accent_angle_rad.cos();
    let accent_y = wheel_radius + ring_radius * accent_angle_rad.sin();

    let handle_wheel_interaction = move |evt: &MouseEvent| {
        // Get click position relative to wheel center
        let rect = evt.element_coordinates();
        let x = rect.x - wheel_radius;
        let y = rect.y - wheel_radius;

        // atan2(y,x) gives angle where 0 = right (3 o'clock), matching our gradient
        let angle = y.atan2(x) * 180.0 / std::f64::consts::PI;
        let new_hue = ((angle + 360.0) % 360.0) as u16;
        on_change.call(new_hue);
    };

    rsx! {
        div { class: "hue-picker-container",
            button {
                class: "icon-btn hue-picker-toggle",
                title: "Change theme color",
                onclick: move |_| {
                    show_popover.set(!show_popover());
                },
                Palette { size: 18, stroke_width: 2 }
            }

            if *show_popover.read() {
                // Invisible backdrop to close popover when clicking outside
                div {
                    class: "hue-picker-backdrop",
                    onclick: move |_| {
                        show_popover.set(false);
                    },
                }
                div { class: "hue-picker-popover",
                    div {
                        class: "hue-wheel",
                        onmousedown: move |evt| {
                            is_dragging.set(true);
                            handle_wheel_interaction(&evt);
                        },
                        onmousemove: move |evt| {
                            if *is_dragging.read() {
                                handle_wheel_interaction(&evt);
                            }
                        },
                        onmouseup: move |_| {
                            is_dragging.set(false);
                        },
                        onmouseleave: move |_| {
                            is_dragging.set(false);
                        },
                        // Primary indicator (user-controlled)
                        div {
                            class: "hue-indicator primary",
                            style: "left: {primary_x}px; top: {primary_y}px;",
                            title: "Primary: {primary_hue}°",
                        }
                        // Accent indicator (complementary)
                        div {
                            class: "hue-indicator accent",
                            style: "left: {accent_x}px; top: {accent_y}px;",
                            title: "Accent: {accent_hue}°",
                        }
                    }
                    div { class: "hue-labels",
                        span { class: "hue-label primary", "Primary: {primary_hue}°" }
                        span { class: "hue-label accent", "Accent: {accent_hue}°" }
                    }
                }
            }
        }
    }
}
