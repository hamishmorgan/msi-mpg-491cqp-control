# Protocol Comparison: Our Implementation vs msigd

**Date**: 2025-12-06
**Purpose**: Detailed technical comparison between our MSI MPG 491CQP USB HID protocol implementation and the existing msigd project

---

## Executive Summary

Both projects control MSI gaming monitors via USB HID (VID `0x1462`, PID `0x3fa4`), but with **significant protocol differences**:

**Key Finding**: msigd and our project appear to use **different but related protocol variants**. msigd uses 5-character feature codes with `58`/`5b` prefixes, while we use `5800`/`5b00` prefixes with 3/2-character feature codes. This suggests:

1. **Protocol Evolution**: MSI may have changed the protocol between monitor generations
2. **Model-Specific Variants**: Different MSI monitor series may use different protocol formats
3. **Discovery Methodology**: We captured actual USB traffic, msigd may have reverse-engineered through trial/error

---

## 1. USB HID Command Format Comparison

### 1.1 GET (Query) Commands

**msigd Implementation**:
```cpp
// Command structure
std::string cmd("\001" + "58" + setting.m_cmd + "\r");

// Example for brightness (feature code "00400"):
// \x01 + "58" + "00400" + \r
// Full command: \x01 58 00400 \r
//               [SOH][prefix][5-char feature][CR]
```

**Our Implementation**:
```python
# Command structure
cmd = f"5800{feature}"  # feature is 3 characters
report = bytearray(65)
report[0] = 0x01  # Report ID
report[1:1+len(cmd_bytes)] = (cmd + '\r').encode('ascii')

# Example for brightness (feature code "400"):
# Report ID: 0x01
# Payload: "5800400\r"
# Full command: 01 35 38 30 30 34 30 30 0D
#               [ID][5  8  0  0  4  0  0  \r]
```

**Differences**:
| Aspect | msigd | Our Project |
|--------|-------|-------------|
| **Report ID** | Included in string (`\x01`) | Separate byte (`report[0] = 0x01`) |
| **Prefix** | `58` (2 chars) | `5800` (4 chars) |
| **Feature Code Length** | 5 characters (e.g., `00400`) | 3 characters (e.g., `400`) |
| **Total Payload** | 1 + 2 + 5 + 1 = 9 bytes | 1 + 4 + 3 + 1 = 9 bytes (same length!) |

**Analysis**: Despite different structure, **total command length is identical** (9 bytes). This suggests the protocol may be more flexible than either implementation assumes.

### 1.2 SET (Write) Commands

**msigd Implementation**:
```cpp
// Command structure
std::string cmd("\001" + "5b" + setting.m_cmd + value + "\r");

// Value encoding (3 characters, base 10):
return msi_utos(static_cast<unsigned>(v), m_base, 3);

// Example for brightness 75%:
// \x01 + "5b" + "00400" + "075" + \r
// Full command: \x01 5b 00400 075 \r
//               [SOH][prefix][5-char feature][3-char value][CR]
```

**Our Implementation**:
```python
# Command structure
set_feature = feature[:-1]  # Convert 3-char GET to 2-char SET
value_str = f"{int(value):04d}"
cmd = f"5b00{set_feature}{value_str}"

# Example for brightness 75%:
# Report ID: 0x01
# Payload: "5b00400075\r"
# Full command: 01 35 62 30 30 34 30 30 30 37 35 0D
#               [ID][5  b  0  0  4  0  0  0  7  5  \r]
```

**Differences**:
| Aspect | msigd | Our Project |
|--------|-------|-------------|
| **Prefix** | `5b` (2 chars) | `5b00` (4 chars) |
| **Feature Code Length** | 5 characters (e.g., `00400`) | 2 characters (e.g., `40`) |
| **Value Length** | 3 characters (e.g., `075`) | 4 characters (e.g., `0075`) |
| **Total Payload** | 1 + 2 + 5 + 3 + 1 = 12 bytes | 1 + 4 + 2 + 4 + 1 = 12 bytes (same!) |

