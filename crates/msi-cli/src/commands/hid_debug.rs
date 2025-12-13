//! HID protocol debugging commands

use comfy_table::{Attribute, Cell, ContentArrangement, Table};
use hidparser::{ReportDescriptor, ReportField, parse_report_descriptor};
use msi_core::Result;
use msi_core::device::HidDevice;
use msi_core::types::DeviceIndex;

/// Dump HID report descriptor and debug information
pub fn cmd_hid_debug(device_index: DeviceIndex) -> Result<()> {
    println!("🔍 HID Debug Information");
    println!("========================\n");

    // Enumerate devices first
    let devices = HidDevice::enumerate()?;
    let device_info =
        devices
            .get(*device_index)
            .ok_or_else(|| msi_core::MonitorError::DeviceNotFound {
                vid: msi_core::types::VendorId::new(0x1462),
                pid: msi_core::types::ProductId::new(0x3FA4),
            })?;

    // Device info table
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.load_preset(comfy_table::presets::NOTHING);

    table.add_row(vec![
        Cell::new("Device").add_attribute(Attribute::Bold),
        Cell::new(format!(
            "{:04X}:{:04X}",
            device_info.vendor_id(),
            device_info.product_id()
        )),
    ]);
    table.add_row(vec![
        Cell::new("Manufacturer"),
        Cell::new(device_info.manufacturer_string().unwrap_or("Unknown")),
    ]);
    table.add_row(vec![
        Cell::new("Product"),
        Cell::new(device_info.product_string().unwrap_or("Unknown")),
    ]);
    table.add_row(vec![
        Cell::new("Usage Page"),
        Cell::new(format!(
            "0x{:04X} ({})",
            device_info.usage_page(),
            usage_page_name(device_info.usage_page())
        )),
    ]);
    table.add_row(vec![
        Cell::new("Usage"),
        Cell::new(format!("0x{:04X}", device_info.usage())),
    ]);
    table.add_row(vec![
        Cell::new("Interface"),
        Cell::new(format!("{}", device_info.interface_number())),
    ]);

    println!("📱 Device Information:");
    println!("{table}\n");

    // Open and get report descriptor
    let device = HidDevice::open(device_info.vendor_id(), device_info.product_id())?;

    println!("📋 HID Report Descriptor:");
    match device.get_report_descriptor() {
        Ok(descriptor_bytes) => {
            println!("   Length: {} bytes\n", descriptor_bytes.len());

            // Hex dump
            print_descriptor_hex(&descriptor_bytes);
            println!();

            // Parse with hidparser
            match parse_report_descriptor(&descriptor_bytes) {
                Ok(descriptor) => {
                    display_parsed_descriptor(&descriptor);
                }
                Err(e) => {
                    println!("   ⚠️  Failed to parse descriptor: {:?}", e);
                }
            }
        }
        Err(e) => {
            println!("   Error getting descriptor: {}", e);
        }
    }

    println!();
    println!("🔌 Testing Report Access:");

    // Try to get feature reports with different IDs
    println!("\n   Feature Reports (via GET_REPORT):");
    for report_id in 0..=4 {
        match device.get_hid_feature_report(report_id) {
            Ok(data) => {
                let preview: Vec<String> =
                    data.iter().take(8).map(|b| format!("{:02x}", b)).collect();
                println!(
                    "   Report ID {}: ✓ {} bytes [{}...]",
                    report_id,
                    data.len(),
                    preview.join(" ")
                );
            }
            Err(_) => {
                println!("   Report ID {}: ✗ Not available", report_id);
            }
        }
    }

    // Test MSI protocol with different Report IDs
    println!("\n🧪 Testing MSI Protocol with Different Report IDs:");
    println!("   Sending brightness GET (0x0400) with each Report ID...\n");

    for report_id in 1..=4u8 {
        // Build the GET command for brightness (0x0400)
        let mut command = [0u8; 65];
        command[0] = report_id; // Variable report ID
        command[1..9].copy_from_slice(b"5800400\r"); // GET brightness

        // Write command
        match device.raw_write(&command) {
            Ok(_) => {
                // Try to read response with 500ms timeout
                let mut response = [0u8; 65];
                match device.raw_read_timeout(&mut response, 500) {
                    Ok(bytes) if bytes > 0 => {
                        let hex: Vec<String> = response[..bytes.min(16)]
                            .iter()
                            .map(|b| format!("{:02x}", b))
                            .collect();
                        let ascii = String::from_utf8_lossy(&response[1..bytes.min(16)]);
                        println!("   Report ID {}: ✓ Response ({} bytes)", report_id, bytes);
                        println!("      Hex: {}", hex.join(" "));
                        println!("      ASCII: {:?}", ascii);
                    }
                    Ok(_) => {
                        println!("   Report ID {}: ✗ Timeout (no response)", report_id);
                    }
                    Err(e) => {
                        println!("   Report ID {}: ✗ Read error: {}", report_id, e);
                    }
                }
            }
            Err(e) => {
                println!("   Report ID {}: ✗ Write error: {}", report_id, e);
            }
        }
    }

    Ok(())
}

