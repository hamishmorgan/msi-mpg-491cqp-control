//! Persistent application configuration

use serde::{Deserialize, Serialize};
use std::path::PathBuf;

/// A hue value on the color wheel (0-359 degrees)
#[derive(Clone, Copy, Debug, PartialEq, Serialize, Deserialize)]
#[serde(transparent)]
pub struct Hue(u16);

impl Hue {
    /// Create a new hue, normalizing to 0-359
    pub fn new(value: u16) -> Self {
        Self(value % 360)
    }

    /// Get the raw value for CSS/display
    pub fn value(self) -> u16 {
        self.0
    }

    /// Get the complementary accent hue (180° opposite)
    pub fn accent(self) -> Self {
        Self((self.0 + 180) % 360)
    }
}

impl Default for Hue {
    fn default() -> Self {
        Self(70) // Greenish-yellow
    }
}

/// Persisted theme configuration
#[derive(Clone, Debug, Default, PartialEq, Serialize, Deserialize)]
pub struct ThemeConfig {
    /// Primary hue (0-359), accent is derived via `hue_primary.accent()`
    #[serde(default)]
    pub hue_primary: Hue,
    /// Dark mode enabled
    #[serde(default)]
    pub dark_mode: bool,
}

impl ThemeConfig {
    /// Get the config file path
    fn config_path() -> Option<PathBuf> {
        directories::ProjectDirs::from("com", "msi-monitor-control", "msi-gui")
            .map(|dirs| dirs.config_dir().join("theme.json"))
    }

    /// Load config from disk, or return defaults
    pub fn load() -> Self {
        let Some(path) = Self::config_path() else {
            tracing::warn!("Could not determine config directory");
            return Self::default();
        };

        match std::fs::read_to_string(&path) {
            Ok(contents) => match serde_json::from_str(&contents) {
                Ok(config) => {
                    tracing::debug!("Loaded config from {}", path.display());
                    config
                }
                Err(e) => {
                    tracing::warn!("Failed to parse config: {e}");
                    Self::default()
                }
            },
            Err(e) if e.kind() == std::io::ErrorKind::NotFound => {
                tracing::debug!("No config file, using defaults");
                Self::default()
            }
            Err(e) => {
                tracing::warn!("Failed to read config: {e}");
                Self::default()
            }
        }
    }

    /// Save config to disk
    pub fn save(&self) {
        let Some(path) = Self::config_path() else {
            tracing::warn!("Could not determine config directory");
            return;
        };

        if let Some(parent) = path.parent()
            && let Err(e) = std::fs::create_dir_all(parent)
        {
            tracing::warn!("Failed to create config directory: {e}");
            return;
        }

        match serde_json::to_string_pretty(self) {
            Ok(json) => {
                if let Err(e) = std::fs::write(&path, json) {
                    tracing::warn!("Failed to write config: {e}");
                }
            }
            Err(e) => {
                tracing::warn!("Failed to serialize config: {e}");
            }
        }
    }
}
