//! Encoding utilities for MSI monitor protocol
//!
//! This module provides encoding/decoding functions for the BCD-to-ASCII
//! format used by MSI monitors.

pub mod bcd_ascii;

pub use bcd_ascii::{
    decode_nibble, decode_u16, decode_u32, decode_u64, decode_u8, encode_nibble, encode_u16,
    encode_u32, encode_u64, encode_u8, Nibble,
};

