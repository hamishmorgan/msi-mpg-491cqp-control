//! HID report buffer type
//!
//! This module defines the `Report` type, which is the fundamental unit of
//! communication with HID devices. Reports are fixed-size byte buffers.

/// HID report size (1 byte report ID + 64 bytes payload)
pub const HID_REPORT_SIZE: usize = 65;

/// Report ID for MSI monitor commands
pub const REPORT_ID: u8 = 0x01;

/// A fixed-size HID report buffer
///
/// This is the fundamental unit of communication with the device.
/// Reports are 65 bytes: 1 byte report ID + 64 bytes payload.
#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub struct Report([u8; HID_REPORT_SIZE]);

impl Report {
    /// Create a new zeroed report
    pub const fn new() -> Self {
        Self([0u8; HID_REPORT_SIZE])
    }

    /// Create a report from a byte array
    pub const fn from_bytes(bytes: [u8; HID_REPORT_SIZE]) -> Self {
        Self(bytes)
    }

    /// Get the report as a byte slice
    pub fn as_bytes(&self) -> &[u8; HID_REPORT_SIZE] {
        &self.0
    }

    /// Get the report as a mutable byte slice
    pub fn as_bytes_mut(&mut self) -> &mut [u8; HID_REPORT_SIZE] {
        &mut self.0
    }

    /// Convert to a Vec for cases that need owned data
    pub fn to_vec(&self) -> Vec<u8> {
        self.0.to_vec()
    }
}

impl Default for Report {
    fn default() -> Self {
        Self::new()
    }
}

impl AsRef<[u8]> for Report {
    fn as_ref(&self) -> &[u8] {
        &self.0
    }
}

impl std::ops::Deref for Report {
    type Target = [u8];
    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl std::ops::DerefMut for Report {
    fn deref_mut(&mut self) -> &mut Self::Target {
        &mut self.0
    }
}

impl std::ops::Index<usize> for Report {
    type Output = u8;
    fn index(&self, index: usize) -> &Self::Output {
        &self.0[index]
    }
}

impl std::ops::IndexMut<usize> for Report {
    fn index_mut(&mut self, index: usize) -> &mut Self::Output {
        &mut self.0[index]
    }
}

impl std::ops::Index<std::ops::Range<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::Range<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::IndexMut<std::ops::Range<usize>> for Report {
    fn index_mut(&mut self, range: std::ops::Range<usize>) -> &mut Self::Output {
        &mut self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeFrom<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeFrom<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::IndexMut<std::ops::RangeFrom<usize>> for Report {
    fn index_mut(&mut self, range: std::ops::RangeFrom<usize>) -> &mut Self::Output {
        &mut self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeTo<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeTo<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::IndexMut<std::ops::RangeTo<usize>> for Report {
    fn index_mut(&mut self, range: std::ops::RangeTo<usize>) -> &mut Self::Output {
        &mut self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeFull> for Report {
    type Output = [u8];
    fn index(&self, _: std::ops::RangeFull) -> &Self::Output {
        &self.0
    }
}

impl std::ops::IndexMut<std::ops::RangeFull> for Report {
    fn index_mut(&mut self, _: std::ops::RangeFull) -> &mut Self::Output {
        &mut self.0
    }
}
