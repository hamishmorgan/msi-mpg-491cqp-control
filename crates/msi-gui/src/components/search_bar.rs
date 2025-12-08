//! Search bar component

use dioxus::prelude::*;

/// Search input with clear button
#[component]
pub fn SearchBar(
    search_query: String,
    on_change: EventHandler<String>,
    on_clear: EventHandler<()>,
) -> Element {
    rsx! {
        div { class: "search",
            label { "Search:" }
            input {
                r#type: "text",
                placeholder: "Filter features...",
                value: "{search_query}",
                oninput: move |evt| {
                    on_change.call(evt.value());
                },
            }
            button {
                onclick: move |_| {
                    on_clear.call(());
                },
                "Clear"
            }
        }
    }
}
