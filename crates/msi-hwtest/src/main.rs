//! Hardware validation tool for MSI monitors
//!
//! This tool validates monitor features against real hardware.
//! It requires a physical MSI monitor to be connected and is intended
//! for manual validation, not automated CI testing.
//!
//! # Usage
//!
//! ```bash
//! # Run all tests
//! cargo run --bin msi-hwtest
//!
//! # Run only read tests
//! cargo run --bin msi-hwtest -- --operation read
//!
//! # Run only write tests
//! cargo run --bin msi-hwtest -- --operation write
//!
//! # Test specific feature
//! cargo run --bin msi-hwtest -- --feature brightness
//!
//! # Test multiple features
//! cargo run --bin msi-hwtest -- --feature brightness --feature contrast
//!
//! # Test by category
//! cargo run --bin msi-hwtest -- --category gaming
//!
//! # Test by group
//! cargo run --bin msi-hwtest -- --group crosshair
//!
//! # Combine filters
//! cargo run --bin msi-hwtest -- --category gaming --operation write
//!
//! # Interactive mode - prompt user to verify each test
//! cargo run --bin msi-hwtest -- --interactive
//!
//! # List available tests without running
//! cargo run --bin msi-hwtest -- --list
//! ```

use clap::{Parser, ValueEnum};
use colored::*;
use msi_core::catalog::Catalog;
use msi_core::device::DeviceIndex;
use msi_core::features::{Category, FeatureCode, SubFeature, ValueSpec};
use msi_core::logging::init_logging_with_default;
use msi_core::monitor::Monitor;
use std::collections::HashMap;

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

    /// Interactive mode - prompt user to verify each test result
    #[arg(short, long)]
    interactive: bool,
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
    error: Option<String>,
    actual_value: Option<u16>,
    user_verified: Option<bool>, // None = not asked, Some(true) = user confirmed, Some(false) = user rejected
}

fn main() {
    let args = Args::parse();

    init_logging_with_default("info");

    println!("{}", "MSI Monitor Integration Tests".bright_cyan().bold());
    println!("{}", "=".repeat(50).bright_black());
    println!();

    // Create the catalog once for all operations
    let catalog = Catalog::new();

    // Open monitor first (needed to get its definition for test generation)
    println!("Opening monitor {}...", args.monitor);
    let mut monitor = match Monitor::open(&catalog, DeviceIndex::new(args.monitor)) {
        Ok(m) => {
            println!("{} Monitor opened successfully\n", "✓".green());
            m
        }
        Err(e) => {
            eprintln!("{} Failed to open monitor: {}", "✗".red(), e);
            std::process::exit(1);
        }
    };

    // Generate all test cases from the connected monitor's definition
    let all_tests = generate_test_cases(monitor.definition());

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

    // Run tests
    println!("Running {} test(s)...\n", filtered_tests.len());
    if args.interactive {
        println!(
            "{}",
            "Interactive mode enabled - you will be prompted to verify each test\n".bright_yellow()
        );
    }
    let results = run_tests(
        &mut monitor,
        &filtered_tests,
        args.fail_fast,
        args.interactive,
    );

    // Print results
    print_results(&results);
}

