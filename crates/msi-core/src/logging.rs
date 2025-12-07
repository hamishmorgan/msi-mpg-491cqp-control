//! Logging configuration for MSI Monitor Control
//!
//! This module provides a unified logging setup that all applications can use.
//! Call `init_logging()` once at application startup.
//!
//! # Log Levels
//!
//! - **error**: Critical failures (device disconnected, protocol errors)
//! - **warn**: Recoverable issues (validation failures, unsupported features)
//! - **info**: Major events (feature read/set, monitor connected)
//! - **debug**: Fine-grained details (HID commands, response parsing)
//! - **trace**: Very detailed debugging (raw bytes, timing)
//!
//! # Environment Variable
//!
//! Set `RUST_LOG` to control log level:
//! - `RUST_LOG=info` - Show info and above (default)
//! - `RUST_LOG=debug` - Show debug and above
//! - `RUST_LOG=msi_core=debug` - Debug for msi_core only
//! - `RUST_LOG=warn` - Warnings and errors only

use std::sync::Once;
use tracing_subscriber::EnvFilter;

static INIT: Once = Once::new();

/// Initialize logging with default settings.
///
/// This function is idempotent - calling it multiple times has no effect
/// after the first call. The default log level is `info`.
///
/// # Example
///
/// ```
/// msi_core::init_logging();
/// ```
pub fn init_logging() {
    init_logging_with_default("info")
}

/// Initialize logging with a custom default level.
///
/// The level can be overridden by setting the `RUST_LOG` environment variable.
///
/// # Example
///
/// ```
/// msi_core::logging::init_logging_with_default("debug");
/// ```
pub fn init_logging_with_default(default_level: &str) {
    INIT.call_once(|| {
        let filter = EnvFilter::try_from_default_env()
            .unwrap_or_else(|_| EnvFilter::new(default_level));

        tracing_subscriber::fmt()
            .with_env_filter(filter)
            .with_target(false)
            .init();
    });
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_init_logging_idempotent() {
        // Should not panic when called multiple times
        init_logging();
        init_logging();
    }
}
