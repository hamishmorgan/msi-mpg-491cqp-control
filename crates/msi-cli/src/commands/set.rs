//! Set feature value command

use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use msi_core::Result;

pub fn cmd_set(device_index: DeviceIndex, feature_name: &str, value_str: &str) -> Result<()> {
    let monitor = Monitor::open(device_index)?;

    // Use smart string parsing
    monitor.set_from_string(feature_name, value_str)?;

    tracing::info!("Set {} to {}", feature_name, value_str);

    Ok(())
}

