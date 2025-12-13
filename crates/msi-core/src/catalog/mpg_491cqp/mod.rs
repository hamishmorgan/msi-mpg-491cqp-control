//! MSI MPG 491CQP monitor definition
//!
//! This module contains the complete definition for the MSI MPG 491CQP
//! 49" ultrawide QD-OLED gaming monitor.

pub mod features;
pub mod groups;

use super::{Definition, FeatureRegistry};
use crate::device::{ProductId, VendorId};
use crate::features::{FeatureGroup, FeatureGroupId};
use std::collections::HashMap;
use std::sync::LazyLock;

/// USB Vendor ID for MSI
pub const VID: u16 = 0x1462;

/// USB Product ID for MSI MPG 491CQP
pub const PID: u16 = 0x3FA4;

/// Feature registry for MPG 491CQP (lazily initialized)
static REGISTRY: LazyLock<FeatureRegistry> =
    LazyLock::new(|| FeatureRegistry::new(features::create_features()));

/// Feature groups for MPG 491CQP (lazily initialized)
static GROUPS: LazyLock<HashMap<FeatureGroupId, FeatureGroup>> = LazyLock::new(|| {
    groups::create_groups()
        .into_iter()
        .map(|g| (g.id, g))
        .collect()
});

/// Complete definition for MSI MPG 491CQP
pub static DEFINITION: Definition = Definition::new(
    VendorId::new(VID),
    ProductId::new(PID),
    "MSI MPG 491CQP",
    &REGISTRY,
    &GROUPS,
);

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_definition_basic_info() {
        assert_eq!(DEFINITION.name, "MSI MPG 491CQP");
        assert_eq!(*DEFINITION.vid, 0x1462);
        assert_eq!(*DEFINITION.pid, 0x3FA4);
    }

    #[test]
    fn test_definition_features() {
        let features = DEFINITION.features();
        assert!(!features.is_empty());
        assert!(features.len() >= 60); // We have 66+ features
    }

    #[test]
    fn test_definition_feature_lookup() {
        // By name
        let brightness = DEFINITION.get_feature_by_name("brightness");
        assert!(brightness.is_some());
        assert_eq!(brightness.unwrap().display_name, "Brightness");

        // By code
        let code = brightness.unwrap().code;
        let brightness2 = DEFINITION.get_feature(&code);
        assert!(brightness2.is_some());
        assert_eq!(brightness2.unwrap().name, "brightness");
    }

    #[test]
    fn test_definition_groups() {
        let groups = DEFINITION.groups();
        assert!(!groups.is_empty());

        // Check specific group exists
        let color_cal = DEFINITION.get_group(FeatureGroupId::ColorCalibration);
        assert!(color_cal.is_some());
        assert_eq!(color_cal.unwrap().display_name, "Color Calibration");
    }
}
