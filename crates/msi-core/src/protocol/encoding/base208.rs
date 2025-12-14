//! Base-208 Encoding for MSI Monitor Protocol
//!
//! This module implements **base-208** positional encoding, a scheme where each
//! byte represents a digit in base 208, with `'0'` (0x30) added to make bytes
//! printable/transmittable.
//!
//! This encoding is used for model identification codes (p140) and potentially
//! other variable-length numeric identifiers in the MSI protocol.
//!
//! # Why Base 208?
//!
//! The base is derived from the ASCII encoding scheme:
//! - Minimum encoded byte: `0x30` ('0')
//! - Maximum encoded byte: `0xFF`
//! - Number of valid values: `0xFF - 0x30 + 1 = 208`
//!
//! This allows any byte value from 0x30-0xFF to represent a digit 0-207.
//!
//! # Encoding Scheme
//!
//! ```text
//! encode: byte = digit + 0x30
//! decode: digit = byte - 0x30
//! ```
//!
//! For multi-digit values, big-endian positional notation is used:
//!
//! ```text
//! value = d[0] * 208^(n-1) + d[1] * 208^(n-2) + ... + d[n-1] * 208^0
//! ```
//!
//! # Examples
//!
//! ```
//! use msi_core::protocol::encoding::base208;
//!
//! // Decode model ID "00\x85" (MD272QP)
//! // '\x85' = 0x85, 0x85 - 0x30 = 0x55 = 85
//! let decoded = base208::decode(b"00\x85").unwrap();
//! assert_eq!(decoded, 85);
//!
//! // Encode back
//! let encoded = base208::encode(85, 3);
//! assert_eq!(encoded, b"00\x85");
//!
//! // Works with larger values too
//! let encoded = base208::encode(208, 3);  // First value requiring second digit
//! assert_eq!(encoded, b"010");  // 1*208 + 0 = 208
//! ```
//!
//! # Capacity
//!
//! | Digits | Max Value | Formula |
//! |--------|-----------|---------|
//! | 1      | 207       | 208^1 - 1 |
//! | 2      | 43,263    | 208^2 - 1 |
//! | 3      | 8,998,911 | 208^3 - 1 |
//!
//! # Comparison with BCD-ASCII
//!
//! | Property | BCD-ASCII | Base-208 |
//! |----------|-----------|----------|
//! | Byte range | 0x30-0x3F | 0x30-0xFF |
//! | Values per byte | 16 (nibble) | 208 |
//! | 3-byte capacity | 4,096 | 8,998,912 |
//! | Use case | Feature codes | Model IDs |

use super::EncodingError;

/// Result type for base-208 encoding operations
pub type Result<T> = std::result::Result<T, EncodingError>;

/// ASCII offset for encoding (0x30 = '0')
const ASCII_OFFSET: u8 = 0x30;

/// The base used for positional encoding (208 = 0xFF - 0x30 + 1)
pub const BASE: u64 = 208;

/// Maximum digit value (0-207)
pub const MAX_DIGIT: u8 = 207;

/// Minimum valid encoded byte (0x30 = '0')
const MIN_ENCODED: u8 = 0x30;

// Maximum valid encoded byte is 0xFF (no need to check upper bound for u8)

// ============================================================================
// Single Digit Operations
// ============================================================================

/// A single digit in base-208 (value 0-207).
///
/// This newtype wrapper provides type safety for operations that work with
/// individual base-208 digits.
#[derive(Debug, Copy, Clone, PartialEq, Eq, Hash, PartialOrd, Ord)]
pub struct Digit(u8);

impl Digit {
    /// Minimum digit value (0)
    pub const MIN: u8 = 0;

    /// Maximum digit value (207)
    pub const MAX: u8 = MAX_DIGIT;

