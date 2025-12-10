//! Dangerous raw protocol access commands

use comfy_table::{Attribute, Cell, ContentArrangement, Table};
use msi_core::features::FeatureCode;
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;
use serde_json::json;

pub fn cmd_dangerous_raw_read(
    device_index: DeviceIndex,
    code_str: &str,
    json: bool,
    compact: bool,
) -> Result<()> {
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

    if !compact {
        eprintln!("⚠️  WARNING: Reading raw feature code 0x{:X}", code_value);
        eprintln!("⚠️  This may have unexpected side effects!");
        eprintln!();
    }

    let monitor = Monitor::open(device_index)?;
    let raw_bytes = monitor.get_feature_raw(feature_code)?;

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

/// Print compact single-line response (for scanning)
fn print_compact_response(raw: &[u8], requested_code: u32) {
    if raw.is_empty() {
        println!("0x{:05X}  ❌ Empty", requested_code);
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
        println!("0x{:05X}  ❌ Malformed", requested_code);
        return;
    }

    // Helper to format bytes as hex
    let fmt_hex = |bytes: &[u8]| -> String {
        bytes.iter().map(|b| format!("{:02x}", b)).collect::<Vec<_>>().join(" ")
    };
    
    // Helper to format bytes as ASCII (. for non-printable)
    let fmt_ascii = |bytes: &[u8]| -> String {
        bytes.iter().map(|&b| {
            if b >= 0x20 && b <= 0x7E { b as char } else { '.' }
        }).collect()
    };

    // Format as: report_id | response_type | feature_code | payload+terminator
    let report_id_hex = fmt_hex(&meaningful[0..1]);
    let report_id_ascii = fmt_ascii(&meaningful[0..1]);
    
    let (resp_type_hex, resp_type_ascii, feature_hex, feature_ascii, payload_hex, payload_ascii) = 
        if meaningful.len() >= 8 {
            (
                fmt_hex(&meaningful[1..3]),
                fmt_ascii(&meaningful[1..3]),
                fmt_hex(&meaningful[3..8]),
                fmt_ascii(&meaningful[3..8]),
                if meaningful.len() > 8 { fmt_hex(&meaningful[8..]) } else { String::new() },
                if meaningful.len() > 8 { fmt_ascii(&meaningful[8..]) } else { String::new() },
            )
        } else if meaningful.len() >= 3 {
            // Error response (shorter)
            (
                fmt_hex(&meaningful[1..3]),
                fmt_ascii(&meaningful[1..3]),
                "??".to_string(),
                "?".to_string(),
                if meaningful.len() > 3 { fmt_hex(&meaningful[3..]) } else { String::new() },
                if meaningful.len() > 3 { fmt_ascii(&meaningful[3..]) } else { String::new() },
            )
        } else {
            ("??".to_string(), "?".to_string(), "??".to_string(), "?".to_string(), String::new(), String::new())
        };

    // Print: CODE  hex_bytes | ascii_chars
    println!(
        "0x{:05X}  {} | {} | {} | {}      {} | {} | {} | {}",
        requested_code,
        report_id_hex, resp_type_hex, feature_hex, payload_hex,
        report_id_ascii, resp_type_ascii, feature_ascii, payload_ascii
    );
}

/// Decode extended BCD-ASCII (handles bytes > 0x3F)
fn decode_extended_bcd_ascii(bytes: &[u8]) -> Option<u32> {
    let mut result = 0u32;
    for &byte in bytes {
        if byte < 0x30 {
            return None;
        }
        let val = byte.wrapping_sub(0x30);
        result = (result << 8) | (val as u32);
    }
    Some(result)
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

