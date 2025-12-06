//! MSI Monitor Control CLI

use clap::{Parser, Subcommand};
use msi_core::features::{Category, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;

#[derive(Parser)]
#[command(name = "msi-monitor")]
#[command(about = "Control MSI monitors via USB HID")]
#[command(version)]
struct Cli {
    /// Monitor index (0-based, default: 0)
    #[arg(short, long, global = true, default_value = "0")]
    device: usize,

    /// Verbose logging (-v, -vv, -vvv)
    #[arg(short, long, global = true, action = clap::ArgAction::Count)]
    verbose: u8,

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
        model_id, fw_version, cur_mode, refresh_rate, freesync_status, hdr_status, uart_version\n\n\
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
        msi-monitor set brightness 75\n  \
        msi-monitor set brightness 75%\n  \
        msi-monitor set fps_counter on\n  \
        msi-monitor set kvm_mode 1\n\n\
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
    },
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

    tracing_subscriber::fmt()
        .with_env_filter(tracing_subscriber::EnvFilter::new(log_level))
        .with_target(false)
        .with_thread_ids(false)
        .with_thread_names(false)
        .init();

    let device_index = DeviceIndex::new(cli.device);

    match cli.command {
        Command::List => cmd_list(),
        Command::Info => cmd_info(device_index),
        Command::Get { feature } => cmd_get(device_index, &feature),
        Command::Set { feature, value } => cmd_set(device_index, &feature, &value),
        Command::Features { category } => cmd_features(category),
    }
}

fn cmd_list() -> Result<()> {
    use msi_core::device::HidDevice;

    println!("Detected MSI monitors:");

    let devices = HidDevice::enumerate()?;

    for (i, device_info) in devices.iter().enumerate() {
        let manufacturer = device_info.manufacturer_string().unwrap_or("Unknown");
        let product = device_info.product_string().unwrap_or("Unknown");
        let serial = device_info.serial_number().unwrap_or("");

        print!(
            "  [{}] {} {} (VID:{:04x} PID:{:04x})",
            i, manufacturer, product, device_info.vendor_id(), device_info.product_id()
        );

        // Try to get model name by querying the device
        if let Ok(monitor) = Monitor::open(DeviceIndex::new(i)) {
            print!(" - {}", monitor.config().name);
        }

        println!(" S/N:{}", serial);
    }

    Ok(())
}

fn cmd_info(device_index: DeviceIndex) -> Result<()> {
    let monitor = Monitor::open(device_index)?;
    let info = monitor.info();

    println!("Monitor Information:");
    println!("  Device: {}", info);
    println!("  Model: {} ({})", monitor.config().name, info.model_id);
    println!("  Firmware: {}", info.firmware_version);
    println!("  UART: {}", info.uart_version);
    println!("  Serial: {}", info.serial_number);

    Ok(())
}

fn cmd_get(device_index: DeviceIndex, feature_name: &str) -> Result<()> {
    let monitor = Monitor::open(device_index)?;

    // Get feature info from registry
    let feature = FEATURE_REGISTRY
        .get_by_name(feature_name)
        .ok_or_else(|| {
            msi_core::MonitorError::ParseError(format!("Unknown feature: {}", feature_name))
        })?;

    // Try to get as integer first
    match monitor.get_feature(feature.code) {
        Ok(value) => {
            // Try to get enum name if applicable
            if let Some(name) = feature.constraint.enum_name(value) {
                println!("{} = {} ({})", feature_name, value, name);
            } else {
                println!("{} = {}", feature_name, value);
            }
        }
        Err(msi_core::MonitorError::ProtocolError(ref msg)) if msg.contains("non-numeric value") => {
            // Extract string value from error message
            if let Some(start) = msg.find(": ") {
                let string_value = &msg[start + 2..];
                println!("{} = {}", feature_name, string_value);
            } else {
                return Err(msi_core::MonitorError::ProtocolError(msg.clone()));
            }
        }
        Err(e) => return Err(e),
    }

    Ok(())
}

fn cmd_set(device_index: DeviceIndex, feature_name: &str, value_str: &str) -> Result<()> {
    let monitor = Monitor::open(device_index)?;

    // Use smart string parsing
    monitor.set_from_string(feature_name, value_str)?;

    println!("Set {} to {}", feature_name, value_str);

    Ok(())
}

fn cmd_features(category_filter: Option<String>) -> Result<()> {
    let features = if let Some(cat_str) = category_filter {
        let category = match cat_str.to_lowercase().as_str() {
            "display" => Category::Display,
            "gaming" => Category::Gaming,
            "kvm" => Category::KVM,
            "audio" => Category::Audio,
            "rgb" => Category::RGB,
            "oled" => Category::OLED,
            "power" => Category::Power,
            "system" => Category::System,
            _ => {
                return Err(msi_core::MonitorError::ParseError(format!(
                    "Unknown category: {}",
                    cat_str
                )))
            }
        };
        FEATURE_REGISTRY.by_category(category)
    } else {
        FEATURE_REGISTRY.all().iter().collect()
    };

    if features.is_empty() {
        println!("No features found");
        return Ok(());
    }

    // Try to open monitor to get current values
    let monitor = Monitor::open(DeviceIndex::new(0)).ok();

    // Print table header
    println!("{:<20} {:<12} {:<35} {}",
        "FEATURE", "CURRENT", "VALID VALUES", "DESCRIPTION");
    println!("{}", "-".repeat(95));

    let mut current_category = None;
    let first_category = features.first().map(|f| f.category);

    for feature in &features {
        // Print category separator
        if current_category != Some(feature.category) {
            current_category = Some(feature.category);
            if current_category != first_category {
                println!();
            }
        }

        // Get current value
        let current_val = if let Some(ref mon) = monitor {
            match mon.get_feature(feature.code) {
                Ok(val) => {
                    // Try to get enum name if applicable
                    if let Some(name) = feature.constraint.enum_name(val) {
                        format!("{} ({})", val, name)
                    } else {
                        format!("{}", val)
                    }
                }
                Err(e) => {
                    // Show specific reason for N/A
                    use msi_core::MonitorError;
                    match e {
                        MonitorError::UnsupportedFeature(_) => "N/A (not supported)".to_string(),
                        MonitorError::DeviceDisconnected => "N/A (device disconnected)".to_string(),
                        MonitorError::CommandRejected { .. } => "N/A (read rejected)".to_string(),
                        _ => "N/A (read error)".to_string(),
                    }
                }
            }
        } else {
            "N/A".to_string()
        };

        // Format constraint info
        let constraint_str = match &feature.constraint {
            msi_core::features::Constraint::Range { min, max } => {
                format!("{}..{}", min, max)
            }
            msi_core::features::Constraint::Enum { values, names } => {
                let pairs: Vec<String> = values.iter().zip(names.iter())
                    .map(|(v, n)| format!("{}={}", v, n))
                    .collect();
                pairs.join(", ")
            }
            msi_core::features::Constraint::Boolean => {
                "0=off, 1=on".to_string()
            }
            msi_core::features::Constraint::Any => {
                if feature.read_only { "(read-only)".to_string() } else { "any".to_string() }
            }
        };

        // Truncate long constraint strings
        let constraint_display = if constraint_str.len() > 35 {
            format!("{}...", &constraint_str[..32])
        } else {
            constraint_str
        };

        println!("{:<20} {:<12} {:<35} {}",
            feature.name, current_val, constraint_display, feature.description);
    }

    Ok(())
}
