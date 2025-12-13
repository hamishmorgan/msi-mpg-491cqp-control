//! MSI MPG 491CQP monitor definition
//!
//! This module contains the complete definition for the MSI MPG 491CQP
//! 49" ultrawide QD-OLED gaming monitor.

pub mod features;
pub mod groups;

use super::DeviceDefinition;
use crate::device::{ProductId, VendorId};
use crate::features::FeatureRegistry;

/// USB Vendor ID for MSI
const VID: u16 = 0x1462;

/// USB Product ID for MSI MPG 491CQP
const PID: u16 = 0x3FA4;

/// Create the complete definition for MSI MPG 491CQP
pub fn create_definition() -> DeviceDefinition {
    let registry = FeatureRegistry::new(features::create_features());
    let groups = groups::create_groups()
        .into_iter()
        .map(|g| (g.id, g))
        .collect();

    DeviceDefinition::new(
        VendorId::new(VID),
        ProductId::new(PID),
        "MSI MPG 491CQP",
        registry,
        groups,
    )
}

#[cfg(test)]
mod tests {
    use super::*;
    use crate::features::FeatureGroupId;

    #[test]
    fn test_definition_basic_info() {
        let def = create_definition();
        assert_eq!(def.name, "MSI MPG 491CQP");
        assert_eq!(*def.vid, 0x1462);
        assert_eq!(*def.pid, 0x3FA4);
    }

    #[test]
    fn test_definition_features() {
        let def = create_definition();
        let features = def.features();
        assert!(!features.is_empty());
        assert!(features.len() >= 60); // We have 66+ features
    }

    #[test]
    fn test_definition_feature_lookup() {
        let def = create_definition();

        // By name
        let brightness = def.get_feature_by_name("brightness");
        assert!(brightness.is_some());
        assert_eq!(brightness.unwrap().display_name, "Brightness");

        // By code
        let code = brightness.unwrap().code;
        let brightness2 = def.get_feature(&code);
        assert!(brightness2.is_some());
        assert_eq!(brightness2.unwrap().name, "brightness");
    }

    #[test]
    fn test_definition_groups() {
        let def = create_definition();
        let groups = def.groups();
        assert!(!groups.is_empty());

        // Check specific group exists
        let color_cal = def.get_group(FeatureGroupId::ColorCalibration);
        assert!(color_cal.is_some());
        assert_eq!(color_cal.unwrap().display_name, "Color Calibration");
    }
}
