//! Sidebar component for category filtering

use crate::icons::{
    Cable, Gamepad2, Keyboard, LayoutGrid, Menu, Monitor, Palette, Settings, Sun, Volume2, Zap,
};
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
                LayoutGrid {}
                span { "All Features" }
            }
            for category in categories {
                button {
                    class: if selected_category == Some(*category) { "selected" } else { "" },
                    onclick: move |_| {
                        on_select.call(Some(*category));
                    },
                    {category_icon(*category)}
                    span { {category.as_str()} }
                }
            }
        }
    }
}

/// Render the appropriate icon for a category
pub fn category_icon(category: Category) -> Element {
    match category {
        Category::Display => rsx! { Monitor {} },
        Category::Input => rsx! { Cable {} },
        Category::Gaming => rsx! { Gamepad2 {} },
        Category::KVM => rsx! { Keyboard {} },
        Category::RGB => rsx! { Palette {} },
        Category::OLED => rsx! { Sun {} },
        Category::Audio => rsx! { Volume2 {} },
        Category::Power => rsx! { Zap {} },
        Category::OSD => rsx! { Menu {} },
        Category::System => rsx! { Settings {} },
    }
}
