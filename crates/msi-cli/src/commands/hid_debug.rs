//! HID protocol debugging commands

use comfy_table::{Attribute, Cell, ContentArrangement, Table};
use msi_core::device::HidDevice;
use msi_core::types::DeviceIndex;
use msi_core::Result;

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

    // Device info table
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.load_preset(comfy_table::presets::NOTHING);

    table.add_row(vec![
        Cell::new("Device").add_attribute(Attribute::Bold),
        Cell::new(format!("{:04X}:{:04X}", device_info.vendor_id(), device_info.product_id())),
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
        Cell::new(format!("0x{:04X} ({})",
            device_info.usage_page(),
            usage_page_name(device_info.usage_page()))),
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
        Ok(descriptor) => {
            println!("   Length: {} bytes\n", descriptor.len());

            // Hex dump
            print_descriptor_hex(&descriptor);
            println!();

            // Parse and display structured info
            let parsed = parse_descriptor(&descriptor);
            display_parsed_descriptor(&parsed);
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
                let preview: Vec<String> = data.iter().take(8).map(|b| format!("{:02x}", b)).collect();
                println!("   Report ID {}: ✓ {} bytes [{}...]",
                         report_id, data.len(), preview.join(" "));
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
        command[0] = report_id;  // Variable report ID
        command[1..9].copy_from_slice(b"5800400\r");  // GET brightness
        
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
        let ascii: String = chunk.iter()
            .map(|&b| if (0x20..=0x7e).contains(&b) { b as char } else { '.' })
            .collect();
        println!("   {:04x}: {:48} {}", i * 16, hex.join(" "), ascii);
    }
}

/// Parsed HID descriptor information
#[derive(Debug, Default)]
struct ParsedDescriptor {
    usage_page: u16,
    usage: u16,
    reports: Vec<ReportInfo>,
    items: Vec<DescriptorItem>,
}

#[derive(Debug, Clone)]
struct ReportInfo {
    id: u8,
    report_type: ReportType,
    size_bits: u32,
    count: u32,
}

#[derive(Debug, Clone)]
struct DescriptorItem {
    offset: usize,
    item: HidItem,
    value: u32,
    indent: usize,
}

// ============================================================================
// HID Report Descriptor Types (USB HID Specification 1.11)
// ============================================================================

/// HID Item Type - determines how to interpret the tag
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
#[repr(u8)]
enum ItemType {
    /// Main items define or group data fields
    Main = 0,
    /// Global items describe data characteristics that apply to subsequent items
    Global = 1,
    /// Local items define characteristics of individual controls
    Local = 2,
    /// Reserved for future use
    Reserved = 3,
}

impl ItemType {
    fn from_bits(bits: u8) -> Self {
        match bits & 0x03 {
            0 => Self::Main,
            1 => Self::Global,
            2 => Self::Local,
            _ => Self::Reserved,
        }
    }
}

/// Main Item Tags (ItemType::Main)
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
#[repr(u8)]
enum MainTag {
    Input = 0x08,
    Output = 0x09,
    Collection = 0x0A,
    Feature = 0x0B,
    EndCollection = 0x0C,
    Unknown(u8),
}

impl MainTag {
    fn from_bits(bits: u8) -> Self {
        match bits {
            0x08 => Self::Input,
            0x09 => Self::Output,
            0x0A => Self::Collection,
            0x0B => Self::Feature,
            0x0C => Self::EndCollection,
            other => Self::Unknown(other),
        }
    }
}

impl std::fmt::Display for MainTag {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Input => write!(f, "Input"),
            Self::Output => write!(f, "Output"),
            Self::Collection => write!(f, "Collection"),
            Self::Feature => write!(f, "Feature"),
            Self::EndCollection => write!(f, "End Collection"),
            Self::Unknown(v) => write!(f, "Unknown Main(0x{:02X})", v),
        }
    }
}

/// Global Item Tags (ItemType::Global)
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
#[repr(u8)]
enum GlobalTag {
    UsagePage = 0x00,
    LogicalMin = 0x01,
    LogicalMax = 0x02,
    PhysicalMin = 0x03,
    PhysicalMax = 0x04,
    UnitExponent = 0x05,
    Unit = 0x06,
    ReportSize = 0x07,
    ReportId = 0x08,
    ReportCount = 0x09,
    Push = 0x0A,
    Pop = 0x0B,
    Unknown(u8),
}

