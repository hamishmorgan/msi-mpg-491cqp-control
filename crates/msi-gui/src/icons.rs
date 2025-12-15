//! Vendored Lucide icons - subset of https://github.com/RustForWeb/lucide
//!
//! Only includes the ~45 icons actually used by msi-gui to avoid compiling
//! thousands of unused icon components.

use dioxus::prelude::*;

/// Common icon props - simplified from lucide-dioxus
#[derive(Clone, PartialEq, Props)]
pub struct IconProps {
    #[props(default = 24)]
    pub size: usize,
    #[props(default = "currentColor".to_string())]
    pub color: String,
    #[props(default = "none".to_string())]
    pub fill: String,
    #[props(default = 2)]
    pub stroke_width: usize,
    pub class: Option<String>,
}

// =============================================================================
// Icon Components
// =============================================================================

#[component]
pub fn AlarmClock(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "13", r: "8" }
            path { d: "M12 9v4l2 2" }
            path { d: "M5 3 2 6" }
            path { d: "m22 6-3-3" }
            path { d: "M6.38 18.7 4 21" }
            path { d: "M17.64 18.67 20 21" }
        }
    }
}

#[component]
pub fn Battery(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M 22 14 L 22 10" }
            rect { x: "2", y: "6", width: "16", height: "12", rx: "2" }
        }
    }
}

#[component]
pub fn Cable(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M17 19a1 1 0 0 1-1-1v-2a2 2 0 0 1 2-2h2a2 2 0 0 1 2 2v2a1 1 0 0 1-1 1z" }
            path { d: "M17 21v-2" }
            path { d: "M19 14V6.5a1 1 0 0 0-7 0v11a1 1 0 0 1-7 0V10" }
            path { d: "M21 21v-2" }
            path { d: "M3 5V3" }
            path { d: "M4 10a2 2 0 0 1-2-2V6a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1v2a2 2 0 0 1-2 2z" }
            path { d: "M7 5V3" }
        }
    }
}

#[component]
pub fn CircleDot(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "10" }
            circle { cx: "12", cy: "12", r: "1" }
        }
    }
}

#[component]
pub fn Clock(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12 6v6l4 2" }
            circle { cx: "12", cy: "12", r: "10" }
        }
    }
}

#[component]
pub fn Contrast(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "10" }
            path { d: "M12 18a6 6 0 0 0 0-12v12z" }
        }
    }
}

#[component]
pub fn Cpu(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12 20v2" }
            path { d: "M12 2v2" }
            path { d: "M17 20v2" }
            path { d: "M17 2v2" }
            path { d: "M2 12h2" }
            path { d: "M2 17h2" }
            path { d: "M2 7h2" }
            path { d: "M20 12h2" }
            path { d: "M20 17h2" }
            path { d: "M20 7h2" }
            rect { x: "6", y: "6", width: "12", height: "12", rx: "2" }
            rect { x: "9", y: "9", width: "6", height: "6" }
        }
    }
}

#[component]
pub fn Crosshair(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "10" }
            line { x1: "22", x2: "18", y1: "12", y2: "12" }
            line { x1: "6", x2: "2", y1: "12", y2: "12" }
            line { x1: "12", x2: "12", y1: "6", y2: "2" }
            line { x1: "12", x2: "12", y1: "22", y2: "18" }
        }
    }
}

#[component]
pub fn Droplet(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12 22a7 7 0 0 0 7-7c0-2-1-3.9-3-5.5s-3.5-4-4-6.5c-.5 2.5-2 4.9-4 6.5C6 11.1 5 13 5 15a7 7 0 0 0 7 7z" }
        }
    }
}

#[component]
pub fn Eye(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M2.062 12.348a1 1 0 0 1 0-.696 10.75 10.75 0 0 1 19.876 0 1 1 0 0 1 0 .696 10.75 10.75 0 0 1-19.876 0" }
            circle { cx: "12", cy: "12", r: "3" }
        }
    }
}

#[component]
pub fn FileText(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M6 22a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h8a2.4 2.4 0 0 1 1.704.706l3.588 3.588A2.4 2.4 0 0 1 20 8v12a2 2 0 0 1-2 2z" }
            path { d: "M14 2v5a1 1 0 0 0 1 1h5" }
            path { d: "M10 9H8" }
            path { d: "M16 13H8" }
            path { d: "M16 17H8" }
        }
    }
}

