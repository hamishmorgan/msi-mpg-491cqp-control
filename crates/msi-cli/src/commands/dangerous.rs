//! Dangerous raw protocol access commands

use comfy_table::{Attribute, Cell, ContentArrangement, Table};
use msi_core::features::FeatureCode;
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;
use serde_json::json;

pub fn cmd_dangerous_raw_read(device_index: DeviceIndex, code_str: &str, json: bool) -> Result<()> {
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
        let end = ascii_content
            .iter()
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
    table.add_row(vec![
        "Report ID",
        &format!("0x{:02X}", report_id),
        "HID Report ID",
    ]);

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
        table.add_row(vec!["Response Type", &type_str, interpretation]);
    }

    if ascii_section.len() >= 7 {
        let feature_code_bcd = &ascii_section[2..7];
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

    // Extract payload (value or error code)
    if ascii_section.len() > 7 {
        let payload_start = 7;
        let payload_end = ascii_section
            .iter()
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

            table.add_row(vec!["Payload", &payload_str, &interpretation]);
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

