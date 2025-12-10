//! MSI Monitor Control CLI

use clap::{Parser, Subcommand};
use msi_core::Result;
use msi_core::features::{Category, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;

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
    ///   msi-cli dangerously-read-raw-feature 0x8E0
    #[command(name = "dangerously-read-raw-feature")]
    DangerouslyReadRawFeature {
        /// Feature code in hex (e.g., 0x2A0) or decimal (e.g., 672)
        code: String,
    },
}

fn output_features_json(features: &[&msi_core::features::Feature]) -> Result<()> {
    use serde_json::json;

    let monitor = Monitor::open(DeviceIndex::new(0)).ok();

    let features_json: Vec<serde_json::Value> = features
        .iter()
        .map(|feature| {
            let current_value = if let Some(ref mon) = monitor {
                mon.get_feature(feature.code).ok()
            } else {
                None
            };

            json!({
                "name": feature.name,
                "display_name": feature.display_name,
                "code": format!("{}", feature.code),
                "category": feature.category.as_str(),
                "description": feature.description,
                "read_only": feature.read_only,
                "current_value": current_value,
                "constraint": match &feature.constraint {
                    msi_core::features::Constraint::Range { min, max } => {
                        json!({"type": "range", "min": min, "max": max})
                    }
                    msi_core::features::Constraint::Boolean => {
                        json!({"type": "boolean"})
                    }
                    msi_core::features::Constraint::Enum { values, names } => {
                        json!({"type": "enum", "values": values, "names": names})
                    }
                    msi_core::features::Constraint::EnumWithDisabled { values, names, disabled_indices } => {
                        json!({"type": "enum", "values": values, "names": names, "disabled_indices": disabled_indices})
                    }
                    msi_core::features::Constraint::Any => {
                        json!({"type": "any"})
                    }
                }
            })
        })
        .collect();

    let json_str = serde_json::to_string_pretty(&features_json)
        .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
    println!("{}", json_str);
    Ok(())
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

    let device_index = DeviceIndex::new(cli.device);
    let json = cli.json;
    let no_color = cli.no_color;

    match cli.command {
        Command::List => cmd_list(json),
        Command::Info => cmd_info(device_index, json),
        Command::Get { feature } => cmd_get(device_index, &feature, json),
        Command::Set { feature, value } => cmd_set(device_index, &feature, &value),
        Command::Features {
            category,
            writable,
            readable,
        } => cmd_features(category, writable, readable, no_color, json),
        Command::DangerouslyReadRawFeature { code } => {
            cmd_dangerous_raw_read(device_index, &code, json)
        }
    }
}

fn cmd_list(json: bool) -> Result<()> {
    use msi_core::device::HidDevice;

    let devices = HidDevice::enumerate()?;

    if json {
        use serde_json::json;
        let devices_json: Vec<_> = devices
            .iter()
            .enumerate()
            .map(|(i, device_info)| {
                let mut dev_json = json!({
                    "index": i,
                    "manufacturer": device_info.manufacturer_string().unwrap_or("Unknown"),
                    "product": device_info.product_string().unwrap_or("Unknown"),
                    "vendor_id": format!("{:04x}", device_info.vendor_id()),
                    "product_id": format!("{:04x}", device_info.product_id()),
                    "serial": device_info.serial_number().unwrap_or(""),
                });

                // Try to get model name
                if let Ok(monitor) = Monitor::open(DeviceIndex::new(i))
                    && let Some(obj) = dev_json.as_object_mut()
                {
                    obj.insert("model".to_string(), json!(monitor.config().name));
                }
                dev_json
            })
            .collect();

        let json_str = serde_json::to_string_pretty(&devices_json)
            .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
        println!("{}", json_str);
    } else {
        println!("Detected MSI monitors:");

        for (i, device_info) in devices.iter().enumerate() {
            let manufacturer = device_info.manufacturer_string().unwrap_or("Unknown");
            let product = device_info.product_string().unwrap_or("Unknown");
            let serial = device_info.serial_number().unwrap_or("");

            print!(
                "  [{}] {} {} (VID:{:04x} PID:{:04x})",
                i,
                manufacturer,
                product,
                device_info.vendor_id(),
                device_info.product_id()
            );

            // Try to get model name by querying the device
            if let Ok(monitor) = Monitor::open(DeviceIndex::new(i)) {
                print!(" - {}", monitor.config().name);
            }

            println!(" S/N:{}", serial);
        }
    }

    Ok(())
}