    /// Try to create a new `Digit` from a value.
    ///
    /// Returns `None` if the value is greater than 207.
    #[inline]
    pub const fn try_new(value: u8) -> Option<Self> {
        if value <= Self::MAX {
            Some(Self(value))
        } else {
            None
        }
    }

    /// Create a digit by taking modulo 208.
    ///
    /// This always succeeds because the modulo guarantees a valid value.
    #[inline]
    pub const fn from_wrapped(value: u64) -> Self {
        Self((value % BASE) as u8)
    }

    /// Get the inner value (0-207).
    #[inline]
    pub const fn value(self) -> u8 {
        self.0
    }

    /// Convert to encoded byte by adding ASCII offset.
    #[inline]
    pub const fn to_byte(self) -> u8 {
        self.0.wrapping_add(ASCII_OFFSET)
    }
}

impl std::fmt::Display for Digit {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}", self.0)
    }
}

impl From<Digit> for u8 {
    #[inline]
    fn from(d: Digit) -> u8 {
        d.0
    }
}

impl TryFrom<u8> for Digit {
    type Error = EncodingError;

    fn try_from(value: u8) -> Result<Self> {
        Self::try_new(value).ok_or(EncodingError::InvalidBase208Digit { value })
    }
}

// ============================================================================
// Encoding Functions
// ============================================================================

/// Encode a single digit to its byte representation.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208::{self, Digit};
///
/// assert_eq!(base208::encode_digit(Digit::try_new(0).unwrap()), 0x30);
/// assert_eq!(base208::encode_digit(Digit::try_new(85).unwrap()), 0x85);
/// assert_eq!(base208::encode_digit(Digit::try_new(207).unwrap()), 0xFF);
/// ```
#[inline]
pub const fn encode_digit(digit: Digit) -> u8 {
    digit.to_byte()
}

/// Decode a single byte to a digit.
///
/// # Errors
///
/// Returns an error if the byte is less than 0x30.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// assert_eq!(base208::decode_digit(0x30).unwrap().value(), 0);
/// assert_eq!(base208::decode_digit(0x85).unwrap().value(), 85);
/// assert_eq!(base208::decode_digit(0xFF).unwrap().value(), 207);
///
/// // Invalid: below minimum
/// assert!(base208::decode_digit(0x2F).is_err());
/// ```
#[inline]
pub fn decode_digit(byte: u8) -> Result<Digit> {
    if byte >= MIN_ENCODED {
        Ok(Digit(byte - ASCII_OFFSET))
    } else {
        Err(EncodingError::InvalidBase208Byte { byte })
    }
}

// ============================================================================
// Multi-Digit Operations
// ============================================================================

/// Decode a byte slice from base-208 to an integer.
///
/// Bytes are interpreted as big-endian base-208 digits.
///
/// # Errors
///
/// Returns an error if:
/// - Any byte is less than 0x30
/// - The slice is empty
/// - The resulting value would overflow `u64`
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// // Single digit
/// assert_eq!(base208::decode(b"0").unwrap(), 0);
/// assert_eq!(base208::decode(b"\x85").unwrap(), 85);
///
/// // Multi-digit (p140 model IDs)
/// assert_eq!(base208::decode(b"001").unwrap(), 1);      // MPG27CQ
/// assert_eq!(base208::decode(b"00;").unwrap(), 11);     // MAG321CURV (';' = 0x3B)
/// assert_eq!(base208::decode(b"00\x85").unwrap(), 85);  // MD272QP
///
/// // Larger values
/// assert_eq!(base208::decode(b"010").unwrap(), 208);    // 1*208 + 0
/// assert_eq!(base208::decode(b"100").unwrap(), 43264);  // 1*208^2
/// ```
pub fn decode(bytes: &[u8]) -> Result<u64> {
    if bytes.is_empty() {
        return Err(EncodingError::EmptyInput {
            encoding: "base-208",
        });
    }

    let mut result: u64 = 0;

    for (i, &byte) in bytes.iter().enumerate() {
        let digit = decode_digit(byte)?;

        // Check for overflow before multiplication
        let power = bytes.len() - 1 - i;
        let place_value =
            BASE.checked_pow(power as u32)
                .ok_or_else(|| EncodingError::Overflow {
                    encoding: "base-208",
                    details: format!("string too long ({} digits)", bytes.len()),
                })?;

        let contribution = (digit.value() as u64)
            .checked_mul(place_value)
            .ok_or_else(|| EncodingError::Overflow {
                encoding: "base-208",
                details: "overflow during multiplication".to_string(),
            })?;

        result = result
            .checked_add(contribution)
            .ok_or_else(|| EncodingError::Overflow {
                encoding: "base-208",
                details: "overflow during addition".to_string(),
            })?;
    }

    Ok(result)
}

