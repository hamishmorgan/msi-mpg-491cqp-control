# MSI Monitor Integration Tests

Hardware integration tests for validating all monitor features against real MSI monitors.

## Overview

This test suite provides comprehensive testing of:

- **Read operations** - Verify all features can be read correctly
- **Write operations** - Verify all features can be written and verified
- **Value validation** - Test extreme values, enum values, and composite features

**IMPORTANT**: These tests interact with real hardware and are **NOT** run automatically. They must be explicitly invoked.

## Building

```bash
cargo build --release --bin msi-test
```

## Usage

### List All Available Tests

```bash
./target/release/msi-test --list
```

Shows all 300+ available tests organized by category.

### Run All Tests

```bash
./target/release/msi-test
```

**Warning**: This will write to your monitor hardware. Use with caution.

### Filter by Operation

```bash
# Only read tests (safe, non-destructive)
./target/release/msi-test --operation read

# Only write tests
./target/release/msi-test --operation write
```

### Filter by Feature

```bash
# Test a specific feature
./target/release/msi-test --feature brightness

# Test multiple features
./target/release/msi-test --feature brightness --feature contrast

# Test crosshair sub-features
./target/release/msi-test --feature crosshair
```

### Filter by Category

```bash
# Test all gaming features
./target/release/msi-test --category gaming

# Test all display features
./target/release/msi-test --category display

# Available categories:
#   system, display, gaming, kvm, rgb, oled, audio, power
```

### Filter by Group

```bash
# Test crosshair composite feature
./target/release/msi-test --group crosshair

# Test FPS counter
./target/release/msi-test --group fps_counter
```

### Combine Filters

```bash
# Test only gaming reads
./target/release/msi-test --category gaming --operation read

# Test crosshair writes
./target/release/msi-test --group crosshair --operation write

# Test brightness and contrast reads
./target/release/msi-test --feature brightness --feature contrast --operation read
```

### Additional Options

```bash
# Use a different monitor (default is 0)
./target/release/msi-test --monitor 1

# Stop on first failure
./target/release/msi-test --fail-fast

# List tests without running
./target/release/msi-test --category gaming --list
```

## Test Coverage

The test suite automatically generates tests for:

- **Regular features**:
  - 1 read test
  - 2 write tests for booleans (on/off)
  - 3 write tests for ranges (min/mid/max)
  - N write tests for enums (one per value)

- **Composite features** (crosshair, fps_counter, etc.):
  - 1 read test per sub-feature
  - Write tests per constraint (as above)

### Example: Crosshair Tests

```text
READ  read_crosshair_enabled       - Read enable toggle
READ  read_crosshair_style         - Read style value
READ  read_crosshair_color         - Read color value
WRITE write_crosshair_enabled_off  - Disable crosshair
WRITE write_crosshair_enabled_on   - Enable crosshair
WRITE write_crosshair_style_1      - Set style 1
WRITE write_crosshair_style_2      - Set style 2
WRITE write_crosshair_style_3      - Set style 3
WRITE write_crosshair_style_4      - Set style 4
WRITE write_crosshair_style_5      - Set style 5
WRITE write_crosshair_style_6      - Set style 6
WRITE write_crosshair_color_red    - Set red color
WRITE write_crosshair_color_green  - Set green color
WRITE write_crosshair_color_blue_white - Set blue/white color
```

## Example Output

```text
MSI Monitor Integration Tests
==================================================

Opening monitor 0...
✓ Monitor opened successfully

Running 15 test(s)...

[1/15] read_crosshair_enabled ... PASS (value=1)
[2/15] read_crosshair_style ... PASS (value=3)
[3/15] read_crosshair_color ... PASS (value=1000)
[4/15] write_crosshair_style_1 ... PASS (value=1)
[5/15] write_crosshair_style_2 ... PASS (value=2)
[6/15] write_crosshair_style_3 ... PASS (value=3)
[7/15] write_crosshair_style_4 ... PASS (value=4)
[8/15] write_crosshair_style_5 ... PASS (value=5)
[9/15] write_crosshair_style_6 ... PASS (value=6)
[10/15] write_crosshair_color_red ... PASS (value=0)
[11/15] write_crosshair_color_green ... PASS (value=1)
[12/15] write_crosshair_color_blue_white ... PASS (value=2)
[13/15] write_crosshair_enabled_off ... PASS (value=0)
[14/15] write_crosshair_enabled_on ... PASS (value=1)
[15/15] write_brightness_mid ... PASS (value=50)

==================================================
Test Summary
  Total:  15
  Passed: 15
  Failed: 0

All tests passed! ✓
```

## Use Cases

### Validate Protocol Implementation

Test that encoding/decoding works correctly for all features:

```bash
# Test all crosshair values
./target/release/msi-test --group crosshair
```

### Verify Hardware Behavior

Check that hardware accepts and returns expected values:

```bash
# Safe read-only testing
./target/release/msi-test --operation read

# Full validation (writes and verifies)
./target/release/msi-test
```

### Debug Issues

When a specific feature isn't working:

```bash
# Test just that feature
./target/release/msi-test --feature fps_counter --operation write

# Get detailed logs
RUST_LOG=debug ./target/release/msi-test --feature brightness
```

### Regression Testing

After protocol changes, validate everything still works:

```bash
# Test everything (takes a while)
./target/release/msi-test

# Or test by category
./target/release/msi-test --category gaming
./target/release/msi-test --category display
```

## Safety Notes

- **Read tests** are safe and non-destructive
- **Write tests** modify monitor settings
- Tests include verification (write then read back)
- Some features may affect visual display during testing
- The monitor will be in an unknown state after testing

## Implementation Details

The test framework:

1. Auto-generates tests from the feature registry
2. Encodes values correctly for composite features (respecting `value_offset`)
3. Writes values and verifies by reading back
4. Reports mismatches between expected and actual values
5. Categorizes and organizes tests for easy filtering

Each test:

- Has a unique name
- Belongs to a category and optional group
- Tests a specific value for a specific feature
- Validates the result by reading back
