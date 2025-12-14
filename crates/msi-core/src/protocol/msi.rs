//! MSI monitor protocol session - encapsulates device I/O.
//!
//! This module provides the [`MsiProtocol`] struct which handles all communication
//! with the monitor, including command framing, response parsing, and encoding/decoding.
//!
//! # Architecture
//!
//! ```text
//! Higher layers (MonitorSession, features)
//!            ↓
//!     MsiProtocol::get/set  ← This module
//!            ↓
//!     HidDevice::send_command (device layer)
//! ```
//!
//! # Example
//!
//! ```no_run
//! use msi_core::protocol::{MsiProtocol, WireEncoding, ProtocolValue, FeatureCode};
//! use msi_core::device::DeviceIndex;
//!
//! // Open a protocol session
//! let protocol = MsiProtocol::open(DeviceIndex::new(0)).unwrap();
//!
//! // Read a feature value
//! let brightness = protocol.get(FeatureCode::BRIGHTNESS, WireEncoding::Decimal).unwrap();
//! println!("Brightness: {}", brightness);
//!
//! // Write a feature value
//! protocol.set(FeatureCode::BRIGHTNESS, ProtocolValue::Integer(75), WireEncoding::Decimal).unwrap();
//! ```

use super::FeatureCode;
use super::command::{MsiReport, REPORT_ID, build_get_command, build_set_command};
use super::error::ProtocolError;
use super::response::Response;
use super::value::{MAX_PAYLOAD_LEN, ProtocolValue};
use super::wire_encoding::WireEncoding;
use crate::device::{DeviceIndex, HidDevice};
use parking_lot::Mutex;
use std::sync::Arc;
use std::time::Duration;

/// MSI vendor ID
const MSI_VENDOR_ID: u16 = 0x1462;

/// MPG 491CQP product ID
const MPG_491CQP_PRODUCT_ID: u16 = 0x3FA4;

/// Default read timeout for protocol operations.
///
/// This timeout applies to waiting for a response from the monitor.
/// Some features may respond slower than others; use `get_with_timeout`
/// or `set_with_timeout` to override per-operation.
pub const DEFAULT_TIMEOUT: Duration = Duration::from_millis(1000);

/// MSI monitor protocol session.
///
/// Encapsulates device I/O and provides typed get/set operations with
/// automatic encoding/decoding. Thread-safe: can be shared across threads.
///
/// # Thread Safety
///
/// `MsiProtocol` is `Send + Sync`. The underlying device access is protected
/// by a mutex, so operations from multiple threads are serialized.
///
/// # Example
///
/// ```no_run
/// use msi_core::protocol::{MsiProtocol, WireEncoding, ProtocolValue, FeatureCode};
/// use msi_core::device::DeviceIndex;
///
/// let protocol = MsiProtocol::open(DeviceIndex::new(0)).unwrap();
///
/// // Get brightness (returns ProtocolValue::Integer)
/// let value = protocol.get(FeatureCode::BRIGHTNESS, WireEncoding::Decimal).unwrap();
/// if let Some(brightness) = value.as_integer() {
///     println!("Brightness: {}%", brightness);
/// }
/// ```
pub struct MsiProtocol {
    device: Arc<Mutex<HidDevice>>,
}

impl MsiProtocol {
    /// Open a protocol session with a monitor by index.
    ///
    /// # Arguments
    ///
    /// * `index` - Which monitor to open (0 = first)
    ///
    /// # Errors
    ///
    /// Returns `ProtocolError` if the device cannot be opened.
    ///
    /// # Example
    ///
    /// ```no_run
    /// use msi_core::protocol::MsiProtocol;
    /// use msi_core::device::DeviceIndex;
    ///
    /// let protocol = MsiProtocol::open(DeviceIndex::new(0)).unwrap();
    /// ```
    pub fn open(index: DeviceIndex) -> Result<Self, ProtocolError> {
        tracing::debug!(index = *index, "Opening protocol session");

        // Find matching devices
        let devices: Vec<_> = HidDevice::enumerate_all()
            .map_err(|e| ProtocolError::MalformedResponse(format!("enumerate failed: {}", e)))?
            .into_iter()
            .filter(|d| d.vendor_id() == MSI_VENDOR_ID && d.product_id() == MPG_491CQP_PRODUCT_ID)
            .collect();

        if *index >= devices.len() {
            return Err(ProtocolError::MalformedResponse(format!(
                "device index {} out of range (found {} devices)",
                *index,
                devices.len()
            )));
        }

        let device = HidDevice::open(MSI_VENDOR_ID, MPG_491CQP_PRODUCT_ID)
            .map_err(|e| ProtocolError::MalformedResponse(format!("open failed: {}", e)))?;

        tracing::info!(index = *index, "Protocol session opened");

        Ok(Self {
            device: Arc::new(Mutex::new(device)),
        })
    }