/// Encode an integer to a base-208 byte vector with specified width.
///
/// The result is zero-padded to the specified width. If the value requires
/// more digits than `width`, additional digits are prepended.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// // Fixed width (3 digits, like p140)
/// assert_eq!(base208::encode(0, 3), b"000");
/// assert_eq!(base208::encode(1, 3), b"001");
/// // 85 + 0x30 = 133 = 0x85
/// assert_eq!(base208::encode(85, 3), b"00\x85");
/// // 207 + 0x30 = 255 = 0xFF (max digit)
/// assert_eq!(base208::encode(207, 3), b"00\xff");
/// assert_eq!(base208::encode(208, 3), b"010");
///
/// // Value exceeds width - extends as needed
/// assert_eq!(base208::encode(43264, 2), b"100");  // Needs 3 digits
///
/// // Minimum width
/// assert_eq!(base208::encode(0, 1), b"0");
/// assert_eq!(base208::encode(207, 1), b"\xff");
/// ```
pub fn encode(value: u64, min_width: usize) -> Vec<u8> {
    if value == 0 {
        return vec![ASCII_OFFSET; min_width.max(1)];
    }

    // Calculate number of digits needed
    let mut digits = Vec::new();
    let mut remaining = value;

    while remaining > 0 {
        let digit = (remaining % BASE) as u8;
        digits.push(digit + ASCII_OFFSET);
        remaining /= BASE;
    }

    // Pad to minimum width
    while digits.len() < min_width {
        digits.push(ASCII_OFFSET); // Push '0' (0x30)
    }

    // Reverse to get big-endian order
    digits.reverse();
    digits
}

/// Encode an integer to a fixed-size array.
///
/// # Panics
///
/// Panics if the value cannot fit in `N` digits.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// let encoded: [u8; 3] = base208::encode_fixed(85);
/// assert_eq!(&encoded, b"00\x85");
///
/// let encoded: [u8; 3] = base208::encode_fixed(208);
/// assert_eq!(&encoded, b"010");
/// ```
pub fn encode_fixed<const N: usize>(value: u64) -> [u8; N] {
    let vec = encode(value, N);
    assert!(
        vec.len() == N,
        "Value {} requires {} digits, but only {} allowed",
        value,
        vec.len(),
        N
    );
    let mut result = [0u8; N];
    result.copy_from_slice(&vec);
    result
}

/// Try to encode an integer to a fixed-size array.
///
/// Returns `None` if the value cannot fit in `N` digits.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// // Fits in 3 digits
/// let encoded: Option<[u8; 3]> = base208::try_encode_fixed(85);
/// assert_eq!(encoded, Some(*b"00\x85"));
///
/// // 208^3 = 8,998,912 doesn't fit in 3 digits
/// let encoded: Option<[u8; 3]> = base208::try_encode_fixed(8_998_912);
/// assert_eq!(encoded, None);
/// ```
pub fn try_encode_fixed<const N: usize>(value: u64) -> Option<[u8; N]> {
    // Check if value fits
    let max_value = BASE.saturating_pow(N as u32).saturating_sub(1);
    if value > max_value {
        return None;
    }

    let vec = encode(value, N);
    if vec.len() != N {
        return None;
    }

    let mut result = [0u8; N];
    result.copy_from_slice(&vec);
    Some(result)
}

