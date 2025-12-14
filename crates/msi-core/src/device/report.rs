//! HID report buffer type
//!
//! This module defines the `Report` type, which is the fundamental unit of
//! communication with HID devices. A report consists of a 1-byte report ID
//! followed by an N-byte payload.
//!
//! This is a pure HID abstraction - it knows nothing about the MSI protocol.
//! The payload size is a const generic parameter since different HID devices
//! use different payload sizes.

/// A fixed-size HID report buffer
///
/// This is the fundamental unit of communication with the device.
/// The size `N` is the payload size (typically 64 bytes). The full wire
/// format is 1 byte report ID + N bytes payload.
///
/// Reports are immutable once created. Use [`ReportBuilder`] to construct them.
#[repr(C)]
#[derive(Clone, Copy, PartialEq, Eq)]
pub struct Report<const N: usize> {
    /// HID report ID (first byte on wire)
    report_id: u8,
    /// Payload data (remaining bytes on wire)
    payload: [u8; N],
}

impl<const N: usize> std::fmt::Debug for Report<N> {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        // Find the meaningful content (up to first null byte)
        let content_len = self.payload.iter().position(|&b| b == 0).unwrap_or(N);
        let content = &self.payload[..content_len];

        // Show report ID as hex, payload as escaped string
        if content.is_empty() {
            write!(f, "Report([{:02x}] empty)", self.report_id)
        } else {
            write!(
                f,
                "Report([{:02x}] {:?})",
                self.report_id,
                String::from_utf8_lossy(content)
            )
        }
    }
}

impl<const N: usize> std::fmt::Display for Report<N> {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        // Find the meaningful content (up to first null byte)
        let content_len = self.payload.iter().position(|&b| b == 0).unwrap_or(N);
        let content = &self.payload[..content_len];

        // Show report ID as hex, payload as string
        if content.is_empty() {
            write!(f, "[{:02x}] (empty)", self.report_id)
        } else {
            write!(
                f,
                "[{:02x}] {}",
                self.report_id,
                String::from_utf8_lossy(content)
            )
        }
    }
}

impl<const N: usize> Report<N> {
    /// Create a new zeroed report with report ID 0
    pub const fn new() -> Self {
        Self {
            report_id: 0,
            payload: [0u8; N],
        }
    }

    /// Create a report with a specific report ID
    pub const fn with_report_id(report_id: u8) -> Self {
        Self {
            report_id,
            payload: [0u8; N],
        }
    }

    /// Start building a new report
    pub fn builder() -> ReportBuilder<N> {
        ReportBuilder::new()
    }

    /// Get the report ID
    pub const fn report_id(&self) -> u8 {
        self.report_id
    }

    /// Get the payload size
    pub const fn payload_size(&self) -> usize {
        N
    }

    /// Get the wire size (report ID + payload)
    pub const fn wire_size(&self) -> usize {
        1 + N
    }

    /// Get the payload as a byte slice
    pub fn payload(&self) -> &[u8; N] {
        &self.payload
    }

    /// Get the payload as a mutable byte slice
    pub fn payload_mut(&mut self) -> &mut [u8; N] {
        &mut self.payload
    }

    /// Get the full wire format as a byte slice (report ID + payload)
    ///
    /// This returns the bytes as they appear on the wire for HID communication.
    /// The first byte is the report ID, followed by the payload.
    ///
    /// # Safety
    /// This is safe because `repr(C)` with all u8 fields guarantees
    /// contiguous layout with no padding.
    pub fn as_bytes(&self) -> &[u8] {
        // Safety: repr(C) with u8 and [u8; N] guarantees no padding,
        // so the struct is exactly 1 + N contiguous bytes
        unsafe { std::slice::from_raw_parts(self as *const Self as *const u8, 1 + N) }
    }

    /// Get the full wire format as a mutable byte slice
    ///
    /// This is used for receiving responses from the device.
    ///
    /// # Safety
    /// This is safe because `repr(C)` with all u8 fields guarantees
    /// contiguous layout with no padding.
    pub(crate) fn as_bytes_mut(&mut self) -> &mut [u8] {
        // Safety: repr(C) with u8 and [u8; N] guarantees no padding,
        // so the struct is exactly 1 + N contiguous bytes
        unsafe { std::slice::from_raw_parts_mut(self as *mut Self as *mut u8, 1 + N) }
    }

