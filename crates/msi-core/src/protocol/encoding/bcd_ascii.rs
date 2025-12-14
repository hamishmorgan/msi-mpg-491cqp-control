//! BCD-to-ASCII Encoding for MSI Monitor Protocol
//!
//! This module implements **BCD-to-ASCII** encoding, a standard technique where
//! each nibble (4-bit value) is converted to an ASCII character by adding 0x30.
//!
//! Standard BCD-to-ASCII covers digits 0-9. MSI extends this to cover all hex
//! digits (0-F) by continuing into the ASCII punctuation range:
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
//! # Examples
//!
//! ```
//! use msi_core::protocol::encoding::bcd_ascii::{self, Nibble};
//!
//! // Encode a single nibble (type-safe)
//! let nibble = Nibble::try_new(0xE).unwrap();
//! assert_eq!(bcd_ascii::encode_nibble(nibble), b'>');
//!
//! // Encode a u16 value
//! let encoded = bcd_ascii::encode_u16(0x08E0);
//! assert_eq!(&encoded, b"08>0");
//!
//! // Decode back
//! let decoded = bcd_ascii::decode_u16(&encoded).unwrap();
//! assert_eq!(decoded, 0x08E0);
//! ```
//!
//! # Background
//!
//! **BCD-to-ASCII** is a standard technique in embedded systems where each
//! decimal digit (0-9) is encoded as `digit + 0x30` to produce ASCII '0'-'9'.
//! This is also known as "unpacked BCD" or "zoned decimal" encoding.
//!
//! Related encodings:
//! - **EBCDIC Zoned Decimal**: IBM mainframes use `digit + 0xF0`
//! - **ASCII hex**: Uses 'A'-'F' (0x41-0x46) for digits 10-15 (non-contiguous)
//!
//! MSI's variant extends BCD-to-ASCII to cover all hex digits by using the
//! contiguous ASCII range 0x30-0x3F, mapping 0xA-0xF to `:;<=>?` instead of
//! letters. This enables simple branchless conversion in firmware.

use super::EncodingError;

/// Result type for BCD-ASCII encoding operations
pub type Result<T> = std::result::Result<T, EncodingError>;

/// ASCII offset for encoding (0x30 = '0')
const ASCII_OFFSET: u8 = 0x30;

/// Minimum valid encoded byte (0x30 = '0')
const MIN_ENCODED: u8 = 0x30;

/// Maximum valid encoded byte (0x3F = '?')
const MAX_ENCODED: u8 = 0x3F;

// ============================================================================
// Nibble Type
// ============================================================================

/// A 4-bit unsigned integer (nibble).
///
/// This newtype wrapper provides type safety for operations that work with
/// individual hex digits (0x0-0xF). The value is stored in a `u8` but is
/// guaranteed to be in the range 0-15.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii::Nibble;
///
/// // Create from a value (validates range)
/// let n = Nibble::try_new(0xA).unwrap();
/// assert_eq!(n.value(), 0xA);
///
/// // Invalid values return None
/// assert!(Nibble::try_new(0x10).is_none());
///
/// // Extract low nibble from a byte
/// let low = Nibble::low(0xAB);
/// assert_eq!(low.value(), 0xB);
///
/// // Extract high nibble from a byte
/// let high = Nibble::high(0xAB);
/// assert_eq!(high.value(), 0xA);
/// ```
#[derive(Debug, Copy, Clone, PartialEq, Eq, Hash, PartialOrd, Ord)]
pub struct Nibble(u8);

impl Nibble {
    /// Minimum nibble value (0)
    pub const MIN: u8 = 0x0;

    /// Maximum nibble value (15)
    pub const MAX: u8 = 0xF;

    /// Try to create a new `Nibble` from a value.
    ///
    /// Returns `None` if the value is greater than 0xF.
    ///
    /// # Examples
    ///
    /// ```
    /// use msi_core::protocol::encoding::bcd_ascii::Nibble;
    ///
    /// assert!(Nibble::try_new(0x0).is_some());
    /// assert!(Nibble::try_new(0xF).is_some());
    /// assert!(Nibble::try_new(0x10).is_none());
    /// ```
    #[inline]
    pub const fn try_new(value: u8) -> Option<Self> {
        if value <= Self::MAX {
            Some(Self(value))
        } else {
            None
        }
    }

