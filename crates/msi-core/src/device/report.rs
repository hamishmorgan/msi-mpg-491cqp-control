//! HID report buffer type
//!
//! This module defines the `Report` type, which is the fundamental unit of
//! communication with HID devices. Reports are fixed-size byte buffers.
//!
//! This is a pure HID abstraction - it knows nothing about the MSI protocol.
//! Protocol-specific constants (like report ID, command prefixes) belong in
//! the `protocol` module.

/// HID report size (1 byte report ID + 64 bytes payload)
pub const HID_REPORT_SIZE: usize = 65;

/// A fixed-size HID report buffer
///
/// This is the fundamental unit of communication with the device.
/// Reports are 65 bytes: 1 byte report ID + 64 bytes payload.
///
/// Reports are immutable once created. Use [`ReportBuilder`] to construct them.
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

    /// Start building a new report
    pub fn builder() -> ReportBuilder {
        ReportBuilder::new()
    }

    /// Get the report as a byte slice
    pub fn as_bytes(&self) -> &[u8; HID_REPORT_SIZE] {
        &self.0
    }

    /// Get the report as a mutable byte slice
    ///
    /// This is only used internally for receiving responses from the device.
    pub(crate) fn as_bytes_mut(&mut self) -> &mut [u8; HID_REPORT_SIZE] {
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

impl std::ops::Index<usize> for Report {
    type Output = u8;
    fn index(&self, index: usize) -> &Self::Output {
        &self.0[index]
    }
}

impl std::ops::Index<std::ops::Range<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::Range<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeFrom<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeFrom<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeTo<usize>> for Report {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeTo<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl std::ops::Index<std::ops::RangeFull> for Report {
    type Output = [u8];
    fn index(&self, _: std::ops::RangeFull) -> &Self::Output {
        &self.0
    }
}

/// Builder for constructing HID reports
///
/// Tracks the current write position and allows sequential writes.
/// Starts at position 0 with a zeroed buffer - the caller is responsible
/// for writing the report ID as the first byte if required.
///
/// # Example
/// ```
/// use msi_core::device::Report;
///
/// let report = Report::builder()
///     .write_byte(0x01)        // Report ID (protocol-specific)
///     .write_bytes(b"58")      // Command prefix
///     .write_bytes(b"00400")   // Payload
///     .write_byte(b'\r')       // Terminator
///     .build();
///
/// assert_eq!(report[0], 0x01);
/// assert_eq!(&report[1..3], b"58");
/// ```
#[derive(Debug)]
pub struct ReportBuilder {
    buffer: [u8; HID_REPORT_SIZE],
    pos: usize,
}

impl ReportBuilder {
    /// Create a new report builder
    ///
    /// Starts at position 0 with a zeroed buffer.
    pub fn new() -> Self {
        let buffer = [0u8; HID_REPORT_SIZE];
        Self { buffer, pos: 0 }
    }

    /// Write a single byte at the current position
    pub fn write_byte(mut self, byte: u8) -> Self {
        debug_assert!(self.pos < HID_REPORT_SIZE, "Report buffer overflow");
        self.buffer[self.pos] = byte;
        self.pos += 1;
        self
    }

    /// Write a slice of bytes at the current position
    pub fn write_bytes(mut self, bytes: &[u8]) -> Self {
        debug_assert!(
            self.pos + bytes.len() <= HID_REPORT_SIZE,
            "Report buffer overflow"
        );
        self.buffer[self.pos..self.pos + bytes.len()].copy_from_slice(bytes);
        self.pos += bytes.len();
        self
    }

    /// Get the current write position (for debugging/logging)
    pub fn position(&self) -> usize {
        self.pos
    }

    /// Get a slice of the written content (excluding trailing zeros)
    pub fn written(&self) -> &[u8] {
        &self.buffer[..self.pos]
    }

    /// Build the final immutable report
    pub fn build(self) -> Report {
        Report(self.buffer)
    }
}

impl Default for ReportBuilder {
    fn default() -> Self {
        Self::new()
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    // ========== Report tests ==========

    #[test]
    fn test_report_new() {
        let r = Report::new();
        assert_eq!(r.len(), HID_REPORT_SIZE);
        assert!(r.iter().all(|&b| b == 0));
    }

    #[test]
    fn test_report_from_bytes() {
        let mut bytes = [0u8; HID_REPORT_SIZE];
        bytes[0] = 0x01;
        bytes[1] = 0x58;
        let r = Report::from_bytes(bytes);
        assert_eq!(r[0], 0x01);
        assert_eq!(r[1], 0x58);
    }

    #[test]
    fn test_report_default() {
        let r = Report::default();
        assert_eq!(r, Report::new());
    }

    #[test]
    fn test_report_as_bytes() {
        let r = Report::new();
        let bytes = r.as_bytes();
        assert_eq!(bytes.len(), HID_REPORT_SIZE);
    }

    #[test]
    fn test_report_to_vec() {
        let r = Report::builder().write_byte(0x42).build();
        let v = r.to_vec();
        assert_eq!(v.len(), HID_REPORT_SIZE);
        assert_eq!(v[0], 0x42);
    }

    #[test]
    fn test_report_as_ref() {
        let r = Report::builder().write_byte(0x01).build();
        let slice: &[u8] = r.as_ref();
        assert_eq!(slice[0], 0x01);
    }

    #[test]
    fn test_report_deref() {
        let r = Report::builder().write_bytes(b"hello").build();
        // Deref allows slice methods
        assert!(r.starts_with(b"hello"));
    }

    #[test]
    fn test_report_index_usize() {
        let r = Report::builder().write_byte(0xAB).build();
        assert_eq!(r[0], 0xAB);
    }

    #[test]
    fn test_report_index_range() {
        let r = Report::builder().write_bytes(b"hello").build();
        assert_eq!(&r[0..5], b"hello");
    }

    #[test]
    fn test_report_index_range_from() {
        let r = Report::builder().write_bytes(b"abc").build();
        assert!(r[1..].starts_with(b"bc"));
    }

    #[test]
    fn test_report_index_range_to() {
        let r = Report::builder().write_bytes(b"xyz").build();
        assert_eq!(&r[..3], b"xyz");
    }

    #[test]
    fn test_report_index_range_full() {
        let r = Report::new();
        assert_eq!(r[..].len(), HID_REPORT_SIZE);
    }

    #[test]
    fn test_report_clone_copy() {
        let r1 = Report::builder().write_byte(0x99).build();
        let r2 = r1; // Copy
        let r3 = r1.clone();
        assert_eq!(r1, r2);
        assert_eq!(r1, r3);
    }

    #[test]
    fn test_report_eq() {
        let r1 = Report::builder().write_bytes(b"test").build();
        let r2 = Report::builder().write_bytes(b"test").build();
        let r3 = Report::builder().write_bytes(b"diff").build();
        assert_eq!(r1, r2);
        assert_ne!(r1, r3);
    }

    #[test]
    fn test_report_debug() {
        let r = Report::new();
        let debug = format!("{:?}", r);
        assert!(debug.contains("Report"));
    }

    // ========== Builder tests ==========

    #[test]
    fn test_builder_basic() {
        let report = Report::builder()
            .write_byte(0x01)
            .write_bytes(b"58")
            .write_bytes(b"00400")
            .write_byte(b'\r')
            .build();

        assert_eq!(report[0], 0x01);
        assert_eq!(&report[1..3], b"58");
        assert_eq!(&report[3..8], b"00400");
        assert_eq!(report[8], b'\r');
        assert_eq!(report[9], 0);
    }

    #[test]
    fn test_builder_position() {
        let builder = Report::builder().write_bytes(b"58").write_bytes(b"00400");
        assert_eq!(builder.position(), 7);
    }

    #[test]
    fn test_builder_written() {
        let builder = Report::builder()
            .write_byte(0x01)
            .write_bytes(b"58")
            .write_byte(b'\r');

        assert_eq!(builder.written(), &[0x01, b'5', b'8', b'\r']);
    }

    #[test]
    fn test_builder_default() {
        let b1 = ReportBuilder::new();
        let b2 = ReportBuilder::default();
        assert_eq!(b1.position(), b2.position());
    }

    #[test]
    fn test_builder_debug() {
        let b = Report::builder().write_byte(0x01);
        let debug = format!("{:?}", b);
        assert!(debug.contains("ReportBuilder"));
    }
}
