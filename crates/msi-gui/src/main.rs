//! MSI Monitor Control GUI - Dioxus version

mod app;
mod components;
mod config;
mod controls;
mod icons;
mod io_thread;
mod polling;
mod rendering;
mod state;

use app::App;

fn main() {
    msi_core::logging::init_file_logging();
    dioxus::LaunchBuilder::desktop()
        .with_cfg(
            dioxus::desktop::Config::new().with_window(
                dioxus::desktop::WindowBuilder::new()
                    .with_title("MSI Monitor Control")
                    .with_inner_size(dioxus::desktop::LogicalSize::new(1024, 768))
                    .with_visible(false), // Start hidden to prevent white flash
            ),
        )
        .launch(App);
}
