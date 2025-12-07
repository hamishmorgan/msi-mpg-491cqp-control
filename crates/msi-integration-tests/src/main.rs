//! Integration tests for MSI monitor hardware
//!
//! This test suite validates all monitor features against real hardware.
//! Tests are NOT run automatically - they must be explicitly invoked.
//!
//! # Usage
//!
//! ```bash
//! # Run all tests
//! cargo run --bin msi-test
//!
//! # Run only read tests
//! cargo run --bin msi-test -- --operation read
//!
//! # Run only write tests
//! cargo run --bin msi-test -- --operation write
//!
//! # Test specific feature
//! cargo run --bin msi-test -- --feature brightness
//!
//! # Test multiple features
//! cargo run --bin msi-test -- --feature brightness --feature contrast
//!
//! # Test by category
//! cargo run --bin msi-test -- --category gaming
//!
//! # Test by group
//! cargo run --bin msi-test -- --group crosshair
//!
//! # Combine filters
//! cargo run --bin msi-test -- --category gaming --operation write
//!
//! # List available tests without running
//! cargo run --bin msi-test -- --list
//! ```

use clap::{Parser, ValueEnum};
use colored::*;
use msi_core::features::{Category, Constraint, FeatureCode, SubFeature, FEATURE_GROUPS, FEATURE_REGISTRY};
use msi_core::logging::init_logging_with_default;
use msi_core::monitor::Monitor;
use msi_core::types::DeviceIndex;
use std::collections::HashMap;
use std::time::Instant;

#[derive(Parser, Debug)]
#[command(name = "msi-test")]
#[command(about = "Integration tests for MSI monitor hardware", long_about = None)]
struct Args {
    /// Filter by operation type
    #[arg(short, long, value_enum)]
    operation: Option<Operation>,

    /// Filter by feature name (can be specified multiple times)
    #[arg(short, long)]
    feature: Vec<String>,

    /// Filter by category
    #[arg(short, long, value_enum)]
    category: Option<CategoryFilter>,

    /// Filter by feature group name (can be specified multiple times)
    #[arg(short, long)]
    group: Vec<String>,

    /// List available tests without running them
    #[arg(short, long)]
    list: bool,

    /// Monitor index (default: 0)
    #[arg(short, long, default_value = "0")]
    monitor: usize,

    /// Stop on first failure
    #[arg(long)]
    fail_fast: bool,
}

#[derive(Debug, Clone, ValueEnum)]
enum Operation {
    Read,
    Write,
}

#[derive(Debug, Clone, ValueEnum)]
enum CategoryFilter {
    System,
    Display,
    Gaming,
    Kvm,
    Rgb,
    Oled,
    Audio,
    Power,
}

impl From<CategoryFilter> for Category {
    fn from(cat: CategoryFilter) -> Self {
        match cat {
            CategoryFilter::System => Category::System,
            CategoryFilter::Display => Category::Display,
            CategoryFilter::Gaming => Category::Gaming,
            CategoryFilter::Kvm => Category::KVM,
            CategoryFilter::Rgb => Category::RGB,
            CategoryFilter::Oled => Category::OLED,
            CategoryFilter::Audio => Category::Audio,
            CategoryFilter::Power => Category::Power,
        }
    }
}

#[derive(Debug, Clone)]
struct TestCase {
    name: String,
    feature_code: FeatureCode,
    feature_name: String,
    category: Category,
    group: Option<String>,
    operation: TestOperation,
    value: u16,
    description: String,
}

#[derive(Debug, Clone, PartialEq)]
enum TestOperation {
    Read,
    Write,
}

#[derive(Debug)]
struct TestResult {
    test: TestCase,
    success: bool,
    duration_ms: u64,
    error: Option<String>,
    actual_value: Option<u16>,
}

