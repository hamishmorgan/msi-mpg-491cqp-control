//! ASCII-Hex Encoding for MSI Monitor Protocol
//!
//! MSI monitors use a custom encoding where each hex nibble (0x0-0xF) is
//! converted to an ASCII character by adding 0x30:
//!
//! | Nibble | ASCII | Char |
//! |--------|-------|------|
//! | 0x0    | 0x30  | '0'  |
//! | 0x1    | 0x31  | '1'  |
//! | ...    | ...   | ...  |
//! | 0x9    | 0x39  | '9'  |
//! | 0xA    | 0x3A  | ':'  |
//! | 0xB    | 0x3B  | ';'  |
//! | 0xC    | 0x3C  | '<'  |
//! | 0xD    | 0x3D  | '='  |
//! | 0xE    | 0x3E  | '>'  |
//! | 0xF    | 0x3F  | '?'  |
//!
//! This encoding uses a **contiguous ASCII range** (0x30-0x3F), which allows
//! for branchless encode/decode operations:
//!
//! ```text
//! encode: ascii = nibble + 0x30
//! decode: nibble = ascii - 0x30
//! ```
//!
//! This is similar to BCD-to-ASCII conversion (standard in embedded systems),
//! but extended to cover hex digits A-F using punctuation characters instead
//! of letters.
//!
//! # Examples
//!
//! ```
//! use msi_core::encoding::ascii_hex;
//!
//! // Encode a u16 value
//! let encoded = ascii_hex::encode_u16(0x08E0);
//! assert_eq!(&encoded, b"08>0");
//!
//! // Decode back
//! let decoded = ascii_hex::decode_u16(&encoded).unwrap();
//! assert_eq!(decoded, 0x08E0);
//! ```
//!
//! # Background
//!
//! This encoding is related to:
//! - **BCD (Binary Coded Decimal)**: Standard embedded technique where decimal
//!   digits 0-9 are encoded as `digit + 0x30` to get ASCII '0'-'9'
//! - **EBCDIC Zoned Decimal**: IBM mainframes use a similar scheme with `digit + 0xF0`
//!
//! MSI extends the BCD pattern to cover all hex digits (0-F) by continuing
//! into the ASCII punctuation range (`:;<=>?`). This appears to be an
//! optimization for simple firmware parsers.

use crate::error::{MonitorError, Result};

/// ASCII offset for encoding (0x30 = '0')
const ASCII_OFFSET: u8 = 0x30;

/// Minimum valid encoded byte (0x30 = '0')
const MIN_ENCODED: u8 = 0x30;

/// Maximum valid encoded byte (0x3F = '?')
const MAX_ENCODED: u8 = 0x3F;

// ============================================================================
// Single Nibble Operations
// ============================================================================

/// Encode a single nibble (0x0-0xF) to ASCII (0x30-0x3F).
///
/// # Panics
///
/// Panics in debug mode if `nibble > 0xF`.
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::encode_nibble(0x0), b'0');
/// assert_eq!(ascii_hex::encode_nibble(0x9), b'9');
/// assert_eq!(ascii_hex::encode_nibble(0xA), b':');
/// assert_eq!(ascii_hex::encode_nibble(0xE), b'>');
/// assert_eq!(ascii_hex::encode_nibble(0xF), b'?');
/// ```
#[inline]
pub const fn encode_nibble(nibble: u8) -> u8 {
    debug_assert!(nibble <= 0xF, "nibble must be 0x0-0xF");
    nibble + ASCII_OFFSET
}

/// Decode a single ASCII byte (0x30-0x3F) to a nibble (0x0-0xF).
///
/// # Errors
///
/// Returns an error if the byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::decode_nibble(b'0').unwrap(), 0x0);
/// assert_eq!(ascii_hex::decode_nibble(b'9').unwrap(), 0x9);
/// assert_eq!(ascii_hex::decode_nibble(b':').unwrap(), 0xA);
/// assert_eq!(ascii_hex::decode_nibble(b'>').unwrap(), 0xE);
/// assert_eq!(ascii_hex::decode_nibble(b'?').unwrap(), 0xF);
///
/// // Invalid bytes return an error
/// assert!(ascii_hex::decode_nibble(b'A').is_err());
/// assert!(ascii_hex::decode_nibble(0x00).is_err());
/// ```
#[inline]
pub fn decode_nibble(byte: u8) -> Result<u8> {
    if (MIN_ENCODED..=MAX_ENCODED).contains(&byte) {
        Ok(byte - ASCII_OFFSET)
    } else {
        Err(MonitorError::ProtocolError(format!(
            "Invalid ASCII-hex byte: 0x{:02X} (expected 0x30-0x3F)",
            byte
        )))
    }
}

