//! Dangerous raw protocol access commands

use comfy_table::{Attribute, Cell, ContentArrangement, Table};
use msi_core::device::HidDevice;
use msi_core::features::FeatureCode;
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;
use serde_json::json;
use std::time::Duration;

/// Dump HID report descriptor and debug information
pub fn cmd_hid_debug(device_index: DeviceIndex) -> Result<()> {
    println!("🔍 HID Debug Information");
    println!("========================\n");

    // Enumerate devices first
    let devices = HidDevice::enumerate()?;
    let device_info = devices.get(*device_index).ok_or_else(|| {
        msi_core::MonitorError::DeviceNotFound {
            vid: msi_core::types::VendorId::new(0x1462),
            pid: msi_core::types::ProductId::new(0x3FA4),
        }
    })?;

    println!("📱 Device: {:04X}:{:04X}", device_info.vendor_id(), device_info.product_id());
    println!("   Manufacturer: {:?}", device_info.manufacturer_string());
    println!("   Product: {:?}", device_info.product_string());
    println!("   Serial: {:?}", device_info.serial_number());
    println!("   Path: {:?}", device_info.path());
    println!("   Interface: {}", device_info.interface_number());
    println!("   Usage Page: 0x{:04X}", device_info.usage_page());
    println!("   Usage: 0x{:04X}", device_info.usage());
    println!();

    // Open and get report descriptor
    let device = HidDevice::open(device_info.vendor_id(), device_info.product_id())?;

    println!("📋 HID Report Descriptor:");
    match device.get_report_descriptor() {
        Ok(descriptor) => {
            println!("   Length: {} bytes", descriptor.len());
            println!();
            
            // Hex dump
            print_descriptor_hex(&descriptor);
            println!();
            
            // Try to parse basic structure
            parse_report_descriptor(&descriptor);
        }
        Err(e) => {
            println!("   Error getting descriptor: {}", e);
        }
    }

    println!();
    println!("🔌 Testing Feature Reports (Control Endpoint):");
    
    // Try to get feature reports with different IDs
    for report_id in [0x00, 0x01, 0x02, 0x03] {
        match device.get_hid_feature_report(report_id) {
            Ok(data) => {
                let hex: Vec<String> = data.iter().map(|b| format!("{:02x}", b)).collect();
                println!("   Report ID 0x{:02X}: {} bytes - {}", 
                         report_id, data.len(), hex.join(" "));
            }
            Err(e) => {
                println!("   Report ID 0x{:02X}: Error - {}", report_id, e);
            }
        }
    }

    Ok(())
}

/// Print hex dump of descriptor
fn print_descriptor_hex(data: &[u8]) {
    for (i, chunk) in data.chunks(16).enumerate() {
        let hex: Vec<String> = chunk.iter().map(|b| format!("{:02x}", b)).collect();
        let ascii: String = chunk.iter()
            .map(|&b| if (0x20..=0x7e).contains(&b) { b as char } else { '.' })
            .collect();
        println!("   {:04x}: {:48} {}", i * 16, hex.join(" "), ascii);
    }
}