#[component]
pub fn Focus(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "3" }
            path { d: "M3 7V5a2 2 0 0 1 2-2h2" }
            path { d: "M17 3h2a2 2 0 0 1 2 2v2" }
            path { d: "M21 17v2a2 2 0 0 1-2 2h-2" }
            path { d: "M7 21H5a2 2 0 0 1-2-2v-2" }
        }
    }
}

#[component]
pub fn Gamepad2(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            line { x1: "6", x2: "10", y1: "11", y2: "11" }
            line { x1: "8", x2: "8", y1: "9", y2: "13" }
            line { x1: "15", x2: "15.01", y1: "12", y2: "12" }
            line { x1: "18", x2: "18.01", y1: "10", y2: "10" }
            path { d: "M17.32 5H6.68a4 4 0 0 0-3.978 3.59c-.006.052-.01.101-.017.152C2.604 9.416 2 14.456 2 16a3 3 0 0 0 3 3c1 0 1.5-.5 2-1l1.414-1.414A2 2 0 0 1 9.828 16h4.344a2 2 0 0 1 1.414.586L17 18c.5.5 1 1 2 1a3 3 0 0 0 3-3c0-1.545-.604-6.584-.685-7.258-.007-.05-.011-.1-.017-.151A4 4 0 0 0 17.32 5z" }
        }
    }
}

#[component]
pub fn Gauge(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "m12 14 4-4" }
            path { d: "M3.34 19a10 10 0 1 1 17.32 0" }
        }
    }
}

#[component]
pub fn Image(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "18", height: "18", x: "3", y: "3", rx: "2", ry: "2" }
            circle { cx: "9", cy: "9", r: "2" }
            path { d: "m21 15-3.086-3.086a2 2 0 0 0-2.828 0L6 21" }
        }
    }
}

#[component]
pub fn Info(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "10" }
            path { d: "M12 16v-4" }
            path { d: "M12 8h.01" }
        }
    }
}

#[component]
pub fn Keyboard(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M10 8h.01" }
            path { d: "M12 12h.01" }
            path { d: "M14 8h.01" }
            path { d: "M16 12h.01" }
            path { d: "M18 8h.01" }
            path { d: "M6 8h.01" }
            path { d: "M7 16h10" }
            path { d: "M8 12h.01" }
            rect { width: "20", height: "16", x: "2", y: "4", rx: "2" }
        }
    }
}

#[component]
pub fn Layers(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12.83 2.18a2 2 0 0 0-1.66 0L2.6 6.08a1 1 0 0 0 0 1.83l8.58 3.91a2 2 0 0 0 1.66 0l8.58-3.9a1 1 0 0 0 0-1.83z" }
            path { d: "M2 12a1 1 0 0 0 .58.91l8.6 3.91a2 2 0 0 0 1.65 0l8.58-3.9A1 1 0 0 0 22 12" }
            path { d: "M2 17a1 1 0 0 0 .58.91l8.6 3.91a2 2 0 0 0 1.65 0l8.58-3.9A1 1 0 0 0 22 17" }
        }
    }
}

#[component]
pub fn LayoutGrid(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "7", height: "7", x: "3", y: "3", rx: "1" }
            rect { width: "7", height: "7", x: "14", y: "3", rx: "1" }
            rect { width: "7", height: "7", x: "14", y: "14", rx: "1" }
            rect { width: "7", height: "7", x: "3", y: "14", rx: "1" }
        }
    }
}

#[component]
pub fn Lightbulb(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M15 14c.2-1 .7-1.7 1.5-2.5 1-.9 1.5-2.2 1.5-3.5A6 6 0 0 0 6 8c0 1 .2 2.2 1.5 3.5.7.7 1.3 1.5 1.5 2.5" }
            path { d: "M9 18h6" }
            path { d: "M10 22h4" }
        }
    }
}

#[component]
pub fn Lock(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "18", height: "11", x: "3", y: "11", rx: "2", ry: "2" }
            path { d: "M7 11V7a5 5 0 0 1 10 0v4" }
        }
    }
}

#[component]
pub fn Maximize(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M8 3H5a2 2 0 0 0-2 2v3" }
            path { d: "M21 8V5a2 2 0 0 0-2-2h-3" }
            path { d: "M3 16v3a2 2 0 0 0 2 2h3" }
            path { d: "M16 21h3a2 2 0 0 0 2-2v-3" }
        }
    }
}

#[component]
pub fn Menu(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M4 5h16" }
            path { d: "M4 12h16" }
            path { d: "M4 19h16" }
        }
    }
}

#[component]
pub fn Monitor(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "20", height: "14", x: "2", y: "3", rx: "2" }
            line { x1: "8", x2: "16", y1: "21", y2: "21" }
            line { x1: "12", x2: "12", y1: "17", y2: "21" }
        }
    }
}

