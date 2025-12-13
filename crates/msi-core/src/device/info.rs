//! USB device information

use super::{ManufacturerName, ProductId, ProductName, SerialNumber, VendorId};

/// Device information from USB descriptors
#[derive(Debug, Clone)]
pub struct Info {
    pub vendor_id: VendorId,
    pub product_id: ProductId,
    pub manufacturer: ManufacturerName,
    pub product: ProductName,
    pub serial_number: SerialNumber,
}

impl std::fmt::Display for Info {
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
        let info = Info {
            vendor_id: VendorId::new(0x1462),
            product_id: ProductId::new(0x3FA4),
            manufacturer: ManufacturerName::new_unchecked("MSI"),
            product: ProductName::new_unchecked("Gaming Controller"),
            serial_number: SerialNumber::new_unchecked("ABC123"),
        };

        let display = format!("{info}");
        assert!(display.contains("MSI"));
        assert!(display.contains("Gaming Controller"));
        assert!(display.contains("ABC123"));
        assert!(display.contains("1462"));
        assert!(display.contains("3fa4"));
    }
}