impl GlobalTag {
    fn from_bits(bits: u8) -> Self {
        match bits {
            0x00 => Self::UsagePage,
            0x01 => Self::LogicalMin,
            0x02 => Self::LogicalMax,
            0x03 => Self::PhysicalMin,
            0x04 => Self::PhysicalMax,
            0x05 => Self::UnitExponent,
            0x06 => Self::Unit,
            0x07 => Self::ReportSize,
            0x08 => Self::ReportId,
            0x09 => Self::ReportCount,
            0x0A => Self::Push,
            0x0B => Self::Pop,
            other => Self::Unknown(other),
        }
    }
}

impl std::fmt::Display for GlobalTag {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::UsagePage => write!(f, "Usage Page"),
            Self::LogicalMin => write!(f, "Logical Min"),
            Self::LogicalMax => write!(f, "Logical Max"),
            Self::PhysicalMin => write!(f, "Physical Min"),
            Self::PhysicalMax => write!(f, "Physical Max"),
            Self::UnitExponent => write!(f, "Unit Exponent"),
            Self::Unit => write!(f, "Unit"),
            Self::ReportSize => write!(f, "Report Size"),
            Self::ReportId => write!(f, "Report ID"),
            Self::ReportCount => write!(f, "Report Count"),
            Self::Push => write!(f, "Push"),
            Self::Pop => write!(f, "Pop"),
            Self::Unknown(v) => write!(f, "Unknown Global(0x{:02X})", v),
        }
    }
}

/// Local Item Tags (ItemType::Local)
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
#[repr(u8)]
enum LocalTag {
    Usage = 0x00,
    UsageMin = 0x01,
    UsageMax = 0x02,
    DesignatorIndex = 0x03,
    DesignatorMin = 0x04,
    DesignatorMax = 0x05,
    StringIndex = 0x07,
    StringMin = 0x08,
    StringMax = 0x09,
    Delimiter = 0x0A,
    Unknown(u8),
}

impl LocalTag {
    fn from_bits(bits: u8) -> Self {
        match bits {
            0x00 => Self::Usage,
            0x01 => Self::UsageMin,
            0x02 => Self::UsageMax,
            0x03 => Self::DesignatorIndex,
            0x04 => Self::DesignatorMin,
            0x05 => Self::DesignatorMax,
            0x07 => Self::StringIndex,
            0x08 => Self::StringMin,
            0x09 => Self::StringMax,
            0x0A => Self::Delimiter,
            other => Self::Unknown(other),
        }
    }
}

impl std::fmt::Display for LocalTag {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Usage => write!(f, "Usage"),
            Self::UsageMin => write!(f, "Usage Min"),
            Self::UsageMax => write!(f, "Usage Max"),
            Self::DesignatorIndex => write!(f, "Designator Index"),
            Self::DesignatorMin => write!(f, "Designator Min"),
            Self::DesignatorMax => write!(f, "Designator Max"),
            Self::StringIndex => write!(f, "String Index"),
            Self::StringMin => write!(f, "String Min"),
            Self::StringMax => write!(f, "String Max"),
            Self::Delimiter => write!(f, "Delimiter"),
            Self::Unknown(v) => write!(f, "Unknown Local(0x{:02X})", v),
        }
    }
}

/// A fully parsed HID descriptor item
#[derive(Debug, Clone, Copy)]
enum HidItem {
    Main(MainTag),
    Global(GlobalTag),
    Local(LocalTag),
    Reserved(u8),
}

impl HidItem {
    fn parse(item_type_bits: u8, tag_bits: u8) -> Self {
        match ItemType::from_bits(item_type_bits) {
            ItemType::Main => Self::Main(MainTag::from_bits(tag_bits)),
            ItemType::Global => Self::Global(GlobalTag::from_bits(tag_bits)),
            ItemType::Local => Self::Local(LocalTag::from_bits(tag_bits)),
            ItemType::Reserved => Self::Reserved(tag_bits),
        }
    }
}

impl std::fmt::Display for HidItem {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Main(tag) => write!(f, "{}", tag),
            Self::Global(tag) => write!(f, "{}", tag),
            Self::Local(tag) => write!(f, "{}", tag),
            Self::Reserved(v) => write!(f, "Reserved(0x{:02X})", v),
        }
    }
}

/// Report type for summary table
#[derive(Debug, Clone, Copy, PartialEq)]
enum ReportType {
    Input,
    Output,
    Feature,
}

