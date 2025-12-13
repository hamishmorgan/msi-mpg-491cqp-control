//! Monitor configuration

use crate::device::ProductId;

/// Monitor configuration
#[derive(Debug, Clone)]
pub struct MonitorConfig {
    pub name: String,
    pub usb_pid: ProductId,
}

impl MonitorConfig {
    /// Load configuration for a specific monitor
    ///
    /// Configuration is determined by USB PID alone. Power status is informational.
    pub fn load(usb_pid: ProductId) -> Option<Self> {
        // For now, we only support MPG 491CQP
        match *usb_pid {
            0x3FA4 => Some(Self {
                name: "MSI MPG 491CQP".to_string(),
                usb_pid,
            }),
            _ => None,
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_load() {
        let config = MonitorConfig::load(ProductId::new(0x3FA4));
        assert!(config.is_some());
        assert_eq!(config.unwrap().name, "MSI MPG 491CQP");

        let unknown = MonitorConfig::load(ProductId::new(0x0000));
        assert!(unknown.is_none());
    }
}
