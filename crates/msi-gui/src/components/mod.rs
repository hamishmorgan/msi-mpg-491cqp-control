//! UI Components

mod composite_group;
mod control_renderer;
mod crosshair_icons;
mod feature_icons;
mod feature_list;
mod feature_row;
mod header;
mod hue_picker;
mod search_bar;
mod sidebar;
mod sub_feature_row;

pub use composite_group::CompositeFeatureGroup;
pub use feature_list::render_feature_list;
pub use feature_row::FeatureRow;
pub use header::Header;
pub use hue_picker::HuePicker;
pub use search_bar::SearchBar;
pub use sidebar::Sidebar;

/// Get the CSS accent class for RGB color gain features
///
/// Returns "accent-red", "accent-green", "accent-blue", or empty string
pub fn get_color_accent(name: &str) -> &'static str {
    if name == "color_red" || name.ends_with("_red") {
        "accent-red"
    } else if name == "color_green" || name.ends_with("_green") {
        "accent-green"
    } else if name == "color_blue" || name.ends_with("_blue") {
        "accent-blue"
    } else {
        ""
    }
}
