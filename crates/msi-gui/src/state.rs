//! Application state and I/O message types

use msi_core::catalog::DeviceDefinition;
use msi_core::features::values::AnyValue;
use msi_core::features::{Category, FeatureCode, FeatureGroupId};
use std::collections::{HashMap, HashSet, VecDeque};
use std::time::Instant;

/// A refresh request - either a single feature or a group of sub-features
#[derive(Debug, Clone)]
pub enum RefreshRequest {
    /// Refresh a single regular feature
    Feature { code: FeatureCode, name: String },
    /// Refresh a composite group (reads parent once, decodes all sub-features)
    Group { group_id: FeatureGroupId },
}

/// Global application state
#[derive(Clone)]
pub struct AppState {
    pub monitor_info: Option<String>,
    /// The connected monitor's definition (features, groups, etc.)
    pub definition: Option<&'static DeviceDefinition>,
    pub error_message: Option<String>,
    pub error_timestamp: Option<Instant>,
    /// Feature values keyed by name. Values are stored as AnyValue to preserve
    /// type information (percentage, bounded, enum, strings, triples, raw bytes).
    pub feature_values: HashMap<String, Option<AnyValue>>,
    pub selected_category: Option<Category>,
    pub search_query: String,
    /// Features currently loading (being refreshed or set)
    pub loading_features: HashSet<String>,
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
            definition: None,
            error_message: None,
            error_timestamp: None,
            feature_values: HashMap::new(),
            selected_category: None,
            search_query: String::new(),
            loading_features: HashSet::new(),
            feature_errors: HashMap::new(),
            is_refreshing: true,
            refresh_queue: VecDeque::new(),
        }
    }
}

impl AppState {
    /// Queue a single feature for refresh
    pub fn queue_feature(&mut self, code: FeatureCode, name: String) {
        // Don't add duplicates
        let already_queued = self.refresh_queue.iter().any(|r| match r {
            RefreshRequest::Feature { name: n, .. } => n == &name,
            _ => false,
        });
        if !already_queued {
            tracing::trace!(
                "queue_feature({}) - queue_len={}",
                name,
                self.refresh_queue.len()
            );
            self.loading_features.insert(name.clone());
            self.refresh_queue
                .push_back(RefreshRequest::Feature { code, name });
        }
    }

    /// Queue a composite group for refresh
    pub fn queue_group(&mut self, group_id: FeatureGroupId, sub_feature_names: Vec<String>) {
        // Don't add duplicate groups
        let already_queued = self.refresh_queue.iter().any(|r| match r {
            RefreshRequest::Group { group_id: gid, .. } => gid == &group_id,
            _ => false,
        });
        if !already_queued {
            tracing::trace!(
                "queue_group({:?}) - {} sub-features, queue_len={}",
                group_id,
                sub_feature_names.len(),
                self.refresh_queue.len()
            );
            for name in sub_feature_names {
                self.loading_features.insert(name);
            }
            self.refresh_queue
                .push_back(RefreshRequest::Group { group_id });
        }
    }

    /// Clear the queue and loading states, mark refresh as starting
    pub fn reset_refresh(&mut self) {
        self.refresh_queue.clear();
        self.loading_features.clear();
        self.is_refreshing = true;
    }

    /// Get the next refresh request from the queue
    pub fn next_refresh(&mut self) -> Option<RefreshRequest> {
        self.refresh_queue.pop_front()
    }

    /// Mark a feature refresh as complete
    pub fn complete_refresh(&mut self, name: &str) {
        self.loading_features.remove(name);
        self.check_refresh_complete();
    }

    /// Mark multiple features as complete (for group refresh)
    pub fn complete_group_refresh(&mut self, names: &[String]) {
        for name in names {
            self.loading_features.remove(name);
        }
        self.check_refresh_complete();
    }

    /// Check if all refresh operations are complete
    fn check_refresh_complete(&mut self) {
        if self.refresh_queue.is_empty() && self.loading_features.is_empty() {
            self.is_refreshing = false;
        }
    }

    /// Check if a feature is currently loading
    pub fn is_loading(&self, name: &str) -> bool {
        self.loading_features.contains(name)
    }

    /// Mark a feature as loading (for set operations)
    pub fn set_loading(&mut self, name: String) {
        self.loading_features.insert(name);
    }
}

/// Commands sent to the I/O thread
#[derive(Debug, Clone)]
pub enum IoCommand {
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
pub enum IoResponse {
    Connected {
        info: String,
        definition: &'static DeviceDefinition,
    },
    Disconnected {
        error: String,
    },
    AllValues {
        values: HashMap<String, Option<AnyValue>>,
    },
    /// Response to RefreshFeature - single feature value
    FeatureValue {
        name: String,
        value: Option<AnyValue>,
    },
    /// Response after setting a feature - returns the new decoded value
    FeatureSet {
        name: String,
        value: AnyValue,
    },
    FeatureError {
        name: String,
        message: String,
    },
}