/// Decode a fixed-size array from base-208.
///
/// # Errors
///
/// Returns an error if any byte is less than 0x30.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// assert_eq!(base208::decode_fixed(b"001").unwrap(), 1);
/// assert_eq!(base208::decode_fixed(b"00\x85").unwrap(), 85);
/// assert_eq!(base208::decode_fixed(b"010").unwrap(), 208);
/// ```
#[inline]
pub fn decode_fixed<const N: usize>(bytes: &[u8; N]) -> Result<u64> {
    decode(bytes.as_slice())
}

// ============================================================================
// Validation
// ============================================================================

/// Check if a byte is a valid base-208 encoded digit (>= 0x30).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// assert!(base208::is_valid_byte(0x30));  // '0'
/// assert!(base208::is_valid_byte(0x85));
/// assert!(base208::is_valid_byte(0xFF));
///
/// assert!(!base208::is_valid_byte(0x00));
/// assert!(!base208::is_valid_byte(0x2F));
/// ```
#[inline]
pub const fn is_valid_byte(byte: u8) -> bool {
    byte >= MIN_ENCODED
}

/// Check if all bytes in a slice are valid base-208 digits.
///
/// Returns `true` for an empty slice (vacuously true).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// assert!(base208::is_valid(b"001"));
/// assert!(base208::is_valid(b"00\x85"));
/// assert!(base208::is_valid(b""));
///
/// assert!(!base208::is_valid(b"\x00\x00\x85"));
/// ```
#[inline]
pub fn is_valid(bytes: &[u8]) -> bool {
    bytes.iter().all(|&b| is_valid_byte(b))
}

/// Calculate the maximum value that can be represented in `n` digits.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::base208;
///
/// assert_eq!(base208::max_value(1), 207);
/// assert_eq!(base208::max_value(2), 43263);
/// assert_eq!(base208::max_value(3), 8998911);
/// ```
#[inline]
pub const fn max_value(digits: u32) -> u64 {
    if digits == 0 {
        return 0;
    }
    // 208^n - 1, but we need to handle overflow carefully
    match BASE.checked_pow(digits) {
        Some(v) => v - 1,
        None => u64::MAX,
    }
}

// ============================================================================
// Tests
// ============================================================================

#[cfg(test)]
mod tests {
    use super::*;

    mod digit_type {
        use super::*;

        #[test]
        fn new_valid() {
            for i in 0..=207 {
                let d = Digit::try_new(i);
                assert!(d.is_some(), "Digit {} should be valid", i);
                assert_eq!(d.unwrap().value(), i);
            }
        }

        #[test]
        fn new_invalid() {
            assert!(Digit::try_new(208).is_none());
            assert!(Digit::try_new(255).is_none());
        }

        #[test]
        fn from_wrapped() {
            assert_eq!(Digit::from_wrapped(0).value(), 0);
            assert_eq!(Digit::from_wrapped(207).value(), 207);
            assert_eq!(Digit::from_wrapped(208).value(), 0);
            assert_eq!(Digit::from_wrapped(209).value(), 1);
            assert_eq!(Digit::from_wrapped(416).value(), 0);
        }

        #[test]
        fn to_byte() {
            assert_eq!(Digit::try_new(0).unwrap().to_byte(), 0x30);
            assert_eq!(Digit::try_new(85).unwrap().to_byte(), 0x85);
            assert_eq!(Digit::try_new(207).unwrap().to_byte(), 0xFF);
        }
    }

    mod single_digit {
        use super::*;

        #[test]
        fn encode_all() {
            for i in 0..=207 {
                let d = Digit::try_new(i).unwrap();
                assert_eq!(encode_digit(d), i + 0x30);
            }
        }

