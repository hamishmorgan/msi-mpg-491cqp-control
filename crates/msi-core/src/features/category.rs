//! Feature category for organization and display grouping

/// Feature category for organization and display grouping
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub enum Category {
    Display,
    Input,
    Gaming,
    KVM,
    RGB,
    OLED,
    Audio,
    Power,
    OSD,
    System,
}

impl Category {
    /// Returns all categories in display order
    pub fn all() -> &'static [Category] {
        &[
            Self::Display,
            Self::Input,
            Self::Gaming,
            Self::KVM,
            Self::Audio,
            Self::RGB,
            Self::OLED,
            Self::Power,
            Self::OSD,
            Self::System,
        ]
    }

    pub fn as_str(&self) -> &'static str {
        match self {
            Self::Display => "Display",
            Self::Input => "Video Inputs",
            Self::Gaming => "Gaming",
            Self::KVM => "KVM",
            Self::RGB => "RGB",
            Self::OLED => "OLED",
            Self::Audio => "Audio",
            Self::Power => "Power",
            Self::OSD => "OSD",
            Self::System => "System",
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_as_str() {
        assert_eq!(Category::Display.as_str(), "Display");
        assert_eq!(Category::Gaming.as_str(), "Gaming");
        assert_eq!(Category::KVM.as_str(), "KVM");
    }

    #[test]
    fn test_all() {
        let categories = Category::all();
        assert_eq!(categories.len(), 10);
        assert!(categories.contains(&Category::Display));
        assert!(categories.contains(&Category::System));
    }
}