fn generate_test_cases(definition: &msi_core::catalog::DeviceDefinition) -> Vec<TestCase> {
    let mut tests = Vec::new();

    // For each feature in the monitor's definition
    for feature in definition.features() {
        let group_name = feature
            .group
            .and_then(|group_id| definition.get_group(group_id).map(|g| g.name.to_string()));

        // Check if this feature is the parent of sub-features
        // A feature is composite if:
        // 1. It has a group
        // 2. That group has sub-features
        // 3. This feature's code matches the parent_code of those sub-features
        let is_composite = feature.group.is_some_and(|group_id| {
            definition.get_group(group_id).is_some_and(|g| {
                !g.sub_features.is_empty()
                    && g.sub_features
                        .iter()
                        .any(|sf| sf.parent_code == feature.code)
            })
        });

        if is_composite {
            // Generate tests for sub-features
            if let Some(group_id) = feature.group
                && let Some(group) = definition.get_group(group_id)
            {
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
        } else {
            // Generate tests for regular feature
            generate_feature_tests(
                &mut tests,
                feature.code,
                feature.name,
                feature.category,
                group_name.as_deref(),
                &feature.spec,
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
    spec: &ValueSpec,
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

    // Add write tests based on spec
    match spec {
        ValueSpec::Boolean => {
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
        ValueSpec::Percentage => {
            // Percentage is 0-100
            let (min, max) = (0u16, 100u16);
            tests.push(TestCase {
                name: format!("write_{}_min", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: min,
                description: format!("Set {} to minimum ({})", name, min),
            });
            tests.push(TestCase {
                name: format!("write_{}_max", name),
                feature_code: code,
                feature_name: name.to_string(),
                category,
                group: group.map(|s| s.to_string()),
                operation: TestOperation::Write,
                value: max,
                description: format!("Set {} to maximum ({})", name, max),
            });
            let mid = 50;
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
        ValueSpec::Bounded { min, max } => {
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
            if *max - *min > 1 {
                let mid = (*min + *max) / 2;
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
        ValueSpec::Enum { values, names } => {
            // Test all enum values
            for (i, &value) in values.iter().enumerate() {
                let enum_name = names.get(i).unwrap_or(&"Unknown");
                tests.push(TestCase {
                    name: format!(
                        "write_{}_{}",
                        name,
                        enum_name.to_lowercase().replace(" ", "_").replace("/", "_")
                    ),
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
        ValueSpec::EnumWithDisabled {
            values,
            names,
            disabled_indices,
        } => {
            // Test only non-disabled enum values
            for (i, &value) in values.iter().enumerate() {
                if disabled_indices.contains(&i) {
                    continue; // Skip disabled values
                }
                let enum_name = names.get(i).unwrap_or(&"Unknown");
                tests.push(TestCase {
                    name: format!(
                        "write_{}_{}",
                        name,
                        enum_name.to_lowercase().replace(" ", "_").replace("/", "_")
                    ),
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
        ValueSpec::Raw => {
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
        // String, ChecksummedString, Triple, Base208 - read-only or require special handling
        _ => {}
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
        description: format!(
            "Read {} (sub-feature of {})",
            sub_feature.display_name, parent_name
        ),
    });

    // Write tests based on spec
    match &sub_feature.spec {
        ValueSpec::Percentage => {
            tests.push(TestCase {
                name: format!("write_{}_min", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: 0,
                description: format!("Set {} to minimum (0%)", sub_feature.display_name),
            });
            tests.push(TestCase {
                name: format!("write_{}_max", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: 100,
                description: format!("Set {} to maximum (100%)", sub_feature.display_name),
            });
            tests.push(TestCase {
                name: format!("write_{}_mid", full_name),
                feature_code: parent_code,
                feature_name: full_name.clone(),
                category,
                group: Some(group_name.to_string()),
                operation: TestOperation::Write,
                value: 50,
                description: format!("Set {} to mid (50%)", sub_feature.display_name),
            });
        }
        ValueSpec::Boolean => {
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
        ValueSpec::Bounded { min, max } => {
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
        ValueSpec::Enum { values, names } => {
            for (i, &enum_value) in values.iter().enumerate() {
                let enum_name = names.get(i).unwrap_or(&"Unknown");
                tests.push(TestCase {
                    name: format!(
                        "write_{}_{}",
                        full_name,
                        enum_name.to_lowercase().replace(" ", "_").replace("/", "_")
                    ),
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
        ValueSpec::EnumWithDisabled {
            values,
            names,
            disabled_indices,
        } => {
            for (i, &enum_value) in values.iter().enumerate() {
                if disabled_indices.contains(&i) {
                    continue; // Skip disabled values
                }
                let enum_name = names.get(i).unwrap_or(&"Unknown");
                tests.push(TestCase {
                    name: format!(
                        "write_{}_{}",
                        full_name,
                        enum_name.to_lowercase().replace(" ", "_").replace("/", "_")
                    ),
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
        ValueSpec::Raw | ValueSpec::Base208 => {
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
        // String types and Triple - read-only or require special handling
        _ => {}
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
                let matches = test.group.as_ref().is_some_and(|g| {
                    args.group
                        .iter()
                        .any(|filter_group| g.contains(filter_group))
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
        by_category.entry(test.category).or_default().push(test);
    }

    for (category, mut category_tests) in by_category {
        println!(
            "{} {} ({} tests)",
            "●".bright_blue(),
            format!("{:?}", category).bold(),
            category_tests.len()
        );
        category_tests.sort_by(|a, b| a.name.cmp(&b.name));

        for test in category_tests {
            let op_str = match test.operation {
                TestOperation::Read => "READ".green(),
                TestOperation::Write => "WRITE".yellow(),
            };
            println!(
                "  {} {} - {}",
                op_str,
                test.name.bright_white(),
                test.description.bright_black()
            );
        }
        println!();
    }
}

fn run_tests(
    monitor: &mut Monitor,
    tests: &[TestCase],
    fail_fast: bool,
    interactive: bool,
) -> Vec<TestResult> {
    let mut results = Vec::new();
    let total = tests.len();

    for (i, test) in tests.iter().enumerate() {
        print!("[{}/{}] {} ... ", i + 1, total, test.name.bright_white());
        std::io::Write::flush(&mut std::io::stdout()).unwrap();

        let mut result = run_test(monitor, test);

        let success = result.success;
        print_test_result(&result);

        // Interactive verification
        if interactive {
            result.user_verified = Some(prompt_user_verification(test, &result));
        }

        results.push(result);

        if !success && fail_fast {
            println!("\n{} Stopping due to --fail-fast", "✗".red());
            break;
        }
    }

    results
}

fn run_test(monitor: &mut Monitor, test: &TestCase) -> TestResult {
    let definition = monitor.definition();

    match test.operation {
        TestOperation::Read => {
            // Determine if this is a sub-feature by checking if this feature is the parent
            let is_sub_feature = if let Some(group_id) = definition
                .get_feature(&test.feature_code)
                .and_then(|f| f.group)
            {
                definition.get_group(group_id).is_some_and(|g| {
                    !g.sub_features.is_empty()
                        && g.sub_features
                            .iter()
                            .any(|sf| sf.parent_code == test.feature_code)
                })
            } else {
                false
            };

            if is_sub_feature {
                // Read sub-feature
                if let Some(group_id) = definition
                    .get_feature(&test.feature_code)
                    .and_then(|f| f.group)
                    && let Some(group) = definition.get_group(group_id)
                {
                    // Find the sub-feature
                    for sub_feature in &group.sub_features {
                        let full_name = format!("{}_{}", group.name, sub_feature.name);
                        if full_name == test.feature_name {
                            return match monitor.get_sub_feature(sub_feature) {
                                Ok(value) => TestResult {
                                    test: test.clone(),
                                    success: true,
                                    error: None,
                                    actual_value: Some(value),
                                    user_verified: None,
                                },
                                Err(e) => TestResult {
                                    test: test.clone(),
                                    success: false,
                                    error: Some(e.to_string()),
                                    actual_value: None,
                                    user_verified: None,
                                },
                            };
                        }
                    }
                }
                TestResult {
                    test: test.clone(),
                    success: false,
                    error: Some("Sub-feature not found".to_string()),
                    actual_value: None,
                    user_verified: None,
                }
            } else {
                // Read regular feature
                match monitor.get_feature(test.feature_code) {
                    Ok(value) => TestResult {
                        test: test.clone(),
                        success: true,
                        error: None,
                        actual_value: Some(value),
                        user_verified: None,
                    },
                    Err(e) => TestResult {
                        test: test.clone(),
                        success: false,
                        error: Some(e.to_string()),
                        actual_value: None,
                        user_verified: None,
                    },
                }
            }
        }
        TestOperation::Write => {
            // Determine if this is a sub-feature by checking if this feature is the parent
            let is_sub_feature = if let Some(group_id) = definition
                .get_feature(&test.feature_code)
                .and_then(|f| f.group)
            {
                definition.get_group(group_id).is_some_and(|g| {
                    !g.sub_features.is_empty()
                        && g.sub_features
                            .iter()
                            .any(|sf| sf.parent_code == test.feature_code)
                })
            } else {
                false
            };

            if is_sub_feature {
                // Write sub-feature
                if let Some(group_id) = definition
                    .get_feature(&test.feature_code)
                    .and_then(|f| f.group)
                    && let Some(group) = definition.get_group(group_id)
                {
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
                                            error: None,
                                            actual_value: Some(actual),
                                            user_verified: None,
                                        },
                                        Ok(actual) => TestResult {
                                            test: test.clone(),
                                            success: false,
                                            error: Some(format!(
                                                "Expected {}, got {}",
                                                test.value, actual
                                            )),
                                            actual_value: Some(actual),
                                            user_verified: None,
                                        },
                                        Err(e) => TestResult {
                                            test: test.clone(),
                                            success: false,
                                            error: Some(format!("Verification failed: {}", e)),
                                            actual_value: None,
                                            user_verified: None,
                                        },
                                    }
                                }
                                Err(e) => TestResult {
                                    test: test.clone(),
                                    success: false,
                                    error: Some(e.to_string()),
                                    actual_value: None,
                                    user_verified: None,
                                },
                            };
                        }
                    }
                }
                TestResult {
                    test: test.clone(),
                    success: false,
                    error: Some("Sub-feature not found".to_string()),
                    actual_value: None,
                    user_verified: None,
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
                                error: None,
                                actual_value: Some(actual),
                                user_verified: None,
                            },
                            Ok(actual) => TestResult {
                                test: test.clone(),
                                success: false,
                                error: Some(format!("Expected {}, got {}", test.value, actual)),
                                actual_value: Some(actual),
                                user_verified: None,
                            },
                            Err(e) => TestResult {
                                test: test.clone(),
                                success: false,
                                error: Some(format!("Verification failed: {}", e)),
                                actual_value: None,
                                user_verified: None,
                            },
                        }
                    }
                    Err(e) => TestResult {
                        test: test.clone(),
                        success: false,
                        error: Some(e.to_string()),
                        actual_value: None,
                        user_verified: None,
                    },
                }
            }
        }
    }
}

fn prompt_user_verification(test: &TestCase, result: &TestResult) -> bool {
    use std::io::{Write, stdin, stdout};

    println!("  {} {}", "Description:".bright_cyan(), test.description);
    if let Some(value) = result.actual_value {
        println!("  {} {}", "Value:".bright_cyan(), value);
    }

    loop {
        print!(
            "  {} ",
            "Did this test work correctly? (y/n/s=skip):".bright_yellow()
        );
        stdout().flush().unwrap();

        let mut input = String::new();
        stdin().read_line(&mut input).unwrap();

        match input.trim().to_lowercase().as_str() {
            "y" | "yes" => return true,
            "n" | "no" => return false,
            "s" | "skip" => {
                println!("  {}", "Skipped - using automated result".bright_black());
                return result.success;
            }
            _ => {
                println!(
                    "  {} Please enter 'y' (yes), 'n' (no), or 's' (skip)",
                    "Invalid input.".red()
                );
            }
        }
    }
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

    // User verification stats
    let user_verified_count = results.iter().filter(|r| r.user_verified.is_some()).count();
    let user_confirmed = results
        .iter()
        .filter(|r| r.user_verified == Some(true))
        .count();
    let user_rejected = results
        .iter()
        .filter(|r| r.user_verified == Some(false))
        .count();

    println!("{}", "Test Summary".bright_cyan().bold());
    println!("  Total:  {}", total);
    println!("  Passed: {}", format!("{}", passed).green());
    println!("  Failed: {}", format!("{}", failed).red());

    if user_verified_count > 0 {
        println!("\n{}", "User Verification:".bright_yellow().bold());
        println!("  Verified:  {}/{}", user_verified_count, total);
        println!("  Confirmed: {}", format!("{}", user_confirmed).green());
        println!("  Rejected:  {}", format!("{}", user_rejected).red());
    }

    if failed > 0 {
        println!("\n{}", "Failed Tests:".red().bold());
        for result in results.iter().filter(|r| !r.success) {
            print!("  {} {}", "✗".red(), result.test.name);
            if let Some(user_verified) = result.user_verified {
                if user_verified {
                    print!(" {}", "(user confirmed pass)".green());
                } else {
                    print!(" {}", "(user confirmed fail)".red());
                }
            }
            println!();
            if let Some(ref error) = result.error {
                println!("    {}", error.bright_black());
            }
        }
    }

    // Show tests where automated result differs from user verification
    let mismatches: Vec<_> = results
        .iter()
        .filter(|r| r.user_verified.is_some() && r.user_verified != Some(r.success))
        .collect();

    if !mismatches.is_empty() {
        println!(
            "\n{}",
            "Automated vs User Verification Mismatches:"
                .bright_magenta()
                .bold()
        );
        for result in mismatches {
            let auto_status = if result.success { "PASS" } else { "FAIL" };
            let user_status = if result.user_verified == Some(true) {
                "PASS"
            } else {
                "FAIL"
            };
            println!(
                "  {} {} - Automated: {}, User: {}",
                "⚠".yellow(),
                result.test.name,
                auto_status.bright_black(),
                user_status.bright_yellow()
            );
        }
    }

    println!();
    if failed == 0 {
        println!("{}", "All tests passed! ✓".green().bold());
    } else {
        println!("{}", format!("{} test(s) failed", failed).red().bold());
    }
}
