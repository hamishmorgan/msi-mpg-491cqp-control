//! Value rendering for the GUI
//!
//! This module provides GUI-specific rendering for each value type.
//! The core library provides basic text representation via `as_text()`,
//! but the GUI can render values with richer formatting, icons, and colors.

pub mod checksummed;
pub mod triple;