fn cmd_info(device_index: DeviceIndex, json: bool) -> Result<()> {
    let monitor = Monitor::open(device_index)?;
    let info = monitor.info();

    if json {
        use serde_json::json;
        let info_json = json!({
            "device": format!("{}", info),
            "model_name": monitor.config().name,
            "model_id": format!("{}", info.model_id),
            "firmware_version": format!("{}", info.firmware_version),
            "uart_version": info.uart_version,
            "serial_number": format!("{}", info.serial_number),
        });
        let json_str = serde_json::to_string_pretty(&info_json)
            .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
        println!("{}", json_str);
    } else {
        println!("Monitor Information:");
        println!("  Device: {}", info);
        println!("  Model: {} ({})", monitor.config().name, info.model_id);
        println!("  Firmware: {}", info.firmware_version);
        println!("  UART: {}", info.uart_version);
        println!("  Serial: {}", info.serial_number);
    }

    Ok(())
}

fn cmd_get(device_index: DeviceIndex, feature_name: &str, json: bool) -> Result<()> {
    let monitor = Monitor::open(device_index)?;

    // Get feature info from registry
    let feature = FEATURE_REGISTRY.get_by_name(feature_name).ok_or_else(|| {
        msi_core::MonitorError::ParseError(format!("Unknown feature: {}", feature_name))
    })?;

    // Try to get as integer first
    match monitor.get_feature(feature.code) {
        Ok(value) => {
            if json {
                use serde_json::json;
                let value_json = json!({
                    "feature": feature_name,
                    "value": value,
                    "value_name": feature.constraint.enum_name(value),
                });
                let json_str = serde_json::to_string_pretty(&value_json)
                    .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
                println!("{}", json_str);
            } else {
                // Try to get enum name if applicable
                if let Some(name) = feature.constraint.enum_name(value) {
                    println!("{} = {} ({})", feature_name, value, name);
                } else {
                    println!("{} = {}", feature_name, value);
                }
            }
        }
        Err(msi_core::MonitorError::ProtocolError(ref msg))
            if msg.contains("non-numeric value") =>
        {
            // Extract string value from error message
            if let Some(start) = msg.find(": ") {
                let string_value = &msg[start + 2..];
                if json {
                    use serde_json::json;
                    let value_json = json!({
                        "feature": feature_name,
                        "value": string_value,
                    });
                    let json_str = serde_json::to_string_pretty(&value_json)
                        .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
                    println!("{}", json_str);
                } else {
                    println!("{} = {}", feature_name, string_value);
                }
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

    tracing::info!("Set {} to {}", feature_name, value_str);

    Ok(())
}

fn cmd_features(
    category_filter: Option<String>,
    writable_only: bool,
    readable_only: bool,
    no_color: bool,
    json_output: bool,
) -> Result<()> {
    let mut features = if let Some(cat_str) = category_filter {
        let category = match cat_str.to_lowercase().as_str() {
            "display" => Category::Display,
            "input" => Category::Input,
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
                )));
            }
        };
        FEATURE_REGISTRY.by_category(category)
    } else {
        FEATURE_REGISTRY.all().iter().collect()
    };

    // Filter by read/write status
    if writable_only && readable_only {
        return Err(msi_core::MonitorError::ParseError(
            "Cannot specify both --writable and --readable".to_string(),
        ));
    }
    if writable_only {
        features.retain(|f| !f.read_only);
    }
    if readable_only {
        features.retain(|f| f.read_only);
    }

    if features.is_empty() {
        println!("No features found");
        return Ok(());
    }

    // Handle JSON output
    if json_output {
        return output_features_json(&features);
    }

    use comfy_table::{Attribute, Cell, Color, ContentArrangement, Table, TableComponent};

    // Try to open monitor to get current values
    let monitor = Monitor::open(DeviceIndex::new(0)).ok();

    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);

    // Create minimal style: no vertical lines, only header separator
    table.load_preset(comfy_table::presets::NOTHING);
    table.set_style(TableComponent::HeaderLines, '─');

    table.set_header(vec![
        Cell::new("Feature").add_attribute(Attribute::Bold),
        Cell::new("Current").add_attribute(Attribute::Bold),
        Cell::new("Valid Values").add_attribute(Attribute::Bold),
        Cell::new("Description").add_attribute(Attribute::Bold),
    ]);

    let mut current_category = None;
    let mut processed_groups = std::collections::HashSet::new();

    for feature in &features {
        // Add category separator row
        if current_category != Some(feature.category) {
            current_category = Some(feature.category);
            if table.row_iter().count() > 0 {
                table.add_row(vec!["", "", "", ""]);
            }
        }

        // Check if this feature belongs to a group with sub-features
        if let Some(group_id) = feature.group {
            // Skip if we already processed this group
            if processed_groups.contains(&group_id) {
                continue;
            }
            processed_groups.insert(group_id);

            // Get the group from registry
            if let Some(group) = msi_core::features::FEATURE_GROUPS.get(&group_id)
                && !group.sub_features.is_empty()
            {
                // This is a composite feature group - show sub-features instead
                display_composite_group(&mut table, group, monitor.as_ref(), no_color);
                continue;
            }
        }

        // Get current value with color coding
        let (current_val, value_color) = if let Some(ref mon) = monitor {
            match mon.get_feature(feature.code) {
                Ok(val) => {
                    // Try to get enum name if applicable
                    let text = if let Some(name) = feature.constraint.enum_name(val) {
                        format!("{} ({})", val, name)
                    } else {
                        format!("{}", val)
                    };
                    // Green for successfully read values
                    (text, Some(Color::Green))
                }
                Err(e) => {
                    // Show specific reason for N/A with yellow/dim colors
                    use msi_core::MonitorError;
                    match e {
                        MonitorError::UnsupportedFeature(_) => {
                            ("N/A (not supported)".to_string(), Some(Color::DarkYellow))
                        }
                        MonitorError::DeviceDisconnected => {
                            ("N/A (disconnected)".to_string(), Some(Color::Yellow))
                        }
                        MonitorError::CommandRejected { .. } => {
                            ("N/A (rejected)".to_string(), Some(Color::Yellow))
                        }
                        _ => ("N/A (error)".to_string(), Some(Color::Red)),
                    }
                }
            }
        } else {
            ("N/A".to_string(), Some(Color::Grey))
        };

        // Format constraint info
        let constraint_str = match &feature.constraint {
            msi_core::features::Constraint::Range { min, max } => {
                format!("{}..{}", min, max)
            }
            msi_core::features::Constraint::Enum { values, names }
            | msi_core::features::Constraint::EnumWithDisabled { values, names, .. } => {
                let pairs: Vec<String> = values
                    .iter()
                    .zip(names.iter())
                    .map(|(v, n)| format!("{}={}", v, n))
                    .collect();
                // Truncate if too long
                let joined = pairs.join(", ");
                if joined.len() > 60 {
                    format!("{}...", &joined[..57])
                } else {
                    joined
                }
            }
            msi_core::features::Constraint::Boolean => "0=off, 1=on".to_string(),
            msi_core::features::Constraint::Any => {
                if feature.read_only {
                    "(read-only)".to_string()
                } else {
                    "any".to_string()
                }
            }
        };

        // Create cells with color coding (if not disabled)
        let mut value_cell = Cell::new(current_val);
        if !no_color && let Some(color) = value_color {
            value_cell = value_cell.fg(color);
        }

        // Dim read-only features (if color enabled)
        let name_cell = if !no_color && feature.read_only {
            Cell::new(feature.display_name).fg(Color::DarkCyan)
        } else {
            Cell::new(feature.display_name)
        };

        table.add_row(vec![
            name_cell,
            value_cell,
            Cell::new(constraint_str),
            Cell::new(feature.description),
        ]);
    }

    println!("{}", table);

    Ok(())
}