// ============================================================================
// u8 Operations (2 nibbles)
// ============================================================================

/// Encode a `u8` value to 2 ASCII-hex bytes.
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::encode_u8(0x00), *b"00");
/// assert_eq!(ascii_hex::encode_u8(0x42), *b"42");
/// assert_eq!(ascii_hex::encode_u8(0xAB), *b":;");
/// assert_eq!(ascii_hex::encode_u8(0xFF), *b"??");
/// ```
#[inline]
pub const fn encode_u8(value: u8) -> [u8; 2] {
    [
        encode_nibble((value >> 4) & 0xF),
        encode_nibble(value & 0xF),
    ]
}

/// Decode 2 ASCII-hex bytes to a `u8` value.
///
/// # Errors
///
/// Returns an error if any byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::decode_u8(b"00").unwrap(), 0x00);
/// assert_eq!(ascii_hex::decode_u8(b"42").unwrap(), 0x42);
/// assert_eq!(ascii_hex::decode_u8(b":;").unwrap(), 0xAB);
/// assert_eq!(ascii_hex::decode_u8(b"??").unwrap(), 0xFF);
/// ```
#[inline]
pub fn decode_u8(bytes: &[u8; 2]) -> Result<u8> {
    let high = decode_nibble(bytes[0])?;
    let low = decode_nibble(bytes[1])?;
    Ok((high << 4) | low)
}

// ============================================================================
// u16 Operations (4 nibbles)
// ============================================================================

/// Encode a `u16` value to 4 ASCII-hex bytes.
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::encode_u16(0x0000), *b"0000");
/// assert_eq!(ascii_hex::encode_u16(0x0400), *b"0400");  // Brightness
/// assert_eq!(ascii_hex::encode_u16(0x08E0), *b"08>0");  // KVM mode
/// assert_eq!(ascii_hex::encode_u16(0xABCD), *b":;<=");
/// assert_eq!(ascii_hex::encode_u16(0xFFFF), *b"????");
/// ```
#[inline]
pub const fn encode_u16(value: u16) -> [u8; 4] {
    [
        encode_nibble(((value >> 12) & 0xF) as u8),
        encode_nibble(((value >> 8) & 0xF) as u8),
        encode_nibble(((value >> 4) & 0xF) as u8),
        encode_nibble((value & 0xF) as u8),
    ]
}

/// Decode 4 ASCII-hex bytes to a `u16` value.
///
/// # Errors
///
/// Returns an error if any byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::decode_u16(b"0000").unwrap(), 0x0000);
/// assert_eq!(ascii_hex::decode_u16(b"0400").unwrap(), 0x0400);
/// assert_eq!(ascii_hex::decode_u16(b"08>0").unwrap(), 0x08E0);
/// assert_eq!(ascii_hex::decode_u16(b":;<=").unwrap(), 0xABCD);
/// assert_eq!(ascii_hex::decode_u16(b"????").unwrap(), 0xFFFF);
/// ```
#[inline]
pub fn decode_u16(bytes: &[u8; 4]) -> Result<u16> {
    let mut result: u16 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (3 - i) * 4;
        result |= (nibble as u16) << shift;
    }
    Ok(result)
}

// ============================================================================
// u32 Operations (8 nibbles)
// ============================================================================

/// Encode a `u32` value to 8 ASCII-hex bytes.
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::encode_u32(0x00000000), *b"00000000");
/// assert_eq!(ascii_hex::encode_u32(0x12345678), *b"12345678");
/// assert_eq!(ascii_hex::encode_u32(0xDEADBEEF), *b"=>:=;>>?");
/// ```
#[inline]
pub const fn encode_u32(value: u32) -> [u8; 8] {
    [
        encode_nibble(((value >> 28) & 0xF) as u8),
        encode_nibble(((value >> 24) & 0xF) as u8),
        encode_nibble(((value >> 20) & 0xF) as u8),
        encode_nibble(((value >> 16) & 0xF) as u8),
        encode_nibble(((value >> 12) & 0xF) as u8),
        encode_nibble(((value >> 8) & 0xF) as u8),
        encode_nibble(((value >> 4) & 0xF) as u8),
        encode_nibble((value & 0xF) as u8),
    ]
}