/// Print hex dump of descriptor
fn print_descriptor_hex(data: &[u8]) {
    for (i, chunk) in data.chunks(16).enumerate() {
        let hex: Vec<String> = chunk.iter().map(|b| format!("{:02x}", b)).collect();
        let ascii: String = chunk
            .iter()
            .map(|&b| {
                if (0x20..=0x7e).contains(&b) {
                    b as char
                } else {
                    '.'
                }
            })
            .collect();
        println!("   {:04x}: {:48} {}", i * 16, hex.join(" "), ascii);
    }
}

/// Display parsed descriptor using hidparser
fn display_parsed_descriptor(descriptor: &ReportDescriptor) {
    println!("📊 Parsed Descriptor (via hidparser):\n");

    // Input reports
    if !descriptor.input_reports.is_empty() {
        println!("   📥 Input Reports: {}", descriptor.input_reports.len());
        for (i, report) in descriptor.input_reports.iter().enumerate() {
            let report_id = report
                .report_id
                .map_or("None".to_string(), |id| u32::from(id).to_string());
            let size_bits: u32 = report.fields.iter().map(field_bits).sum();
            println!(
                "      [{}] Report ID: {}, Size: {} bits ({} bytes), Fields: {}",
                i,
                report_id,
                size_bits,
                size_bits.div_ceil(8),
                report.fields.len()
            );
            // Only show first few fields to avoid spam
            print_fields_summary("         ", &report.fields);
        }
        println!();
    }

    // Output reports
    if !descriptor.output_reports.is_empty() {
        println!("   📤 Output Reports: {}", descriptor.output_reports.len());
        for (i, report) in descriptor.output_reports.iter().enumerate() {
            let report_id = report
                .report_id
                .map_or("None".to_string(), |id| u32::from(id).to_string());
            let size_bits: u32 = report.fields.iter().map(field_bits).sum();
            println!(
                "      [{}] Report ID: {}, Size: {} bits ({} bytes), Fields: {}",
                i,
                report_id,
                size_bits,
                size_bits.div_ceil(8),
                report.fields.len()
            );
        }
        println!();
    }

    // Feature reports
    if !descriptor.features.is_empty() {
        println!("   🔧 Feature Reports: {}", descriptor.features.len());
        for (i, report) in descriptor.features.iter().enumerate() {
            let report_id = report
                .report_id
                .map_or("None".to_string(), |id| u32::from(id).to_string());
            let size_bits: u32 = report.fields.iter().map(field_bits).sum();
            println!(
                "      [{}] Report ID: {}, Size: {} bits ({} bytes), Fields: {}",
                i,
                report_id,
                size_bits,
                size_bits.div_ceil(8),
                report.fields.len()
            );
        }
        println!();
    } else {
        println!("   🔧 Feature Reports: None");
        println!();
    }

    // Summary table
    println!("📦 Report Summary:\n");
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.load_preset(comfy_table::presets::UTF8_BORDERS_ONLY);

    table.set_header(vec![
        Cell::new("Type").add_attribute(Attribute::Bold),
        Cell::new("Report ID").add_attribute(Attribute::Bold),
        Cell::new("Size").add_attribute(Attribute::Bold),
        Cell::new("Fields").add_attribute(Attribute::Bold),
    ]);

    for report in &descriptor.input_reports {
        let report_id = report
            .report_id
            .map_or("—".to_string(), |id| u32::from(id).to_string());
        let size_bits: u32 = report.fields.iter().map(field_bits).sum();
        table.add_row(vec![
            Cell::new("Input"),
            Cell::new(&report_id),
            Cell::new(format!("{} bytes", size_bits.div_ceil(8))),
            Cell::new(format!("{}", report.fields.len())),
        ]);
    }

    for report in &descriptor.output_reports {
        let report_id = report
            .report_id
            .map_or("—".to_string(), |id| u32::from(id).to_string());
        let size_bits: u32 = report.fields.iter().map(field_bits).sum();
        table.add_row(vec![
            Cell::new("Output"),
            Cell::new(&report_id),
            Cell::new(format!("{} bytes", size_bits.div_ceil(8))),
            Cell::new(format!("{}", report.fields.len())),
        ]);
    }

    for report in &descriptor.features {
        let report_id = report
            .report_id
            .map_or("—".to_string(), |id| u32::from(id).to_string());
        let size_bits: u32 = report.fields.iter().map(field_bits).sum();
        table.add_row(vec![
            Cell::new("Feature"),
            Cell::new(&report_id),
            Cell::new(format!("{} bytes", size_bits.div_ceil(8))),
            Cell::new(format!("{}", report.fields.len())),
        ]);
    }

    println!("{table}\n");

    // Key insights
    println!("💡 Key Insights:");

    let input_ids: Vec<u32> = descriptor
        .input_reports
        .iter()
        .filter_map(|r| r.report_id.map(u32::from))
        .collect();
    let output_ids: Vec<u32> = descriptor
        .output_reports
        .iter()
        .filter_map(|r| r.report_id.map(u32::from))
        .collect();
    let feature_ids: Vec<u32> = descriptor
        .features
        .iter()
        .filter_map(|r| r.report_id.map(u32::from))
        .collect();

    let mut all_ids: Vec<u32> = input_ids
        .iter()
        .chain(output_ids.iter())
        .chain(feature_ids.iter())
        .copied()
        .collect();
    all_ids.sort();
    all_ids.dedup();

    println!("   • Report IDs: {:?}", all_ids);
    println!(
        "   • Input reports: {}",
        if descriptor.input_reports.is_empty() {
            "✗ No"
        } else {
            "✓ Yes"
        }
    );
    println!(
        "   • Output reports: {}",
        if descriptor.output_reports.is_empty() {
            "✗ No"
        } else {
            "✓ Yes"
        }
    );
    println!(
        "   • Feature reports: {}",
        if descriptor.features.is_empty() {
            "✗ No"
        } else {
            "✓ Yes"
        }
    );

    if descriptor.features.is_empty() {
        println!("   • ⚠️  No Feature reports - must use Input/Output (read/write)");
    }

    if all_ids.contains(&1) {
        println!("   • Report ID 1 exists - this is what we use for MSI protocol");
    }

    let other_ids: Vec<u32> = all_ids.iter().filter(|&&id| id != 1).copied().collect();
    if !other_ids.is_empty() {
        println!(
            "   • 🔍 Unexplored Report IDs: {:?} - may have additional functionality",
            other_ids
        );
    }
}