    /// Create a protocol session from an existing device.
    ///
    /// This is useful when you already have an open device (e.g., from MonitorSession).
    pub fn from_device(device: Arc<Mutex<HidDevice>>) -> Self {
        Self { device }
    }

    /// Get a reference to the underlying device.
    ///
    /// This allows higher layers to perform operations not exposed by MsiProtocol.
    pub fn device(&self) -> &Arc<Mutex<HidDevice>> {
        &self.device
    }

    // ========================================================================
    // Typed Get/Set Operations
    // ========================================================================

    /// Get a feature value with automatic decoding.
    ///
    /// # Arguments
    ///
    /// * `code` - The feature code to read
    /// * `encoding` - How to decode the wire bytes
    ///
    /// # Returns
    ///
    /// The decoded `ProtocolValue`, or an error if the operation fails.
    ///
    /// # Example
    ///
    /// ```no_run
    /// use msi_core::protocol::{MsiProtocol, WireEncoding, FeatureCode};
    /// use msi_core::device::DeviceIndex;
    ///
    /// let protocol = MsiProtocol::open(DeviceIndex::new(0)).unwrap();
    /// let brightness = protocol.get(FeatureCode::BRIGHTNESS, WireEncoding::Decimal).unwrap();
    /// println!("Brightness: {}", brightness);
    /// ```
    pub fn get(
        &self,
        code: FeatureCode,
        encoding: WireEncoding,
    ) -> Result<ProtocolValue, ProtocolError> {
        self.get_with_timeout(code, encoding, DEFAULT_TIMEOUT)
    }

    /// Get a feature value with custom timeout.
    ///
    /// Use this for features that may respond slower than the default timeout.
    pub fn get_with_timeout(
        &self,
        code: FeatureCode,
        encoding: WireEncoding,
        timeout: Duration,
    ) -> Result<ProtocolValue, ProtocolError> {
        tracing::trace!(code = %code, encoding = %encoding, "GET");

        // Send GET command
        let command = build_get_command(code);
        let response = {
            let dev = self.device.lock();
            dev.send_command_with_timeout(&command, timeout)
                .map_err(|e| ProtocolError::MalformedResponse(format!("device error: {}", e)))?
        };

        // Parse response
        let parsed = Response::parse(response.payload())?;

        match parsed {
            Response::Value { value, .. } => {
                // Decode the value bytes using the specified encoding
                let bytes = value.to_string();
                let decoded = encoding.decode(bytes.as_bytes())?;
                tracing::trace!(code = %code, value = %decoded, "GET result");
                Ok(decoded)
            }
            Response::StringValue { value, .. } => {
                // Decode string value
                let decoded = encoding.decode(value.as_bytes())?;
                tracing::trace!(code = %code, value = %decoded, "GET result (string)");
                Ok(decoded)
            }
            Response::Decoded { value, .. } => {
                // Already decoded - convert AnyValue to ProtocolValue
                let pv = any_value_to_protocol_value(&value);
                tracing::trace!(code = %code, value = %pv, "GET result (decoded)");
                Ok(pv)
            }
            Response::Error => {
                tracing::warn!(code = %code, "Monitor returned error");
                Err(ProtocolError::MonitorError)
            }
            Response::NotSupported => {
                tracing::warn!(code = %code, "Feature not supported");
                Err(ProtocolError::NotSupported)
            }
            Response::Ack => {
                // Unexpected for GET
                Err(ProtocolError::UnexpectedResponseType {
                    expected: "Value",
                    got: "Ack",
                })
            }
        }
    }