    /// Convert to a Vec containing the full wire format
    pub fn to_vec(&self) -> Vec<u8> {
        self.as_bytes().to_vec()
    }
}

impl<const N: usize> Default for Report<N> {
    fn default() -> Self {
        Self::new()
    }
}

impl<const N: usize> AsRef<[u8]> for Report<N> {
    /// Returns the full wire format (report ID + payload)
    fn as_ref(&self) -> &[u8] {
        self.as_bytes()
    }
}

impl<const N: usize> std::ops::Deref for Report<N> {
    type Target = [u8; N];

    /// Derefs to the payload (not the wire format)
    ///
    /// This allows convenient access to payload bytes via slice methods.
    /// Use `as_bytes()` if you need the full wire format including report ID.
    fn deref(&self) -> &Self::Target {
        &self.payload
    }
}

impl<const N: usize> std::ops::Index<usize> for Report<N> {
    type Output = u8;

    /// Index into the payload (not the wire format)
    fn index(&self, index: usize) -> &Self::Output {
        &self.payload[index]
    }
}

impl<const N: usize> std::ops::Index<std::ops::Range<usize>> for Report<N> {
    type Output = [u8];

    /// Index into the payload (not the wire format)
    fn index(&self, range: std::ops::Range<usize>) -> &Self::Output {
        &self.payload[range]
    }
}

impl<const N: usize> std::ops::Index<std::ops::RangeFrom<usize>> for Report<N> {
    type Output = [u8];

    /// Index into the payload (not the wire format)
    fn index(&self, range: std::ops::RangeFrom<usize>) -> &Self::Output {
        &self.payload[range]
    }
}

impl<const N: usize> std::ops::Index<std::ops::RangeTo<usize>> for Report<N> {
    type Output = [u8];

    /// Index into the payload (not the wire format)
    fn index(&self, range: std::ops::RangeTo<usize>) -> &Self::Output {
        &self.payload[range]
    }
}

impl<const N: usize> std::ops::Index<std::ops::RangeFull> for Report<N> {
    type Output = [u8];

    /// Index into the payload (not the wire format)
    fn index(&self, _: std::ops::RangeFull) -> &Self::Output {
        &self.payload
    }
}

/// Builder for constructing HID reports
///
/// Tracks the current write position and allows sequential writes to the payload.
/// The report ID is set separately via `report_id()`.
///
/// # Example
/// ```
/// use msi_core::protocol::PAYLOAD_SIZE;
/// use msi_core::device::Report;
///
/// let report: Report<PAYLOAD_SIZE> = Report::builder()
///     .report_id(0x01)         // HID report ID
///     .write_bytes(b"58")      // Command prefix
///     .write_bytes(b"00400")   // Feature code
///     .write_byte(b'\r')       // Terminator
///     .build();
///
/// assert_eq!(report.report_id(), 0x01);
/// assert_eq!(&report[0..2], b"58");  // Payload starts at index 0
/// assert_eq!(&report[2..7], b"00400");
/// ```
#[derive(Debug)]
pub struct ReportBuilder<const N: usize> {
    report_id: u8,
    payload: [u8; N],
    pos: usize,
}

impl<const N: usize> ReportBuilder<N> {
    /// Create a new report builder
    ///
    /// Starts with report ID 0 and an empty payload.
    pub fn new() -> Self {
        Self {
            report_id: 0,
            payload: [0u8; N],
            pos: 0,
        }
    }

    /// Set the report ID
    pub fn report_id(mut self, id: u8) -> Self {
        self.report_id = id;
        self
    }

    /// Write a single byte to the payload at the current position
    pub fn write_byte(mut self, byte: u8) -> Self {
        debug_assert!(self.pos < N, "Payload buffer overflow");
        self.payload[self.pos] = byte;
        self.pos += 1;
        self
    }

    /// Write a slice of bytes to the payload at the current position
    pub fn write_bytes(mut self, bytes: &[u8]) -> Self {
        debug_assert!(self.pos + bytes.len() <= N, "Payload buffer overflow");
        self.payload[self.pos..self.pos + bytes.len()].copy_from_slice(bytes);
        self.pos += bytes.len();
        self
    }

