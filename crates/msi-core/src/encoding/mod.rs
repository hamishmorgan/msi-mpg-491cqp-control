//! Encoding utilities for MSI monitor protocol
//!
//! This module provides encoding/decoding functions for various formats
//! used by MSI monitors:
//!
//! - [`bcd_ascii`]: BCD-to-ASCII encoding for feature codes (4-bit nibbles, range 0x30-0x3F)
//! - [`base208`]: Base-208 encoding for model identifiers (full byte range 0x30-0xFF)

pub mod base208;
pub mod bcd_ascii;

pub use bcd_ascii::{
    decode_nibble, decode_u16, decode_u32, decode_u64, decode_u8, encode_nibble, encode_u16,
    encode_u32, encode_u64, encode_u8, Nibble,
};

