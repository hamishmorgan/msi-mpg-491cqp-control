//! Sidebar component for category filtering

use dioxus::prelude::*;
use lucide_dioxus::{
    Cable, Gamepad2, Keyboard, LayoutGrid, Menu, Monitor, Palette, Settings, Sun, Volume2, Zap,
};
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
                LayoutGrid { size: 16, stroke_width: 2 }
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
    let size = 16;
    let stroke_width = 2;

    match category {
        Category::Display => rsx! { Monitor { size, stroke_width } },
        Category::Input => rsx! { Cable { size, stroke_width } },
        Category::Gaming => rsx! { Gamepad2 { size, stroke_width } },
        Category::KVM => rsx! { Keyboard { size, stroke_width } },
        Category::RGB => rsx! { Palette { size, stroke_width } },
        Category::OLED => rsx! { Sun { size, stroke_width } },
        Category::Audio => rsx! { Volume2 { size, stroke_width } },
        Category::Power => rsx! { Zap { size, stroke_width } },
        Category::OSD => rsx! { Menu { size, stroke_width } },
        Category::System => rsx! { Settings { size, stroke_width } },
    }
}
