//! MSI Monitor Control CLI

use clap::{Parser, Subcommand};
use msi_core::Result;
use msi_core::catalog::Catalog;
use msi_core::device::DeviceIndex;

mod commands;
mod output;

use commands::*;

#[derive(Parser)]
#[command(name = "msi-cli")]
#[command(about = "Control MSI monitors via USB HID")]
#[command(version)]
struct Cli {
    /// Monitor index (0-based, default: 0)
    #[arg(short, long, global = true, default_value = "0")]
    device: usize,

    /// Verbose logging (-v, -vv, -vvv)
    #[arg(short, long, global = true, action = clap::ArgAction::Count)]
    verbose: u8,

    /// Output in JSON format
    #[arg(long, global = true)]
    json: bool,

    /// Disable color output
    #[arg(long, global = true)]
    no_color: bool,

    #[command(subcommand)]
    command: Command,
}

#[derive(Subcommand)]
enum Command {
    /// List detected monitors
    #[command(alias = "ls")]
    List,

    /// Show monitor information
    Info,

    #[command(arg_required_else_help = true)]
    #[command(about = "Get feature value\n\n\
        Readable features:\n  \
        brightness, contrast, sharpness, color_temperature, color_red, color_green, color_blue,\n  \
        gaming_mode, black_equalizer, fps_counter, motion_blur_free,\n  \
        kvm_mode, audio_select, audio_volume, mystic_light,\n  \
        power_status, fw_version, cur_mode, refresh_rate, freesync_status, hdr_status, uart_version\n\n\
        Use 'features' command for full details with constraints and descriptions.")]
    Get {
        /// Feature name
        feature: String,
    },

    #[command(arg_required_else_help = true)]
    #[command(about = "Set feature value\n\n\
        Writable features:\n  \
        brightness, contrast, sharpness, color_temperature, color_red, color_green, color_blue,\n  \
        gaming_mode, black_equalizer, fps_counter, motion_blur_free,\n  \
        kvm_mode, audio_select, audio_volume, mystic_light\n\n\
        Examples:\n  \
        msi-cli set brightness 75\n  \
        msi-cli set brightness 75%\n  \
        msi-cli set fps_counter on\n  \
        msi-cli set kvm_mode 1\n\n\
        Use 'features' command for full details with valid values and ranges.")]
    Set {
        /// Feature name
        feature: String,
        /// Value to set
        value: String,
    },

    /// List available features
    #[command(alias = "ls-features")]
    Features {
        /// Filter by category
        #[arg(short, long)]
        category: Option<String>,

        /// Show only writable features
        #[arg(short = 'w', long)]
        writable: bool,

        /// Show only readable (read-only) features
        #[arg(short = 'r', long)]
        readable: bool,
    },

    /// ⚠️  DANGER: Read raw feature code and show byte response
    ///
    /// This reads an arbitrary feature code and returns the raw response
    /// bytes. Non-printable characters are shown as hex escapes (e.g., \x0d).
    ///
    /// WARNING: Reading unknown feature codes may have unexpected side effects.
    /// Use only for debugging and testing.
    ///
    /// Example:
    ///   msi-cli dangerously-read-raw-feature 0x2A0
    ///   msi-cli dangerously-read-raw-feature 0x8E0 --compact
    ///   msi-cli dangerously-read-raw-feature '0x2??' --compact --timeout 100
    ///   msi-cli dangerously-read-raw-feature 0x1000..0xFFFF --compact --timeout 100
    #[command(name = "dangerously-read-raw-feature")]
    DangerouslyReadRawFeature {
        /// Feature code in hex (e.g., 0x2A0) or decimal (e.g., 672)
        /// Supports wildcards: 0x14? scans 0x140-0x14F
        /// Supports ranges: 0x1000..0xFFFF scans inclusive range
        code: String,

        /// Compact single-line output (useful for scanning)
        #[arg(long)]
        compact: bool,

        /// Read timeout in milliseconds (default: 1000)
        #[arg(long, default_value = "1000")]
        timeout: u32,

        /// Show error responses (protocol errors like "56"). Hidden by default.
        #[arg(long)]
        show_errors: bool,
    },

    /// Dump HID report descriptor and debug information
    ///
    /// Shows low-level HID protocol details:
    /// - Report descriptor (defines report structure)
    /// - Feature reports (Control endpoint)
    /// - Device capabilities
    #[command(name = "hid-debug")]
    HidDebug,
}

fn main() -> Result<()> {
    let cli = Cli::parse();

    // Setup logging
    let log_level = match cli.verbose {
        0 => "warn",
        1 => "info",
        2 => "debug",
        _ => "trace",
    };
    msi_core::logging::init_logging_with_default(log_level);

    // Create catalog once, pass to all commands
    let catalog = Catalog::new();
    let device_index = DeviceIndex::new(cli.device);
    let json = cli.json;
    let no_color = cli.no_color;

    match cli.command {
        Command::List => cmd_list(&catalog, json),
        Command::Info => cmd_info(&catalog, device_index, json),
        Command::Get { feature } => cmd_get(&catalog, device_index, &feature, json),
        Command::Set { feature, value } => cmd_set(&catalog, device_index, &feature, &value),
        Command::Features {
            category,
            writable,
            readable,
        } => cmd_features(
            &catalog,
            device_index,
            category,
            writable,
            readable,
            no_color,
            json,
        ),
        Command::DangerouslyReadRawFeature {
            code,
            compact,
            timeout,
            show_errors,
        } => cmd_dangerous_raw_read(
            &catalog,
            device_index,
            &code,
            json,
            compact,
            timeout,
            show_errors,
        ),
        Command::HidDebug => cmd_hid_debug(&catalog, device_index),
    }
}