    /// Create a new `Nibble`, masking to the low 4 bits.
    ///
    /// This always succeeds because the mask guarantees a valid value.
    ///
    /// # Examples
    ///
    /// ```
    /// use msi_core::protocol::encoding::bcd_ascii::Nibble;
    ///
    /// let n = Nibble::from_masked(0xFF);
    /// assert_eq!(n.value(), 0xF);
    /// ```
    #[inline]
    pub const fn from_masked(value: u8) -> Self {
        Self(value & 0x0F)
    }

    /// Extract the low nibble (bits 0-3) from a byte.
    ///
    /// # Examples
    ///
    /// ```
    /// use msi_core::protocol::encoding::bcd_ascii::Nibble;
    ///
    /// let n = Nibble::low(0xAB);
    /// assert_eq!(n.value(), 0xB);
    /// ```
    #[inline]
    pub const fn low(byte: u8) -> Self {
        Self(byte & 0x0F)
    }

    /// Extract the high nibble (bits 4-7) from a byte.
    ///
    /// # Examples
    ///
    /// ```
    /// use msi_core::protocol::encoding::bcd_ascii::Nibble;
    ///
    /// let n = Nibble::high(0xAB);
    /// assert_eq!(n.value(), 0xA);
    /// ```
    #[inline]
    pub const fn high(byte: u8) -> Self {
        Self((byte >> 4) & 0x0F)
    }

    /// Get the inner value (0x0-0xF).
    #[inline]
    pub const fn value(self) -> u8 {
        self.0
    }

    /// Convert to ASCII hex character using MSI encoding.
    ///
    /// This is equivalent to `encode_nibble(self)`.
    #[inline]
    pub const fn to_ascii(self) -> u8 {
        self.0 + ASCII_OFFSET
    }
}

impl std::fmt::Display for Nibble {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{:X}", self.0)
    }
}

impl From<Nibble> for u8 {
    #[inline]
    fn from(n: Nibble) -> u8 {
        n.0
    }
}

impl TryFrom<u8> for Nibble {
    type Error = EncodingError;

    fn try_from(value: u8) -> Result<Self> {
        Self::try_new(value).ok_or(EncodingError::InvalidNibble { value })
    }
}

// ============================================================================
// Single Nibble Operations
// ============================================================================

/// Encode a [`Nibble`] to its ASCII representation (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii::{self, Nibble};
///
/// assert_eq!(bcd_ascii::encode_nibble(Nibble::try_new(0x0).unwrap()), b'0');
/// assert_eq!(bcd_ascii::encode_nibble(Nibble::try_new(0x9).unwrap()), b'9');
/// assert_eq!(bcd_ascii::encode_nibble(Nibble::try_new(0xA).unwrap()), b':');
/// assert_eq!(bcd_ascii::encode_nibble(Nibble::try_new(0xE).unwrap()), b'>');
/// assert_eq!(bcd_ascii::encode_nibble(Nibble::try_new(0xF).unwrap()), b'?');
/// ```
#[inline]
pub const fn encode_nibble(nibble: Nibble) -> u8 {
    nibble.to_ascii()
}