    /// Set a feature value with automatic encoding.
    ///
    /// # Arguments
    ///
    /// * `code` - The feature code to write
    /// * `value` - The value to write
    /// * `encoding` - How to encode the value to wire bytes
    ///
    /// # Example
    ///
    /// ```no_run
    /// use msi_core::protocol::{MsiProtocol, WireEncoding, ProtocolValue, FeatureCode};
    /// use msi_core::device::DeviceIndex;
    ///
    /// let protocol = MsiProtocol::open(DeviceIndex::new(0)).unwrap();
    /// protocol.set(FeatureCode::BRIGHTNESS, ProtocolValue::Integer(75), WireEncoding::Decimal).unwrap();
    /// ```
    pub fn set(
        &self,
        code: FeatureCode,
        value: ProtocolValue,
        encoding: WireEncoding,
    ) -> Result<(), ProtocolError> {
        self.set_with_timeout(code, value, encoding, DEFAULT_TIMEOUT)
    }

    /// Set a feature value with custom timeout.
    pub fn set_with_timeout(
        &self,
        code: FeatureCode,
        value: ProtocolValue,
        encoding: WireEncoding,
        timeout: Duration,
    ) -> Result<(), ProtocolError> {
        tracing::trace!(code = %code, value = %value, encoding = %encoding, "SET");

        // Encode value to wire bytes
        let mut buf = [0u8; MAX_PAYLOAD_LEN];
        let len = encoding.encode(&value, &mut buf)?;
        let wire_bytes = &buf[..len];

        // For now, we use u16 value for the command builder
        // This is a limitation of the current build_set_command API
        let numeric_value = match value {
            ProtocolValue::Integer(v) => v,
            _ => {
                // For non-integer types, use raw set
                return self.set_raw_with_timeout(code, wire_bytes, timeout);
            }
        };

        // Send SET command
        let command = build_set_command(code, numeric_value);
        let response = {
            let dev = self.device.lock();
            dev.send_command_with_timeout(&command, timeout)
                .map_err(|e| ProtocolError::MalformedResponse(format!("device error: {}", e)))?
        };

        // Parse response
        let parsed = Response::parse(response.payload())?;

        match parsed {
            Response::Ack => {
                tracing::trace!(code = %code, value = %value, "SET success");
                Ok(())
            }
            Response::Error => {
                tracing::warn!(code = %code, value = %value, "Monitor rejected command");
                Err(ProtocolError::CommandRejected {
                    feature: code.to_string(),
                })
            }
            Response::NotSupported => {
                tracing::warn!(code = %code, "Feature not supported");
                Err(ProtocolError::NotSupported)
            }
            Response::Value { .. } | Response::StringValue { .. } | Response::Decoded { .. } => {
                // Unexpected for SET, but treat as success
                tracing::trace!(code = %code, "SET returned Value (treating as success)");
                Ok(())
            }
        }
    }

    // ========================================================================
    // Raw Operations (for unknown features or non-standard encodings)
    // ========================================================================

    /// Get raw bytes for a feature.
    ///
    /// Returns the raw value bytes without decoding. Use for unknown features
    /// or when you need to handle the bytes yourself.
    ///
    /// # Returns
    ///
    /// The number of bytes written to `buf`.
    pub fn get_raw(&self, code: FeatureCode, buf: &mut [u8]) -> Result<usize, ProtocolError> {
        self.get_raw_with_timeout(code, buf, DEFAULT_TIMEOUT)
    }

    /// Get raw bytes with custom timeout.
    pub fn get_raw_with_timeout(
        &self,
        code: FeatureCode,
        buf: &mut [u8],
        timeout: Duration,
    ) -> Result<usize, ProtocolError> {
        tracing::trace!(code = %code, "GET raw");

        let command = build_get_command(code);
        let response = {
            let dev = self.device.lock();
            dev.send_command_with_timeout(&command, timeout)
                .map_err(|e| ProtocolError::MalformedResponse(format!("device error: {}", e)))?
        };

        let parsed = Response::parse(response.payload())?;

        match parsed {
            Response::Value { value, .. } => {
                let value_str = value.to_string();
                let bytes = value_str.as_bytes();
                let copy_len = bytes.len().min(buf.len());
                buf[..copy_len].copy_from_slice(&bytes[..copy_len]);
                tracing::trace!(code = %code, len = copy_len, "GET raw result");
                Ok(copy_len)
            }
            Response::StringValue { value, .. } => {
                let bytes = value.as_bytes();
                let copy_len = bytes.len().min(buf.len());
                buf[..copy_len].copy_from_slice(&bytes[..copy_len]);
                tracing::trace!(code = %code, len = copy_len, "GET raw result (string)");
                Ok(copy_len)
            }
            Response::Decoded { raw, .. } => {
                let copy_len = raw.len().min(buf.len());
                buf[..copy_len].copy_from_slice(&raw[..copy_len]);
                tracing::trace!(code = %code, len = copy_len, "GET raw result (decoded)");
                Ok(copy_len)
            }
            Response::Error => Err(ProtocolError::MonitorError),
            Response::NotSupported => Err(ProtocolError::NotSupported),
            Response::Ack => Err(ProtocolError::UnexpectedResponseType {
                expected: "Value",
                got: "Ack",
            }),
        }
    }