#[component]
pub fn MonitorCog(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12 17v4" }
            path { d: "m14.305 7.53.923-.382" }
            path { d: "m15.228 4.852-.923-.383" }
            path { d: "m16.852 3.228-.383-.924" }
            path { d: "m16.852 8.772-.383.923" }
            path { d: "m19.148 3.228.383-.924" }
            path { d: "m19.53 9.696-.382-.924" }
            path { d: "m20.772 4.852.924-.383" }
            path { d: "m20.772 7.148.924.383" }
            path { d: "M22 13v2a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h7" }
            path { d: "M8 21h8" }
            circle { cx: "18", cy: "6", r: "3" }
        }
    }
}

#[component]
pub fn Moon(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M20.985 12.486a9 9 0 1 1-9.473-9.472c.405-.022.617.46.402.803a6 6 0 0 0 8.268 8.268c.344-.215.825-.004.803.401" }
        }
    }
}

#[component]
pub fn Palette(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12 22a1 1 0 0 1 0-20 10 9 0 0 1 10 9 5 5 0 0 1-5 5h-2.25a1.75 1.75 0 0 0-1.4 2.8l.3.4a1.75 1.75 0 0 1-1.4 2.8z" }
            circle { cx: "13.5", cy: "6.5", r: ".5", fill: "currentColor" }
            circle { cx: "17", cy: "10", r: ".5", fill: "currentColor" }
            circle { cx: "8.5", cy: "7.5", r: ".5", fill: "currentColor" }
            circle { cx: "6.5", cy: "12", r: ".5", fill: "currentColor" }
        }
    }
}

#[component]
pub fn PanelBottom(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "18", height: "18", x: "3", y: "3", rx: "2" }
            path { d: "M3 15h18" }
        }
    }
}

#[component]
pub fn Power(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12 2v10" }
            path { d: "M18.4 6.6a9 9 0 1 1-12.77.04" }
        }
    }
}

#[component]
pub fn Ratio(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "12", height: "20", x: "6", y: "2", rx: "2" }
            rect { width: "20", height: "12", x: "2", y: "6", rx: "2" }
        }
    }
}

#[component]
pub fn RefreshCw(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M3 12a9 9 0 0 1 9-9 9.75 9.75 0 0 1 6.74 2.74L21 8" }
            path { d: "M21 3v5h-5" }
            path { d: "M21 12a9 9 0 0 1-9 9 9.75 9.75 0 0 1-6.74-2.74L3 16" }
            path { d: "M8 16H3v5" }
        }
    }
}

#[component]
pub fn RotateCcw(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8" }
            path { d: "M3 3v5h5" }
        }
    }
}

#[component]
pub fn Scan(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M3 7V5a2 2 0 0 1 2-2h2" }
            path { d: "M17 3h2a2 2 0 0 1 2 2v2" }
            path { d: "M21 17v2a2 2 0 0 1-2 2h-2" }
            path { d: "M7 21H5a2 2 0 0 1-2-2v-2" }
        }
    }
}

#[component]
pub fn Search(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "m21 21-4.34-4.34" }
            circle { cx: "11", cy: "11", r: "8" }
        }
    }
}

#[component]
pub fn Settings(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M9.671 4.136a2.34 2.34 0 0 1 4.659 0 2.34 2.34 0 0 0 3.319 1.915 2.34 2.34 0 0 1 2.33 4.033 2.34 2.34 0 0 0 0 3.831 2.34 2.34 0 0 1-2.33 4.033 2.34 2.34 0 0 0-3.319 1.915 2.34 2.34 0 0 1-4.659 0 2.34 2.34 0 0 0-3.32-1.915 2.34 2.34 0 0 1-2.33-4.033 2.34 2.34 0 0 0 0-3.831A2.34 2.34 0 0 1 6.35 6.051a2.34 2.34 0 0 0 3.319-1.915" }
            circle { cx: "12", cy: "12", r: "3" }
        }
    }
}

#[component]
pub fn Shield(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M20 13c0 5-3.5 7.5-7.66 8.95a1 1 0 0 1-.67-.01C7.5 20.5 4 18 4 13V6a1 1 0 0 1 1-1c2 0 4.5-1.2 6.24-2.72a1.17 1.17 0 0 1 1.52 0C14.51 3.81 17 5 19 5a1 1 0 0 1 1 1z" }
        }
    }
}

