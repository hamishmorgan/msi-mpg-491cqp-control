//! List monitors command

use msi_core::Result;
use msi_core::catalog::Catalog;
use msi_core::device::DeviceIndex;
use msi_core::monitor::MonitorSession;

pub fn cmd_list(catalog: &Catalog, json: bool) -> Result<()> {
    let devices = catalog.enumerate_monitors()?;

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
                if let Ok(monitor) = MonitorSession::open(catalog, DeviceIndex::new(i))
                    && let Some(obj) = dev_json.as_object_mut()
                {
                    obj.insert("model".to_string(), json!(monitor.name()));
                }
                dev_json
            })
            .collect();

        let json_str = serde_json::to_string_pretty(&devices_json)
            .map_err(|e| msi_core::Error::ParseError(e.to_string()))?;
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
            if let Ok(monitor) = MonitorSession::open(catalog, DeviceIndex::new(i)) {
                print!(" - {}", monitor.name());
            }

            println!(" S/N:{}", serial);
        }
    }

    Ok(())
}