impl std::fmt::Display for ReportType {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Input => write!(f, "Input"),
            Self::Output => write!(f, "Output"),
            Self::Feature => write!(f, "Feature"),
        }
    }
}

/// Parse HID report descriptor into structured data
fn parse_descriptor(data: &[u8]) -> ParsedDescriptor {
    let mut result = ParsedDescriptor::default();

    // Global state (persists across items)
    let mut current_report_id: u8 = 0;
    let mut report_size: u32 = 0;
    let mut report_count: u32 = 0;
    let mut indent: usize = 0;

    let mut i = 0;
    while i < data.len() {
        let prefix = data[i];

        // Parse item size (bits 0-1)
        let size = match prefix & 0x03 {
            0 => 0,
            1 => 1,
            2 => 2,
            3 => 4,
            _ => unreachable!(),
        };

        // Parse item type (bits 2-3) and tag (bits 4-7)
        let item_type_bits = (prefix >> 2) & 0x03;
        let tag_bits = (prefix >> 4) & 0x0F;
        let item = HidItem::parse(item_type_bits, tag_bits);

        if i + 1 + size > data.len() {
            break;
        }

        // Parse value (little-endian)
        let value: u32 = match size {
            0 => 0,
            1 => data[i + 1] as u32,
            2 => u16::from_le_bytes([data[i + 1], data[i + 2]]) as u32,
            4 => u32::from_le_bytes([data[i + 1], data[i + 2], data[i + 3], data[i + 4]]),
            _ => unreachable!(),
        };

        // Handle indent for End Collection (before recording)
        if matches!(item, HidItem::Main(MainTag::EndCollection)) {
            indent = indent.saturating_sub(2);
        }

        // Record the item
        result.items.push(DescriptorItem {
            offset: i,
            item,
            value,
            indent,
        });

        // Update indent for Collection (after recording)
        if matches!(item, HidItem::Main(MainTag::Collection)) {
            indent += 2;
        }

        // Update global state and collect report definitions
        match item {
            HidItem::Global(GlobalTag::UsagePage) => result.usage_page = value as u16,
            HidItem::Global(GlobalTag::ReportSize) => report_size = value,
            HidItem::Global(GlobalTag::ReportId) => current_report_id = value as u8,
            HidItem::Global(GlobalTag::ReportCount) => report_count = value,
            HidItem::Local(LocalTag::Usage) => result.usage = value as u16,
            HidItem::Main(MainTag::Input) => {
                result.reports.push(ReportInfo {
                    id: current_report_id,
                    report_type: ReportType::Input,
                    size_bits: report_size,
                    count: report_count,
                });
            }
            HidItem::Main(MainTag::Output) => {
                result.reports.push(ReportInfo {
                    id: current_report_id,
                    report_type: ReportType::Output,
                    size_bits: report_size,
                    count: report_count,
                });
            }
            HidItem::Main(MainTag::Feature) => {
                result.reports.push(ReportInfo {
                    id: current_report_id,
                    report_type: ReportType::Feature,
                    size_bits: report_size,
                    count: report_count,
                });
            }
            _ => {} // Other items already recorded
        }

        i += 1 + size;
    }

    result
}

