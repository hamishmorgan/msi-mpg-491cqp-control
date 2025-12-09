//! Encoding utilities for MSI monitor protocol
//!
//! This module provides encoding/decoding functions for the custom ASCII-hex
//! format used by MSI monitors.

pub mod ascii_hex;

pub use ascii_hex::{
    decode_nibble, decode_u16, decode_u32, decode_u8, encode_nibble, encode_u16, encode_u32,
    encode_u8, Nibble,
};

