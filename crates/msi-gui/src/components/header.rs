//! Header component

use super::HuePicker;
use crate::icons::{MonitorCog, RefreshCw};
use dioxus::prelude::*;

/// Application header with title, monitor info, and refresh button
#[component]
pub fn Header(
    monitor_info: Option<String>,
    is_refreshing: bool,
    hue_primary: u16,
    on_refresh: EventHandler<()>,
    on_hue_change: EventHandler<u16>,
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