    /// Build the final immutable report
    pub fn build(self) -> Report<N> {
        Report {
            report_id: self.report_id,
            payload: self.payload,
        }
    }
}

impl<const N: usize> Default for ReportBuilder<N> {
    fn default() -> Self {
        Self::new()
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    // Payload size for tests (same as MSI monitors)
    const TEST_PAYLOAD_SIZE: usize = 64;
    type TestReport = Report<TEST_PAYLOAD_SIZE>;

    // ========== Report tests ==========

    #[test]
    fn test_report_new() {
        let r = TestReport::new();
        assert_eq!(r.report_id(), 0);
        assert_eq!(r.payload_size(), TEST_PAYLOAD_SIZE);
        assert!(r.payload().iter().all(|&b| b == 0));
    }

    #[test]
    fn test_report_with_report_id() {
        let r = TestReport::with_report_id(0x01);
        assert_eq!(r.report_id(), 0x01);
        assert!(r.payload().iter().all(|&b| b == 0));
    }

    #[test]
    fn test_report_default() {
        let r = TestReport::default();
        assert_eq!(r, TestReport::new());
    }

    #[test]
    fn test_report_sizes() {
        let r = TestReport::new();
        assert_eq!(r.payload_size(), TEST_PAYLOAD_SIZE);
        assert_eq!(r.wire_size(), TEST_PAYLOAD_SIZE + 1);
    }

    #[test]
    fn test_report_as_bytes_wire_format() {
        let r: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"hello")
            .build();
        let bytes = r.as_bytes();

        // Wire format: report ID first, then payload
        assert_eq!(bytes.len(), TEST_PAYLOAD_SIZE + 1);
        assert_eq!(bytes[0], 0x01); // Report ID
        assert_eq!(&bytes[1..6], b"hello"); // Payload
    }

    #[test]
    fn test_report_to_vec() {
        let r: TestReport = Report::builder().report_id(0x01).write_byte(0x42).build();
        let v = r.to_vec();

        assert_eq!(v.len(), TEST_PAYLOAD_SIZE + 1);
        assert_eq!(v[0], 0x01); // Report ID
        assert_eq!(v[1], 0x42); // First payload byte
    }

    #[test]
    fn test_report_as_ref_returns_wire_format() {
        let r: TestReport = Report::builder().report_id(0x01).write_byte(0xAB).build();
        let slice: &[u8] = r.as_ref();

        assert_eq!(slice.len(), TEST_PAYLOAD_SIZE + 1);
        assert_eq!(slice[0], 0x01); // Report ID
        assert_eq!(slice[1], 0xAB); // First payload byte
    }

    #[test]
    fn test_report_deref_returns_payload() {
        let r: TestReport = Report::builder().write_bytes(b"hello").build();
        // Deref returns payload, so slice methods work on payload
        assert!(r.starts_with(b"hello"));
        assert_eq!(r.len(), TEST_PAYLOAD_SIZE);
    }

    #[test]
    fn test_report_index_usize() {
        let r: TestReport = Report::builder().write_byte(0xAB).build();
        // Indexing accesses payload, not wire format
        assert_eq!(r[0], 0xAB);
    }

    #[test]
    fn test_report_index_range() {
        let r: TestReport = Report::builder().write_bytes(b"hello").build();
        assert_eq!(&r[0..5], b"hello");
    }

    #[test]
    fn test_report_index_range_from() {
        let r: TestReport = Report::builder().write_bytes(b"abc").build();
        assert!(r[1..].starts_with(b"bc"));
    }

    #[test]
    fn test_report_index_range_to() {
        let r: TestReport = Report::builder().write_bytes(b"xyz").build();
        assert_eq!(&r[..3], b"xyz");
    }

    #[test]
    fn test_report_index_range_full() {
        let r = TestReport::new();
        assert_eq!(r[..].len(), TEST_PAYLOAD_SIZE);
    }

    #[test]
    fn test_report_clone_copy() {
        let r1: TestReport = Report::builder().report_id(0x01).write_byte(0x99).build();
        let r2 = r1; // Copy
        #[allow(clippy::clone_on_copy)]
        let r3 = r1.clone();
        assert_eq!(r1, r2);
        assert_eq!(r1, r3);
    }