        #[test]
        fn decode_all() {
            for byte in 0x30..=0xFF {
                let d = decode_digit(byte).unwrap();
                assert_eq!(d.value(), byte - 0x30);
            }
        }

        #[test]
        fn decode_invalid() {
            for byte in 0x00..0x30 {
                assert!(decode_digit(byte).is_err());
            }
        }

        #[test]
        fn roundtrip() {
            for i in 0..=207 {
                let d = Digit::try_new(i).unwrap();
                let encoded = encode_digit(d);
                let decoded = decode_digit(encoded).unwrap();
                assert_eq!(decoded.value(), i);
            }
        }
    }

    mod multi_digit {
        use super::*;

        #[test]
        fn decode_single_digit() {
            assert_eq!(decode(b"0").unwrap(), 0);
            assert_eq!(decode(b"9").unwrap(), 9);
            // 0x85 - 0x30 = 133 - 48 = 85
            assert_eq!(decode(b"\x85").unwrap(), 85);
            // 0xCF - 0x30 = 207 - 48 = 159
            assert_eq!(decode(b"\xcf").unwrap(), 159);
            // 0xFF - 0x30 = 255 - 48 = 207 (max digit)
            assert_eq!(decode(b"\xff").unwrap(), 207);
        }

        #[test]
        fn decode_model_ids() {
            // Real p140 model IDs from msigd
            assert_eq!(decode(b"001").unwrap(), 1); // MPG27CQ
            assert_eq!(decode(b"002").unwrap(), 2); // MAG241C
            assert_eq!(decode(b"004").unwrap(), 4); // MAG241CR
            assert_eq!(decode(b"00;").unwrap(), 11); // MAG321CURV (';' = 0x3B)
            assert_eq!(decode(b"00:").unwrap(), 10); // MAG321CQR (':' = 0x3A)
            assert_eq!(decode(b"00>").unwrap(), 14); // MPG341CQR ('>' = 0x3E)
            assert_eq!(decode(b"00?").unwrap(), 15); // PS341WU ('?' = 0x3F)
            assert_eq!(decode(b"00\x85").unwrap(), 85); // MD272QP
        }

        #[test]
        fn decode_boundary_values() {
            // 0xCF - 0x30 = 159
            assert_eq!(decode(b"00\xcf").unwrap(), 159);
            // 0xFF - 0x30 = 207 (max single digit value)
            assert_eq!(decode(b"00\xff").unwrap(), 207);
            // First two-position value: 1*208 + 0 = 208
            assert_eq!(decode(b"010").unwrap(), 208);
            assert_eq!(decode(b"011").unwrap(), 209);
            // First three-position value
            assert_eq!(decode(b"100").unwrap(), 208 * 208);
        }

        #[test]
        fn decode_empty() {
            assert!(decode(b"").is_err());
        }

        #[test]
        fn decode_invalid_byte() {
            assert!(decode(b"\x2f").is_err()); // Below 0x30
            assert!(decode(b"00\x00").is_err());
        }

        #[test]
        fn encode_single_digit() {
            assert_eq!(encode(0, 1), b"0"); // 0 + 0x30 = 0x30 = '0'
            assert_eq!(encode(9, 1), b"9"); // 9 + 0x30 = 0x39 = '9'
            // 85 + 0x30 = 85 + 48 = 133 = 0x85
            assert_eq!(encode(85, 1), b"\x85");
            // 159 + 0x30 = 159 + 48 = 207 = 0xCF
            assert_eq!(encode(159, 1), b"\xcf");
            // 207 + 0x30 = 207 + 48 = 255 = 0xFF (max digit)
            assert_eq!(encode(207, 1), b"\xff");
        }

        #[test]
        fn encode_padded() {
            assert_eq!(encode(0, 3), b"000");
            assert_eq!(encode(1, 3), b"001");
            assert_eq!(encode(85, 3), b"00\x85");
            assert_eq!(encode(159, 3), b"00\xcf");
            assert_eq!(encode(207, 3), b"00\xff");
        }