/// Parse and display report descriptor structure
fn parse_report_descriptor(data: &[u8]) {
    println!("📊 Descriptor Analysis:");
    
    let mut i = 0;
    let mut indent: usize = 0;
    
    while i < data.len() {
        let prefix = data[i];
        let size = match prefix & 0x03 {
            0 => 0,
            1 => 1,
            2 => 2,
            3 => 4,
            _ => 0,
        };
        let item_type = (prefix >> 2) & 0x03;
        let tag = (prefix >> 4) & 0x0F;
        
        if i + 1 + size > data.len() {
            break;
        }
        
        let value: u32 = match size {
            0 => 0,
            1 => data[i + 1] as u32,
            2 => u16::from_le_bytes([data[i + 1], data[i + 2]]) as u32,
            4 => u32::from_le_bytes([data[i + 1], data[i + 2], data[i + 3], data[i + 4]]),
            _ => 0,
        };
        
        let (name, adjust_indent): (&str, i32) = match (item_type, tag) {
            // Main items
            (0, 0x08) => ("Input", 0),
            (0, 0x09) => ("Output", 0),
            (0, 0x0B) => ("Feature", 0),
            (0, 0x0C) => { indent = indent.saturating_sub(2); ("Collection End", 0) },
            (0, 0x0A) => ("Collection", 2),
            // Global items
            (1, 0x00) => ("Usage Page", 0),
            (1, 0x01) => ("Logical Min", 0),
            (1, 0x02) => ("Logical Max", 0),
            (1, 0x03) => ("Physical Min", 0),
            (1, 0x04) => ("Physical Max", 0),
            (1, 0x07) => ("Report Size", 0),
            (1, 0x08) => ("Report ID", 0),
            (1, 0x09) => ("Report Count", 0),
            // Local items
            (2, 0x00) => ("Usage", 0),
            (2, 0x01) => ("Usage Min", 0),
            (2, 0x02) => ("Usage Max", 0),
            _ => ("Unknown", 0),
        };
        
        println!("   {:indent$}{}: 0x{:X} ({})", "", name, value, value, indent = indent);
        indent = (indent as i32 + adjust_indent).max(0) as usize;
        
        i += 1 + size;
    }
}

