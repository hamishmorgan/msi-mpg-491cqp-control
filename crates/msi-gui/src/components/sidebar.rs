//! Sidebar component for category filtering

use dioxus::prelude::*;
use msi_core::features::Category;

/// Sidebar with category filter buttons
#[component]
pub fn Sidebar(
    selected_category: Option<Category>,
    on_select: EventHandler<Option<Category>>,
) -> Element {
    let categories = Category::all();

    rsx! {
        aside { class: "sidebar",
            h3 { "Categories" }
            button {
                class: if selected_category.is_none() { "selected" } else { "" },
                onclick: move |_| {
                    on_select.call(None);
                },
                "All Features"
            }
            for category in categories {
                button {
                    class: if selected_category == Some(*category) { "selected" } else { "" },
                    onclick: move |_| {
                        on_select.call(Some(*category));
                    },
                    {category.as_str()}
                }
            }
        }
    }
}
