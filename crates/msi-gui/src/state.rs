//! Application state and I/O message types

use msi_core::features::{Category, FeatureCode, FeatureGroupId};
use std::collections::{HashMap, VecDeque};
use std::time::Instant;

/// A refresh request for a single feature
#[derive(Debug, Clone)]
pub struct RefreshRequest {
    pub code: FeatureCode,
    pub name: String,
}

/// Global application state
#[derive(Clone)]
pub struct AppState {
    pub monitor_info: Option<String>,
    pub error_message: Option<String>,
    pub error_timestamp: Option<Instant>,
    pub feature_values: HashMap<String, Option<u16>>,
    pub selected_category: Option<Category>,
    pub search_query: String,
    /// Features currently loading (being refreshed or set)
    pub loading_features: HashMap<String, bool>,
    /// Features that have errors (name -> error message)
    pub feature_errors: HashMap<String, String>,
    /// Whether a bulk refresh is in progress
    pub is_refreshing: bool,
    /// Queue of features waiting to be refreshed
    pub refresh_queue: VecDeque<RefreshRequest>,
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
            refresh_queue: VecDeque::new(),
        }
    }
}

impl AppState {
    /// Queue a single feature for refresh
    ///
    /// The feature is marked as loading immediately and added to the queue.
    /// Call `process_refresh_queue` to start/continue processing.
    pub fn queue_refresh(&mut self, code: FeatureCode, name: String) {
        // Don't add duplicates
        if !self.refresh_queue.iter().any(|r| r.name == name) {
            self.loading_features.insert(name.clone(), true);
            self.refresh_queue.push_back(RefreshRequest { code, name });
        }
    }

    /// Queue all features for refresh
    ///
    /// Clears the existing queue and adds all registered features.
    pub fn queue_all_refresh(&mut self, features: impl Iterator<Item = (FeatureCode, String)>) {
        self.refresh_queue.clear();
        for (code, name) in features {
            self.loading_features.insert(name.clone(), true);
            self.refresh_queue.push_back(RefreshRequest { code, name });
        }
        self.is_refreshing = true;
    }

    /// Get the next feature to refresh from the queue
    ///
    /// Returns None if the queue is empty.
    pub fn next_refresh(&mut self) -> Option<RefreshRequest> {
        self.refresh_queue.pop_front()
    }

    /// Mark a feature refresh as complete
    pub fn complete_refresh(&mut self, name: &str) {
        self.loading_features.remove(name);
        // If queue is empty and this was the last one, clear refreshing flag
        if self.refresh_queue.is_empty() {
            self.is_refreshing = false;
        }
    }

    /// Mark a single feature as loading (for SetFeature operations)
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
    /// Refresh a single feature's value
    RefreshFeature { code: FeatureCode, name: String },
    /// Refresh all sub-features in a group
    RefreshGroup { group_id: FeatureGroupId },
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