fn cmd_dangerous_raw_read(device_index: DeviceIndex, code_str: &str, json: bool) -> Result<()> {
    use msi_core::features::FeatureCode;

    // Parse the code (supports 0x prefix for hex, otherwise decimal)
    let code_value = if let Some(hex_str) = code_str.strip_prefix("0x") {
        u32::from_str_radix(hex_str, 16)
    } else if let Some(hex_str) = code_str.strip_prefix("0X") {
        u32::from_str_radix(hex_str, 16)
    } else {
        code_str.parse::<u32>()
    }
    .map_err(|e| msi_core::MonitorError::ParseError(format!("Invalid code '{}': {}", code_str, e)))?;

    let feature_code = FeatureCode::try_new(code_value).ok_or_else(|| {
        msi_core::MonitorError::ParseError(format!(
            "Code 0x{:X} exceeds maximum value 0x{:X}",
            code_value,
            FeatureCode::MAX_VALUE
        ))
    })?;

    eprintln!("⚠️  WARNING: Reading raw feature code 0x{:X}", code_value);
    eprintln!("⚠️  This may have unexpected side effects!");
    eprintln!();

    let monitor = Monitor::open(device_index)?;
    let raw_bytes = monitor.get_feature_raw(feature_code)?;

    if json {
        use serde_json::json;
        let hex_bytes: Vec<String> = raw_bytes.iter().map(|b| format!("{:02x}", b)).collect();
        let parsed = parse_raw_response(&raw_bytes);
        let value_json = json!({
            "code": format!("0x{:X}", code_value),
            "raw_bytes": hex_bytes,
            "parsed": parsed,
            "length": raw_bytes.len(),
        });
        let json_str = serde_json::to_string_pretty(&value_json)
            .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
        println!("{}", json_str);
    } else {
        print_raw_response_human(&raw_bytes, code_value);
    }

    Ok(())
}