/// Decode a single ASCII byte (0x30-0x3F) to a [`Nibble`].
///
/// # Errors
///
/// Returns an error if the byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::decode_nibble(b'0').unwrap().value(), 0x0);
/// assert_eq!(bcd_ascii::decode_nibble(b'9').unwrap().value(), 0x9);
/// assert_eq!(bcd_ascii::decode_nibble(b':').unwrap().value(), 0xA);
/// assert_eq!(bcd_ascii::decode_nibble(b'>').unwrap().value(), 0xE);
/// assert_eq!(bcd_ascii::decode_nibble(b'?').unwrap().value(), 0xF);
///
/// // Invalid bytes return an error
/// assert!(bcd_ascii::decode_nibble(b'A').is_err());
/// assert!(bcd_ascii::decode_nibble(0x00).is_err());
/// ```
#[inline]
pub fn decode_nibble(byte: u8) -> Result<Nibble> {
    if (MIN_ENCODED..=MAX_ENCODED).contains(&byte) {
        // Invariant: subtraction result is always 0x0-0xF
        Ok(Nibble(byte - ASCII_OFFSET))
    } else {
        Err(EncodingError::InvalidBcdByte { byte })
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::encode_u8(0x00), *b"00");
/// assert_eq!(bcd_ascii::encode_u8(0x42), *b"42");
/// assert_eq!(bcd_ascii::encode_u8(0xAB), *b":;");
/// assert_eq!(bcd_ascii::encode_u8(0xFF), *b"??");
/// ```
#[inline]
pub const fn encode_u8(value: u8) -> [u8; 2] {
    [
        Nibble::high(value).to_ascii(),
        Nibble::low(value).to_ascii(),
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::decode_u8(b"00").unwrap(), 0x00);
/// assert_eq!(bcd_ascii::decode_u8(b"42").unwrap(), 0x42);
/// assert_eq!(bcd_ascii::decode_u8(b":;").unwrap(), 0xAB);
/// assert_eq!(bcd_ascii::decode_u8(b"??").unwrap(), 0xFF);
/// ```
#[inline]
pub fn decode_u8(bytes: &[u8; 2]) -> Result<u8> {
    let high = decode_nibble(bytes[0])?;
    let low = decode_nibble(bytes[1])?;
    Ok((high.value() << 4) | low.value())
}

// ============================================================================
// u16 Operations (4 nibbles)
// ============================================================================

/// Encode a `u16` value to 4 ASCII-hex bytes.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::encode_u16(0x0000), *b"0000");
/// assert_eq!(bcd_ascii::encode_u16(0x0400), *b"0400");  // Brightness
/// assert_eq!(bcd_ascii::encode_u16(0x08E0), *b"08>0");  // KVM mode
/// assert_eq!(bcd_ascii::encode_u16(0xABCD), *b":;<=");
/// assert_eq!(bcd_ascii::encode_u16(0xFFFF), *b"????");
/// ```
#[inline]
pub const fn encode_u16(value: u16) -> [u8; 4] {
    [
        Nibble::from_masked(((value >> 12) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 8) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 4) & 0xF) as u8).to_ascii(),
        Nibble::from_masked((value & 0xF) as u8).to_ascii(),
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::decode_u16(b"0000").unwrap(), 0x0000);
/// assert_eq!(bcd_ascii::decode_u16(b"0400").unwrap(), 0x0400);
/// assert_eq!(bcd_ascii::decode_u16(b"08>0").unwrap(), 0x08E0);
/// assert_eq!(bcd_ascii::decode_u16(b":;<=").unwrap(), 0xABCD);
/// assert_eq!(bcd_ascii::decode_u16(b"????").unwrap(), 0xFFFF);
/// ```
#[inline]
pub fn decode_u16(bytes: &[u8; 4]) -> Result<u16> {
    let mut result: u16 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (3 - i) * 4;
        result |= (nibble.value() as u16) << shift;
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::encode_u32(0x00000000), *b"00000000");
/// assert_eq!(bcd_ascii::encode_u32(0x12345678), *b"12345678");
/// assert_eq!(bcd_ascii::encode_u32(0xDEADBEEF), *b"=>:=;>>?");
/// ```
#[inline]
pub const fn encode_u32(value: u32) -> [u8; 8] {
    [
        Nibble::from_masked(((value >> 28) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 24) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 20) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 16) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 12) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 8) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 4) & 0xF) as u8).to_ascii(),
        Nibble::from_masked((value & 0xF) as u8).to_ascii(),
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::decode_u32(b"00000000").unwrap(), 0x00000000);
/// assert_eq!(bcd_ascii::decode_u32(b"12345678").unwrap(), 0x12345678);
/// assert_eq!(bcd_ascii::decode_u32(b"=>:=;>>?").unwrap(), 0xDEADBEEF);
/// ```
#[inline]
pub fn decode_u32(bytes: &[u8; 8]) -> Result<u32> {
    let mut result: u32 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (7 - i) * 4;
        result |= (nibble.value() as u32) << shift;
    }
    Ok(result)
}

// ============================================================================
// 64-bit Operations
// ============================================================================

/// Encode a `u64` value to 16 BCD-ASCII bytes.
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::encode_u64(0x0000000000000000), *b"0000000000000000");
/// assert_eq!(bcd_ascii::encode_u64(0x123456789ABCDEF0), *b"123456789:;<=>?0");
/// assert_eq!(bcd_ascii::encode_u64(0xFFFFFFFFFFFFFFFF), *b"????????????????");
/// ```
#[inline]
pub const fn encode_u64(value: u64) -> [u8; 16] {
    [
        Nibble::from_masked(((value >> 60) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 56) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 52) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 48) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 44) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 40) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 36) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 32) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 28) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 24) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 20) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 16) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 12) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 8) & 0xF) as u8).to_ascii(),
        Nibble::from_masked(((value >> 4) & 0xF) as u8).to_ascii(),
        Nibble::from_masked((value & 0xF) as u8).to_ascii(),
    ]
}

