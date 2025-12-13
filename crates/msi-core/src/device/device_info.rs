//! USB device information

use super::{ManufacturerName, ProductId, ProductName, SerialNumber, VendorId};

/// Device information from USB descriptors
#[derive(Debug, Clone)]
pub struct DeviceInfo {
    pub vendor_id: VendorId,
    pub product_id: ProductId,
    pub manufacturer: ManufacturerName,
    pub product: ProductName,
    pub serial_number: SerialNumber,
}

impl std::fmt::Display for DeviceInfo {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(
            f,
            "{} {} (VID:{} PID:{}, S/N:{})",
            self.manufacturer, self.product, self.vendor_id, self.product_id, self.serial_number
        )
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_display() {
        let info = DeviceInfo {
            vendor_id: VendorId::new(0x1462),
            product_id: ProductId::new(0x3FA4),
            manufacturer: ManufacturerName::try_new("MSI".to_string()).unwrap(),
            product: ProductName::try_new("Gaming Controller".to_string()).unwrap(),
            serial_number: SerialNumber::try_new("ABC123".to_string()).unwrap(),
        };

        let display = format!("{info}");
        assert!(display.contains("MSI"));
        assert!(display.contains("Gaming Controller"));
        assert!(display.contains("ABC123"));
        assert!(display.contains("1462"));
        assert!(display.contains("3fa4"));
    }
}