/// Parse raw HID response into structured format
fn parse_raw_response(raw: &[u8]) -> serde_json::Value {
    use serde_json::json;
    
    if raw.is_empty() {
        return json!({"error": "Empty response"});
    }

    let report_id = raw[0];
    
    // Find the ASCII content (between report ID and first null/non-ASCII)
    let mut ascii_end = 1;
    for i in 1..raw.len() {
        if raw[i] == 0 || raw[i] > 0x7E {
            ascii_end = i;
            break;
        }
    }
    
    let ascii_content = &raw[1..ascii_end];
    let ascii_str = String::from_utf8_lossy(ascii_content);
    
    // Parse protocol structure
    let response_type = if ascii_content.len() >= 2 {
        match &ascii_content[0..2] {
            b"5b" => "value",
            b"56" => "error", 
            b"58" => "echo",
            _ => "unknown",
        }
    } else {
        "malformed"
    };
    
    // Extract feature code (bytes 2-7 in ASCII section, if present)
    let feature_code_str = if ascii_content.len() >= 7 {
        String::from_utf8_lossy(&ascii_content[2..7]).to_string()
    } else {
        "N/A".to_string()
    };
    
    // Extract value/payload (after feature code until \r)
    let payload = if ascii_content.len() > 7 {
        let end = ascii_content.iter()
            .position(|&b| b == b'\r')
            .unwrap_or(ascii_content.len());
        String::from_utf8_lossy(&ascii_content[7..end]).to_string()
    } else {
        "N/A".to_string()
    };

    json!({
        "report_id": report_id,
        "response_type": response_type,
        "ascii_content": ascii_str.to_string(),
        "feature_code": feature_code_str,
        "payload": payload,
    })
}

/// Print raw response in human-readable format
fn print_raw_response_human(raw: &[u8], requested_code: u32) {
    use comfy_table::{Attribute, Cell, Color, ContentArrangement, Table};
    use msi_core::features::FeatureCode;

    println!("📊 Raw Response Analysis");
    println!();
    
    // Protocol structure table
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.set_header(vec![
        Cell::new("Field").add_attribute(Attribute::Bold),
        Cell::new("Value").add_attribute(Attribute::Bold),
        Cell::new("Interpretation").add_attribute(Attribute::Bold),
    ]);
    
    if raw.is_empty() {
        println!("❌ Empty response");
        return;
    }

    let report_id = raw[0];
    table.add_row(vec!["Report ID", &format!("0x{:02X}", report_id), "HID Report ID"]);
    
    // Find ASCII section
    let mut ascii_end = 1;
    for i in 1..raw.len() {
        if raw[i] == 0 || raw[i] > 0x7E {
            ascii_end = i;
            break;
        }
    }
    
    let ascii_section = &raw[1..ascii_end];
    let ascii_str = String::from_utf8_lossy(ascii_section);
    
    // Parse protocol fields
    if ascii_section.len() >= 2 {
        let response_type = &ascii_section[0..2];
        let type_str = String::from_utf8_lossy(response_type);
        let interpretation = match response_type {
            b"5b" => "Value Response (success)",
            b"56" => "Error Response (rejected/unsupported)",
            b"58" => "Echo/Query",
            _ => "Unknown response type",
        };
        table.add_row(vec![
            "Response Type",
            &type_str,
            interpretation,
        ]);
    }
    
    if ascii_section.len() >= 7 {
        let feature_code_bcd = &ascii_section[2..7];
        let code_str = String::from_utf8_lossy(feature_code_bcd);
        
        // Try to decode the BCD-ASCII feature code
        let decoded = if let Ok(decoded_code) = FeatureCode::decode(
            feature_code_bcd.try_into().unwrap_or(&[0; 5])
        ) {
            format!("0x{:X} (requested: 0x{:X})", decoded_code.value(), requested_code)
        } else {
            format!("Invalid BCD-ASCII (requested: 0x{:X})", requested_code)
        };
        
        table.add_row(vec![
            "Feature Code",
            &code_str,
            &decoded,
        ]);
    }
    
    // Extract payload (value or error code)
    if ascii_section.len() > 7 {
        let payload_start = 7;
        let payload_end = ascii_section.iter()
            .skip(payload_start)
            .position(|&b| b == b'\r')
            .map(|p| p + payload_start)
            .unwrap_or(ascii_section.len());
        
        if payload_start < payload_end {
            let payload = &ascii_section[payload_start..payload_end];
            let payload_str = String::from_utf8_lossy(payload);
            
            // Try to parse as decimal value
            let interpretation = if let Ok(val) = payload_str.parse::<u16>() {
                format!("Decimal: {}", val)
            } else {
                "Non-numeric".to_string()
            };
            
            table.add_row(vec![
                "Payload",
                &payload_str,
                &interpretation,
            ]);
        }
    }
    
    println!("{}", table);
    println!();
    
    // Show full ASCII content
    println!("📝 Full ASCII Content: {}", ascii_str);
    println!();
    
    // Show hex dump of first 16 bytes
    println!("🔍 Hex Dump (first 16 bytes):");
    print!("   ");
    for i in 0..16.min(raw.len()) {
        print!("{:02x} ", raw[i]);
    }
    println!();
    print!("   ");
    for i in 0..16.min(raw.len()) {
        let byte = raw[i];
        if byte >= 0x20 && byte <= 0x7E {
            print!(" {}  ", byte as char);
        } else {
            print!(" .  ");
        }
    }
    println!();
}