**Critical Discovery**: Again, **total length is identical**. The msigd feature code `00400` might be decomposed as:
- Our GET code: `400` (last 3 chars of msigd's `00400`)
- Our SET code: `40` (chars 3-4 of msigd's `00400`)

This suggests **msigd uses a unified 5-character feature code** while **we discovered the GET/SET asymmetry**.

---

## 2. Feature Code Mapping Comparison

### msigd Feature Codes (5 Characters)

From the msigd source code:

```cpp
{"power",       {"00100", ENC_INTPOS, /* ... */}},
{"mode",        {"00120", ENC_INTPOS, /* ... */}},
{"game_mode",   {"00200", ENC_STRINGPOS, /* ... */}},
{"brightness",  {"00400", ENC_INT, /* ... */}},
{"input",       {"00500", ENC_STRINGPOS, /* ... */}},
{"language",    {"00800", ENC_STRINGPOS, /* ... */}},
{"night_vision",{"00a00", ENC_INTPOS, /* ... */}},
{"pro_mode",    {"00b00", ENC_INTPOS, /* ... */}},
{"response_time",{"00c00", ENC_INTPOS, /* ... */}},
{"screen_size", {"00d00", ENC_STRINGPOS, /* ... */}},  // Known to crash!
{"eye_saver",   {"01000", ENC_INTPOS, /* ... */}},
{"hdcr",        {"01100", ENC_INTPOS, /* ... */}},
{"refresh_rate",{"01200", ENC_STRINGPOS, /* ... */}},
{"contrast",    {"00410", ENC_INT, /* ... */}},
{"sharpness",   {"00420", ENC_INT, /* ... */}},
// ... and many more
```

### Our Feature Codes (3-char GET / 2-char SET)

From our validated commands:

| Feature | GET Code | SET Code | Description | msigd Equivalent? |
|---------|----------|----------|-------------|-------------------|
| Brightness | `400` | `40` | 0-100% | `00400` ✅ MATCH |
| Contrast | `410` | `41` | 0-100% | `00410` ✅ MATCH |
| Sharpness | `420` | `42` | 0-100% | `00420` ✅ MATCH |
| Gaming Mode | `200` | `20` | 0-5 modes | `00200` ✅ MATCH |
| Eye Saver | `1000` | `100` | 0-2 levels | `01000` ✅ MATCH (note: 4-char GET!) |
| **KVM Mode** | `200` | `20` | 0-3 (Auto/HDMI1/2/TypeC) | ❌ NOT IN MSIGD |
| **HDMI1 KVM** | `210` | `21` | 0-1 (Off/On) | ❌ NOT IN MSIGD |
| **Type-C KVM** | `270` | `27` | 0-1 (Off/On) | ❌ NOT IN MSIGD |
| Crosshair | `270` | `27` | 0-6 styles | Conflict with our TypeC KVM! |
| OptixScope | `2A0` | `2A` | 0-1 (Off/On) | ❌ NOT IN MSIGD |
| OLED Protect | `810-930` | `81-93` | Various | ❌ NOT IN MSIGD (OLED-specific) |

### Analysis of Feature Code Relationship

**Pattern Discovery**:
- msigd's `00400` → Our GET `400` + SET `40`
- msigd's `00410` → Our GET `410` + SET `41`
- msigd's `01000` → Our GET `1000` + SET `100` (4-char GET exception!)

**Rule**:
```
msigd_code = "00" + our_get_code  (for 3-char GET codes)
msigd_code = "0" + our_get_code   (for 4-char GET codes like "1000")

our_set_code = our_get_code[:-1]  (strip trailing char, usually '0')
```

**Exception Handling**:
- When GET code is 4+ characters (e.g., `1000`), msigd uses fewer leading zeros
- SET code is derived by removing trailing character from GET code

---

## 3. Response Parsing Comparison

### msigd Response Parsing

```cpp
std::string read_return()
{
    char buf[64] = {0, 0};
    if (read(buf, 64))
        return "";

    std::string ret("");
    for (int i=1; i<64; i++)  // Skip first byte (Report ID)
    {
        if (buf[i] == '\r')
            break;
        else if (buf[i] != 0)
            ret += buf[i];
        else
            ret += '_';  // Replace nulls with underscores
    }
    return ret;
}

// Response validation
if (ret.size() > cmd.size() &&
    (ret.substr(0, cmd.size()) == std::string("5b") + setting.m_cmd ||
     cmd == "5800260" || ret.substr(0, cmd.size()) == "5b00000"))
{
    s = ret.substr(cmd.size());  // Extract value after command echo
    return 0;
}
```

**Expected Response Format**:
```
GET:  "5b" + feature_code + value + "\r"
      Example: "5b00400064\r" for brightness 64%

SET:  "5b" + feature_code + "\r" (success)
      OR error response
```

### Our Response Parsing

```python
def read_response(self, timeout_ms: int = 1000) -> Optional[str]:
    time.sleep(0.05)  # 50ms delay before reading
    response = self.dev.read(64, timeout_ms=timeout_ms)

    if not response:
        return None

    if isinstance(response, list):
        response = bytes(response)

    # Skip Report ID byte
    if response and response[0] == 0x01:
        response = response[1:]

    return response.decode('ascii', errors='ignore').rstrip('\x00')

# Response validation
if response.startswith('5b00'):
    data = response[4:].split('\r')[0]  # Skip "5b00", extract until \r
    if len(data) >= 4:
        return data[-4:]  # Return last 4 chars (value)

if response.startswith('5600+'):
    return True  # SET success
if response.startswith('5600-'):
    return False  # SET error
```

**Expected Response Format**:
```
GET:  "5b00" + feature_code + value + "\r"
      Example: "5b00400064\r" for brightness 64%

SET:  "5600+\r" (success)
      "5600-\r" (error/unsupported)
```

### Differences in Response Handling

| Aspect | msigd | Our Project |
|--------|-------|-------------|
| **GET Response Prefix** | `5b` + feature (e.g., `5b00400`) | `5b00` + feature (e.g., `5b00400`) |
| **SET Success Response** | Echo of command (implicit) | Explicit `5600+\r` |
| **SET Error Response** | Not documented | Explicit `5600-\r` |
| **Null Handling** | Replaces with `_` | Strips with `rstrip('\x00')` |
| **Value Extraction** | `substr(cmd.size())` | Last 4 characters of data |

**Critical**: msigd expects command echo in response, while we discovered explicit **success/error codes** (`5600+` / `5600-`).

---

## 4. Timing & Delays Comparison

### msigd Timing

```cpp
static const auto cQUERY_DELAY = std::chrono::milliseconds(25);
static const auto cWAIT_DELAY = std::chrono::milliseconds(250);

// Used in monitor query operations:
std::this_thread::sleep_for(cQUERY_DELAY);
```

**Delays**:
- **Query delay**: 25ms between commands
- **Wait delay**: 250ms for polling operations
- **No explicit post-SET delay documented**

### Our Timing

```python
def read_response(self, timeout_ms: int = 1000) -> Optional[str]:
    time.sleep(0.05)  # 50ms delay before reading
    # ...

def set_value(self, feature: str, value: str) -> Tuple[bool, Optional[str]]:
    # ... send command ...
    set_response = self.read_response()

    # Wait for setting to apply
    time.sleep(0.5)  # 500ms post-SET delay

    return True, set_response
```

**Delays**:
- **Pre-read delay**: 50ms before reading response
- **Post-SET delay**: **500ms** (critical for setting to apply)
- **Inter-command interval**: 50ms minimum

### Timing Comparison

| Delay Type | msigd | Our Project | Difference |
|------------|-------|-------------|------------|
| **Query/Inter-command** | 25ms | 50ms | +25ms (more conservative) |
| **Post-SET** | Not documented | **500ms** | We discovered this requirement! |
| **Response timeout** | 1000ms | 1000ms | Same |

**Critical Discovery**: Our **500ms post-SET delay** is a novel finding. msigd doesn't document this, which may explain potential reliability issues with rapid setting changes.

---

## 5. Feature Support Comparison

### Features in msigd (Not in Our Project)

From msigd source, features we haven't validated:

- **Power** (`00100`) - Power on/off
- **Mode** (`00120`) - Display mode presets
- **Language** (`00800`) - OSD language selection
- **Night Vision** (`00a00`) - Low-light enhancement
- **Pro Mode** (`00b00`) - Professional color mode
- **Response Time** (`00c00`) - Pixel response time
- **Screen Size** (`00d00`) - Aspect ratio (4:3, 16:9, etc.) - **Crashes USB interface!**
- **HDCR** (`01100`) - High Dynamic Contrast Ratio
- **Refresh Rate** (`01200`) - Monitor refresh rate selection
- **Color Temp** (`00430`) - Color temperature presets
- **Alarm Clock** (`01500`) - Monitor alarm function
- **Audio Volume** (`00630`) - Built-in speaker volume
- **PIP/PBP** (`01a00-01d00`) - Picture-in-Picture / Picture-by-Picture

### Features in Our Project (Not in msigd)

**KVM Control** (Our Primary Focus):
- `0x20` / `200` - **KVM Mode** (Auto, HDMI1, HDMI2, Type-C)
- `0x21` / `210` - **HDMI1 KVM Setting**
- `0x27` / `270` - **Type-C KVM Setting** (conflicts with msigd's Crosshair!)

**OLED-Specific Features**:
- `0x81-0x93` - **OLED Protection Suite**
  - `0x81` - OLED Care
  - `0x82` - Pixel Shift
  - `0x83` - Logo Dimming
  - `0x84` - Screen Saver
  - `0x85-0x93` - Additional OLED protection features

**Gaming Features**:
- `0x2A` / `2A0` - **OptixScope** (Gaming magnifier)
- `0x2B` / `2B0` - **Another gaming feature**

### Feature Code Conflicts

**Crosshair vs Type-C KVM**:
- msigd: `00270` = Crosshair (7 styles: Off, 1-6)
- Our project: `270` / `27` = Type-C KVM (Off/On)

**Possible Explanations**:
1. **Model-specific**: Different MSI monitors use same code for different features
2. **Protocol version**: MSI changed feature assignments between monitor generations
3. **Discovery error**: One of us misidentified the feature (less likely - both tested)

This conflict strongly suggests **model-specific protocol variants**.

---

## 6. Platform & Implementation Differences

### Language & Architecture

| Aspect | msigd | Our Project |
|--------|-------|-------------|
| **Language** | C++ | Python 3.8+ |
| **USB Backend** | libhidapi (default) or libusb | hidapi (Python bindings) |
| **Build System** | Makefile (manual compilation) | uv + pyproject.toml (modern Python) |
| **Installation** | Compile from source | `uv sync` (simple) |
| **Cross-platform** | Linux, Windows (MinGW), macOS | Linux, macOS (Python) |

### Platform-Specific Issues

**msigd on macOS**:
```cpp
// macOS HID driver claims interface
// No easy workaround - libusb backend conflicts
```

**Our project on macOS**:
- Python `hidapi` may have better compatibility
- Not extensively tested yet

**msigd on Windows**:
- Requires MinGW compilation
- Conflicts with MSI Gaming Intelligence software
- Must terminate `MonitorMicroKeyDetector.exe`

**Our project on Windows**:
- Not yet tested (Linux/macOS focus)
- Python `hidapi` should work with proper drivers

---

## 7. Code Quality & Documentation Comparison

### msigd

**Strengths**:
- ✅ Mature codebase (multiple contributors, years of development)
- ✅ Wide monitor model support (40+ models documented)
- ✅ Cross-platform compilation
- ✅ Comprehensive feature set (brightness, input, RGB LEDs, etc.)

**Weaknesses**:
- ❌ Limited protocol documentation in code
- ❌ No detailed specification documents
- ❌ Magic numbers (e.g., `0x21`, `0x09`) without explanation
- ❌ No systematic testing framework
- ❌ Community-driven testing (inconsistent validation)

### Our Project

**Strengths**:
- ✅ **Comprehensive protocol documentation** (`USB-HID-PROTOCOL-SPEC.md`, 500+ lines)
- ✅ **Systematic testing** (Phase 1-4 methodology, 99 features tested)
- ✅ **Detailed findings** (VALIDATED-SET-COMMANDS.md, test results JSONs)
- ✅ **GET/SET asymmetry discovery** (documented and explained)
- ✅ **Timing requirements** (500ms post-SET delay validated)
- ✅ **Modern tooling** (uv, type hints, docstrings)

**Weaknesses**:
- ❌ Single monitor model focus (MPG 491CQP)
- ❌ Fewer features implemented (focus on KVM)
- ❌ Less mature (recent project)
- ❌ No RGB LED control (yet)

---

## 8. Protocol Variant Hypothesis

### Evidence for Multiple Protocol Versions

**Hypothesis**: MSI uses different protocol variants across monitor model families.

**Evidence**:

1. **Feature Code Conflicts**:
   - Code `27` = Crosshair (msigd) vs Type-C KVM (ours)
   - Suggests model-specific feature assignments

2. **Command Format Differences**:
   - msigd: `58` + 5-char feature
   - Ours: `5800` + 3-char feature
   - Same total length but different structure

3. **Response Format Differences**:
   - msigd: Command echo as success indicator
   - Ours: Explicit `5600+` / `5600-` codes

4. **Monitor Generation**:
   - msigd: Older MAG/MPG series (2019-2022 models)
   - Ours: MPG 491CQP (2024 OLED flagship)

**Possible Protocol Evolution Timeline**:

```
2019-2021: Protocol V1 (msigd compatible)
├─ Prefix: 58/5b
├─ Feature codes: 5 characters (e.g., 00400)
├─ Value: 3 characters
└─ Response: Command echo

2022-2024: Protocol V2 (our findings)
├─ Prefix: 5800/5b00
├─ Feature codes: 3-char GET / 2-char SET
├─ Value: 4 characters
├─ Response: Explicit 5600+/5600-
└─ New OLED-specific features
```

**Alternative Hypothesis**: Both variants coexist and are model-specific rather than chronological.

---

## 9. Key Insights & Recommendations

### What We Learned from msigd

✅ **Valuable Findings**:
1. **Vendor/Product ID confirmation**: VID `0x1462`, PID `0x3fa4`
2. **Command structure validation**: Prefix + feature + value + CR format
3. **Feature code examples**: 40+ documented settings
4. **Platform compatibility insights**: macOS HID driver issues, Windows conflicts
5. **LED control protocol**: Separate HID control messages for RGB

### What msigd Could Learn from Us

✅ **Novel Contributions**:
1. **GET/SET feature code asymmetry**: 3-char vs 2-char codes
2. **POST-SET timing requirement**: 500ms delay critical
3. **Success/error response codes**: `5600+` / `5600-` explicit feedback
4. **KVM control**: Complete KVM switching protocol
5. **OLED features**: Protection features for OLED panels
6. **Systematic validation**: Phase-based testing with JSON results

### Recommendations for Integration

**For msigd Project**:
1. Add MPG 491CQP to supported monitors list
2. Document GET/SET feature code conversion rules
3. Add 500ms post-SET delay for reliability
4. Implement KVM control features (codes 20, 21, 27)
5. Add OLED protection features (codes 81-93)

**For Our Project**:
1. Test msigd's 5-character feature code format on MPG 491CQP
2. Validate if both protocol variants work simultaneously
3. Implement RGB LED control (learn from msigd's LED protocol)
4. Test additional features from msigd's extensive list
5. Contribute findings back to msigd community

**For Collaboration**:
1. Create unified protocol documentation
2. Cross-validate on multiple MSI monitor models
3. Build compatibility matrix (monitor model × protocol variant)
4. Develop protocol auto-detection mechanism

---

## 10. Open Questions for Investigation

### Protocol Questions

1. **Do both variants work on MPG 491CQP?**
   - Can we send `58 00400` AND `5800 400` and get responses?
   - Test hypothesis: Monitor supports both for backward compatibility

2. **Feature code translation rules**:
   - Is the mapping always `msigd[2:] == our_get_code`?
   - Are there exceptions beyond Eye Saver (`01000`)?

3. **Response format determinism**:
   - Does monitor always send `5600+` for SET success?
   - Or does it echo command like msigd expects?

4. **Value encoding**:
   - msigd uses 3 characters, we use 4
   - Does monitor accept both? (e.g., `075` vs `0075`)

### Feature Questions

5. **Crosshair vs Type-C KVM conflict**:
   - Does MPG 491CQP have both features?
   - Is code `27` context-dependent?

6. **Hidden features**:
   - Are there undocumented codes between our 99 tested?
   - Service menu access codes?

7. **RGB LED control**:
   - Does MPG 491CQP support Mystic Light?
   - Can we adapt msigd's LED protocol?

### Compatibility Questions

8. **Cross-model testing**:
   - Does our protocol work on msigd-supported monitors (MAG271, MPG27CQ)?
   - Does msigd protocol work on MPG 491CQP?

9. **Firmware dependencies**:
   - Are protocol differences firmware-based?
   - Can firmware update change protocol variant?

---

## 11. Experimental Test Plan

### Test 1: Dual Protocol Validation

**Objective**: Test if MPG 491CQP responds to both protocol variants

**Method**:
```python
# msigd-style command (5-char feature)
send_raw("\x01" + "58" + "00400" + "\r")  # GET brightness (msigd style)
response1 = read()

# Our style command (3-char feature)
send_raw("\x01" + "5800" + "400" + "\r")  # GET brightness (our style)
response2 = read()

# Compare responses
assert response1 == response2
```

**Expected Results**:
- **Both work**: Monitor supports both variants (backward compatibility)
- **Only ours works**: Protocol V2 only
- **Only msigd works**: We misunderstood the protocol

### Test 2: SET Command Value Length

**Objective**: Test if monitor accepts 3-char or 4-char values

**Method**:
```python
# 3-char value (msigd style)
set_brightness_msigd("5b00400075\r")  # 75% with 3-char "075"

# 4-char value (our style)
set_brightness_ours("5b00400075\r")  # 75% with 4-char "0075"

# Test if both work
```

### Test 3: Feature Code Conflict Resolution

**Objective**: Determine what feature code `27` controls on MPG 491CQP

**Method**:
```python
# Test Type-C KVM (our discovery)
set_value("270", "0000")  # Disable
# Observe: Does Type-C KVM turn off?

set_value("270", "0001")  # Enable
# Observe: Does Type-C KVM turn on?

# Test Crosshair (msigd's feature)
set_value("270", "0001")  # Crosshair style 1
# Observe: Does crosshair appear on screen?

set_value("270", "0006")  # Crosshair style 6
# Observe: Does crosshair style change?
```

**Expected**: Only one feature responds (model-specific assignment).

---

## 12. Conclusion

### Summary of Findings

**Protocol Relationship**:
- msigd and our project likely reverse-engineered **different protocol variants** or **different MSI monitor generations**
- Both use USB HID with same VID/PID but with structural differences
- Total command length is identical despite different decomposition

**Unique Contributions**:

**msigd**:
- ✅ 40+ supported monitor models
- ✅ Comprehensive feature set (brightness, input, RGB, audio, etc.)
- ✅ Cross-platform maturity

**Our project**:
- ✅ GET/SET feature code asymmetry discovery
- ✅ KVM control protocol (first documentation)
- ✅ OLED-specific features
- ✅ Comprehensive protocol documentation
- ✅ Systematic testing methodology

**Collaboration Potential**: HIGH
- Complementary strengths
- Non-overlapping model support (mostly)
- Shared technical foundation

### Recommendations

**Immediate Actions**:
1. ✅ Document all findings (this document)
2. ⏭️ Test dual protocol on MPG 491CQP (Test Plan #1)
3. ⏭️ Contact msigd maintainer to share findings
4. ⏭️ Cross-reference feature codes between projects

**Future Work**:
1. Build unified protocol documentation
2. Create MSI monitor protocol compatibility database
3. Develop automatic protocol detection
4. Contribute MPG 491CQP support to msigd
5. Integrate msigd's RGB LED control into our project

---

**Document Version**: 1.0
**Last Updated**: 2025-12-06
**Related Documents**:
- `PRIOR-ART-ANALYSIS.md` - Community research findings
- `USB-HID-PROTOCOL-SPEC.md` - Our protocol specification
- `VALIDATED-SET-COMMANDS.md` - Our validated feature codes
