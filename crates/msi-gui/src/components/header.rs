//! Header component

use dioxus::prelude::*;

/// Application header with title, monitor info, and refresh button
#[component]
pub fn Header(
    monitor_info: Option<String>,
    is_refreshing: bool,
    on_refresh: EventHandler<()>,
) -> Element {
    rsx! {
        header { class: "header",
            div { class: "header-left",
                h1 { "MSI Monitor Control" }
                p { class: "monitor-info",
                    {monitor_info.as_deref().unwrap_or("Not connected")}
                }
            }
            div { class: "header-right",
                if is_refreshing {
                    span { "Refreshing..." }
                } else {
                    button {
                        onclick: move |_| {
                            on_refresh.call(());
                        },
                        "Refresh All"
                    }
                }
            }
        }
    }
}
