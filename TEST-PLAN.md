# MSI MPG 491CQP Protocol Testing Plan

**Version:** 1.0
**Date:** 2025-12-05
**Purpose:** Systematic testing to fill knowledge gaps in USB HID and VCP/DDC-CI protocols

## Table of Contents

1. [Testing Overview](#testing-overview)
2. [USB HID Protocol Tests](#usb-hid-protocol-tests)
3. [VCP/DDC-CI Protocol Tests](#vcpddc-ci-protocol-tests)
4. [Cross-Protocol Tests](#cross-protocol-tests)
5. [Test Infrastructure](#test-infrastructure)
6. [Results Documentation](#results-documentation)

---

## Testing Overview

### Test Phases

| Phase | Focus | Duration | Prerequisites |
|-------|-------|----------|---------------|
| Phase 1 | USB HID Response Discovery | 2-4 hours | Linux, hidapi |
| Phase 2 | USB HID Command Testing | 8-16 hours | Phase 1 complete |
| Phase 3 | VCP Standard Feature Testing | 4-8 hours | ddcutil |
| Phase 4 | Value Range Discovery | 4-8 hours | Phases 2 & 3 |
| Phase 5 | Cross-Protocol Validation | 2-4 hours | All phases |

**Total Estimated Time:** 20-40 hours

### Test Environment

**Required:**
- MSI MPG 491CQP monitor
- Linux system with uv/Python 3.12+
- hidapi Python library
- ddcutil
- Test scripts (provided)

**Optional:**
- Logic analyzer (for protocol validation)
- Secondary monitor (for safety)
- Windows system (for comparison testing)

### Safety Considerations

**⚠️ CAUTION:**
- Some commands may change monitor settings permanently
- Factory reset commands (VCP 0x04, 0x05, 0x08) should be tested last
- Keep monitor manual handy for reverting settings
- Test one feature at a time
- Document original values before testing

**Backup Current Settings:**
```bash
# Save current VCP values
ddcutil probe > monitor_state_before_test.txt

# Take photos of OSD settings
# Document current USB HID state
```

---

## USB HID Protocol Tests

### Section 2.1: Response Format Discovery [CRITICAL]

**Objective:** Determine how to read command responses

**Duration:** 2-4 hours

#### Test 2.1.1: Basic Response Reading

**Setup:**
```python
#!/usr/bin/env python3
import hid
import time

dev = hid.device()
dev.open(0x1462, 0x3FA4)
```

**Procedure:**

1. **Test HID Input Report (Interrupt):**
```python
def test_input_report():
    # Send known GET command
    report = bytearray(65)
    report[0] = 0x01
    report[1:12] = b'5800600\r'  # Get input source
    dev.write(bytes(report))

    # Try to read response
    print("Method 1: read() with timeout")
    response = dev.read(64, timeout_ms=1000)
    print(f"Response: {response.hex() if response else 'None'}")

    # Try longer timeout
    print("Method 2: read() with 5s timeout")
    dev.write(bytes(report))
    response = dev.read(64, timeout_ms=5000)
    print(f"Response: {response.hex() if response else 'None'}")

    # Try read without timeout
    print("Method 3: read() blocking")
    dev.write(bytes(report))
    try:
        response = dev.read(64)
        print(f"Response: {response.hex() if response else 'None'}")
    except Exception as e:
        print(f"Error: {e}")

test_input_report()
```

2. **Test Feature Report:**
```python
def test_feature_report():
    # Send command
    report = bytearray(65)
    report[0] = 0x01
    report[1:12] = b'5800600\r'
    dev.write(bytes(report))

    # Try get_feature_report
    print("Method 4: get_feature_report(0x01)")
    try:
        response = dev.get_feature_report(0x01, 64)
        print(f"Response: {response.hex()}")
    except Exception as e:
        print(f"Error: {e}")

    # Try different report IDs
    for report_id in [0x00, 0x01, 0x02, 0x03]:
        print(f"Method 5: get_feature_report(0x{report_id:02X})")
        try:
            response = dev.get_feature_report(report_id, 64)
            if response:
                print(f"  Response: {response.hex()}")
        except Exception as e:
            print(f"  Error: {e}")

test_feature_report()
```

3. **Test Unsolicited Responses:**
```python
def test_unsolicited():
    print("Waiting for unsolicited responses...")
    dev.set_nonblocking(1)

    for i in range(60):  # Wait 60 seconds
        response = dev.read(64)
        if response:
            print(f"[{i}s] Received: {response.hex()}")
        time.sleep(1)

test_unsolicited()
```

**Expected Outcomes:**

| Method | Likely Result | Next Step |
|--------|---------------|-----------|
| Input Report | Response or timeout | If response, document format |
| Feature Report | Error or response | If response, use this method |
| Unsolicited | Periodic messages | Document polling responses |

**Documentation:**
Record in `usb_response_format.md`:
- Which method works
- Response packet structure
- Timing (immediate vs delayed)
- Report ID used

---

#### Test 2.1.2: Response Format Analysis

**Prerequisites:** Test 2.1.1 found working read method

**Procedure:**

1. **Send Known Command:**
```python
def analyze_response():
    # Input source should return 0x0F, 0x10, 0x11, or 0x12
    send_command("5800600\r")

    response = dev.read(64, timeout_ms=1000)  # Use method from 2.1.1

    if response:
        print(f"Raw hex: {response.hex(' ')}")

        # Try ASCII decode
        ascii_resp = ''.join(chr(b) if 32 <= b < 127 else f'\\x{b:02x}' for b in response)
        print(f"ASCII: {ascii_resp}")

        # Look for patterns
        if response[0] == 0x01:
            print("Response has Report ID 0x01")

        # Check for command echo
        if b'60' in bytes(response):
            print("Response contains feature code '60'")

        # Check for value
        current_input = get_current_input_vcp()  # Via DDC/CI
        print(f"Current input (VCP): 0x{current_input:02X}")
        if current_input in response:
            print(f"  Found in response at position {response.index(current_input)}")

analyze_response()
```

2. **Test Multiple Commands:**
```python
# Test with different known commands
test_commands = [
    ("5800600\r", "Input Source"),
    ("5800110\r", "Quick Charger"),
    ("58002A0\r", "OptixScope"),
]

for cmd, name in test_commands:
    print(f"\nTesting: {name}")
    send_command(cmd)
    response = dev.read(64, timeout_ms=1000)
    if response:
        print(f"  Response: {response.hex(' ')}")
    else:
        print(f"  No response")
```

**Documentation:**
Create template in `usb_response_format.md`:
```
Response Format:
Byte 0: [Report ID | Other]
Byte 1: [Command echo | Status | Data...]
Bytes N: [Value | Status | ...]

Example:
Send: 01 35 38 30 30 36 30 30 0d (5800600\r)
Recv: ?? ?? ?? ?? ?? ??
Interpretation: ???
```

---

### Section 2.2: GET Command Testing [HIGH PRIORITY]

**Objective:** Test all 125 GET commands, document responses

**Duration:** 8-12 hours

**Approach:** Systematic testing with automated script

#### Test Script: test_all_get_commands.py

```python
#!/usr/bin/env python3
"""Test all USB HID GET commands"""
import hid
import time
import csv

# Load commands from CSV
commands = []
with open('usb_commands_complete.csv', 'r') as f:
    reader = csv.DictReader(f)
    for row in reader:
        if row['Type'] == 'GET':
            commands.append({
                'name': row['CommandName'],
                'ascii': row['ASCII'].replace('\\r', '\r'),
                'feature': row['Hex']
            })

results = []

dev = hid.device()
dev.open(0x1462, 0x3FA4)

for cmd in commands:
    print(f"Testing {cmd['name']}... ", end='')

    # Send command
    report = bytearray(65)
    report[0] = 0x01
    cmd_bytes = cmd['ascii'].encode('ascii')
    report[1:1+len(cmd_bytes)] = cmd_bytes
    dev.write(bytes(report))

    # Read response (using method from 2.1.1)
    time.sleep(0.05)  # Small delay
    response = dev.read(64, timeout_ms=1000)

    result = {
        'command': cmd['name'],
        'ascii': cmd['ascii'].replace('\r', '\\r'),
        'response_received': bool(response),
        'response_hex': response.hex(' ') if response else '',
        'response_ascii': ''.join(chr(b) if 32 <= b < 127 else '.' for b in response) if response else '',
        'timestamp': time.time()
    }

    results.append(result)
    print(f"{'✓' if response else '✗'}")

    time.sleep(0.1)  # Rate limit

# Save results
with open('usb_get_command_results.csv', 'w', newline='') as f:
    writer = csv.DictWriter(f, fieldnames=results[0].keys())
    writer.writeheader()
    writer.writerows(results)

print(f"\nTested {len(results)} commands")
print(f"Responses received: {sum(1 for r in results if r['response_received'])}")

dev.close()
```

**Run Test:**
```bash
uv run python test_all_get_commands.py
```

**Manual Verification (Sample):**

For critical commands, verify response manually:

1. **Brightness (5800400\r):**
   - Set brightness to known value via OSD (e.g., 50)
   - Send GET command
   - Check if response contains 50 (or 0x32, or "50" ASCII)

2. **Input Source (5800600\r):**
   - Switch to HDMI1 via VCP (0x11)
   - Send GET command
   - Check if response contains 0x11 or "11"

3. **Current Mode (5800120\r):**
   - Switch to different picture modes via OSD
   - Send GET command for each
   - Document response patterns

**Documentation:**
Update `usb_get_command_results.csv` and `USB-HID-PROTOCOL-SPEC.md` with:
- Response status for each command
- Response format (if ASCII or binary pattern identified)
- Value interpretations

---

### Section 2.3: SET Command Value Range Testing [HIGH PRIORITY]

**Objective:** Determine valid value ranges for SET commands

**Duration:** 4-8 hours (subset testing)

**⚠️ WARNING:** SET commands change monitor settings. Test carefully!

#### Test 2.3.1: KVM Commands (Already Known)

**Skip** - These are tested and working:
- `5b008>0000\r` - Auto
- `5b008>0001\r` - Upstream
- `5b008>0002\r` - Type-C

#### Test 2.3.2: Safe SET Commands

Test commands unlikely to cause permanent changes:

**1. CrosshairEnable (5b00270000\r):**
```python
def test_crosshair():
    # Test on/off
    for value in [0, 1]:
        cmd = f"5b00270{value:03d}"
        send_command(cmd)
        time.sleep(1)
        # Check if crosshair appears on screen
        response = input(f"Crosshair visible for value {value}? (y/n): ")
        print(f"  Result: {'YES' if response == 'y' else 'NO'}")
```

**2. Test Value Ranges:**
```python
# General pattern for numeric values
def test_value_range(command_template, feature_name, test_values):
    """
    command_template: e.g., "5b002700{:02d}"
    test_values: list of values to test
    """
    print(f"\nTesting {feature_name}")
    results = []

    for value in test_values:
        cmd = command_template.format(value)
        send_command(cmd)
        time.sleep(0.5)

        # Get feedback
        print(f"  Tested value {value}: ", end='')
        response = input("Effect observed? (y/n/u for unknown): ")
        results.append((value, response))

    return results

# Example: Test crosshair (if 0000-0001 are on/off, what about 0002-0009?)
test_value_range("5b00270{:03d}", "Crosshair", range(0, 10))
```

**Manual Testing Checklist:**

For each SET command:
- [ ] Record current setting (if visible)
- [ ] Test minimum value (usually 0000)
- [ ] Test maximum likely value (0100, 1000, 9999)
- [ ] Test boundary values
- [ ] Observe visible effects
- [ ] Document value format (decimal, hex, special?)

**Documentation Template:**
```
Command: 5b00XXYYYY\r
Feature: [Name]
Value Format: [0000-9999 decimal | hex | special]
Valid Range: [min] to [max]
Default: [value]
Tested Values:
  0000 - [Effect]
  0001 - [Effect]
  ...
Side Effects: [any permanent changes?]
Restore Command: [how to undo]
```

---

### Section 2.4: Feature Code Analysis [MEDIUM]

**Objective:** Understand feature code encoding

**Duration:** 2-3 hours

**Approach:** Pattern analysis

```python
def analyze_feature_codes():
    """Analyze feature code patterns"""
    commands = load_commands_from_csv()

    # Group by prefix
    by_prefix = {}
    for cmd in commands:
        prefix = cmd['ascii'][:4]  # "5800" or "5b00"
        feature = cmd['ascii'][4:6]  # Next 2 chars

        if prefix not in by_prefix:
            by_prefix[prefix] = []
        by_prefix[prefix].append((feature, cmd['name']))

    # Look for patterns
    for prefix, features in by_prefix.items():
        print(f"\nPrefix: {prefix}")
        features.sort()

        # Check for sequential patterns
        numeric = [(f, n) for f, n in features if f.isdigit()]
        symbolic = [(f, n) for f, n in features if not f.isdigit()]

        print(f"  Numeric codes: {len(numeric)}")
        print(f"  Symbolic codes: {len(symbolic)}")

        # Symbolic codes
        if symbolic:
            print(f"  Symbols used: {set(f[0] for f, n in symbolic)}")

            # ASCII value analysis
            for feat, name in symbolic[:10]:
                ascii_val = ord(feat[0]) if feat else 0
                print(f"    {feat} (0x{ascii_val:02X}) = {name}")

analyze_feature_codes()
```

**Questions to Answer:**
1. Are feature codes sequential or random?
2. Do symbols (`<>:;=?`) have semantic meaning?
3. Are there feature groups (e.g., all audio features in one range)?
4. Can we predict unknown feature codes?

---

### Section 2.5: Error Handling Testing [MEDIUM]

**Objective:** Discover if/how monitor reports errors

**Duration:** 1-2 hours

```python
def test_error_conditions():
    """Send intentionally bad commands"""

    tests = [
        ("Wrong Report ID", b'\x00' + b'5800600\r' + b'\x00' * 53),
        ("Invalid feature code", b'\x01' + b'5800ZZZ\r' + b'\x00' * 53),
        ("Malformed command", b'\x01' + b'INVALID\r' + b'\x00' * 56),
        ("Out of range value", b'\x01' + b'5b008>9999\r' + b'\x00' * 51),
        ("Missing terminator", b'\x01' + b'5800600' + b'\x00' * 56),
        ("Double terminator", b'\x01' + b'5800600\r\r' + b'\x00' * 52),
    ]

    for name, packet in tests:
        print(f"\nTesting: {name}")
        print(f"  Packet: {packet[:20].hex(' ')}...")

        dev.write(packet)
        response = dev.read(64, timeout_ms=2000)

        if response:
            print(f"  Response: {response.hex(' ')}")
            # Check for error codes
            if any(b in response for b in [0xFF, 0xFE, 0xFD]):  # Common error bytes
                print(f"  Possible error code detected!")
        else:
            print(f"  No response (silent failure)")

test_error_conditions()
```

---

### Section 2.6: Initialization Testing [LOW]

**Objective:** Determine if init sequence is required

**Duration:** 1 hour

```python
def test_without_init():
    """Test if commands work without any init"""
    # Open device
    dev = hid.device()
    dev.open(0x1462, 0x3FA4)

    # Immediately send SET command (no init)
    print("Sending command without initialization...")
    send_command("5b008>0001")  # KVM Upstream
    time.sleep(2)

    # Check if it worked
    result = input("Did KVM switch to Upstream? (y/n): ")

    if result == 'y':
        print("✓ No initialization required")
    else:
        print("✗ Initialization may be needed")

    dev.close()

test_without_init()
```

---

### Section 2.7: Timing & Rate Limit Testing [LOW]

**Objective:** Determine command timing constraints

**Duration:** 1 hour

```python
def test_command_rate():
    """Test how fast we can send commands"""

    # Test rapid-fire commands
    delays = [0, 0.001, 0.010, 0.050, 0.100]

    for delay in delays:
        print(f"\nTesting delay: {delay*1000:.1f}ms")
        start = time.time()

        # Send 10 commands
        for i in range(10):
            send_command("5800600\r")  # Safe GET command
            time.sleep(delay)

        elapsed = time.time() - start
        rate = 10 / elapsed

        print(f"  Commands/sec: {rate:.1f}")
        print(f"  Total time: {elapsed:.3f}s")

        # Check for errors
        response = input("  Any issues? (y/n): ")
        if response == 'y':
            print(f"  ✗ Rate too fast at {delay*1000:.1f}ms delay")
            break
        else:
            print(f"  ✓ Worked at {delay*1000:.1f}ms delay")

test_command_rate()
```

---

### Section 2.8: Polling Commands Analysis [LOW]

**Objective:** Understand periodic polling behavior

**Duration:** 1 hour

```python
def capture_polling():
    """Capture and analyze polling commands"""
    print("Monitoring for periodic messages (60 seconds)...")

    dev.set_nonblocking(1)
    messages = []

    start = time.time()
    while time.time() - start < 60:
        response = dev.read(64)
        if response:
            timestamp = time.time() - start
            messages.append((timestamp, response.hex(' ')))
            print(f"[{timestamp:.1f}s] {response.hex(' ')}")

        time.sleep(0.1)

    # Analyze timing
    if len(messages) >= 2:
        intervals = [messages[i+1][0] - messages[i][0] for i in range(len(messages)-1)]
        avg_interval = sum(intervals) / len(intervals)
        print(f"\nAverage interval: {avg_interval:.2f}s")

    # Look for patterns
    unique = set(msg[1] for msg in messages)
    print(f"Unique messages: {len(unique)}")
    for msg in unique:
        count = sum(1 for m in messages if m[1] == msg)
        print(f"  {msg[:40]}... (x{count})")

capture_polling()
```

---

### Section 2.9: Per-Input KVM Settings [MEDIUM]

**Objective:** Understand per-input KVM commands

**Duration:** 2-3 hours

```python
def test_per_input_kvm():
    """Test per-input KVM settings"""

    # Switch to HDMI1
    set_input_vcp(0x11)
    time.sleep(2)

    # Test HDMI1 KVM setting
    print("Testing HDMI1 KVM settings...")
    for value in range(0, 5):
        cmd = f"5b008>1{value:03d}"
        send_command(cmd)
        time.sleep(1)

        result = input(f"  Value {value:03d} - Effect? (describe): ")
        print(f"    User: {result}")

    # Repeat for other inputs
    # Switch to HDMI2, test 5b008>2XXX
    # Switch to DP, test 5b008>3XXX
    # Switch to Type-C, test 5b008>4XXX
```

---

## VCP/DDC-CI Protocol Tests

### Section 3.1: Standard VCP Feature Testing [HIGH]

**Objective:** Verify all 30 advertised VCP codes work

**Duration:** 4-6 hours

**Priority Order:**
1. Image Quality (High usage, safe)
2. Audio (Medium usage, safe)
3. OSD (Low risk)
4. Info/Read-Only (No risk)
5. Reset Functions (Last - risky!)

#### Test Script: test_vcp_features.py

```python
#!/usr/bin/env python3
"""Systematic VCP feature testing"""
import subprocess
import time
import csv

def ddcutil_getvcp(code):
    """Read VCP code via ddcutil"""
    cmd = f"ddcutil getvcp 0x{code:02x}"
    result = subprocess.run(cmd.shell=True, capture_output=True, text=True)
    return result.stdout

def ddcutil_setvcp(code, value):
    """Write VCP code via ddcutil"""
    cmd = f"ddcutil setvcp 0x{code:02x} {value}"
    result = subprocess.run(cmd, shell=True, capture_output=True, text=True)
    return result.returncode == 0

# Test plan
tests = [
    # Format: (code, name, test_type, test_values, verification_method)
    (0x10, "Brightness", "continuous", [0, 50, 100], "visual"),
    (0x12, "Contrast", "continuous", [0, 50, 100], "visual"),
    (0x14, "Color Preset", "table", [0x01, 0x05, 0x0B], "visual"),
    (0x60, "Input Source", "table", [0x0F, 0x11], "known_working"),
    (0x62, "Volume", "continuous", [0, 50, 100], "audio"),
    # ... more tests
]

results = []

for code, name, test_type, test_values, verification in tests:
    print(f"\nTesting VCP 0x{code:02X}: {name}")

    # Read current value
    original = ddcutil_getvcp(code)
    print(f"  Original: {original.strip()}")

    # Test write capability
    for value in test_values:
        print(f"  Testing value {value}...")

        # Write
        success = ddcutil_setvcp(code, value)
        if not success:
            print(f"    ✗ Write failed")
            continue

        time.sleep(1)

        # Verify
        if verification == "visual":
            response = input(f"    Visual change observed? (y/n): ")
            observed = response == 'y'
        elif verification == "audio":
            response = input(f"    Audio change observed? (y/n): ")
            observed = response == 'y'
        elif verification == "readback":
            current = ddcutil_getvcp(code)
            observed = str(value) in current
        else:
            observed = True  # Known working

        result = {
            'code': f"0x{code:02X}",
            'name': name,
            'value': value,
            'write_success': success,
            'observed_effect': observed
        }
        results.append(result)

        print(f"    {'✓' if observed else '✗'} Effect observed")

    # Restore original (if possible)
    # ... restore code ...

# Save results
with open('vcp_test_results.csv', 'w', newline='') as f:
    writer = csv.DictWriter(f, fieldnames=results[0].keys())
    writer.writeheader()
    writer.writerows(results)
```

**Manual Test Procedure (for each VCP code):**

1. **Record Original Value:**
   ```bash
   ddcutil getvcp 0xXX > original_0xXX.txt
   ```

2. **Test Write:**
   ```bash
   ddcutil setvcp 0xXX <value>
   ```

3. **Verify Change:**
   - Visual: Look at screen
   - Audio: Listen for change
   - Read-back: `ddcutil getvcp 0xXX` and compare

4. **Test Multiple Values:**
   - Minimum (0 or table min)
   - Middle (50 or table mid)
   - Maximum (100 or table max)

5. **Restore Original:**
   ```bash
   ddcutil setvcp 0xXX <original_value>
   ```

6. **Document Results:**
   - Works as expected?
   - Any side effects?
   - Value range accurate?

---

### Section 3.2: Value Range Validation [HIGH]

**Objective:** Confirm actual value ranges match capabilities

**Duration:** 2-3 hours

**Test Boundary Values:**

```python
def test_vcp_boundaries(code, spec_min, spec_max):
    """Test boundary values for VCP code"""
    print(f"\nTesting VCP 0x{code:02X} boundaries")

    test_values = [
        spec_min - 10,  # Below minimum
        spec_min,        # Minimum
        spec_min + 1,    # Just above minimum
        spec_max - 1,    # Just below maximum
        spec_max,        # Maximum
        spec_max + 10,   # Above maximum
    ]

    for value in test_values:
        result = ddcutil_setvcp(code, value)
        print(f"  {value}: {'✓ Accepted' if result else '✗ Rejected'}")

        if result:
            # Read back to see what was actually set
            current = ddcutil_getvcp(code)
            print(f"    Readback: {current.strip()}")
```

**Example: Brightness (0x10)**
```bash
# Spec says 0-100, but test:
ddcutil setvcp 0x10 -10  # Should reject
ddcutil setvcp 0x10 0    # Should accept
ddcutil setvcp 0x10 100  # Should accept
ddcutil setvcp 0x10 110  # Should reject or clamp to 100
```

---

### Section 3.3: Vendor Code Investigation [MEDIUM]

**Objective:** Determine purpose of vendor codes

**Duration:** 1-2 hours

```python
def investigate_vendor_codes():
    """Try to understand vendor code purposes"""

    vendor_codes = [0xE6, 0xF1, 0xF4, 0xFE, 0xFF]

    for code in vendor_codes:
        print(f"\nInvestigating VCP 0x{code:02X}")

        # Read value
        value = ddcutil_getvcp(code)
        print(f"  Current: {value}")

        # Try writing (if allowed)
        print(f"  Attempting write...")
        for test_val in [0, 1, 0xFFFF]:
            result = ddcutil_setvcp(code, test_val)
            if result:
                print(f"    Write {test_val}: SUCCESS")
                # Read back
                new_value = ddcutil_getvcp(code)
                print(f"    New value: {new_value}")
            else:
                print(f"    Write {test_val}: REJECTED")

        # Monitor state correlation
        # Does value change with:
        # - Input source?
        # - KVM mode?
        # - Picture mode?
        # Test and document correlations
```

---

### Section 3.4: Undocumented Code Scanning [LOW]

**Objective:** Search for hidden VCP codes

**Duration:** 4-6 hours (automated, but slow)

**⚠️ CAUTION:** Writing to unknown codes could damage monitor!

```bash
#!/bin/bash
# Scan for undocumented VCP codes (READ-ONLY)

echo "Scanning VCP codes 0x00-0xFF (read-only)"

for code in {0..255}; do
    hex=$(printf "0x%02x" $code)
    echo -n "Testing $hex: "

    output=$(ddcutil getvcp $hex 2>&1)

    if echo "$output" | grep -q "Invalid feature code"; then
        echo "Not supported"
    elif echo "$output" | grep -q "Unsupported"; then
        echo "Unsupported"
    else
        echo "RESPONSIVE:"
        echo "  $output"
    fi

    sleep 0.5  # Rate limit
done > vcp_scan_results.txt
```

---

### Section 3.5: DDC/CI Timing Analysis [LOW]

**Objective:** Measure command timing

**Duration:** 1 hour

```python
import time

def measure_ddcci_timing():
    """Measure DDC/CI command timing"""

    # Test read speed
    print("Measuring read speed...")
    start = time.time()
    for i in range(10):
        ddcutil_getvcp(0x10)  # Brightness
    elapsed = time.time() - start
    print(f"  10 reads: {elapsed:.3f}s ({elapsed/10*1000:.1f}ms each)")

    # Test write speed
    print("Measuring write speed...")
    start = time.time()
    for i in range(10):
        ddcutil_setvcp(0x10, 50)  # Brightness = 50
    elapsed = time.time() - start
    print(f"  10 writes: {elapsed:.3f}s ({elapsed/10*1000:.1f}ms each)")

    # Test rapid writes
    print("Testing rapid write rate...")
    ddcutil_setvcp(0x10, 0)
    time.sleep(0.1)
    for i in range(1, 11):
        ddcutil_setvcp(0x10, i * 10)
        # No delay - as fast as possible
    print("  Check if brightness smoothly increased 0->100")
    response = input("  Smooth transition? (y/n): ")
```

---

## Cross-Protocol Tests

### Section 4.1: Feature Overlap Testing [MEDIUM]

**Objective:** Compare USB HID vs VCP for same features

**Duration:** 2-3 hours

```python
def test_protocol_overlap():
    """Test features available in both protocols"""

    overlaps = [
        ("Brightness", "5800400\r", 0x10),
        ("Contrast", "5800410\r", 0x12),
        ("Input Source", "5800150\r", 0x60),
    ]

    for name, usb_cmd, vcp_code in overlaps:
        print(f"\nTesting {name}")

        # Set via VCP
        print("  Setting via VCP...")
        ddcutil_setvcp(vcp_code, 50)
        time.sleep(1)

        # Read via USB HID
        print("  Reading via USB HID...")
        send_command(usb_cmd)
        usb_response = read_response()

        # Read via VCP
        vcp_response = ddcutil_getvcp(vcp_code)

        print(f"  USB: {usb_response}")
        print(f"  VCP: {vcp_response}")

        # Do they match?
        # ... comparison logic ...

        # Set via USB HID
        # Read via VCP
        # Compare again
```

---

### Section 4.2: Protocol Conflict Testing [LOW]

**Objective:** Test simultaneous protocol usage

**Duration:** 1 hour

```python
def test_protocol_conflicts():
    """Test if protocols conflict"""

    # Set brightness via VCP
    ddcutil_setvcp(0x10, 25)
    time.sleep(0.5)

    # Set brightness via USB HID (if possible)
    send_command("5b00400050")  # Hypothetical brightness SET
    time.sleep(0.5)

    # Read via both
    vcp_value = ddcutil_getvcp(0x10)
    usb_value = send_get_command("5800400\r")

    print(f"After conflict: VCP={vcp_value}, USB={usb_value}")

    # Which one won?
    # Are they synced?
    # Any errors?
```

---

## Test Infrastructure

### Required Scripts

1. **test_utils.py** - Common functions
```python
#!/usr/bin/env python3
"""Common test utilities"""
import hid
import subprocess
import time

class MonitorTester:
    def __init__(self):
        self.hid_dev = None
        self.open_hid()

    def open_hid(self):
        self.hid_dev = hid.device()
        self.hid_dev.open(0x1462, 0x3FA4)

    def send_hid_command(self, cmd_str):
        report = bytearray(65)
        report[0] = 0x01
        cmd = (cmd_str + '\r').encode('ascii')
        report[1:1+len(cmd)] = cmd
        self.hid_dev.write(bytes(report))

    def read_hid_response(self, timeout_ms=1000):
        return self.hid_dev.read(64, timeout_ms=timeout_ms)

    def ddcutil_get(self, code):
        cmd = f"ddcutil getvcp 0x{code:02x}"
        result = subprocess.run(cmd, shell=True, capture_output=True, text=True)
        return result.stdout

    def ddcutil_set(self, code, value):
        cmd = f"ddcutil setvcp 0x{code:02x} {value}"
        result = subprocess.run(cmd, shell=True)
        return result.returncode == 0

    def close(self):
        if self.hid_dev:
            self.hid_dev.close()
```

2. **test_runner.py** - Orchestrate all tests
```python
#!/usr/bin/env python3
"""Master test runner"""
import sys
import importlib

phases = [
    "test_usb_responses",
    "test_usb_get_commands",
    "test_usb_set_commands",
    "test_vcp_features",
    "test_vcp_ranges",
    "test_cross_protocol",
]

def run_phase(phase_name):
    print(f"\n{'='*70}")
    print(f"PHASE: {phase_name}")
    print(f"{'='*70}\n")

    module = importlib.import_module(phase_name)
    module.run_tests()

def main():
    if len(sys.argv) > 1:
        # Run specific phase
        phase = sys.argv[1]
        run_phase(phase)
    else:
        # Run all phases
        for phase in phases:
            run_phase(phase)
            input("\nPress Enter to continue to next phase...")

if __name__ == '__main__':
    main()
```

### Directory Structure

```
tests/
├── test_runner.py
├── test_utils.py
├── phase1_usb_responses/
│   ├── test_response_format.py
│   └── results/
├── phase2_usb_commands/
│   ├── test_get_commands.py
│   ├── test_set_commands.py
│   └── results/
├── phase3_vcp_features/
│   ├── test_standard_codes.py
│   ├── test_vendor_codes.py
│   └── results/
└── results/
    ├── summary.md
    └── full_report.csv
```

---

## Results Documentation

### Result File Formats

**1. USB HID Command Results CSV:**
```csv
CommandName,Type,ASCII,Tested,ResponseReceived,ResponseHex,ResponseASCII,ValueExtracted,Notes
Brightness,GET,5800400\r,Yes,Yes,01 36 38 30 30 34 30 30 35 30,6800400050,50,Brightness = 50%
KVM,SET,5b008>0000\r,Yes,No,,,N/A,Command accepted (KVM switched)
...
```

**2. VCP Feature Results CSV:**
```csv
Code,Name,ReadWorks,WriteWorks,MinValue,MaxValue,DefaultValue,VisualEffect,Notes
0x10,Brightness,Yes,Yes,0,100,50,Yes,Smooth dimming
0x60,Input Source,Yes,Yes,0x0F,0x12,0x11,Yes,Instant switch
...
```

**3. Test Summary Markdown:**
```markdown
# Test Results Summary

## USB HID Protocol
- **Total Commands:** 144
- **Tested:** 144 (100%)
- **Working:** 132 (91.7%)
- **Response Format:** [Documented in results/usb_response_format.md]

## VCP/DDC-CI Protocol
- **Total Codes:** 30
- **Tested:** 30 (100%)
- **Working:** 28 (93.3%)
- **Issues:** [List any problems]

## Overall Status
- Protocol coverage: 100%
- Documented: Yes
- Production ready: [Yes/No]
```

### Update Documentation

After testing, update these files:

1. **USB-HID-PROTOCOL-SPEC.md**
   - Fill in Response Format section
   - Mark tested commands with ✓
   - Add response examples
   - Document value ranges

2. **VCP-DDC-CI-SPEC.md**
   - Mark tested codes with ✓
   - Update value ranges
   - Add behavioral notes
   - Document any issues

3. **TODO-MISSING-INFO.md**
   - Move items from Unknown to Known
   - Update testing progress
   - Remove completed items

4. **README.md**
   - Update feature status
   - Add discovered capabilities
   - Note any limitations

---

## Testing Safety & Recovery

### Before Starting Tests

1. **Backup Current State:**
   ```bash
   ddcutil probe > backup/monitor_state.txt
   # Take photos of OSD settings
   # Document current USB HID state
   ```

2. **Create Recovery Script:**
   ```bash
   #!/bin/bash
   # restore_defaults.sh
   ddcutil setvcp 0x04 1  # Factory reset
   # Or restore from backup
   ```

3. **Have Manual Ready:**
   - Know how to access OSD
   - Know factory reset procedure
   - Know power cycle procedure

### If Something Goes Wrong

1. **Monitor unresponsive:**
   - Power cycle: Unplug for 30 seconds
   - OSD factory reset: Settings → Reset

2. **Display issues:**
   - Reset brightness/contrast: VCP 0x05
   - Reset colors: VCP 0x08
   - Full factory reset: VCP 0x04

3. **USB HID not working:**
   - Unplug/replug USB cable
   - Restart computer
   - Check udev rules

---

**Document Version:** 1.0
**Last Updated:** 2025-12-05
**Status:** Ready for execution
**Estimated Completion:** 20-40 hours of systematic testing
