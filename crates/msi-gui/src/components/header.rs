//! Header component

use dioxus::prelude::*;
use lucide_dioxus::{MonitorCog, RefreshCw};

/// Application header with title, monitor info, and refresh button
#[component]
pub fn Header(
    monitor_info: Option<String>,
    is_refreshing: bool,
    on_refresh: EventHandler<()>,
) -> Element {
    let reload_class = if is_refreshing {
        "reload-btn header-reload loading"
    } else {
        "reload-btn header-reload"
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