pub fn cmd_dangerous_raw_read(
    device_index: DeviceIndex,
    code_str: &str,
    json: bool,
    compact: bool,
    timeout_ms: u32,
    show_errors: bool,
) -> Result<()> {
    let timeout = Duration::from_millis(timeout_ms as u64);

    // Check if this is a range (contains '..')
    if code_str.contains("..") {
        return scan_range(device_index, code_str, json, compact, timeout, show_errors);
    }

    // Check if this is a pattern (contains '?')
    if code_str.contains('?') {
        return scan_pattern(device_index, code_str, json, compact, timeout, show_errors);
    }

    // Parse single code (supports 0x prefix for hex, otherwise decimal)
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

    if !compact {
        eprintln!("⚠️  WARNING: Reading raw feature code 0x{:X}", code_value);
        eprintln!("⚠️  This may have unexpected side effects!");
        eprintln!();
    }

    let monitor = Monitor::open(device_index)?;
    let raw_bytes = monitor.get_feature_raw_with_timeout(feature_code, timeout)?;

    if compact {
        print_compact_response(&raw_bytes, code_value);
    } else if json {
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

/// Parse a hex or decimal value
fn parse_code_value(s: &str) -> std::result::Result<u32, String> {
    let s = s.trim();
    if let Some(hex_str) = s.strip_prefix("0x").or_else(|| s.strip_prefix("0X")) {
        u32::from_str_radix(hex_str, 16)
            .map_err(|e| format!("Invalid hex '{}': {}", s, e))
    } else {
        s.parse::<u32>()
            .map_err(|e| format!("Invalid number '{}': {}", s, e))
    }
}

/// Scan a range like "0x1000..0xFFFF" (inclusive)
fn scan_range(
    device_index: DeviceIndex,
    range_str: &str,
    json: bool,
    _compact: bool,
    timeout: Duration,
    show_errors: bool,
) -> Result<()> {
    // Parse range: "start..end" (inclusive)
    let parts: Vec<&str> = range_str.split("..").collect();
    if parts.len() != 2 {
        return Err(msi_core::MonitorError::ParseError(
            "Range must be 'start..end' (e.g., 0x1000..0xFFFF)".to_string(),
        ));
    }

    let start = parse_code_value(parts[0])
        .map_err(|e| msi_core::MonitorError::ParseError(e))?;
    let end = parse_code_value(parts[1])
        .map_err(|e| msi_core::MonitorError::ParseError(e))?;

    if start > end {
        return Err(msi_core::MonitorError::ParseError(
            format!("Start (0x{:X}) must be <= end (0x{:X})", start, end),
        ));
    }

    if end > FeatureCode::MAX_VALUE {
        return Err(msi_core::MonitorError::ParseError(
            format!("End 0x{:X} exceeds maximum 0x{:X}", end, FeatureCode::MAX_VALUE),
        ));
    }

    let count = end - start + 1;

    if !json {
        eprintln!(
            "⚠️  WARNING: Scanning {} codes from 0x{:X} to 0x{:X} (timeout: {}ms)",
            count, start, end, timeout.as_millis()
        );
        eprintln!();
    }

    let monitor = Monitor::open(device_index)?;

    // Known dangerous codes to skip
    const DANGEROUS_CODES: &[u32] = &[
        0x40A,  // Causes device to stop responding (requires monitor reboot)
        0x960,  // Causes USB disconnect
    ];

    for code_value in start..=end {
        // Skip dangerous codes
        if DANGEROUS_CODES.contains(&code_value) {
            if !json {
                println!("0x{:05X}   (skipped - known to cause issues)", code_value);
            }
            continue;
        }

        // Validate code
        let Some(feature_code) = FeatureCode::try_new(code_value) else {
            continue;
        };

        // Read and display (always compact for scanning)
        match monitor.get_feature_raw_with_timeout(feature_code, timeout) {
            Ok(raw_bytes) => {
                // Skip error responses unless show_errors is enabled
                if !show_errors && is_error_response(&raw_bytes) {
                    continue;
                }
                if json {
                    // TODO: JSON array output
                } else {
                    print_compact_response(&raw_bytes, code_value);
                }
            }
            Err(e) => {
                // Always show timeouts (they're different from protocol errors)
                if !json {
                    println!("0x{:05X}   (error: {})", code_value, e);
                }
            }
        }

        // Small delay to avoid overwhelming the monitor
        std::thread::sleep(std::time::Duration::from_millis(10));
    }

    Ok(())
}

/// Scan a pattern like "0x14?" or "0x2?0"
fn scan_pattern(
    device_index: DeviceIndex,
    pattern: &str,
    json: bool,
    _compact: bool,
    timeout: Duration,
    show_errors: bool,
) -> Result<()> {
    // Parse pattern - must be 0x prefix with hex digits and ?
    let hex_pattern = pattern
        .strip_prefix("0x")
        .or_else(|| pattern.strip_prefix("0X"))
        .ok_or_else(|| {
            msi_core::MonitorError::ParseError(
                "Pattern must start with 0x (e.g., 0x14?, 0x2?0)".to_string()
            )
        })?;

    if hex_pattern.is_empty() || hex_pattern.len() > 5 {
        return Err(msi_core::MonitorError::ParseError(
            "Pattern must be 1-5 hex digits/wildcards".to_string(),
        ));
    }

    // Generate all codes matching the pattern
    let codes = expand_pattern(hex_pattern)?;

    if codes.is_empty() {
        return Err(msi_core::MonitorError::ParseError(
            "Pattern matched no codes".to_string(),
        ));
    }

    if !json {
        eprintln!("⚠️  WARNING: Scanning {} codes matching pattern '{}' (timeout: {}ms)",
                  codes.len(), pattern, timeout.as_millis());
        eprintln!();
    }

    let monitor = Monitor::open(device_index)?;

    // Known dangerous codes to skip (cause device to become unresponsive)
    const DANGEROUS_CODES: &[u32] = &[
        0x40A,  // Causes device to stop responding (requires monitor reboot)
        0x960,  // Causes USB disconnect
    ];

    for code_value in codes {
        // Skip dangerous codes
        if DANGEROUS_CODES.contains(&code_value) {
            if !json {
                println!("0x{:05X}   (skipped - known to cause issues)", code_value);
            }
            continue;
        }

        // Validate code
        let Some(feature_code) = FeatureCode::try_new(code_value) else {
            continue;
        };

        // Read and display (always compact for scanning)
        match monitor.get_feature_raw_with_timeout(feature_code, timeout) {
            Ok(raw_bytes) => {
                // Skip error responses unless show_errors is enabled
                if !show_errors && is_error_response(&raw_bytes) {
                    continue;
                }
                if json {
                    // TODO: JSON array output
                } else {
                    print_compact_response(&raw_bytes, code_value);
                }
            }
            Err(e) => {
                // Always show timeouts (they're different from protocol errors)
                if !json {
                    println!("0x{:05X}   (error: {})", code_value, e);
                }
            }
        }

        // Small delay to avoid overwhelming the monitor
        std::thread::sleep(std::time::Duration::from_millis(10));
    }

    Ok(())
}

/// Expand a hex pattern with wildcards into all matching codes
fn expand_pattern(pattern: &str) -> Result<Vec<u32>> {
    let mut codes = Vec::new();

    // Find wildcard positions
    let wildcard_positions: Vec<usize> = pattern
        .chars()
        .enumerate()
        .filter_map(|(i, c)| if c == '?' { Some(i) } else { None })
        .collect();

    if wildcard_positions.is_empty() {
        return Err(msi_core::MonitorError::ParseError(
            "Pattern must contain at least one '?' wildcard".to_string(),
        ));
    }

    // Generate all combinations
    let num_wildcards = wildcard_positions.len();
    let combinations = 16_u32.pow(num_wildcards as u32);

    for combo in 0..combinations {
        let mut result = pattern.to_string();

        // Replace each ? with a hex digit
        for (wildcard_idx, &pos) in wildcard_positions.iter().enumerate() {
            let digit = (combo >> (4 * (num_wildcards - 1 - wildcard_idx))) & 0xF;
            let hex_char = format!("{:X}", digit);

            // Replace the ? at this position
            let mut chars: Vec<char> = result.chars().collect();
            chars[pos] = hex_char.chars().next().unwrap();
            result = chars.into_iter().collect();
        }

        // Parse the resulting hex string
        if let Ok(value) = u32::from_str_radix(&result, 16) {
            if value <= FeatureCode::MAX_VALUE {
                codes.push(value);
            }
        }
    }

    codes.sort_unstable();
    Ok(codes)
}

/// Parse raw HID response into structured format
fn parse_raw_response(raw: &[u8]) -> serde_json::Value {
    if raw.is_empty() {
        return json!({"error": "Empty response"});
    }

    let report_id = raw[0];

    // Find the terminator (\r) in the raw data
    let terminator_pos = raw[1..]
        .iter()
        .position(|&b| b == b'\r')
        .map(|p| p + 1) // Adjust for skipping report_id
        .unwrap_or(raw.len() - 1);

    let content = &raw[1..terminator_pos];

    // Parse protocol structure
    let response_type = if content.len() >= 2 {
        match &content[0..2] {
            b"5b" => "value",
            b"56" => "error",
            b"58" => "echo",
            _ => "unknown",
        }
    } else {
        "malformed"
    };

    // Extract feature code (bytes 2-7, if present)
    let feature_code_str = if content.len() >= 7 {
        String::from_utf8_lossy(&content[2..7]).to_string()
    } else {
        "N/A".to_string()
    };

    // Extract payload (everything after feature code, may contain non-ASCII)
    let (payload, payload_hex) = if content.len() > 7 {
        let payload_bytes = &content[7..];
        let payload_str = String::from_utf8_lossy(payload_bytes).to_string();
        let payload_hex: Vec<String> = payload_bytes.iter().map(|b| format!("{:02x}", b)).collect();
        (payload_str, payload_hex.join(" "))
    } else {
        ("N/A".to_string(), "N/A".to_string())
    };

    // Get printable ASCII content for display
    let ascii_content: String = content
        .iter()
        .map(|&b| if b >= 0x20 && b <= 0x7E { b as char } else { '.' })
        .collect();

    json!({
        "report_id": report_id,
        "response_type": response_type,
        "ascii_content": ascii_content,
        "feature_code": feature_code_str,
        "payload": payload,
        "payload_hex": payload_hex,
    })
}

/// Print raw response in human-readable format
fn print_raw_response_human(raw: &[u8], requested_code: u32) {
    println!("📊 Raw Response Analysis");
    println!();

    // Protocol structure table
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.load_preset(comfy_table::presets::NOTHING);
    table.set_style(comfy_table::TableComponent::HeaderLines, '─');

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
    table.add_row(vec![
        "Report ID",
        &format!("0x{:02X}", report_id),
        "HID Report ID",
    ]);

    // Find the terminator (\r) in raw data
    let terminator_pos = raw[1..]
        .iter()
        .position(|&b| b == b'\r')
        .map(|p| p + 1)
        .unwrap_or(raw.len() - 1);

    let content = &raw[1..terminator_pos];

    // Parse protocol fields
    if content.len() >= 2 {
        let response_type = &content[0..2];
        let type_str = String::from_utf8_lossy(response_type);
        let interpretation = match response_type {
            b"5b" => "Value Response (success)",
            b"56" => "Error Response (rejected/unsupported)",
            b"58" => "Echo/Query",
            _ => "Unknown response type",
        };
        table.add_row(vec!["Response Type", &type_str, interpretation]);
    }

    if content.len() >= 7 {
        let feature_code_bcd = &content[2..7];
        let code_str = String::from_utf8_lossy(feature_code_bcd);

        // Try to decode the BCD-ASCII feature code
        let decoded = if let Ok(decoded_code) =
            FeatureCode::decode(feature_code_bcd.try_into().unwrap_or(&[0; 5]))
        {
            format!(
                "0x{:X} (requested: 0x{:X})",
                decoded_code.value(),
                requested_code
            )
        } else {
            format!("Invalid BCD-ASCII (requested: 0x{:X})", requested_code)
        };

        table.add_row(vec!["Feature Code", &code_str, &decoded]);
    }

    // Extract payload (everything after feature code until \r, may contain non-ASCII)
    if content.len() > 7 {
        let payload_bytes = &content[7..];
        let payload_hex: Vec<String> = payload_bytes.iter().map(|b| format!("{:02x}", b)).collect();
        let payload_str = String::from_utf8_lossy(payload_bytes);

        // Try multiple decoding strategies
        let interpretation = if let Ok(val) = payload_str.parse::<u16>() {
            // Pure ASCII numeric
            format!("Decimal: {} | Hex: {}", val, payload_hex.join(" "))
        } else {
            // Try BCD-ASCII decoding (each byte - 0x30 = nibble)
            let decoded_result: Option<u32> = if let Ok(array) = <&[u8; 2]>::try_from(payload_bytes) {
                msi_core::encoding::bcd_ascii::decode_u8(array).ok().map(|v| v as u32)
            } else if let Ok(array) = <&[u8; 4]>::try_from(payload_bytes) {
                msi_core::encoding::bcd_ascii::decode_u16(array).ok().map(|v| v as u32)
            } else if let Ok(array) = <&[u8; 8]>::try_from(payload_bytes) {
                msi_core::encoding::bcd_ascii::decode_u32(array).ok()
            } else {
                // Variable length - decode manually (allow extended bytes like 0x9B)
                let mut result = 0u32;
                let mut all_valid = true;
                for &byte in payload_bytes {
                    // MSI protocol may use bytes outside standard BCD-ASCII range (0x30-0x3F)
                    // We still subtract 0x30 to get the value
                    if byte < 0x30 {
                        all_valid = false;
                        break;
                    }
                    let val = byte.wrapping_sub(0x30);
                    result = (result << 8) | (val as u32); // Use byte shifts, not nibbles
                }
                if all_valid { Some(result) } else { None }
            };

            if let Some(decoded) = decoded_result {
                format!("BCD-ASCII decoded: {} (0x{:X}) | Raw hex: {}", decoded, decoded, payload_hex.join(" "))
            } else {
                format!("Non-decodable | Hex: {}", payload_hex.join(" "))
            }
        };

        table.add_row(vec!["Payload", &payload_str, &interpretation]);
    }

    println!("{}", table);
    println!();

    // Show full content (ASCII + non-ASCII visualized)
    let content_display: String = content
        .iter()
        .map(|&b| {
            if b >= 0x20 && b <= 0x7E {
                format!("{}", b as char)
            } else {
                format!("\\x{:02x}", b)
            }
        })
        .collect();
    println!("📝 Full Content: {}", content_display);
    println!();

    // Show hex dump in table format
    print_hex_dump_table(raw);
}

/// Check if a response is a protocol error (prefix "56" = error)
fn is_error_response(raw: &[u8]) -> bool {
    // Error responses have prefix "56" at bytes 1-2 (after report ID)
    // Success responses have prefix "5b" (91 = 0x5B)
    raw.len() >= 3 && raw[1] == 0x35 && raw[2] == 0x36  // "56"
}

/// Print compact single-line response (for scanning)
fn print_compact_response(raw: &[u8], requested_code: u32) {
    if raw.is_empty() {
        println!("0x{:05X}   (empty)", requested_code);
        return;
    }

    // Find terminator
    let terminator_pos = raw[1..]
        .iter()
        .position(|&b| b == b'\r')
        .map(|p| p + 1 + 1) // +1 for skipped report_id, +1 to include \r
        .unwrap_or(raw.len());

    // Extract meaningful data (report_id to \r inclusive)
    let meaningful = &raw[..terminator_pos];

    if meaningful.len() < 3 {
        println!("0x{:05X}   (malformed)", requested_code);
        return;
    }

    // Just format all bytes as hex, with spacing after logical groups
    // Format: reportID   respType   feature(if present)   payload...
    let mut parts = Vec::new();

    // Report ID (1 byte)
    parts.push(format!("{:02x}", meaningful[0]));

    // Response type (2 bytes)
    if meaningful.len() >= 3 {
        parts.push(format!("{:02x} {:02x}", meaningful[1], meaningful[2]));
    }

    // Feature code (5 bytes for 5b responses, or rest for 56 errors)
    if meaningful.len() >= 8 && &meaningful[1..3] == b"5b" {
        // Value response - has feature code
        let feature_hex: Vec<String> = meaningful[3..8].iter().map(|b| format!("{:02x}", b)).collect();
        parts.push(feature_hex.join(" "));

        // Payload (rest until end)
        if meaningful.len() > 8 {
            let payload_hex: Vec<String> = meaningful[8..].iter().map(|b| format!("{:02x}", b)).collect();
            parts.push(payload_hex.join(" "));
        }
    } else if meaningful.len() > 3 {
        // Error response or other - just show rest as one group
        let rest_hex: Vec<String> = meaningful[3..].iter().map(|b| format!("{:02x}", b)).collect();
        parts.push(rest_hex.join(" "));
    }

    println!("0x{:05X}   {}", requested_code, parts.join("   "));
}

/// Print hex dump as a formatted table
fn print_hex_dump_table(raw: &[u8]) {
    let mut dump_table = Table::new();
    dump_table.set_content_arrangement(ContentArrangement::Dynamic);
    dump_table.load_preset(comfy_table::presets::NOTHING);

    dump_table.set_header(vec![
        Cell::new("Offset").add_attribute(Attribute::Bold),
        Cell::new("Hex Bytes").add_attribute(Attribute::Bold),
        Cell::new("ASCII").add_attribute(Attribute::Bold),
    ]);

    // Find last non-zero byte
    let last_nonzero = raw.iter()
        .rposition(|&b| b != 0)
        .map(|pos| pos + 1)
        .unwrap_or(raw.len());

    let meaningful_data = &raw[..last_nonzero];

    // Process in 16-byte chunks
    for chunk_start in (0..meaningful_data.len()).step_by(16) {
        let chunk_end = (chunk_start + 16).min(meaningful_data.len());
        let chunk = &meaningful_data[chunk_start..chunk_end];

        // Build hex string with spacing
        let hex_str: String = chunk
            .iter()
            .map(|b| format!("{:02x}", b))
            .collect::<Vec<_>>()
            .join(" ");

        // Build ASCII representation
        let ascii_str: String = chunk
            .iter()
            .map(|&b| {
                if b >= 0x20 && b <= 0x7E {
                    b as char
                } else {
                    '.'
                }
            })
            .collect();

        dump_table.add_row(vec![
            &format!("{:04x}", chunk_start),
            &hex_str,
            &ascii_str,
        ]);
    }

    println!("🔍 Hex Dump:");
    println!("{}", dump_table);
}

