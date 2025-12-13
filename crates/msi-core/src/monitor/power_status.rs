//! Monitor power status

use std::ops::Deref;

/// Power status read from feature 0x100
///
/// Typically 1 = on, 0 = standby. The exact values may vary by model.
/// Note: This was historically misnamed as "model_id" but doesn't identify
/// the monitor model - the USB PID is the actual model identifier.
#[derive(Debug, Clone, Copy, PartialEq, Eq, Hash)]
pub struct PowerStatus(u16);

impl PowerStatus {
    /// Create a new power status value
    pub fn new(value: u16) -> Self {
        Self(value)
    }

    /// Get the raw value
    pub fn value(&self) -> u16 {
        self.0
    }

    /// Check if monitor is powered on (value == 1)
    pub fn is_on(&self) -> bool {
        self.0 == 1
    }
}

impl From<u16> for PowerStatus {
    fn from(value: u16) -> Self {
        Self(value)
    }
}

impl Deref for PowerStatus {
    type Target = u16;

    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::fmt::Display for PowerStatus {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self.0 {
            1 => write!(f, "On"),
            0 => write!(f, "Standby"),
            v => write!(f, "Unknown ({v})"),
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[test]
    fn test_display() {
        assert_eq!(format!("{}", PowerStatus::new(1)), "On");
        assert_eq!(format!("{}", PowerStatus::new(0)), "Standby");
        assert_eq!(format!("{}", PowerStatus::new(99)), "Unknown (99)");
    }

    #[test]
    fn test_is_on() {
        assert!(PowerStatus::new(1).is_on());
        assert!(!PowerStatus::new(0).is_on());
        assert!(!PowerStatus::new(99).is_on());
    }

    #[test]
    fn test_value_and_from() {
        let status = PowerStatus::new(1);
        assert_eq!(status.value(), 1);
        assert_eq!(*status, 1);

        let status2: PowerStatus = 0u16.into();
        assert_eq!(status2.value(), 0);
    }

    #[test]
    fn test_hash() {
        let mut set = HashSet::new();
        set.insert(PowerStatus::new(1));
        assert!(set.contains(&PowerStatus::new(1)));
    }
}
