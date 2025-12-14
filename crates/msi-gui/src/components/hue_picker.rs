//! Hue picker component for changing the accent color

use crate::icons::Palette;
use dioxus::prelude::*;

/// A color hue picker that appears as a button with popover slider
#[component]
pub fn HuePicker(hue: u16, on_change: EventHandler<u16>) -> Element {
    let mut show_popover = use_signal(|| false);

    rsx! {
        div { class: "hue-picker-container",
            button {
                class: "icon-btn hue-picker-toggle",
                title: "Change accent color",
                onclick: move |_| {
                    show_popover.set(!show_popover());
                },
                Palette { size: 18, stroke_width: 2 }
            }

            if *show_popover.read() {
                div { class: "hue-picker-popover",
                    label { "Accent Hue" }
                    input {
                        r#type: "range",
                        min: "0",
                        max: "360",
                        value: "{hue}",
                        class: "hue-slider",
                        oninput: move |evt| {
                            if let Ok(h) = evt.value().parse::<u16>() {
                                on_change.call(h);
                            }
                        },
                    }
                    span { class: "hue-value", "{hue}" }
                }
            }
        }
    }
}