#[component]
pub fn SlidersHorizontal(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M10 5H3" }
            path { d: "M12 19H3" }
            path { d: "M14 3v4" }
            path { d: "M16 17v4" }
            path { d: "M21 12h-9" }
            path { d: "M21 19h-5" }
            path { d: "M21 5h-7" }
            path { d: "M8 10v4" }
            path { d: "M8 12H3" }
        }
    }
}

#[component]
pub fn Sparkles(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M11.017 2.814a1 1 0 0 1 1.966 0l1.051 5.558a2 2 0 0 0 1.594 1.594l5.558 1.051a1 1 0 0 1 0 1.966l-5.558 1.051a2 2 0 0 0-1.594 1.594l-1.051 5.558a1 1 0 0 1-1.966 0l-1.051-5.558a2 2 0 0 0-1.594-1.594l-5.558-1.051a1 1 0 0 1 0-1.966l5.558-1.051a2 2 0 0 0 1.594-1.594z" }
            path { d: "M20 2v4" }
            path { d: "M22 4h-4" }
            circle { cx: "4", cy: "20", r: "2" }
        }
    }
}

#[component]
pub fn Speaker(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            rect { width: "16", height: "20", x: "4", y: "2", rx: "2" }
            path { d: "M12 6h.01" }
            circle { cx: "12", cy: "14", r: "4" }
            path { d: "M12 14h.01" }
        }
    }
}

#[component]
pub fn Split(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M16 3h5v5" }
            path { d: "M8 3H3v5" }
            path { d: "M12 22v-8.3a4 4 0 0 0-1.172-2.872L3 3" }
            path { d: "m15 9 6-6" }
        }
    }
}

#[component]
pub fn Sun(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "12", cy: "12", r: "4" }
            path { d: "M12 2v2" }
            path { d: "M12 20v2" }
            path { d: "m4.93 4.93 1.41 1.41" }
            path { d: "m17.66 17.66 1.41 1.41" }
            path { d: "M2 12h2" }
            path { d: "M20 12h2" }
            path { d: "m6.34 17.66-1.41 1.41" }
            path { d: "m19.07 4.93-1.41 1.41" }
        }
    }
}

#[component]
pub fn Thermometer(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M14 4v10.54a4 4 0 1 1-4 0V4a2 2 0 0 1 4 0Z" }
        }
    }
}

#[component]
pub fn Timer(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            line { x1: "10", x2: "14", y1: "2", y2: "2" }
            line { x1: "12", x2: "15", y1: "14", y2: "11" }
            circle { cx: "12", cy: "14", r: "8" }
        }
    }
}

#[component]
pub fn Volume2(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M11 4.702a.705.705 0 0 0-1.203-.498L6.413 7.587A1.4 1.4 0 0 1 5.416 8H3a1 1 0 0 0-1 1v6a1 1 0 0 0 1 1h2.416a1.4 1.4 0 0 1 .997.413l3.383 3.384A.705.705 0 0 0 11 19.298z" }
            path { d: "M16 9a5 5 0 0 1 0 6" }
            path { d: "M19.364 18.364a9 9 0 0 0 0-12.728" }
        }
    }
}

#[component]
pub fn Wind(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M12.8 19.6A2 2 0 1 0 14 16H2" }
            path { d: "M17.5 8a2.5 2.5 0 1 1 2 4H2" }
            path { d: "M9.8 4.4A2 2 0 1 1 11 8H2" }
        }
    }
}

#[component]
pub fn Zap(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            path { d: "M4 14a1 1 0 0 1-.78-1.63l9.9-10.2a.5.5 0 0 1 .86.46l-1.92 6.02A1 1 0 0 0 13 10h7a1 1 0 0 1 .78 1.63l-9.9 10.2a.5.5 0 0 1-.86-.46l1.92-6.02A1 1 0 0 0 11 14z" }
        }
    }
}

#[component]
pub fn ZoomIn(props: IconProps) -> Element {
    rsx! {
        svg {
            xmlns: "http://www.w3.org/2000/svg",
            class: props.class,
            width: props.size,
            height: props.size,
            view_box: "0 0 24 24",
            fill: "{props.fill}",
            stroke: "{props.color}",
            stroke_width: props.stroke_width,
            stroke_linecap: "round",
            stroke_linejoin: "round",
            circle { cx: "11", cy: "11", r: "8" }
            line { x1: "21", x2: "16.65", y1: "21", y2: "16.65" }
            line { x1: "11", x2: "11", y1: "8", y2: "14" }
            line { x1: "8", x2: "14", y1: "11", y2: "11" }
        }
    }
}
