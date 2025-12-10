//! Monitor info command

use comfy_table::{Attribute, Cell, ContentArrangement, Table, TableComponent};
use msi_core::features::{FeatureCode, FEATURE_REGISTRY};
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;

/// Structured monitor information for display
#[derive(Debug, Clone)]
struct MonitorInfoDisplay {
    // USB Hardware
    usb_vid: String,
    usb_pid: String,
    manufacturer: String,
    product: String,
    serial_number: String,

    // Monitor Identity
    model_name: String,
    model_id: String,
    firmware_version: String,
    uart_version: String,
    display_controller_id: Option<String>,

    // Feature Statistics
    total_features: usize,
    writable_features: usize,
    readonly_features: usize,
    categories: Vec<String>,
}

pub fn cmd_info(device_index: DeviceIndex, json: bool) -> Result<()> {
    let monitor = Monitor::open(device_index)?;
    let display_info = gather_info(&monitor)?;

    if json {
        output_info_json(&display_info)
    } else {
        output_info_table(&display_info)
    }
}

/// Gather all monitor information
fn gather_info(monitor: &Monitor) -> Result<MonitorInfoDisplay> {
    let info = monitor.info();

    // Try to read display controller ID (may not be available on all monitors)
    let display_controller_id = monitor
        .get_feature(FeatureCode::DISPLAY_CONTROLLER_ID)
        .ok()
        .map(|v| format!("V{}", v));

    // Gather feature statistics from registry
    let all_features = FEATURE_REGISTRY.all();
    let writable = all_features.iter().filter(|f| !f.read_only).count();
    let readonly = all_features.iter().filter(|f| f.read_only).count();

    // Get unique categories
    let mut categories: Vec<String> = all_features
        .iter()
        .map(|f| f.category.as_str().to_string())
        .collect::<std::collections::HashSet<_>>()
        .into_iter()
        .collect();
    categories.sort();

    Ok(MonitorInfoDisplay {
        usb_vid: format!("0x{:04X}", info.usb_vid.value()),
        usb_pid: format!("0x{:04X}", info.usb_pid.value()),
        manufacturer: info.manufacturer.to_string(),
        product: info.product.to_string(),
        serial_number: info.serial_number.to_string(),
        model_name: monitor.config().name.clone(),
        model_id: info.model_id.to_string(),
        firmware_version: info.firmware_version.to_string(),
        uart_version: info.uart_version.clone(),
        display_controller_id,
        total_features: all_features.len(),
        writable_features: writable,
        readonly_features: readonly,
        categories,
    })
}

/// Output info as JSON
fn output_info_json(info: &MonitorInfoDisplay) -> Result<()> {
    use serde_json::json;

    let info_json = json!({
        "hardware": {
            "usb_vid": info.usb_vid,
            "usb_pid": info.usb_pid,
            "manufacturer": info.manufacturer,
            "product": info.product,
            "serial_number": info.serial_number,
        },
        "monitor": {
            "model_name": info.model_name,
            "model_id": info.model_id,
            "firmware_version": info.firmware_version,
            "uart_version": info.uart_version,
            "display_controller_id": info.display_controller_id,
        },
        "features": {
            "total": info.total_features,
            "writable": info.writable_features,
            "readonly": info.readonly_features,
            "categories": info.categories,
        }
    });

    let json_str = serde_json::to_string_pretty(&info_json)
        .map_err(|e| msi_core::MonitorError::ParseError(e.to_string()))?;
    println!("{}", json_str);
    Ok(())
}