/// Decode 8 ASCII-hex bytes to a `u32` value.
///
/// # Errors
///
/// Returns an error if any byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert_eq!(ascii_hex::decode_u32(b"00000000").unwrap(), 0x00000000);
/// assert_eq!(ascii_hex::decode_u32(b"12345678").unwrap(), 0x12345678);
/// assert_eq!(ascii_hex::decode_u32(b"=>:=;>>?").unwrap(), 0xDEADBEEF);
/// ```
#[inline]
pub fn decode_u32(bytes: &[u8; 8]) -> Result<u32> {
    let mut result: u32 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (7 - i) * 4;
        result |= (nibble as u32) << shift;
    }
    Ok(result)
}

// ============================================================================
// Variable-width Operations (for FeatureCode compatibility)
// ============================================================================

/// Encode a value to a fixed number of nibbles (big-endian).
///
/// This is useful for non-standard widths like 5 nibbles (20 bits) used in
/// feature codes.
///
/// # Panics
///
/// Panics if `N > 8` (max nibbles that fit in u32).
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// // 5-nibble encoding for feature codes (20 bits)
/// let encoded: [u8; 5] = ascii_hex::encode_n(0x00400_u32);
/// assert_eq!(&encoded, b"00400");
///
/// let encoded: [u8; 5] = ascii_hex::encode_n(0x008E0_u32);
/// assert_eq!(&encoded, b"008>0");
/// ```
#[inline]
pub const fn encode_n<const N: usize>(value: u32) -> [u8; N] {
    assert!(N <= 8, "N must be <= 8");
    let mut result = [0u8; N];
    let mut i = 0;
    while i < N {
        let shift = (N - 1 - i) * 4;
        result[i] = encode_nibble(((value >> shift) & 0xF) as u8);
        i += 1;
    }
    result
}

/// Decode a fixed number of ASCII-hex bytes to a `u32` (big-endian).
///
/// # Errors
///
/// Returns an error if any byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// // 5-nibble decoding for feature codes
/// assert_eq!(ascii_hex::decode_n::<5>(b"00400").unwrap(), 0x00400);
/// assert_eq!(ascii_hex::decode_n::<5>(b"008>0").unwrap(), 0x008E0);
///
/// // 3-nibble decoding
/// assert_eq!(ascii_hex::decode_n::<3>(b"123").unwrap(), 0x123);
/// ```
#[inline]
pub fn decode_n<const N: usize>(bytes: &[u8; N]) -> Result<u32> {
    let mut result: u32 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (N - 1 - i) * 4;
        result |= (nibble as u32) << shift;
    }
    Ok(result)
}

// ============================================================================
// Utility Functions
// ============================================================================

/// Check if a byte is a valid ASCII-hex encoded nibble.
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert!(ascii_hex::is_valid_byte(b'0'));
/// assert!(ascii_hex::is_valid_byte(b'9'));
/// assert!(ascii_hex::is_valid_byte(b':'));
/// assert!(ascii_hex::is_valid_byte(b'?'));
///
/// assert!(!ascii_hex::is_valid_byte(b'A'));
/// assert!(!ascii_hex::is_valid_byte(b'a'));
/// assert!(!ascii_hex::is_valid_byte(0x00));
/// ```
#[inline]
pub const fn is_valid_byte(byte: u8) -> bool {
    byte >= MIN_ENCODED && byte <= MAX_ENCODED
}

/// Check if all bytes in a slice are valid ASCII-hex encoded nibbles.
///
/// # Examples
///
/// ```
/// use msi_core::encoding::ascii_hex;
///
/// assert!(ascii_hex::is_valid_bytes(b"00400"));
/// assert!(ascii_hex::is_valid_bytes(b"008>0"));
/// assert!(!ascii_hex::is_valid_bytes(b"00ABC"));
/// ```
#[inline]
pub fn is_valid_bytes(bytes: &[u8]) -> bool {
    bytes.iter().all(|&b| is_valid_byte(b))
}

