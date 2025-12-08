//! Custom crosshair style icons for the gaming overlay feature
//!
//! These are SVG icons that match the actual crosshair shapes available on the MSI monitor.

use dioxus::prelude::*;

/// Size of crosshair icons in pixels
const ICON_SIZE: u32 = 20;

/// Render a crosshair style icon by style number (1-6)
#[component]
pub fn CrosshairStyleIcon(style: u16) -> Element {
    match style {
        1 => rsx! { CrosshairBox {} },
        2 => rsx! { CrosshairPlus {} },
        3 => rsx! { CrosshairT {} },
        4 => rsx! { CrosshairX {} },
        5 => rsx! { CrosshairTriangle {} },
        6 => rsx! { CrosshairCircle {} },
        _ => rsx! { CrosshairPlus {} }, // Default fallback
    }
}

/// Style 1: Box/Square crosshair
#[component]
fn CrosshairBox() -> Element {
    rsx! {
        svg {
            width: "{ICON_SIZE}",
            height: "{ICON_SIZE}",
            view_box: "0 0 24 24",
            fill: "none",
            stroke: "currentColor",
            stroke_width: "2",
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { x: "6", y: "6", width: "12", height: "12" }
        }
    }
}

/// Style 2: Plus/Cross (+) crosshair
#[component]
fn CrosshairPlus() -> Element {
    rsx! {
        svg {
            width: "{ICON_SIZE}",
            height: "{ICON_SIZE}",
            view_box: "0 0 24 24",
            fill: "none",
            stroke: "currentColor",
            stroke_width: "2",
            stroke_linecap: "round",
            stroke_linejoin: "round",
            line { x1: "12", y1: "5", x2: "12", y2: "19" }
            line { x1: "5", y1: "12", x2: "19", y2: "12" }
        }
    }
}

/// Style 3: T-shape crosshair (wide horizontal bar, short vertical stub pointing down)
#[component]
fn CrosshairT() -> Element {
    rsx! {
        svg {
            width: "{ICON_SIZE}",
            height: "{ICON_SIZE}",
            view_box: "0 0 24 24",
            fill: "none",
            stroke: "currentColor",
            stroke_width: "2",
            stroke_linecap: "round",
            stroke_linejoin: "round",
            // Wide horizontal bar
            line { x1: "4", y1: "10", x2: "20", y2: "10" }
            // Short vertical stub
            line { x1: "12", y1: "10", x2: "12", y2: "16" }
        }
    }
}

/// Style 4: X-shape (diagonal cross) crosshair
#[component]
fn CrosshairX() -> Element {
    rsx! {
        svg {
            width: "{ICON_SIZE}",
            height: "{ICON_SIZE}",
            view_box: "0 0 24 24",
            fill: "none",
            stroke: "currentColor",
            stroke_width: "2",
            stroke_linecap: "round",
            stroke_linejoin: "round",
            line { x1: "6", y1: "6", x2: "18", y2: "18" }
            line { x1: "18", y1: "6", x2: "6", y2: "18" }
        }
    }
}

/// Style 5: Triangle (pointing upward) crosshair
#[component]
fn CrosshairTriangle() -> Element {
    rsx! {
        svg {
            width: "{ICON_SIZE}",
            height: "{ICON_SIZE}",
            view_box: "0 0 24 24",
            fill: "none",
            stroke: "currentColor",
            stroke_width: "2",
            stroke_linecap: "round",
            stroke_linejoin: "round",
            // Triangle pointing up
            polygon { points: "12,5 5,19 19,19" }
        }
    }
}

/// Style 6: Circle/Dot crosshair
#[component]
fn CrosshairCircle() -> Element {
    rsx! {
        svg {
            width: "{ICON_SIZE}",
            height: "{ICON_SIZE}",
            view_box: "0 0 24 24",
            fill: "none",
            stroke: "currentColor",
            stroke_width: "2",
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "6" }
        }
    }
}

/// Get the name for a crosshair style (for accessibility/tooltips)
pub fn crosshair_style_name(style: u16) -> &'static str {
    match style {
        1 => "Box",
        2 => "Cross",
        3 => "T-Bar",
        4 => "X",
        5 => "Triangle",
        6 => "Circle",
        _ => "Unknown",
    }
}
