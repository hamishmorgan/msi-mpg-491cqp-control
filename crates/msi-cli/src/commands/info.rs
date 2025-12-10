//! Monitor info command

use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;

pub fn cmd_info(device_index: DeviceIndex, json: bool) -> Result<()> {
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