/// Get the bit size of a field
fn field_bits(field: &ReportField) -> u32 {
    match field {
        ReportField::Variable(f) => f.bits.end - f.bits.start,
        ReportField::Array(f) => f.bits.end - f.bits.start,
        ReportField::Padding(f) => f.bits.end - f.bits.start,
    }
}

/// Print a summary of fields (avoid spam with many identical fields)
fn print_fields_summary(indent: &str, fields: &[ReportField]) {
    if fields.is_empty() {
        return;
    }

    // Count field types
    let mut variables = 0;
    let mut arrays = 0;
    let mut padding = 0;

    for field in fields {
        match field {
            ReportField::Variable(_) => variables += 1,
            ReportField::Array(_) => arrays += 1,
            ReportField::Padding(_) => padding += 1,
        }
    }

    // Show summary line
    let mut parts = Vec::new();
    if variables > 0 {
        parts.push(format!("{} Variable", variables));
    }
    if arrays > 0 {
        parts.push(format!("{} Array", arrays));
    }
    if padding > 0 {
        parts.push(format!("{} Padding", padding));
    }

    println!("{}Fields: {}", indent, parts.join(", "));

    // Show first field as example if there are variables
    if let Some(first) = fields.first() {
        if let ReportField::Variable(f) = first {
            let usage_str = format!("0x{:04X}:{:04X}", f.usage.page(), f.usage.id());
            let bits = f.bits.end - f.bits.start;
            println!(
                "{}  Example: {} bits each, usage {}, range {}..{}",
                indent,
                bits,
                usage_str,
                i32::from(f.logical_minimum),
                i32::from(f.logical_maximum)
            );
        }
    }
}

/// Get human-readable name for usage page
fn usage_page_name(page: u16) -> &'static str {
    match page {
        0x01 => "Generic Desktop",
        0x02 => "Simulation",
        0x03 => "VR",
        0x04 => "Sport",
        0x05 => "Game",
        0x06 => "Generic Device",
        0x07 => "Keyboard/Keypad",
        0x08 => "LED",
        0x09 => "Button",
        0x0A => "Ordinal",
        0x0B => "Telephony",
        0x0C => "Consumer",
        0x0D => "Digitizers",
        0x0E => "Haptics",
        0x0F => "PID",
        0x10 => "Unicode",
        0x14 => "Alphanumeric Display",
        0x40 => "Medical Instruments",
        0x80 => "Monitor",
        0x81 => "Monitor Enumerated",
        0x82 => "VESA Virtual Controls",
        0x83 => "VESA Command",
        0x84 => "Power Device",
        0x85 => "Battery System",
        0x8C => "Bar Code Scanner",
        0x8D => "Scale",
        0x8E => "MSR",
        0x90 => "Camera",
        0x91 => "Arcade",
        0xF1D0 => "FIDO Alliance",
        0xFF00..=0xFFFF => "Vendor Defined",
        _ => "Unknown",
    }
}
