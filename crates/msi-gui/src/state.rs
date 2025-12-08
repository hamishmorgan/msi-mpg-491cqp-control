//! Application state and I/O message types

use msi_core::features::{Category, FeatureCode, FeatureGroupId};
use std::collections::{HashMap, VecDeque};
use std::time::Instant;

/// A refresh request - either a single feature or a group of sub-features
#[derive(Debug, Clone)]
pub enum RefreshRequest {
    /// Refresh a single regular feature
    Feature { code: FeatureCode, name: String },
    /// Refresh a composite group (reads parent once, decodes all sub-features)
    Group {
        group_id: FeatureGroupId,
        /// Names of sub-features (used to mark loading state when queuing, not read when processing)
        #[allow(dead_code)]
        sub_feature_names: Vec<String>,
    },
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
    pub fn queue_feature(&mut self, code: FeatureCode, name: String) {
        // Don't add duplicates
        let already_queued = self.refresh_queue.iter().any(|r| match r {
            RefreshRequest::Feature { name: n, .. } => n == &name,
            _ => false,
        });
        if !already_queued {
            tracing::debug!(
                "queue_feature({}) - adding to queue (queue_len={}, loading_count={})",
                name,
                self.refresh_queue.len(),
                self.loading_features.len()
            );
            self.loading_features.insert(name.clone(), true);
            self.refresh_queue
                .push_back(RefreshRequest::Feature { code, name });
        } else {
            tracing::debug!("queue_feature({}) - already queued, skipping", name);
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
            tracing::debug!(
                "queue_group({:?}) - adding {} sub-features to loading (queue_len={}, loading_count={})",
                group_id,
                sub_feature_names.len(),
                self.refresh_queue.len(),
                self.loading_features.len()
            );
            for name in &sub_feature_names {
                self.loading_features.insert(name.clone(), true);
            }
            self.refresh_queue.push_back(RefreshRequest::Group {
                group_id,
                sub_feature_names,
            });
        } else {
            tracing::debug!("queue_group({:?}) - already queued, skipping", group_id);
        }
    }

    /// Clear the queue and loading states, mark refresh as starting
    pub fn start_refresh(&mut self) {
        self.refresh_queue.clear();
        self.loading_features.clear(); // Clear orphaned loading states from interrupted refresh
        self.is_refreshing = true;
    }

    /// Get the next refresh request from the queue
    pub fn next_refresh(&mut self) -> Option<RefreshRequest> {
        self.refresh_queue.pop_front()
    }

    /// Mark a feature refresh as complete
    pub fn complete_refresh(&mut self, name: &str) {
        let was_loading = self.loading_features.remove(name).is_some();
        tracing::debug!(
            "complete_refresh({}) - was_loading={}, queue_len={}, loading_count={}",
            name,
            was_loading,
            self.refresh_queue.len(),
            self.loading_features.len()
        );
        // If queue is empty, clear refreshing flag
        if self.refresh_queue.is_empty() && self.loading_features.is_empty() {
            tracing::debug!("Refresh complete - clearing is_refreshing");
            self.is_refreshing = false;
        }
    }

    /// Mark multiple features as complete (for group refresh)
    pub fn complete_group_refresh(&mut self, names: &[String]) {
        tracing::debug!(
            "complete_group_refresh: clearing {} names (queue_len={}, loading_count={})",
            names.len(),
            self.refresh_queue.len(),
            self.loading_features.len()
        );
        for name in names {
            let was_loading = self.loading_features.remove(name).is_some();
            if !was_loading {
                tracing::trace!(
                    "complete_group_refresh: {} was not in loading_features",
                    name
                );
            }
        }
        tracing::debug!(
            "complete_group_refresh: after clearing, loading_count={}",
            self.loading_features.len()
        );
        // If queue is empty, clear refreshing flag
        if self.refresh_queue.is_empty() && self.loading_features.is_empty() {
            tracing::debug!("Group refresh complete - clearing is_refreshing");
            self.is_refreshing = false;
        }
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