/// Decode 16 BCD-ASCII bytes to a `u64` value.
///
/// # Errors
///
/// Returns an error if any byte is outside the valid range (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert_eq!(bcd_ascii::decode_u64(b"0000000000000000").unwrap(), 0x0000000000000000);
/// assert_eq!(bcd_ascii::decode_u64(b"123456789:;<=>?0").unwrap(), 0x123456789ABCDEF0);
/// assert_eq!(bcd_ascii::decode_u64(b"????????????????").unwrap(), 0xFFFFFFFFFFFFFFFF);
/// ```
#[inline]
pub fn decode_u64(bytes: &[u8; 16]) -> Result<u64> {
    let mut result: u64 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (15 - i) * 4;
        result |= (nibble.value() as u64) << shift;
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// // 5-nibble encoding for feature codes (20 bits)
/// let encoded: [u8; 5] = bcd_ascii::encode_n(0x00400_u32);
/// assert_eq!(&encoded, b"00400");
///
/// let encoded: [u8; 5] = bcd_ascii::encode_n(0x008E0_u32);
/// assert_eq!(&encoded, b"008>0");
/// ```
#[inline]
pub const fn encode_n<const N: usize>(value: u32) -> [u8; N] {
    assert!(N <= 8, "N must be <= 8");
    let mut result = [0u8; N];
    let mut i = 0;
    while i < N {
        let shift = (N - 1 - i) * 4;
        result[i] = Nibble::from_masked(((value >> shift) & 0xF) as u8).to_ascii();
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
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// // 5-nibble decoding for feature codes
/// assert_eq!(bcd_ascii::decode_n::<5>(b"00400").unwrap(), 0x00400);
/// assert_eq!(bcd_ascii::decode_n::<5>(b"008>0").unwrap(), 0x008E0);
///
/// // 3-nibble decoding
/// assert_eq!(bcd_ascii::decode_n::<3>(b"123").unwrap(), 0x123);
/// ```
#[inline]
pub fn decode_n<const N: usize>(bytes: &[u8; N]) -> Result<u32> {
    let mut result: u32 = 0;
    for (i, &byte) in bytes.iter().enumerate() {
        let nibble = decode_nibble(byte)?;
        let shift = (N - 1 - i) * 4;
        result |= (nibble.value() as u32) << shift;
    }
    Ok(result)
}

// ============================================================================
// Utility Functions
// ============================================================================

/// Check if a byte is a decodable BCD-ASCII nibble (0x30-0x3F).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert!(bcd_ascii::is_decodable_byte(b'0'));
/// assert!(bcd_ascii::is_decodable_byte(b'9'));
/// assert!(bcd_ascii::is_decodable_byte(b':'));
/// assert!(bcd_ascii::is_decodable_byte(b'?'));
///
/// assert!(!bcd_ascii::is_decodable_byte(b'A'));
/// assert!(!bcd_ascii::is_decodable_byte(b'a'));
/// assert!(!bcd_ascii::is_decodable_byte(0x00));
/// ```
#[inline]
pub const fn is_decodable_byte(byte: u8) -> bool {
    byte >= MIN_ENCODED && byte <= MAX_ENCODED
}

/// Check if all bytes in a slice are decodable BCD-ASCII nibbles.
///
/// Returns `true` for an empty slice (vacuously true).
///
/// # Examples
///
/// ```
/// use msi_core::protocol::encoding::bcd_ascii;
///
/// assert!(bcd_ascii::is_decodable(b"00400"));
/// assert!(bcd_ascii::is_decodable(b"008>0"));
/// assert!(bcd_ascii::is_decodable(b""));  // empty is vacuously true
/// assert!(!bcd_ascii::is_decodable(b"00ABC"));
/// ```
#[inline]
pub fn is_decodable(bytes: &[u8]) -> bool {
    bytes.iter().all(|&b| is_decodable_byte(b))
}

// ============================================================================
// Tests
// ============================================================================

#[cfg(test)]
mod tests {
    use super::*;

    mod nibble_type {
        use super::*;

        #[test]
        fn new_valid() {
            for i in 0..=0xF {
                let n = Nibble::try_new(i);
                assert!(n.is_some());
                assert_eq!(n.unwrap().value(), i);
            }
        }

        #[test]
        fn new_invalid() {
            assert!(Nibble::try_new(0x10).is_none());
            assert!(Nibble::try_new(0xFF).is_none());
        }

        #[test]
        fn from_masked() {
            assert_eq!(Nibble::from_masked(0x00).value(), 0x0);
            assert_eq!(Nibble::from_masked(0x0F).value(), 0xF);
            assert_eq!(Nibble::from_masked(0xFF).value(), 0xF);
            assert_eq!(Nibble::from_masked(0xAB).value(), 0xB);
        }

        #[test]
        fn high_low() {
            assert_eq!(Nibble::high(0xAB).value(), 0xA);
            assert_eq!(Nibble::low(0xAB).value(), 0xB);
            assert_eq!(Nibble::high(0x12).value(), 0x1);
            assert_eq!(Nibble::low(0x12).value(), 0x2);
        }

        #[test]
        fn to_ascii() {
            assert_eq!(Nibble::try_new(0x0).unwrap().to_ascii(), b'0');
            assert_eq!(Nibble::try_new(0x9).unwrap().to_ascii(), b'9');
            assert_eq!(Nibble::try_new(0xA).unwrap().to_ascii(), b':');
            assert_eq!(Nibble::try_new(0xF).unwrap().to_ascii(), b'?');
        }

        #[test]
        fn display() {
            assert_eq!(format!("{}", Nibble::try_new(0x0).unwrap()), "0");
            assert_eq!(format!("{}", Nibble::try_new(0xA).unwrap()), "A");
            assert_eq!(format!("{}", Nibble::try_new(0xF).unwrap()), "F");
        }

        #[test]
        fn try_from() {
            assert!(Nibble::try_from(0x0).is_ok());
            assert!(Nibble::try_from(0xF).is_ok());
            assert!(Nibble::try_from(0x10).is_err());
        }

        #[test]
        fn ordering() {
            let a = Nibble::try_new(0x5).unwrap();
            let b = Nibble::try_new(0xA).unwrap();
            assert!(a < b);
            assert!(b > a);
        }
    }

    mod nibble_encoding {
        use super::*;

        #[test]
        fn encode_all_values() {
            // 0-9 → '0'-'9'
            for i in 0..=9 {
                let n = Nibble::try_new(i).unwrap();
                assert_eq!(encode_nibble(n), b'0' + i);
            }
            // A-F → ':;<=>?'
            assert_eq!(encode_nibble(Nibble::try_new(0xA).unwrap()), b':');
            assert_eq!(encode_nibble(Nibble::try_new(0xB).unwrap()), b';');
            assert_eq!(encode_nibble(Nibble::try_new(0xC).unwrap()), b'<');
            assert_eq!(encode_nibble(Nibble::try_new(0xD).unwrap()), b'=');
            assert_eq!(encode_nibble(Nibble::try_new(0xE).unwrap()), b'>');
            assert_eq!(encode_nibble(Nibble::try_new(0xF).unwrap()), b'?');
        }

        #[test]
        fn decode_all_values() {
            // '0'-'9' → 0-9
            for i in 0..=9 {
                assert_eq!(decode_nibble(b'0' + i).unwrap().value(), i);
            }
            // ':;<=>?' → A-F
            assert_eq!(decode_nibble(b':').unwrap().value(), 0xA);
            assert_eq!(decode_nibble(b';').unwrap().value(), 0xB);
            assert_eq!(decode_nibble(b'<').unwrap().value(), 0xC);
            assert_eq!(decode_nibble(b'=').unwrap().value(), 0xD);
            assert_eq!(decode_nibble(b'>').unwrap().value(), 0xE);
            assert_eq!(decode_nibble(b'?').unwrap().value(), 0xF);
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
                let n = Nibble::try_new(i).unwrap();
                let encoded = encode_nibble(n);
                let decoded = decode_nibble(encoded).unwrap();
                assert_eq!(decoded.value(), i);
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

        #[test]
        fn decode_invalid() {
            // First byte invalid
            assert!(decode_u8(b"@0").is_err());
            assert!(decode_u8(b"/0").is_err());
            // Second byte invalid
            assert!(decode_u8(b"0@").is_err());
            assert!(decode_u8(b"0/").is_err());
            // Both invalid
            assert!(decode_u8(b"AB").is_err());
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

        #[test]
        fn decode_invalid() {
            // Invalid byte at each position
            assert!(decode_u16(b"@000").is_err());
            assert!(decode_u16(b"0@00").is_err());
            assert!(decode_u16(b"00@0").is_err());
            assert!(decode_u16(b"000@").is_err());
            // Letters not valid
            assert!(decode_u16(b"ABCD").is_err());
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
                0x00000000, 0x00000001, 0x12345678, 0xDEADBEEF, 0xCAFEBABE, 0xFFFFFFFF,
            ];
            for &value in &test_values {
                let encoded = encode_u32(value);
                let decoded = decode_u32(&encoded).unwrap();
                assert_eq!(decoded, value);
            }
        }

        #[test]
        fn decode_invalid() {
            // Invalid byte at first and last positions
            assert!(decode_u32(b"@0000000").is_err());
            assert!(decode_u32(b"0000000@").is_err());
            // Letters not valid
            assert!(decode_u32(b"DEADBEEF").is_err());
        }
    }

    mod u64_encoding {
        use super::*;

        #[test]
        fn encode_values() {
            assert_eq!(encode_u64(0x0000000000000000), *b"0000000000000000");
            assert_eq!(encode_u64(0x123456789ABCDEF0), *b"123456789:;<=>?0");
            assert_eq!(encode_u64(0xDEADBEEFCAFEBABE), *b"=>:=;>>?<:?>;:;>");
            assert_eq!(encode_u64(0xFFFFFFFFFFFFFFFF), *b"????????????????");
        }

        #[test]
        fn decode_values() {
            assert_eq!(decode_u64(b"0000000000000000").unwrap(), 0x0000000000000000);
            assert_eq!(decode_u64(b"123456789:;<=>?0").unwrap(), 0x123456789ABCDEF0);
            assert_eq!(decode_u64(b"=>:=;>>?<:?>;:;>").unwrap(), 0xDEADBEEFCAFEBABE);
            assert_eq!(decode_u64(b"????????????????").unwrap(), 0xFFFFFFFFFFFFFFFF);
        }

        #[test]
        fn roundtrip_sample() {
            let test_values: [u64; 6] = [
                0x0000000000000000,
                0x0000000000000001,
                0x123456789ABCDEF0,
                0xDEADBEEFCAFEBABE,
                0xFEDCBA9876543210,
                0xFFFFFFFFFFFFFFFF,
            ];
            for &value in &test_values {
                let encoded = encode_u64(value);
                let decoded = decode_u64(&encoded).unwrap();
                assert_eq!(decoded, value);
            }
        }

        #[test]
        fn decode_invalid() {
            // Invalid byte at first and last positions
            assert!(decode_u64(b"@000000000000000").is_err());
            assert!(decode_u64(b"000000000000000@").is_err());
            // Letters not valid
            assert!(decode_u64(b"DEADBEEFCAFEBABE").is_err());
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
        fn is_decodable_byte_test() {
            // Decodable range (0x30-0x3F)
            for b in 0x30..=0x3F {
                assert!(is_decodable_byte(b), "0x{:02X} should be decodable", b);
            }

            // Not decodable below
            for b in 0x00..0x30 {
                assert!(!is_decodable_byte(b), "0x{:02X} should not be decodable", b);
            }

            // Not decodable above
            for b in 0x40..=0xFF {
                assert!(!is_decodable_byte(b), "0x{:02X} should not be decodable", b);
            }
        }

        #[test]
        fn is_decodable_test() {
            // Valid encodings
            assert!(is_decodable(b"00400"));
            assert!(is_decodable(b"008>0"));
            assert!(is_decodable(b"????"));

            // Empty slice is vacuously true
            assert!(is_decodable(b""));

            // Invalid: letters
            assert!(!is_decodable(b"00ABC")); // 'A', 'B', 'C' are not decodable
            assert!(!is_decodable(b"DEADBEEF"));

            // Invalid: null bytes
            assert!(!is_decodable(b"\x00\x00"));

            // Invalid: just below/above the valid range
            assert!(!is_decodable(b"//")); // 0x2F is just below 0x30
            assert!(!is_decodable(b"@@")); // 0x40 is just above 0x3F

            // Single valid/invalid bytes
            assert!(is_decodable(b"0"));
            assert!(is_decodable(b"?"));
            assert!(!is_decodable(b"A"));
        }
    }
}
