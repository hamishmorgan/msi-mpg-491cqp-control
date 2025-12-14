//! Header component

use super::HuePicker;
use crate::icons::{MonitorCog, Moon, RefreshCw, Sun};
use dioxus::prelude::*;

/// Application header with title, monitor info, and refresh button
#[component]
pub fn Header(
    monitor_info: Option<String>,
    is_refreshing: bool,
    hue_primary: u16,
    is_dark: bool,
    on_refresh: EventHandler<()>,
    on_hue_change: EventHandler<u16>,
    on_dark_mode_toggle: EventHandler<()>,
) -> Element {
    let reload_class = if is_refreshing {
        "icon-btn header-reload loading"
    } else {
        "icon-btn header-reload"
    };

    rsx! {
        header { class: "header",
            div { class: "header-left",
                h1 { class: "app-title",
                    MonitorCog { size: 28, stroke_width: 2 }
                    span { "MSI Monitor Control" }
                }
                p { class: "monitor-info",
                    {monitor_info.as_deref().unwrap_or("Not connected")}
                }
            }
            div { class: "header-right",
                HuePicker {
                    hue: hue_primary,
                    on_change: on_hue_change,
                }

                button {
                    class: "icon-btn theme-toggle",
                    title: if is_dark { "Switch to light mode" } else { "Switch to dark mode" },
                    onclick: move |_| {
                        on_dark_mode_toggle.call(());
                    },
                    if is_dark {
                        Sun { size: 18, stroke_width: 2 }
                    } else {
                        Moon { size: 18, stroke_width: 2 }
                    }
                }

                button {
                    class: "{reload_class}",
                    disabled: is_refreshing,
                    title: if is_refreshing { "Refreshing all features..." } else { "Refresh all features" },
                    onclick: move |_| {
                        if !is_refreshing {
                            on_refresh.call(());
                        }
                    },
                    RefreshCw { size: 20, stroke_width: 2 }
                }
            }
        }
    }
}