fn main() {
    let args = Args::parse();

    init_logging_with_default("info");

    println!("{}", "MSI Monitor Integration Tests".bright_cyan().bold());
    println!("{}", "=".repeat(50).bright_black());
    println!();

    // Generate all test cases
    let all_tests = generate_test_cases();

    // Apply filters
    let filtered_tests = filter_tests(&all_tests, &args);

    if args.list {
        list_tests(&filtered_tests);
        return;
    }

    if filtered_tests.is_empty() {
        println!("{}", "No tests match the specified filters".yellow());
        return;
    }

    // Open monitor
    println!("Opening monitor {}...", args.monitor);
    let mut monitor = match Monitor::open(DeviceIndex::new(args.monitor)) {
        Ok(m) => {
            println!("{} Monitor opened successfully\n", "✓".green());
            m
        }
        Err(e) => {
            eprintln!("{} Failed to open monitor: {}", "✗".red(), e);
            std::process::exit(1);
        }
    };

    // Run tests
    println!("Running {} test(s)...\n", filtered_tests.len());
    let results = run_tests(&mut monitor, &filtered_tests, args.fail_fast);

    // Print results
    print_results(&results);
}

fn generate_test_cases() -> Vec<TestCase> {
    let mut tests = Vec::new();

    // For each feature in the registry
    for feature in FEATURE_REGISTRY.all() {
        let group_name = feature.group.and_then(|group_id| {
            FEATURE_GROUPS.get(&group_id).map(|g| g.name.to_string())
        });

        // Check if this feature is the parent of sub-features
        // A feature is composite if:
        // 1. It has a group
        // 2. That group has sub-features
        // 3. This feature's code matches the parent_code of those sub-features
        let is_composite = feature.group.map_or(false, |group_id| {
            FEATURE_GROUPS.get(&group_id).map_or(false, |g| {
                !g.sub_features.is_empty() &&
                g.sub_features.iter().any(|sf| sf.parent_code == feature.code)
            })
        });

        if is_composite {
            // Generate tests for sub-features
            if let Some(group_id) = feature.group {
                if let Some(group) = FEATURE_GROUPS.get(&group_id) {
                    for sub_feature in &group.sub_features {
                        generate_sub_feature_tests(
                            &mut tests,
                            feature.code,
                            feature.name,
                            feature.category,
                            group.name,
                            sub_feature,
                        );
                    }
                }
            }
        } else {
            // Generate tests for regular feature
            generate_feature_tests(
                &mut tests,
                feature.code,
                feature.name,
                feature.category,
                group_name.as_deref(),
                &feature.constraint,
                feature.read_only,
            );
        }
    }

    tests
}