// ============================================================================
// Tests
// ============================================================================

#[cfg(test)]
mod tests {
    use super::*;

    mod nibble {
        use super::*;

        #[test]
        fn encode_all_values() {
            // 0-9 → '0'-'9'
            for i in 0..=9 {
                assert_eq!(encode_nibble(i), b'0' + i);
            }
            // A-F → ':;<=>?'
            assert_eq!(encode_nibble(0xA), b':');
            assert_eq!(encode_nibble(0xB), b';');
            assert_eq!(encode_nibble(0xC), b'<');
            assert_eq!(encode_nibble(0xD), b'=');
            assert_eq!(encode_nibble(0xE), b'>');
            assert_eq!(encode_nibble(0xF), b'?');
        }

        #[test]
        fn decode_all_values() {
            // '0'-'9' → 0-9
            for i in 0..=9 {
                assert_eq!(decode_nibble(b'0' + i).unwrap(), i);
            }
            // ':;<=>?' → A-F
            assert_eq!(decode_nibble(b':').unwrap(), 0xA);
            assert_eq!(decode_nibble(b';').unwrap(), 0xB);
            assert_eq!(decode_nibble(b'<').unwrap(), 0xC);
            assert_eq!(decode_nibble(b'=').unwrap(), 0xD);
            assert_eq!(decode_nibble(b'>').unwrap(), 0xE);
            assert_eq!(decode_nibble(b'?').unwrap(), 0xF);
        }

        #[test]
        fn decode_invalid() {
            // Below range
            assert!(decode_nibble(0x00).is_err());
            assert!(decode_nibble(0x2F).is_err());

            // Above range
            assert!(decode_nibble(0x40).is_err());
            assert!(decode_nibble(b'A').is_err());
            assert!(decode_nibble(b'a').is_err());
        }

        #[test]
        fn roundtrip() {
            for i in 0..=0xF {
                let encoded = encode_nibble(i);
                let decoded = decode_nibble(encoded).unwrap();
                assert_eq!(decoded, i);
            }
        }
    }

    mod u8_encoding {
        use super::*;

        #[test]
        fn encode_values() {
            assert_eq!(encode_u8(0x00), *b"00");
            assert_eq!(encode_u8(0x42), *b"42");
            assert_eq!(encode_u8(0xAB), *b":;");
            assert_eq!(encode_u8(0xFF), *b"??");
        }

        #[test]
        fn decode_values() {
            assert_eq!(decode_u8(b"00").unwrap(), 0x00);
            assert_eq!(decode_u8(b"42").unwrap(), 0x42);
            assert_eq!(decode_u8(b":;").unwrap(), 0xAB);
            assert_eq!(decode_u8(b"??").unwrap(), 0xFF);
        }

        #[test]
        fn roundtrip() {
            for i in 0..=0xFF {
                let encoded = encode_u8(i);
                let decoded = decode_u8(&encoded).unwrap();
                assert_eq!(decoded, i);
            }
        }
    }

    mod u16_encoding {
        use super::*;

        #[test]
        fn encode_values() {
            assert_eq!(encode_u16(0x0000), *b"0000");
            assert_eq!(encode_u16(0x0400), *b"0400"); // Brightness
            assert_eq!(encode_u16(0x08E0), *b"08>0"); // KVM mode
            assert_eq!(encode_u16(0xABCD), *b":;<=");
            assert_eq!(encode_u16(0xFFFF), *b"????");
        }

        #[test]
        fn decode_values() {
            assert_eq!(decode_u16(b"0000").unwrap(), 0x0000);
            assert_eq!(decode_u16(b"0400").unwrap(), 0x0400);
            assert_eq!(decode_u16(b"08>0").unwrap(), 0x08E0);
            assert_eq!(decode_u16(b":;<=").unwrap(), 0xABCD);
            assert_eq!(decode_u16(b"????").unwrap(), 0xFFFF);
        }

        #[test]
        fn roundtrip_all() {
            // Test all u16 values
            for i in 0..=0xFFFF_u16 {
                let encoded = encode_u16(i);
                let decoded = decode_u16(&encoded).unwrap();
                assert_eq!(decoded, i);
            }
        }

