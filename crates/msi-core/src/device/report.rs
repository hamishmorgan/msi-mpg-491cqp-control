//! HID report buffer type
//!
//! This module defines the `Report` type, which is the fundamental unit of
//! communication with HID devices. Reports are fixed-size byte buffers.
//!
//! This is a pure HID abstraction - it knows nothing about the MSI protocol.
//! The report size is a const generic parameter since different HID devices
//! use different report sizes.

/// A fixed-size HID report buffer
///
/// This is the fundamental unit of communication with the device.
/// The size `N` is typically 65 bytes (1 byte report ID + 64 bytes payload)
/// but varies by device.
///
/// Reports are immutable once created. Use [`ReportBuilder`] to construct them.
#[derive(Clone, Copy, PartialEq, Eq)]
pub struct Report<const N: usize>([u8; N]);

impl<const N: usize> std::fmt::Debug for Report<N> {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        // Find the meaningful content (up to first null byte)
        let content_len = self.0.iter().position(|&b| b == 0).unwrap_or(N);
        let content = &self.0[..content_len];

        // Show report ID as hex, rest as escaped string
        if content.is_empty() {
            write!(f, "Report(empty)")
        } else {
            write!(
                f,
                "Report([{:02x}] {:?})",
                content[0],
                String::from_utf8_lossy(&content[1..])
            )
        }
    }
}

impl<const N: usize> std::fmt::Display for Report<N> {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        // Find the meaningful content (up to first null byte)
        let content_len = self.0.iter().position(|&b| b == 0).unwrap_or(N);
        let content = &self.0[..content_len];

        // Show report ID as hex, rest as string
        if content.is_empty() {
            write!(f, "(empty)")
        } else {
            write!(
                f,
                "[{:02x}] {}",
                content[0],
                String::from_utf8_lossy(&content[1..])
            )
        }
    }
}

impl<const N: usize> Report<N> {
    /// Create a new zeroed report
    pub const fn new() -> Self {
        Self([0u8; N])
    }

    /// Create a report from a byte array
    pub const fn from_bytes(bytes: [u8; N]) -> Self {
        Self(bytes)
    }

    /// Start building a new report
    pub fn builder() -> ReportBuilder<N> {
        ReportBuilder::new()
    }

    /// Get the report size
    pub const fn size(&self) -> usize {
        N
    }

    /// Get the report as a byte slice
    pub fn as_bytes(&self) -> &[u8; N] {
        &self.0
    }

    /// Get the report as a mutable byte slice
    ///
    /// This is only used internally for receiving responses from the device.
    pub(crate) fn as_bytes_mut(&mut self) -> &mut [u8; N] {
        &mut self.0
    }

    /// Convert to a Vec for cases that need owned data
    pub fn to_vec(&self) -> Vec<u8> {
        self.0.to_vec()
    }
}

impl<const N: usize> Default for Report<N> {
    fn default() -> Self {
        Self::new()
    }
}

impl<const N: usize> AsRef<[u8]> for Report<N> {
    fn as_ref(&self) -> &[u8] {
        &self.0
    }
}

impl<const N: usize> std::ops::Deref for Report<N> {
    type Target = [u8];
    fn deref(&self) -> &Self::Target {
        &self.0
    }
}

impl<const N: usize> std::ops::Index<usize> for Report<N> {
    type Output = u8;
    fn index(&self, index: usize) -> &Self::Output {
        &self.0[index]
    }
}