fn generate_feature_tests(
    tests: &mut Vec<TestCase>,
    code: FeatureCode,
    name: &str,
    category: Category,
    group: Option<&str>,
    constraint: &Constraint,
    read_only: bool,
) {
    // Always add a read test
    tests.push(TestCase {
        name: format!("read_{}", name),
        feature_code: code,
        feature_name: name.to_string(),
        category,
        group: group.map(|s| s.to_string()),
        operation: TestOperation::Read,
        value: 0,
        description: format!("Read current value of {}", name),
    });

    // Skip write tests for read-only features
    if read_only {
        return;
    }

    // Add write tests based on constraint
    match constraint {
        Constraint::Boolean => {
            // Test both on and off
            tests.push(TestCase {
                name: format!("write_{}_off", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: 0,
                description: format!("Set {} to Off", name),
            });
            tests.push(TestCase {
                name: format!("write_{}_on", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: 1,
                description: format!("Set {} to On", name),
            });
        }
        Constraint::Range { min, max } => {
            // Test min, max, and mid values
            tests.push(TestCase {
                name: format!("write_{}_min", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: *min,
                description: format!("Set {} to minimum ({})", name, min),
            });
            tests.push(TestCase {
                name: format!("write_{}_max", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: *max,
                description: format!("Set {} to maximum ({})", name, max),
            });
            if max - min > 1 {
                let mid = (min + max) / 2;
                tests.push(TestCase {
                    name: format!("write_{}_mid", name),
                    feature_code: code,
                    feature_name: name.to_string(),
                    category,
                    group: group.map(|s| s.to_string()),
                    operation: TestOperation::Write,
                    value: mid,
                    description: format!("Set {} to middle ({})", name, mid),
                });
            }
        }
        Constraint::Enum { values, names } => {
            // Test all enum values
            for (i, &value) in values.iter().enumerate() {
                let enum_name = names.get(i).unwrap_or(&"Unknown");
                tests.push(TestCase {
                    name: format!("write_{}_{}", name, enum_name.to_lowercase().replace(" ", "_").replace("/", "_")),
                    feature_code: code,
                    feature_name: name.to_string(),
                    category,
                    group: group.map(|s| s.to_string()),
                    operation: TestOperation::Write,
                    value,
                    description: format!("Set {} to {}", name, enum_name),
                });
            }
        }
        Constraint::Any => {
            // Any value allowed - test min, mid, max of u16 range
            tests.push(TestCase {
                name: format!("write_{}_min", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: 0,
                description: format!("Set {} to minimum (0)", name),
            });
            tests.push(TestCase {
                name: format!("write_{}_max", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: u16::MAX,
                description: format!("Set {} to maximum ({})", name, u16::MAX),
            });
        }
    }
}

fn generate_sub_feature_tests(
    tests: &mut Vec<TestCase>,
    parent_code: FeatureCode,
    parent_name: &str,
    category: Category,
    group_name: &str,
    sub_feature: &SubFeature,
) {
    let full_name = format!("{}_{}", group_name, sub_feature.name);

    // Read test
    tests.push(TestCase {
        name: format!("read_{}", full_name),
        feature_code: parent_code,
        feature_name: full_name.clone(),
        category,
        group: Some(group_name.to_string()),
        operation: TestOperation::Read,
        value: 0,
        description: format!("Read {} (sub-feature of {})", sub_feature.display_name, parent_name),
    });

    // Write tests based on constraint
    match &sub_feature.constraint {
        Constraint::Boolean => {
            tests.push(TestCase {
                name: format!("write_{}_off", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: 0,
                description: format!("Set {} to Off", sub_feature.display_name),
            });
            tests.push(TestCase {
                name: format!("write_{}_on", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: 1,
                description: format!("Set {} to On", sub_feature.display_name),
            });
        }
        Constraint::Range { min, max } => {
            tests.push(TestCase {
                name: format!("write_{}_min", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: *min,
                description: format!("Set {} to minimum ({})", sub_feature.display_name, min),
            });
            tests.push(TestCase {
                name: format!("write_{}_max", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: *max,
                description: format!("Set {} to maximum ({})", sub_feature.display_name, max),
            });
        }
        Constraint::Enum { values, names } => {
            for (i, &enum_value) in values.iter().enumerate() {
                let enum_name = names.get(i).unwrap_or(&"Unknown");
                tests.push(TestCase {
                    name: format!("write_{}_{}", full_name, enum_name.to_lowercase().replace(" ", "_").replace("/", "_")),
                    feature_code: parent_code,
                    feature_name: full_name.clone(),
                    category,
                    group: Some(group_name.to_string()),
                    operation: TestOperation::Write,
                    value: enum_value,
                    description: format!("Set {} to {}", sub_feature.display_name, enum_name),
                });
            }
        }
        Constraint::Any => {
            // Any value allowed
            tests.push(TestCase {
                name: format!("write_{}_min", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: 0,
                description: format!("Set {} to minimum (0)", sub_feature.display_name),
            });
        }
    }
}

fn filter_tests(tests: &[TestCase], args: &Args) -> Vec<TestCase> {
    tests
        .iter()
        .filter(|test| {
            // Filter by operation
            if let Some(ref op) = args.operation {
                let matches = match op {
                    Operation::Read => test.operation == TestOperation::Read,
                    Operation::Write => test.operation == TestOperation::Write,
                };
                if !matches {
                    return false;
                }
            }

            // Filter by feature name
            if !args.feature.is_empty() {
                let matches = args.feature.iter().any(|f| test.feature_name.contains(f));
                if !matches {
                    return false;
                }
            }

            // Filter by category
            if let Some(ref cat) = args.category {
                let category: Category = cat.clone().into();
                if test.category != category {
                    return false;
                }
            }

            // Filter by group
            if !args.group.is_empty() {
                let matches = test.group.as_ref().map_or(false, |g| {
                    args.group.iter().any(|filter_group| g.contains(filter_group))
                });
                if !matches {
                    return false;
                }
            }

            true
        })
        .cloned()
        .collect()
}

fn list_tests(tests: &[TestCase]) {
    println!("{} test(s) available:\n", tests.len());

    let mut by_category: HashMap<Category, Vec<&TestCase>> = HashMap::new();
    for test in tests {
        by_category.entry(test.category).or_insert_with(Vec::new).push(test);
    }

    for (category, mut category_tests) in by_category {
        println!("{} {} ({} tests)", "●".bright_blue(), format!("{:?}", category).bold(), category_tests.len());
        category_tests.sort_by(|a, b| a.name.cmp(&b.name));

        for test in category_tests {
            let op_str = match test.operation {
                TestOperation::Read => "READ".green(),
                TestOperation::Write => "WRITE".yellow(),
            };
            println!("  {} {} - {}", op_str, test.name.bright_white(), test.description.bright_black());
        }
        println!();
    }
}

fn run_tests(monitor: &mut Monitor, tests: &[TestCase], fail_fast: bool) -> Vec<TestResult> {
    let mut results = Vec::new();
    let total = tests.len();

    for (i, test) in tests.iter().enumerate() {
        print!("[{}/{}] {} ... ", i + 1, total, test.name.bright_white());
        std::io::Write::flush(&mut std::io::stdout()).unwrap();

        let start = Instant::now();
        let result = run_test(monitor, test);
        let _duration_ms = start.elapsed().as_millis() as u64;

        let success = result.success;
        print_test_result(&result);

        results.push(result);

        if !success && fail_fast {
            println!("\n{} Stopping due to --fail-fast", "✗".red());
            break;
        }
    }

    results
}

fn run_test(monitor: &mut Monitor, test: &TestCase) -> TestResult {
    let result = match test.operation {
        TestOperation::Read => {
            // Determine if this is a sub-feature by checking if this feature is the parent
            let is_sub_feature = if let Some(group_id) = FEATURE_REGISTRY.get(&test.feature_code).and_then(|f| f.group) {
                FEATURE_GROUPS.get(&group_id).map_or(false, |g| {
                    !g.sub_features.is_empty() &&
                    g.sub_features.iter().any(|sf| sf.parent_code == test.feature_code)
                })
            } else {
                false
            };

            if is_sub_feature {
                // Read sub-feature
                if let Some(group_id) = FEATURE_REGISTRY.get(&test.feature_code).and_then(|f| f.group) {
                    if let Some(group) = FEATURE_GROUPS.get(&group_id) {
                        // Find the sub-feature
                        for sub_feature in &group.sub_features {
                            let full_name = format!("{}_{}", group.name, sub_feature.name);
                            if full_name == test.feature_name {
                                return match monitor.get_sub_feature(sub_feature) {
                                    Ok(value) => TestResult {
                                        test: test.clone(),
                                        success: true,
                                        duration_ms: 0,
                                        error: None,
                                        actual_value: Some(value),
                                    },
                                    Err(e) => TestResult {
                                        test: test.clone(),
                                        success: false,
                                        duration_ms: 0,
                                        error: Some(e.to_string()),
                                        actual_value: None,
                                    },
                                };
                            }
                        }
                    }
                }
                TestResult {
                    test: test.clone(),
                    success: false,
                    duration_ms: 0,
                    error: Some("Sub-feature not found".to_string()),
                    actual_value: None,
                }
            } else {
                // Read regular feature
                match monitor.get_feature(test.feature_code) {
                    Ok(value) => TestResult {
                        test: test.clone(),
                        success: true,
                        duration_ms: 0,
                        error: None,
                        actual_value: Some(value),
                    },
                    Err(e) => TestResult {
                        test: test.clone(),
                        success: false,
                        duration_ms: 0,
                        error: Some(e.to_string()),
                        actual_value: None,
                    },
                }
            }
        }
        TestOperation::Write => {
            // Determine if this is a sub-feature by checking if this feature is the parent
            let is_sub_feature = if let Some(group_id) = FEATURE_REGISTRY.get(&test.feature_code).and_then(|f| f.group) {
                FEATURE_GROUPS.get(&group_id).map_or(false, |g| {
                    !g.sub_features.is_empty() &&
                    g.sub_features.iter().any(|sf| sf.parent_code == test.feature_code)
                })
            } else {
                false
            };

            if is_sub_feature {
                // Write sub-feature
                if let Some(group_id) = FEATURE_REGISTRY.get(&test.feature_code).and_then(|f| f.group) {
                    if let Some(group) = FEATURE_GROUPS.get(&group_id) {
                        // Find the sub-feature
                        for sub_feature in &group.sub_features {
                            let full_name = format!("{}_{}", group.name, sub_feature.name);
                            if full_name == test.feature_name {
                                // Encode the value
                                let encoded_value = if sub_feature.value_offset == 0 {
                                    test.value
                                } else if sub_feature.value_offset >= 1000 {
                                    sub_feature.value_offset + test.value
                                } else {
                                    test.value
                                };

                                return match monitor.set_feature(test.feature_code, encoded_value) {
                                    Ok(_) => {
                                        // Verify by reading back
                                        match monitor.get_sub_feature(sub_feature) {
                                            Ok(actual) if actual == test.value => TestResult {
                                                test: test.clone(),
                                                success: true,
                                                duration_ms: 0,
                                                error: None,
                                                actual_value: Some(actual),
                                            },
                                            Ok(actual) => TestResult {
                                                test: test.clone(),
                                                success: false,
                                                duration_ms: 0,
                                                error: Some(format!("Expected {}, got {}", test.value, actual)),
                                                actual_value: Some(actual),
                                            },
                                            Err(e) => TestResult {
                                                test: test.clone(),
                                                success: false,
                                                duration_ms: 0,
                                                error: Some(format!("Verification failed: {}", e)),
                                                actual_value: None,
                                            },
                                        }
                                    }
                                    Err(e) => TestResult {
                                        test: test.clone(),
                                        success: false,
                                        duration_ms: 0,
                                        error: Some(e.to_string()),
                                        actual_value: None,
                                    },
                                };
                            }
                        }
                    }
                }
                TestResult {
                    test: test.clone(),
                    success: false,
                    duration_ms: 0,
                    error: Some("Sub-feature not found".to_string()),
                    actual_value: None,
                }
            } else {
                // Write regular feature
                match monitor.set_feature(test.feature_code, test.value) {
                    Ok(_) => {
                        // Verify by reading back
                        match monitor.get_feature(test.feature_code) {
                            Ok(actual) if actual == test.value => TestResult {
                                test: test.clone(),
                                success: true,
                                duration_ms: 0,
                                error: None,
                                actual_value: Some(actual),
                            },
                            Ok(actual) => TestResult {
                                test: test.clone(),
                                success: false,
                                duration_ms: 0,
                                error: Some(format!("Expected {}, got {}", test.value, actual)),
                                actual_value: Some(actual),
                            },
                            Err(e) => TestResult {
                                test: test.clone(),
                                success: false,
                                duration_ms: 0,
                                error: Some(format!("Verification failed: {}", e)),
                                actual_value: None,
                            },
                        }
                    }
                    Err(e) => TestResult {
                        test: test.clone(),
                        success: false,
                        duration_ms: 0,
                        error: Some(e.to_string()),
                        actual_value: None,
                    },
                }
            }
        }
    };

    result
}

fn print_test_result(result: &TestResult) {
    if result.success {
        print!("{}", "PASS".green().bold());
        if let Some(value) = result.actual_value {
            print!(" ({})", format!("value={}", value).bright_black());
        }
        println!();
    } else {
        print!("{}", "FAIL".red().bold());
        if let Some(ref error) = result.error {
            print!(" {}", error.bright_black());
        }
        println!();
    }
}

fn print_results(results: &[TestResult]) {
    println!();
    println!("{}", "=".repeat(50).bright_black());

    let passed = results.iter().filter(|r| r.success).count();
    let failed = results.iter().filter(|r| !r.success).count();
    let total = results.len();

    println!("{}", "Test Summary".bright_cyan().bold());
    println!("  Total:  {}", total);
    println!("  Passed: {}", format!("{}", passed).green());
    println!("  Failed: {}", format!("{}", failed).red());

    if failed > 0 {
        println!("\n{}", "Failed Tests:".red().bold());
        for result in results.iter().filter(|r| !r.success) {
            println!("  {} {}", "✗".red(), result.test.name);
            if let Some(ref error) = result.error {
                println!("    {}", error.bright_black());
            }
        }
    }

    println!();
    if failed == 0 {
        println!("{}", "All tests passed! ✓".green().bold());
    } else {
        println!("{}", format!("{} test(s) failed", failed).red().bold());
    }
}
