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

use std::sync::{Once, OnceLock};
use tracing_appender::non_blocking::WorkerGuard;
use tracing_appender::rolling;
use tracing_subscriber::{EnvFilter, Layer, layer::SubscriberExt, util::SubscriberInitExt};

static INIT: Once = Once::new();

/// Holds the file logging guard to ensure logs are flushed on shutdown.
/// Using OnceLock instead of mem::forget ensures proper cleanup.
static FILE_GUARD: OnceLock<WorkerGuard> = OnceLock::new();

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
        let filter =
            EnvFilter::try_from_default_env().unwrap_or_else(|_| EnvFilter::new(default_level));

        tracing_subscriber::fmt()
            .with_env_filter(filter)
            .with_target(false)
            .init();
    });
}

/// Initialize logging with file output for debugging.
///
/// Logs to both console and a rotating log file. The file is written to `/tmp/msi-gui.log`
/// with automatic daily rotation. Console output respects RUST_LOG, file logging is always DEBUG level.
///
/// # Example
///
/// ```
/// msi_core::logging::init_file_logging();
/// ```
pub fn init_file_logging() {
    INIT.call_once(|| {
        // File appender - writes to /tmp with daily rotation
        let file_appender = rolling::daily("/tmp", "msi-gui.log");
        let (non_blocking, guard) = tracing_appender::non_blocking(file_appender);

        // Console filter (respects RUST_LOG env var, defaults to info)
        let console_filter =
            EnvFilter::try_from_default_env().unwrap_or_else(|_| EnvFilter::new("info"));

        // File always logs at debug level
        let file_filter = EnvFilter::new("debug");

        // Console layer
        let console_layer = tracing_subscriber::fmt::layer().with_target(false);

        // File layer
        let file_layer = tracing_subscriber::fmt::layer()
            .with_writer(non_blocking)
            .with_target(true)
            .with_ansi(false);

        // Combine layers with separate filters
        tracing_subscriber::registry()
            .with(console_layer.with_filter(console_filter))
            .with(file_layer.with_filter(file_filter))
            .init();

        // Store the guard in a static to keep it alive for the program duration.
        // This ensures logs are properly flushed on shutdown (unlike mem::forget).
        FILE_GUARD.set(guard).ok();

        tracing::info!("Logging initialized - writing to /tmp/msi-gui.log");
    });
}

// NOTE: No unit tests here.
//
// `tracing_subscriber::fmt().init()` installs a global subscriber for the entire
// process. A unit test that calls `init_logging()` makes `cargo test` output
// noisy (it enables warnings from other tests) and can create cross-test
// interference. Prefer integration-level validation if we ever need it.