/// Output info as formatted table
fn output_info_table(info: &MonitorInfoDisplay) -> Result<()> {
    let mut table = Table::new();
    table.set_content_arrangement(ContentArrangement::Dynamic);
    table.load_preset(comfy_table::presets::NOTHING);
    table.set_style(TableComponent::HeaderLines, '─');

    table.set_header(vec![
        Cell::new("Monitor Information").add_attribute(Attribute::Bold),
        Cell::new("").add_attribute(Attribute::Bold),
    ]);

    // Hardware section
    table.add_row(vec!["", ""]);
    table.add_row(vec![
        Cell::new("USB Hardware").add_attribute(Attribute::Bold),
        Cell::new(""),
    ]);
    table.add_row(vec![
        Cell::new("  Vendor ID").add_attribute(Attribute::Bold),
        Cell::new(&info.usb_vid),
    ]);
    table.add_row(vec![
        Cell::new("  Product ID").add_attribute(Attribute::Bold),
        Cell::new(&info.usb_pid),
    ]);
    table.add_row(vec![
        Cell::new("  Manufacturer").add_attribute(Attribute::Bold),
        Cell::new(&info.manufacturer),
    ]);
    table.add_row(vec![
        Cell::new("  Product").add_attribute(Attribute::Bold),
        Cell::new(&info.product),
    ]);
    table.add_row(vec![
        Cell::new("  Serial Number").add_attribute(Attribute::Bold),
        Cell::new(&info.serial_number),
    ]);

    // Monitor identity section
    table.add_row(vec!["", ""]);
    table.add_row(vec![
        Cell::new("Monitor Identity").add_attribute(Attribute::Bold),
        Cell::new(""),
    ]);
    table.add_row(vec![
        Cell::new("  Model").add_attribute(Attribute::Bold),
        Cell::new(&info.model_name),
    ]);
    table.add_row(vec![
        Cell::new("  Model ID").add_attribute(Attribute::Bold),
        Cell::new(&info.model_id),
    ]);
    table.add_row(vec![
        Cell::new("  Firmware").add_attribute(Attribute::Bold),
        Cell::new(&info.firmware_version),
    ]);
    table.add_row(vec![
        Cell::new("  UART Version").add_attribute(Attribute::Bold),
        Cell::new(&info.uart_version),
    ]);
    if let Some(ref controller_id) = info.display_controller_id {
        table.add_row(vec![
            Cell::new("  Display Controller").add_attribute(Attribute::Bold),
            Cell::new(controller_id.as_str()),
        ]);
    }

    // Feature support section
    table.add_row(vec!["", ""]);
    table.add_row(vec![
        Cell::new("Feature Support").add_attribute(Attribute::Bold),
        Cell::new(""),
    ]);

    let total_str = info.total_features.to_string();
    let writable_str = info.writable_features.to_string();
    let readonly_str = info.readonly_features.to_string();
    let categories_str = info.categories.join(", ");

    table.add_row(vec![
        Cell::new("  Total Features").add_attribute(Attribute::Bold),
        Cell::new(&total_str),
    ]);
    table.add_row(vec![
        Cell::new("  Writable").add_attribute(Attribute::Bold),
        Cell::new(&writable_str),
    ]);
    table.add_row(vec![
        Cell::new("  Read-only").add_attribute(Attribute::Bold),
        Cell::new(&readonly_str),
    ]);
    table.add_row(vec![
        Cell::new("  Categories").add_attribute(Attribute::Bold),
        Cell::new(&categories_str),
    ]);

    println!("{}", table);
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_monitor_info_display_structure() {
        // Test that MonitorInfoDisplay can be constructed
        let info = MonitorInfoDisplay {
            usb_vid: "0x1462".to_string(),
            usb_pid: "0x3FA4".to_string(),
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "TEST123".to_string(),
            model_name: "MSI MPG 491CQP".to_string(),
            model_id: "0x0001".to_string(),
            firmware_version: "v1.3".to_string(),
            uart_version: "00".to_string(),
            display_controller_id: Some("V59".to_string()),
            total_features: 68,
            writable_features: 60,
            readonly_features: 8,
            categories: vec!["Display".to_string(), "Gaming".to_string()],
        };

        // Basic field checks
        assert_eq!(info.usb_vid, "0x1462");
        assert_eq!(info.model_name, "MSI MPG 491CQP");
        assert_eq!(info.total_features, 68);
        assert_eq!(info.writable_features + info.readonly_features, 68);
    }

    #[test]
    fn test_output_info_json_structure() {
        let info = MonitorInfoDisplay {
            usb_vid: "0x1462".to_string(),
            usb_pid: "0x3FA4".to_string(),
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "TEST123".to_string(),
            model_name: "MSI MPG 491CQP".to_string(),
            model_id: "0x0001".to_string(),
            firmware_version: "v1.3".to_string(),
            uart_version: "00".to_string(),
            display_controller_id: Some("V59".to_string()),
            total_features: 68,
            writable_features: 60,
            readonly_features: 8,
            categories: vec!["Display".to_string(), "Gaming".to_string()],
        };

        // Test JSON output doesn't panic and produces valid JSON
        // We can't easily capture stdout in tests, but we can verify the function runs
        // In a real scenario, we'd refactor to return the JSON string
        let result = output_info_json(&info);
        assert!(result.is_ok());
    }

    #[test]
    fn test_output_info_table_runs() {
        let info = MonitorInfoDisplay {
            usb_vid: "0x1462".to_string(),
            usb_pid: "0x3FA4".to_string(),
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "TEST123".to_string(),
            model_name: "MSI MPG 491CQP".to_string(),
            model_id: "0x0001".to_string(),
            firmware_version: "v1.3".to_string(),
            uart_version: "00".to_string(),
            display_controller_id: None, // Test with missing controller ID
            total_features: 68,
            writable_features: 60,
            readonly_features: 8,
            categories: vec!["Display".to_string()],
        };

        // Test table output doesn't panic
        let result = output_info_table(&info);
        assert!(result.is_ok());
    }

    #[test]
    fn test_monitor_info_display_with_all_fields() {
        let info = MonitorInfoDisplay {
            usb_vid: "0x1462".to_string(),
            usb_pid: "0x3FA4".to_string(),
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "ABC123".to_string(),
            model_name: "MSI MPG 491CQP".to_string(),
            model_id: "0x4000".to_string(),
            firmware_version: "v2.0".to_string(),
            uart_version: "0V59".to_string(),
            display_controller_id: Some("V59".to_string()),
            total_features: 70,
            writable_features: 50,
            readonly_features: 20,
            categories: vec![
                "Audio".to_string(),
                "Display".to_string(),
                "Gaming".to_string(),
            ],
        };

        // Verify all fields are accessible
        assert!(!info.usb_vid.is_empty());
        assert!(!info.manufacturer.is_empty());
        assert!(info.display_controller_id.is_some());
        assert_eq!(info.categories.len(), 3);
    }

    #[test]
    fn test_monitor_info_display_without_controller_id() {
        let info = MonitorInfoDisplay {
            usb_vid: "0x1462".to_string(),
            usb_pid: "0x3FA4".to_string(),
            manufacturer: "MSI".to_string(),
            product: "Gaming Controller".to_string(),
            serial_number: "ABC123".to_string(),
            model_name: "MSI MPG 491CQP".to_string(),
            model_id: "0x0001".to_string(),
            firmware_version: "v1.3".to_string(),
            uart_version: "00".to_string(),
            display_controller_id: None, // Some monitors might not have this
            total_features: 68,
            writable_features: 60,
            readonly_features: 8,
            categories: vec![],
        };

        // Should handle missing controller ID gracefully
        let result = output_info_table(&info);
        assert!(result.is_ok());
    }

    #[test]
    fn test_feature_count_consistency() {
        let info = MonitorInfoDisplay {
            usb_vid: "0x1462".to_string(),
            usb_pid: "0x3FA4".to_string(),
            manufacturer: "MSI".to_string(),
            product: "Test".to_string(),
            serial_number: "123".to_string(),
            model_name: "Test Monitor".to_string(),
            model_id: "0x0001".to_string(),
            firmware_version: "v1.0".to_string(),
            uart_version: "00".to_string(),
            display_controller_id: None,
            total_features: 100,
            writable_features: 60,
            readonly_features: 40,
            categories: vec![],
        };

        // Total should equal writable + readonly
        assert_eq!(
            info.total_features,
            info.writable_features + info.readonly_features
        );
    }
}