    #[test]
    fn test_report_eq() {
        let r1: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"test")
            .build();
        let r2: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"test")
            .build();
        let r3: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"diff")
            .build();
        let r4: TestReport = Report::builder()
            .report_id(0x02)
            .write_bytes(b"test")
            .build();

        assert_eq!(r1, r2);
        assert_ne!(r1, r3); // Different payload
        assert_ne!(r1, r4); // Different report ID
    }

    #[test]
    fn test_report_debug() {
        // Empty payload
        let r = TestReport::new();
        let debug = format!("{:?}", r);
        assert_eq!(debug, "Report([00] empty)");

        // Report with content
        let r: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"5800400\r")
            .build();
        let debug = format!("{:?}", r);
        assert!(debug.starts_with("Report([01] "));
        assert!(debug.contains("5800400"));
    }

    #[test]
    fn test_report_display() {
        // Empty payload
        let r = TestReport::new();
        let display = format!("{}", r);
        assert_eq!(display, "[00] (empty)");

        // Report with content
        let r: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"5800400\r")
            .build();
        let display = format!("{}", r);
        assert!(display.starts_with("[01] "));
        assert!(display.contains("5800400"));
    }

    #[test]
    fn test_different_payload_sizes() {
        // Small payload
        let small: Report<8> = Report::builder()
            .report_id(0x01)
            .write_bytes(b"hello")
            .build();
        assert_eq!(small.payload_size(), 8);
        assert_eq!(small.wire_size(), 9);
        assert_eq!(&small[..5], b"hello");

        // Large payload
        let large: Report<128> = Report::builder()
            .report_id(0x01)
            .write_bytes(b"test")
            .build();
        assert_eq!(large.payload_size(), 128);
        assert_eq!(large.wire_size(), 129);
        assert_eq!(&large[..4], b"test");
    }

    #[test]
    fn test_repr_c_layout() {
        // Verify that repr(C) gives us the expected contiguous layout
        let r: TestReport = Report::builder().report_id(0xAA).write_bytes(b"BB").build();

        let wire = r.as_bytes();
        assert_eq!(wire[0], 0xAA); // Report ID
        assert_eq!(wire[1], b'B'); // First payload byte
        assert_eq!(wire[2], b'B'); // Second payload byte
    }

    // ========== Builder tests ==========

    #[test]
    fn test_builder_basic() {
        let report: TestReport = Report::builder()
            .report_id(0x01)
            .write_bytes(b"58")
            .write_bytes(b"00400")
            .write_byte(b'\r')
            .build();

        assert_eq!(report.report_id(), 0x01);
        // Payload indexing starts at 0
        assert_eq!(&report[0..2], b"58");
        assert_eq!(&report[2..7], b"00400");
        assert_eq!(report[7], b'\r');
        assert_eq!(report[8], 0);
    }

    #[test]
    fn test_builder_position() {
        let builder: ReportBuilder<TEST_PAYLOAD_SIZE> =
            Report::builder().write_bytes(b"58").write_bytes(b"00400");
        assert_eq!(builder.pos, 7);
    }

    #[test]
    fn test_builder_written() {
        let builder: ReportBuilder<TEST_PAYLOAD_SIZE> = Report::builder()
            .report_id(0x01)
            .write_bytes(b"58")
            .write_byte(b'\r');

        assert_eq!(builder.report_id, 0x01);
        assert_eq!(&builder.payload[..builder.pos], b"58\r");
    }

    #[test]
    fn test_builder_default() {
        let b1: ReportBuilder<TEST_PAYLOAD_SIZE> = ReportBuilder::new();
        let b2: ReportBuilder<TEST_PAYLOAD_SIZE> = ReportBuilder::default();
        assert_eq!(b1.pos, b2.pos);
        assert_eq!(b1.report_id, b2.report_id);
    }

    #[test]
    fn test_builder_debug() {
        let b: ReportBuilder<TEST_PAYLOAD_SIZE> =
            Report::builder().report_id(0x01).write_byte(0x58);
        let debug = format!("{:?}", b);
        assert!(debug.contains("ReportBuilder"));
    }
}