/// Display parsed descriptor in a readable format
fn display_parsed_descriptor(parsed: &ParsedDescriptor) {
    println!("📊 Descriptor Analysis:\n");

    // Summary
    println!("   Usage Page: 0x{:04X} ({})", parsed.usage_page, usage_page_name(parsed.usage_page));
    println!("   Usage: 0x{:04X}", parsed.usage);
    println!();

    // Full item list with tree structure
    println!("📝 Descriptor Items:\n");
    for item in &parsed.items {
        let value_display = format_item_value(item.item, item.value);
        println!("   {:04x}: {:indent$}{}: {}",
            item.offset,
            "",
            item.item,
            value_display,
            indent = item.indent
        );
    }
    println!();

    // Report table
    println!("📦 Report Summary:\n");
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.load_preset(comfy_table::presets::UTF8_BORDERS_ONLY);

    table.set_header(vec![
        Cell::new("Report ID").add_attribute(Attribute::Bold),
        Cell::new("Type").add_attribute(Attribute::Bold),
        Cell::new("Size").add_attribute(Attribute::Bold),
        Cell::new("Count").add_attribute(Attribute::Bold),
        Cell::new("Total Bytes").add_attribute(Attribute::Bold),
    ]);

    // Group by report ID
    let mut report_ids: Vec<u8> = parsed.reports.iter().map(|r| r.id).collect();
    report_ids.sort();
    report_ids.dedup();

    for id in &report_ids {
        let reports_for_id: Vec<_> = parsed.reports.iter().filter(|r| r.id == *id).collect();
        for report in reports_for_id {
            let total_bytes = (report.size_bits * report.count) / 8;
            table.add_row(vec![
                Cell::new(format!("{}", report.id)),
                Cell::new(format!("{}", report.report_type)),
                Cell::new(format!("{} bits", report.size_bits)),
                Cell::new(format!("{}", report.count)),
                Cell::new(format!("{} bytes", total_bytes)),
            ]);
        }
    }

    println!("{table}\n");

    // Key insights
    println!("💡 Key Insights:");

    let unique_ids: Vec<u8> = report_ids.clone();
    println!("   • {} Report ID(s) defined: {:?}", unique_ids.len(), unique_ids);

    let has_input = parsed.reports.iter().any(|r| r.report_type == ReportType::Input);
    let has_output = parsed.reports.iter().any(|r| r.report_type == ReportType::Output);
    let has_feature = parsed.reports.iter().any(|r| r.report_type == ReportType::Feature);

    println!("   • Input reports: {}", if has_input { "✓ Yes" } else { "✗ No" });
    println!("   • Output reports: {}", if has_output { "✓ Yes" } else { "✗ No" });
    println!("   • Feature reports: {}", if has_feature { "✓ Yes" } else { "✗ No" });

    if !has_feature {
        println!("   • ⚠️  No Feature reports - must use Input/Output (read/write)");
    }

    // Check if we're using report ID 1
    if unique_ids.contains(&1) {
        println!("   • Report ID 1 exists - this is what we use for MSI protocol");
    }

    // Check for other report IDs we might explore
    let other_ids: Vec<u8> = unique_ids.iter().filter(|&&id| id != 1).copied().collect();
    if !other_ids.is_empty() {
        println!("   • 🔍 Unexplored Report IDs: {:?} - may have additional functionality", other_ids);
    }
}

/// Format item value with context-aware display
fn format_item_value(item: HidItem, value: u32) -> String {
    match item {
        // Global items
        HidItem::Global(GlobalTag::UsagePage) => {
            format!("0x{:04X} ({})", value, usage_page_name(value as u16))
        }
        HidItem::Global(GlobalTag::ReportSize | GlobalTag::ReportCount) => {
            format!("{}", value)
        }
        HidItem::Global(GlobalTag::ReportId) => {
            format!("{}", value)
        }
        HidItem::Global(GlobalTag::LogicalMin | GlobalTag::LogicalMax |
                        GlobalTag::PhysicalMin | GlobalTag::PhysicalMax) => {
            format!("{}", value)
        }

        // Local items
        HidItem::Local(LocalTag::Usage | LocalTag::UsageMin | LocalTag::UsageMax) => {
            format!("0x{:04X}", value)
        }

        // Main items
        HidItem::Main(MainTag::Collection) => {
            let coll_type = match value {
                0x00 => "Physical",
                0x01 => "Application",
                0x02 => "Logical",
                0x03 => "Report",
                0x04 => "Named Array",
                0x05 => "Usage Switch",
                0x06 => "Usage Modifier",
                _ => "Vendor Defined",
            };
            format!("0x{:02X} ({})", value, coll_type)
        }
        HidItem::Main(MainTag::EndCollection) => String::new(),
        HidItem::Main(MainTag::Input | MainTag::Output | MainTag::Feature) => {
            let mut flags = Vec::new();
            if value & 0x01 != 0 { flags.push("Constant"); } else { flags.push("Data"); }
            if value & 0x02 != 0 { flags.push("Variable"); } else { flags.push("Array"); }
            if value & 0x04 != 0 { flags.push("Relative"); } else { flags.push("Absolute"); }
            if value & 0x08 != 0 { flags.push("Wrap"); }
            if value & 0x10 != 0 { flags.push("NonLinear"); }
            if value & 0x20 != 0 { flags.push("NoPreferred"); }
            if value & 0x40 != 0 { flags.push("NullState"); }
            if value & 0x100 != 0 { flags.push("Buffered"); }
            format!("0x{:02X} ({})", value, flags.join(", "))
        }

        // Catch-all for unknown/other items
        _ => format!("0x{:X} ({})", value, value),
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
