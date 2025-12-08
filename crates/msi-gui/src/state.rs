//! Application state and I/O message types

use msi_core::features::{Category, FeatureCode, FeatureGroupId};
use std::collections::HashMap;
use std::time::Instant;

/// Global application state
#[derive(Clone)]
pub struct AppState {
    pub monitor_info: Option<String>,
    pub error_message: Option<String>,
    pub error_timestamp: Option<Instant>,
    pub feature_values: HashMap<String, Option<u16>>,
    pub selected_category: Option<Category>,
    pub search_query: String,
    pub loading_features: HashMap<String, bool>,
    /// Features that have errors (name -> error message)
    pub feature_errors: HashMap<String, String>,
    pub is_refreshing: bool,
}

impl Default for AppState {
    fn default() -> Self {
        Self {
            monitor_info: None,
            error_message: None,
            error_timestamp: None,
            feature_values: HashMap::new(),
            selected_category: None,
            search_query: String::new(),
            loading_features: HashMap::new(),
            feature_errors: HashMap::new(),
            is_refreshing: true,
        }
    }
}

impl AppState {
    /// Mark all known features as loading
    ///
    /// Called when RefreshAll is sent to show loading indicators on all features
    pub fn mark_all_loading(&mut self) {
        for name in self.feature_values.keys() {
            self.loading_features.insert(name.clone(), true);
        }
        self.is_refreshing = true;
    }

    /// Mark a single feature as loading
    pub fn mark_loading(&mut self, name: &str) {
        self.loading_features.insert(name.to_string(), true);
    }
}

/// Commands sent to the I/O thread
#[derive(Debug, Clone)]
pub enum MonitorCommand {
    SetFeature {
        code: FeatureCode,
        name: String,
        value: u16,
    },
    RefreshAll,
    /// Refresh a single feature's value
    RefreshFeature {
        code: FeatureCode,
        name: String,
    },
    #[allow(dead_code)]
    RefreshGroup {
        group_id: FeatureGroupId,
    },
}

/// Responses from the I/O thread
#[derive(Debug, Clone)]
pub enum MonitorResponse {
    Connected {
        info: String,
    },
    Disconnected {
        error: String,
    },
    AllValues {
        values: HashMap<String, Option<u16>>,
    },
    /// Response to RefreshFeature - single feature value
    FeatureValue {
        name: String,
        value: Option<u16>,
    },
    FeatureSet {
        name: String,
        value: u16,
    },
    FeatureError {
        name: String,
        message: String,
    },
    #[allow(dead_code)]
    Error {
        message: String,
    },
}