        #[test]
        fn feature_code_examples() {
            // Real feature codes from the MSI protocol
            assert_eq!(encode_u16(0x0400), *b"0400"); // Brightness
            assert_eq!(encode_u16(0x0410), *b"0410"); // Contrast
            assert_eq!(encode_u16(0x08E0), *b"08>0"); // KVM mode
            assert_eq!(encode_u16(0x08A0), *b"08:0"); // HDMI CEC
            assert_eq!(encode_u16(0x02B0), *b"02;0"); // AI Vision
        }
    }

    mod u32_encoding {
        use super::*;

        #[test]
        fn encode_values() {
            assert_eq!(encode_u32(0x00000000), *b"00000000");
            assert_eq!(encode_u32(0x12345678), *b"12345678");
            assert_eq!(encode_u32(0xDEADBEEF), *b"=>:=;>>?");
            assert_eq!(encode_u32(0xFFFFFFFF), *b"????????");
        }

        #[test]
        fn decode_values() {
            assert_eq!(decode_u32(b"00000000").unwrap(), 0x00000000);
            assert_eq!(decode_u32(b"12345678").unwrap(), 0x12345678);
            assert_eq!(decode_u32(b"=>:=;>>?").unwrap(), 0xDEADBEEF);
            assert_eq!(decode_u32(b"????????").unwrap(), 0xFFFFFFFF);
        }

        #[test]
        fn roundtrip_sample() {
            let test_values = [
                0x00000000,
                0x00000001,
                0x12345678,
                0xDEADBEEF,
                0xCAFEBABE,
                0xFFFFFFFF,
            ];
            for &value in &test_values {
                let encoded = encode_u32(value);
                let decoded = decode_u32(&encoded).unwrap();
                assert_eq!(decoded, value);
            }
        }
    }

    mod variable_width {
        use super::*;

        #[test]
        fn encode_5_nibbles() {
            // Feature codes use 5 nibbles
            let encoded: [u8; 5] = encode_n(0x00400);
            assert_eq!(&encoded, b"00400");

            let encoded: [u8; 5] = encode_n(0x008E0);
            assert_eq!(&encoded, b"008>0");

            let encoded: [u8; 5] = encode_n(0xFFFFF);
            assert_eq!(&encoded, b"?????");
        }

        #[test]
        fn decode_5_nibbles() {
            assert_eq!(decode_n::<5>(b"00400").unwrap(), 0x00400);
            assert_eq!(decode_n::<5>(b"008>0").unwrap(), 0x008E0);
            assert_eq!(decode_n::<5>(b"?????").unwrap(), 0xFFFFF);
        }

        #[test]
        fn encode_3_nibbles() {
            let encoded: [u8; 3] = encode_n(0x123);
            assert_eq!(&encoded, b"123");
        }

        #[test]
        fn decode_3_nibbles() {
            assert_eq!(decode_n::<3>(b"123").unwrap(), 0x123);
        }

        #[test]
        fn roundtrip_5_nibbles() {
            // Test a range of 20-bit values
            for i in (0..=0xFFFFF_u32).step_by(0x1111) {
                let encoded: [u8; 5] = encode_n(i);
                let decoded = decode_n::<5>(&encoded).unwrap();
                assert_eq!(decoded, i);
            }
        }
    }

    mod validation {
        use super::*;

        #[test]
        fn is_valid_byte_test() {
            // Valid range
            for b in 0x30..=0x3F {
                assert!(is_valid_byte(b), "0x{:02X} should be valid", b);
            }

            // Invalid below
            for b in 0x00..0x30 {
                assert!(!is_valid_byte(b), "0x{:02X} should be invalid", b);
            }

            // Invalid above
            for b in 0x40..=0xFF {
                assert!(!is_valid_byte(b), "0x{:02X} should be invalid", b);
            }
        }

        #[test]
        fn is_valid_bytes_test() {
            assert!(is_valid_bytes(b"00400"));
            assert!(is_valid_bytes(b"008>0"));
            assert!(is_valid_bytes(b"????"));

            assert!(!is_valid_bytes(b"00ABC")); // 'A', 'B', 'C' are invalid
            assert!(!is_valid_bytes(b"\x00\x00"));
        }
    }
}