impl<const N: usize> std::ops::Index<std::ops::Range<usize>> for Report<N> {
    type Output = [u8];
    fn index(&self, range: std::ops::Range<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl<const N: usize> std::ops::Index<std::ops::RangeFrom<usize>> for Report<N> {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeFrom<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl<const N: usize> std::ops::Index<std::ops::RangeTo<usize>> for Report<N> {
    type Output = [u8];
    fn index(&self, range: std::ops::RangeTo<usize>) -> &Self::Output {
        &self.0[range]
    }
}

impl<const N: usize> std::ops::Index<std::ops::RangeFull> for Report<N> {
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
/// use msi_core::protocol::REPORT_SIZE;
/// use msi_core::device::Report;
///
/// let report: Report<REPORT_SIZE> = Report::builder()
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
pub struct ReportBuilder<const N: usize> {
    buffer: [u8; N],
    pos: usize,
}

impl<const N: usize> ReportBuilder<N> {
    /// Create a new report builder
    ///
    /// Starts at position 0 with a zeroed buffer.
    pub fn new() -> Self {
        let buffer = [0u8; N];
        Self { buffer, pos: 0 }
    }

    /// Write a single byte at the current position
    pub fn write_byte(mut self, byte: u8) -> Self {
        debug_assert!(self.pos < N, "Report buffer overflow");
        self.buffer[self.pos] = byte;
        self.pos += 1;
        self
    }

    /// Write a slice of bytes at the current position
    pub fn write_bytes(mut self, bytes: &[u8]) -> Self {
        debug_assert!(self.pos + bytes.len() <= N, "Report buffer overflow");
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
    pub fn build(self) -> Report<N> {
        Report(self.buffer)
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

    // Use a fixed size for tests (same as MSI reports)
    const TEST_SIZE: usize = 65;
    type TestReport = Report<TEST_SIZE>;

    // ========== Report tests ==========

    #[test]
    fn test_report_new() {
        let r = TestReport::new();
        assert_eq!(r.len(), TEST_SIZE);
        assert!(r.iter().all(|&b| b == 0));
    }

    #[test]
    fn test_report_from_bytes() {
        let mut bytes = [0u8; TEST_SIZE];
        bytes[0] = 0x01;
        bytes[1] = 0x58;
        let r = TestReport::from_bytes(bytes);
        assert_eq!(r[0], 0x01);
        assert_eq!(r[1], 0x58);
    }

    #[test]
    fn test_report_default() {
        let r = TestReport::default();
        assert_eq!(r, TestReport::new());
    }

    #[test]
    fn test_report_size() {
        let r = TestReport::new();
        assert_eq!(r.size(), TEST_SIZE);
    }

    #[test]
    fn test_report_as_bytes() {
        let r = TestReport::new();
        let bytes = r.as_bytes();
        assert_eq!(bytes.len(), TEST_SIZE);
    }

    #[test]
    fn test_report_to_vec() {
        let r: TestReport = Report::builder().write_byte(0x42).build();
        let v = r.to_vec();
        assert_eq!(v.len(), TEST_SIZE);
        assert_eq!(v[0], 0x42);
    }

    #[test]
    fn test_report_as_ref() {
        let r: TestReport = Report::builder().write_byte(0x01).build();
        let slice: &[u8] = r.as_ref();
        assert_eq!(slice[0], 0x01);
    }

    #[test]
    fn test_report_deref() {
        let r: TestReport = Report::builder().write_bytes(b"hello").build();
        // Deref allows slice methods
        assert!(r.starts_with(b"hello"));
    }

    #[test]
    fn test_report_index_usize() {
        let r: TestReport = Report::builder().write_byte(0xAB).build();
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
        assert_eq!(r[..].len(), TEST_SIZE);
    }

    #[test]
    fn test_report_clone_copy() {
        let r1: TestReport = Report::builder().write_byte(0x99).build();
        let r2 = r1; // Copy
        let r3 = r1.clone();
        assert_eq!(r1, r2);
        assert_eq!(r1, r3);
    }

    #[test]
    fn test_report_eq() {
        let r1: TestReport = Report::builder().write_bytes(b"test").build();
        let r2: TestReport = Report::builder().write_bytes(b"test").build();
        let r3: TestReport = Report::builder().write_bytes(b"diff").build();
        assert_eq!(r1, r2);
        assert_ne!(r1, r3);
    }

    #[test]
    fn test_report_debug() {
        // Empty report
        let r = TestReport::new();
        let debug = format!("{:?}", r);
        assert_eq!(debug, "Report(empty)");

        // Report with content
        let r: TestReport = Report::builder()
            .write_byte(0x01)
            .write_bytes(b"5800400\r")
            .build();
        let debug = format!("{:?}", r);
        // Should show report ID in hex and payload as string
        assert!(debug.starts_with("Report([01] "));
        assert!(debug.contains("5800400"));
    }

    #[test]
    fn test_report_display() {
        // Empty report
        let r = TestReport::new();
        let display = format!("{}", r);
        assert_eq!(display, "(empty)");

        // Report with content
        let r: TestReport = Report::builder()
            .write_byte(0x01)
            .write_bytes(b"5800400\r")
            .build();
        let display = format!("{}", r);
        // Should show "[01] 5800400\r"
        assert!(display.starts_with("[01] "));
        assert!(display.contains("5800400"));
    }

    #[test]
    fn test_different_sizes() {
        // Small report
        let small: Report<8> = Report::builder().write_bytes(b"hello").build();
        assert_eq!(small.size(), 8);
        assert_eq!(&small[..5], b"hello");

        // Large report
        let large: Report<128> = Report::builder().write_bytes(b"test").build();
        assert_eq!(large.size(), 128);
        assert_eq!(&large[..4], b"test");
    }

    // ========== Builder tests ==========

    #[test]
    fn test_builder_basic() {
        let report: TestReport = Report::builder()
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
        let builder: ReportBuilder<TEST_SIZE> =
            Report::builder().write_bytes(b"58").write_bytes(b"00400");
        assert_eq!(builder.position(), 7);
    }

    #[test]
    fn test_builder_written() {
        let builder: ReportBuilder<TEST_SIZE> = Report::builder()
            .write_byte(0x01)
            .write_bytes(b"58")
            .write_byte(b'\r');

        assert_eq!(builder.written(), &[0x01, b'5', b'8', b'\r']);
    }

    #[test]
    fn test_builder_default() {
        let b1: ReportBuilder<TEST_SIZE> = ReportBuilder::new();
        let b2: ReportBuilder<TEST_SIZE> = ReportBuilder::default();
        assert_eq!(b1.position(), b2.position());
    }

    #[test]
    fn test_builder_debug() {
        let b: ReportBuilder<TEST_SIZE> = Report::builder().write_byte(0x01);
        let debug = format!("{:?}", b);
        assert!(debug.contains("ReportBuilder"));
    }
}