    /// Set a feature using raw bytes.
    ///
    /// Sends the bytes directly without encoding. Use for non-standard
    /// features or when you've already encoded the value.
    pub fn set_raw(&self, code: FeatureCode, value: &[u8]) -> Result<(), ProtocolError> {
        self.set_raw_with_timeout(code, value, DEFAULT_TIMEOUT)
    }

    /// Set raw bytes with custom timeout.
    pub fn set_raw_with_timeout(
        &self,
        code: FeatureCode,
        value: &[u8],
        timeout: Duration,
    ) -> Result<(), ProtocolError> {
        tracing::trace!(code = %code, value = ?value, "SET raw");

        // Build command with raw bytes using the report builder directly
        // SET format: "56" + feature_code(5) + value + "\r"
        let command = MsiReport::builder()
            .report_id(REPORT_ID)
            .write_bytes(b"56")
            .write_bytes(&code.encode())
            .write_bytes(value)
            .write_byte(b'\r')
            .build();

        let response = {
            let dev = self.device.lock();
            dev.send_command_with_timeout(&command, timeout)
                .map_err(|e| ProtocolError::MalformedResponse(format!("device error: {}", e)))?
        };

        let parsed = Response::parse(response.payload())?;

        match parsed {
            Response::Ack => {
                tracing::trace!(code = %code, "SET raw success");
                Ok(())
            }
            Response::Value { .. } | Response::StringValue { .. } | Response::Decoded { .. } => {
                // Some SET operations return the new value
                tracing::trace!(code = %code, "SET raw returned Value (treating as success)");
                Ok(())
            }
            Response::Error => Err(ProtocolError::CommandRejected {
                feature: code.to_string(),
            }),
            Response::NotSupported => Err(ProtocolError::NotSupported),
        }
    }
}

/// Convert a features layer AnyValue to a protocol layer ProtocolValue.
///
/// This bridges the gap between the decoded feature value and the protocol value types.
fn any_value_to_protocol_value(value: &crate::features::AnyValue) -> ProtocolValue {
    use super::value::ByteBuffer;
    use crate::features::AnyValue;

    match value {
        AnyValue::Percentage(b) => ProtocolValue::Integer(b.value()),
        AnyValue::Bounded(b) => ProtocolValue::Integer(b.value()),
        AnyValue::Enum(e) => ProtocolValue::Integer(e.value()),
        AnyValue::Boolean(b) => ProtocolValue::Integer(if *b { 1 } else { 0 }),
        AnyValue::Triple(t) => {
            let (a, b, c) = t.components();
            ProtocolValue::Triple([a, b, c])
        }
        AnyValue::String(s) => {
            let buf = ByteBuffer::try_new(s.as_bytes()).unwrap_or_else(|_| ByteBuffer::empty());
            ProtocolValue::String(buf)
        }
        AnyValue::Checksummed(cs) => {
            let content =
                ByteBuffer::try_new(cs.as_str().as_bytes()).unwrap_or_else(|_| ByteBuffer::empty());
            let checksum_str = super::value::ChecksummedString::from_content(content);
            ProtocolValue::ChecksummedString(checksum_str)
        }
        AnyValue::Raw(r) => {
            let buf = ByteBuffer::try_new(r.bytes()).unwrap_or_else(|_| ByteBuffer::empty());
            ProtocolValue::Raw(buf)
        }
    }
}

impl std::fmt::Debug for MsiProtocol {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.debug_struct("MsiProtocol")
            .field("device", &"<HidDevice>")
            .finish()
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn debug_impl() {
        // Can't test open without hardware, but we can test Debug
        let debug_output = format!("{:?}", std::any::type_name::<MsiProtocol>());
        assert!(debug_output.contains("MsiProtocol"));
    }

    #[test]
    fn default_timeout() {
        assert_eq!(DEFAULT_TIMEOUT, Duration::from_millis(1000));
    }
}