/// Display a composite feature group with sub-features
fn display_composite_group(
    table: &mut comfy_table::Table,
    group: &msi_core::features::FeatureGroup,
    monitor: Option<&msi_core::Monitor>,
    no_color: bool,
) {
    use comfy_table::{Cell, Color};

    // Add group header row
    let group_header = if no_color {
        Cell::new(format!("┌─ {} ─┐", group.display_name))
    } else {
        Cell::new(format!("┌─ {} ─┐", group.display_name)).fg(Color::Cyan)
    };
    table.add_row(vec![
        group_header,
        Cell::new(""),
        Cell::new(""),
        Cell::new(group.description),
    ]);

    // Display each sub-feature
    for sub_feature in &group.sub_features {
        // Get current value
        let (current_val, value_color) = if let Some(mon) = monitor {
            match mon.get_sub_feature(sub_feature) {
                Ok(val) => {
                    let text = if let Some(name) = sub_feature.constraint.enum_name(val) {
                        format!("{} ({})", val, name)
                    } else {
                        format!("{}", val)
                    };
                    (text, Some(Color::Green))
                }
                Err(_) => ("N/A".to_string(), Some(Color::DarkYellow)),
            }
        } else {
            ("N/A".to_string(), Some(Color::Grey))
        };

        // Format constraint
        let constraint_str = match &sub_feature.constraint {
            msi_core::features::Constraint::Range { min, max } => {
                format!("{}..{}", min, max)
            }
            msi_core::features::Constraint::Enum { values, names }
            | msi_core::features::Constraint::EnumWithDisabled { values, names, .. } => {
                let pairs: Vec<String> = values
                    .iter()
                    .zip(names.iter())
                    .map(|(v, n)| format!("{}={}", v, n))
                    .collect();
                let joined = pairs.join(", ");
                if joined.len() > 60 {
                    format!("{}...", &joined[..57])
                } else {
                    joined
                }
            }
            msi_core::features::Constraint::Boolean => "0=off, 1=on".to_string(),
            msi_core::features::Constraint::Any => "any".to_string(),
        };

        // Create cells with indentation
        // If enabled_when is not Always, it's a dependent sub-feature
        let is_dependent = !matches!(
            sub_feature.enabled_when,
            msi_core::features::EnableCondition::Always
        );
        let name_prefix = if is_dependent {
            "  ├─ "
        } else {
            "  ┌─ "
        };
        let name_cell = if no_color {
            Cell::new(format!("{}{}", name_prefix, sub_feature.display_name))
        } else {
            Cell::new(format!("{}{}", name_prefix, sub_feature.display_name)).fg(if is_dependent {
                Color::DarkCyan
            } else {
                Color::White
            })
        };

        let mut value_cell = Cell::new(current_val);
        if !no_color && let Some(color) = value_color {
            value_cell = value_cell.fg(color);
        }

        table.add_row(vec![
            name_cell,
            value_cell,
            Cell::new(constraint_str),
            Cell::new(sub_feature.description),
        ]);
    }
}
