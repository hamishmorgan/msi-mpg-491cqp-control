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

    let all_selected = selected_category.is_none();

    rsx! {
        aside {
            class: "sidebar",
            role: "navigation",
            aria_label: "Feature categories",
            h3 { "Categories" }
            button {
                class: if all_selected { "selected" } else { "" },
                aria_current: if all_selected { "page" } else { "false" },
                onclick: move |_| {
                    on_select.call(None);
                },
                LayoutGrid {}
                span { "All Features" }
            }
            for category in categories {
                {
                    let is_selected = selected_category == Some(*category);
                    let key = category.as_str();
                    rsx! {
                        button {
                            key: "{key}",
                            class: if is_selected { "selected" } else { "" },
                            aria_current: if is_selected { "page" } else { "false" },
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