        #[test]
        fn encode_boundary_values() {
            // Last value fitting in one digit (207 + 0x30 = 0xFF)
            assert_eq!(encode(207, 3), b"00\xff");
            // First value needing two digits (1*208 + 0)
            assert_eq!(encode(208, 3), b"010");
            assert_eq!(encode(209, 3), b"011");
            // First value needing three digits (1*208^2)
            assert_eq!(encode(43264, 3), b"100");
        }

        #[test]
        fn encode_extends_when_needed() {
            // Value too large for min_width
            assert_eq!(encode(43264, 2), b"100"); // Extends to 3 digits
            assert_eq!(encode(8998912, 3), b"1000"); // Extends to 4 digits
        }

        #[test]
        fn roundtrip() {
            // Test a range of values
            for value in 0..=1000 {
                let encoded = encode(value, 3);
                let decoded = decode(&encoded).unwrap();
                assert_eq!(decoded, value, "Roundtrip failed for {}", value);
            }

            // Test boundary values
            for value in [207, 208, 209, 43263, 43264, 43265, 8998911] {
                let encoded = encode(value, 3);
                let decoded = decode(&encoded).unwrap();
                assert_eq!(decoded, value, "Roundtrip failed for {}", value);
            }
        }
    }

    mod fixed_size {
        use super::*;

        #[test]
        fn encode_fixed_works() {
            let encoded: [u8; 3] = encode_fixed(85);
            assert_eq!(&encoded, b"00\x85");

            let encoded: [u8; 3] = encode_fixed(208);
            assert_eq!(&encoded, b"010");
        }

        #[test]
        #[should_panic]
        fn encode_fixed_overflow() {
            let _: [u8; 3] = encode_fixed(8998912);
        }

        #[test]
        fn try_encode_fixed_works() {
            let encoded: Option<[u8; 3]> = try_encode_fixed(85);
            assert_eq!(encoded, Some(*b"00\x85"));

            let encoded: Option<[u8; 3]> = try_encode_fixed(8998911);
            assert!(encoded.is_some());
        }

        #[test]
        fn try_encode_fixed_overflow() {
            let encoded: Option<[u8; 3]> = try_encode_fixed(8998912);
            assert!(encoded.is_none());
        }

        #[test]
        fn decode_fixed_works() {
            assert_eq!(decode_fixed(b"001").unwrap(), 1);
            assert_eq!(decode_fixed(b"00\x85").unwrap(), 85);
            assert_eq!(decode_fixed(b"010").unwrap(), 208);
        }

        #[test]
        fn roundtrip_fixed() {
            for value in 0..=1000_u64 {
                let encoded: [u8; 3] = encode_fixed(value);
                let decoded = decode_fixed(&encoded).unwrap();
                assert_eq!(decoded, value);
            }
        }
    }

    mod validation {
        use super::*;

        #[test]
        fn is_valid_byte_test() {
            // Valid range
            for b in 0x30..=0xFF {
                assert!(is_valid_byte(b), "0x{:02X} should be valid", b);
            }

            // Invalid range
            for b in 0x00..0x30 {
                assert!(!is_valid_byte(b), "0x{:02X} should be invalid", b);
            }
        }

        #[test]
        fn is_valid_test() {
            assert!(is_valid(b"001"));
            assert!(is_valid(b"00\x85"));
            assert!(is_valid(b""));

            assert!(!is_valid(b"\x00\x00"));
            assert!(!is_valid(b"\x2f00"));
        }

        #[test]
        fn max_value_test() {
            assert_eq!(max_value(0), 0);
            assert_eq!(max_value(1), 207);
            assert_eq!(max_value(2), 43263);
            assert_eq!(max_value(3), 8998911);
        }
    }
}
