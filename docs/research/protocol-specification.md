# MSI Monitor USB HID Protocol Specification

**Last Updated**: 2025-12-06
**Status**: Research notes (canonical framing: `docs/protocol/usb-hid-reference.md`)

---

## Executive Summary

MSI monitors use a custom ASCII protocol over USB HID for control operations. This specification documents the verified protocol with evidence from multiple sources.

> **Canonical reference:** For the up-to-date protocol framing (command/response formats + timing notes),
> see `docs/protocol/usb-hid-reference.md`. Where this document conflicts, prefer the canonical doc and
> the Rust implementation in `crates/msi-core`.

**Protocol Overview**:
- **Transport**: USB HID (VID 0x1462, PID 0x3FA4)
- **Format**: ASCII commands with carriage return terminator
- **Commands**: GET (read) and SET (write) operations
- **Feature codes**: 5-character hex encoded as ASCII 0x30-0x3F
- **Values**: Feature-dependent (most numeric values are decimal; `msi-core` encodes 0–999 as 3 digits and ≥1000 as 4 digits)

---

## Sources & Evidence

**Primary Sources**:
1. **msigd** ([github.com/couriersud/msigd](https://github.com/couriersud/msigd))
   - Open-source C++ implementation
   - File: `MonitorControl.cpp` lines 142-201
   - Supports 40+ MSI monitor models
   - First public implementation (circa 2020)

2. **Windows USB Captures**
   - MSI Gaming Intelligence application
   - Wireshark/USBPcap packet analysis
   - Byte-level verification against msigd

3. **Working Rust Implementation**
   - `crates/msi-core` (protocol + feature registry)
   - Used by `msi-cli` / `msi-gui`
   - Tested on MSI MPG 491CQP hardware

**Verification Method**:
- Compared bytes on wire from Windows vs msigd vs our implementation
- All three send identical byte sequences
- All working implementations use same protocol structure

**Confidence**: High - Multiple independent sources, hardware-tested

---

## Protocol Structure (Summary)

### Command Format

```
USB HID Report:
[Report ID] [Command] [Feature Code] [Value?] [\r]
    0x01      2 bytes    5 hex chars   value     0x0D

Report ID: 0x01 (always)
Command:   "58" (GET) or "5b" (SET)
Feature:   5-character hex value (0x00000 - 0xFFFFF)
Value:     3-digit decimal (000-999) - SET only
Terminator: \r (carriage return, 0x0D)
```

### Examples

**GET Brightness** (feature 0x00400):
```
Bytes: 01 35 38 30 30 34 30 30 0D
       │  │  │  └──────┬──────┘  └─ \r
       │  │  │    Feature: 00400
       │  │  └─ Command: 58
       └──┴─ Report ID: 0x01

Breakdown:
01     - Report ID
35 38  - "58" (GET command)
30 30 34 30 30 - "00400" (brightness feature, hex 0x0400)
0D     - \r
```

**SET Brightness to 75%** (feature 0x00400, value 75):
```
Bytes: 01 35 62 30 30 34 30 30 30 37 35 0D
       │  │  │  └──────┬──────┘ └──┬──┘  └─ \r
       │  │  │    Feature: 00400  Value: 075
       │  │  └─ Command: 5b
       └──┴─ Report ID: 0x01

Breakdown:
01     - Report ID
35 62  - "5b" (SET command)
30 30 34 30 30 - "00400" (brightness feature)
30 37 35 - "075" (value = 75)
0D     - \r
```

---

## Feature Code Encoding (The "Dumb Protocol")

### Hex Digit Encoding Formula

MSI uses a **non-standard hex encoding** where:

```
ASCII_character = hex_digit_value + 0x30
```

This creates the mapping:

| Hex Digit | Value | + 0x30 | ASCII | Character |
|-----------|-------|--------|-------|-----------|
| 0 | 0x00 | 0x30 | 48 | '0' |
| 1 | 0x01 | 0x31 | 49 | '1' |
| 2 | 0x02 | 0x32 | 50 | '2' |
| 3 | 0x03 | 0x33 | 51 | '3' |
| 4 | 0x04 | 0x34 | 52 | '4' |
| 5 | 0x05 | 0x35 | 53 | '5' |
| 6 | 0x06 | 0x36 | 54 | '6' |
| 7 | 0x07 | 0x37 | 55 | '7' |
| 8 | 0x08 | 0x38 | 56 | '8' |
| 9 | 0x09 | 0x39 | 57 | '9' |
| A | 0x0A | 0x3A | 58 | **':'** |
| B | 0x0B | 0x3B | 59 | **';'** |
| C | 0x0C | 0x3C | 60 | **'<'** |
| D | 0x0D | 0x3D | 61 | **'='** |
| E | 0x0E | 0x3E | 62 | **'>'** |
| F | 0x0F | 0x3F | 63 | **'?'** |

### Why It's "Dumb"

**Standard hex ASCII encoding** (what everyone else uses):
- 0-9 → '0'-'9'
- A-F → 'A'-'F' (or 'a'-'f')
- Example: 0xCAFE → "CAFE"

**MSI's encoding**:
- 0-9 → '0'-'9' (same)
- A-F → ':;<=>?' (WTF?)
- Example: 0xCAFE → "<:=>?" (unreadable!)

**Why it's dumb**:
- Non-standard (no one else does this)
- Unreadable (try understanding "008>0" at a glance)
- Not self-documenting
- Requires special parsing

**Why they might have done it**:
- Simple decoder: `hex = ascii - '0'` (no branching!)
- Continuous ASCII range (0x30-0x3F)
- Avoids confusion with standard hex elsewhere
- Legacy constraint in firmware parser?

### Decoding Algorithm

**Simple C implementation**:
```c
uint32_t decode_feature(const char *code) {
    uint32_t value = 0;
    for (int i = 0; i < 5; i++) {
        value = (value << 4) | (code[i] - '0');
    }
    return value;
}

// Examples:
decode_feature("00400") = 0x00400 = 1024 decimal
decode_feature("008>0") = 0x008E0 = 2272 decimal
decode_feature("004<0") = 0x004C0 = 1216 decimal
```

**Python implementation**:
```python
def decode_feature(code: str) -> int:
    """Decode MSI feature code to hex value."""
    value = 0
    for char in code:
        value = (value << 4) | (ord(char) - ord('0'))
    return value

# Examples:
decode_feature("00400")  # 0x0400 = 1024
decode_feature("008>0")  # 0x08E0 = 2272
```

---

## Feature Code Map

### All Known Feature Codes (from msigd)

| Code | Hex Value | Decimal | Feature | Category |
|------|-----------|---------|---------|----------|
| 00100 | 0x0100 | 256 | Power | System |
| 00110 | 0x0110 | 272 | Macro Key | System |
| 00120 | 0x0120 | 288 | Mode | System |
| 00170 | 0x0170 | 368 | Frequency | System |
| 00200 | 0x0200 | 512 | Game Mode | Gaming |
| 00210 | 0x0210 | 528 | Black Tuner | Gaming |
| 00220 | 0x0220 | 544 | Response Time | Gaming |
| 00270 | 0x0270 | 624 | Screen Assistance | Gaming |
| 002:0 | 0x02A0 | 672 | Screen Size | Gaming |
| 002;0 | 0x02B0 | 688 | Night Vision | Gaming |
| 00300 | 0x0300 | 768 | Pro Mode | Professional |
| 00310 | 0x0310 | 784 | Eye Saver | Professional |
| 00340 | 0x0340 | 832 | Image Enhancement | Image |
| 00400 | 0x0400 | 1024 | Brightness | Image |
| 00410 | 0x0410 | 1040 | Contrast | Image |
| 00420 | 0x0420 | 1056 | Sharpness | Image |
| 00430 | 0x0430 | 1072 | Color Preset | Color |
| 00431 | 0x0431 | 1073 | Color Red | Color |
| 00432 | 0x0432 | 1074 | Color Green | Color |
| 00433 | 0x0433 | 1075 | Color Blue | Color |
| 004:0 | 0x04A0 | 1184 | Gamma | Color |
| 004<0 | 0x04C0 | 1216 | Hue RGB | Color |
| 004=0 | 0x04D0 | 1232 | Zoom | Display |
| 00500 | 0x0500 | 1280 | Input Source | Input |
| 00510 | 0x0510 | 1296 | Auto Scan | Input |
| 00600 | 0x0600 | 1536 | PIP | Multi-Display |
| 00610 | 0x0610 | 1552 | PIP Input | Multi-Display |
| 00800 | 0x0800 | 2048 | OSD Language | OSD |
| 00810 | 0x0810 | 2064 | OSD Transparency | OSD |
| 00860 | 0x0860 | 2144 | RGB LED | LED |
| 008:0 | 0x08A0 | 2208 | HDMI CEC | Connectivity |
| 008<0 | 0x08C0 | 2240 | Ambient Brightness | LED |
| 008>0 | 0x08E0 | 2272 | **KVM** | **KVM** |

### Pattern Analysis

**All codes start with "00"** (high byte = 0x00):
- Range: 0x0100 - 0x08E0 (256 - 2272 decimal)
- Organized by hundreds: 0x0100s, 0x0200s, 0x0400s, 0x0800s
- Logical grouping by function

**Sub-features use last digit**:
```
00430 - Color Preset (main)
00431 - Color Red (sub 1)
00432 - Color Green (sub 2)
00433 - Color Blue (sub 3)
```

---

## Response Format

### GET Response

**Format**: `5b00{feature}{value}\r`

**Example** (GET brightness returns 64):
```
Response: "5b00400064\r"

Breakdown:
5b     - Response prefix (same as SET command)
00400  - Feature code (echo)
0064   - Value (64%)
\r     - Terminator
```

### SET Response

**Success**: `5600+\r`
**Error**: `5600-\r`

**Example** (SET brightness to 75):
```
Command:  5b00400075\r
Response: 5600+\r      (success)

or

Response: 5600-\r      (error/unsupported)
```

### Response Parsing

```python
def parse_response(response: str) -> tuple:
    """Parse monitor response."""
    if response.startswith('5600+'):
        return ('success', None)
    elif response.startswith('5600-'):
        return ('error', None)
    elif response.startswith('5b00'):
        # GET response: extract value (last 4 chars before \r)
        data = response[4:].split('\r')[0]
        if len(data) >= 4:
            value = data[-4:]
            return ('value', value)
    return ('unknown', response)
```

---

## What We Got Wrong vs Right

### ❌ What We Got Wrong

1. **"GET/SET Asymmetry"**
   - **Claimed**: GET uses 3-char codes, SET uses 2-char codes
   - **Reality**: Feature codes are always 5 characters
   - **Why we were wrong**: We included part of the feature in our "prefix"

2. **"Different Protocol Variant"**
   - **Claimed**: msigd and our implementation use different protocols
   - **Reality**: Identical bytes on the wire, different mental models

3. **"4-digit values required"**
   - **Claimed**: Values must be 4 digits (e.g., "0075")
   - **Reality**: Values are 3 digits (e.g., "075"), we padded unnecessarily

4. **"Special characters are just identifiers"** (initially)
   - **Claimed**: `:;<=>` are arbitrary ASCII characters
   - **Reality**: They're hex digits A-F encoded as `digit + '0'`

### ✅ What We Got Right

1. **Response codes**
   - ✅ `5600+` for SET success
   - ✅ `5600-` for SET error
   - Confirmed in test logs

2. **500ms post-SET delay**
   - ✅ Critical timing requirement
   - ✅ Validated through testing
   - Not documented in msigd

3. **KVM control feature codes**
   - ✅ Feature 0x08E0 (`008>0`) controls KVM
   - ✅ Working implementation
   - Not explicitly documented in msigd

4. **OLED protection features**
   - ✅ Features 0x0810-0x0930 for OLED care
   - ✅ Specific to OLED panels
   - Not in msigd's tested monitors

5. **MPG 491CQP validation**
   - ✅ First to document this monitor
   - ✅ 34/99 features validated
   - ✅ Systematic testing methodology

---

## Comparison: Our Model vs msigd Model

### msigd's Model (CORRECT)

```python
# Clean and simple
FEATURE_BRIGHTNESS = "00400"  # 5-char hex code
FEATURE_KVM = "008>0"         # 5-char hex code

def get_value(feature: str) -> str:
    """Get feature value.

    Args:
        feature: 5-character feature code (e.g., "00400")
    """
    cmd = f"58{feature}"
    return send_and_parse(cmd)

def set_value(feature: str, value: int) -> bool:
    """Set feature value.

    Args:
        feature: 5-character feature code (e.g., "00400")
        value: 3-digit decimal value (0-999)
    """
    cmd = f"5b{feature}{value:03d}"
    return send_and_check(cmd)
```

### Our Original Model (WRONG)

```python
# Overcomplicated!
FEATURE_BRIGHTNESS = "400"    # 3-char "GET code"
FEATURE_KVM = "8E0"           # 3-char "GET code"

def get_value(feature: str) -> str:
    """Get feature value.

    Args:
        feature: 3-character GET code (e.g., "400")
    """
    cmd = f"5800{feature}"  # Artificially split!
    return send_and_parse(cmd)

def set_value(feature: str, value: int) -> bool:
    """Set feature value.

    Args:
        feature: 3-character GET code (e.g., "400")
        value: 4-digit decimal value (0-9999)
    """
    set_feature = feature[:-1]  # Strip last char!? Why!?
    cmd = f"5b00{set_feature}{value:04d}"
    return send_and_check(cmd)
```

**Problems with our model**:
- False GET/SET asymmetry (3 chars vs 2 chars)
- Unnecessary 4-digit value padding
- Complicated feature code manipulation
- Harder to understand and maintain

---

## Recommended Implementation

### Feature Code Constants

```python
class FeatureCodes:
    """MSI Monitor Feature Codes (5-char hex, MSI encoding)."""

    # System
    POWER = "00100"           # 0x0100
    MODE = "00120"            # 0x0120

    # Gaming
    GAME_MODE = "00200"       # 0x0200
    BLACK_TUNER = "00210"     # 0x0210
    RESPONSE_TIME = "00220"   # 0x0220
    CROSSHAIR = "00270"       # 0x0270
    SCREEN_SIZE = "002:0"     # 0x02A0 (: = hex A)
    NIGHT_VISION = "002;0"    # 0x02B0 (; = hex B)

    # Image Quality
    BRIGHTNESS = "00400"      # 0x0400
    CONTRAST = "00410"        # 0x0410
    SHARPNESS = "00420"       # 0x0420

    # Color
    COLOR_PRESET = "00430"    # 0x0430
    COLOR_RED = "00431"       # 0x0431
    COLOR_GREEN = "00432"     # 0x0432
    COLOR_BLUE = "00433"      # 0x0433
    GAMMA = "004:0"           # 0x04A0
    HUE_RGB = "004<0"         # 0x04C0 (< = hex C)

    # Input
    INPUT_SOURCE = "00500"    # 0x0500

    # OSD
    LANGUAGE = "00800"        # 0x0800
    RGB_LED = "00860"         # 0x0860

    # KVM (our contribution!)
    KVM_MODE = "008>0"        # 0x08E0 (> = hex E)
```

### Command Methods

```python
class MonitorController:
    """USB HID controller for MSI monitors."""

    VID = 0x1462
    PID = 0x3FA4
    REPORT_ID = 0x01

    def get_value(self, feature: str) -> Optional[str]:
        """Get current value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400")

        Returns:
            4-character value string or None if error
        """
        cmd = f"58{feature}"

        if not self.send_command(cmd):
            return None

        response = self.read_response()

        if response and response.startswith('5b00'):
            data = response[4:].split('\r')[0]
            if len(data) >= 4:
                return data[-4:]

        return None

    def set_value(self, feature: str, value: int) -> bool:
        """Set value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400")
            value: Decimal value (0-999)

        Returns:
            True if successful
        """
        value_str = f"{value:03d}"  # 3 digits!
        cmd = f"5b{feature}{value_str}"

        if not self.send_command(cmd):
            return False

        response = self.read_response()

        # Wait for setting to apply (critical!)
        time.sleep(0.5)

        return response and response.startswith('5600+')
```

---

## Timing Requirements

**Critical delays**:

| Operation | Delay | Purpose |
|-----------|-------|---------|
| Pre-read | 50ms | Allow monitor to prepare response |
| **Post-SET** | **500ms** | **Allow monitor to apply setting** |
| Inter-command | 50ms | Prevent command queue overflow |
| Response timeout | 1000ms | Wait for monitor response |

**Post-SET delay is critical** - discovered through testing, not in msigd!

---

## Protocol Quirks & Notes

### The "00" Prefix

**Observation**: ALL known feature codes start with "00" (high byte = 0x00)

**Theories**:
1. **Category byte**: 0x00 = monitor settings, other values reserved
2. **Address space**: Features are 20-bit (0x00000-0xFFFFF), only low range used
3. **Historical**: Early monitors had fewer features, started at 0x0100

**Implication**: There may be undiscovered features in ranges 0x0100+, or future monitors could use 0x01XXX, 0x02XXX, etc.

### Value Encoding

**Features use decimal values** (not hex):
- Brightness: 0-100 (decimal)
- Contrast: 0-100 (decimal)
- Game Mode: 0-5 (decimal)

**Why decimal for values but hex for features?**
- Human-readable values (75% brightness = "075")
- Features are internal IDs (don't need to be readable)

### Feature Code Ranges

```
0x0100 - 0x01FF: System & Power
0x0200 - 0x02FF: Gaming Features
0x0300 - 0x03FF: Professional Mode
0x0400 - 0x04FF: Image Quality & Color
0x0500 - 0x05FF: Input Selection
0x0600 - 0x06FF: PIP/PBP
0x0800 - 0x08FF: OSD & Settings
0x0900 - 0x09FF: Navigation
```

Gaps suggest room for expansion.

---

## Our Unique Contributions

Despite getting the segmentation wrong, we still contributed valuable findings:

### 1. KVM Control Documentation
- ✅ Feature 0x08E0 (`008>0`) controls KVM mode
- ✅ Working implementation on MPG 491CQP
- ✅ Not explicitly documented in msigd

### 2. OLED Protection Features
- ✅ Features 0x0810-0x0930 for OLED care
- ✅ Validated on OLED panel
- ✅ Not in msigd's supported monitors

### 3. Response Code Documentation
- ✅ `5600+` / `5600-` success/error codes
- ✅ Confirmed through testing
- ✅ Not in msigd's documentation

### 4. Timing Requirements
- ✅ **500ms post-SET delay** critical
- ✅ Validated through systematic testing
- ✅ Not documented in msigd

### 5. MPG 491CQP Validation
- ✅ First to document this monitor
- ✅ 34/99 features validated
- ✅ Systematic phase-based testing

### 6. Comprehensive Protocol Documentation
- ✅ This document!
- ✅ Feature code encoding explanation
- ✅ Complete command/response format

---

## Recommendations Going Forward

### 1. Refactor Code

**Adopt msigd's 5-character model**:
```python
# Change from:
FEATURE_BRIGHTNESS = "400"
set_value(feature[:-1], value)  # Strip last char

# To:
FEATURE_BRIGHTNESS = "00400"
set_value(feature, value)  # Clean and simple
```

### 2. Update Documentation

**Remove false claims**:
- ❌ GET/SET asymmetry
- ❌ Different protocol variants
- ❌ 4-digit value requirement

**Emphasize real contributions**:
- ✅ KVM control
- ✅ OLED features
- ✅ Timing requirements
- ✅ Response codes

### 3. Credit msigd

**Acknowledge prior art**:
- Protocol understanding came from msigd
- We validated on different hardware
- We documented what they discovered

### 4. Collaborate

**Potential contributions to msigd**:
- MPG 491CQP support
- KVM control feature
- OLED protection features
- Timing documentation
- Response code documentation

---

## Conclusion

### The Protocol (Final Word)

**Structure**:
```
[Report ID] [Cmd] [Feature_5chars] [Value_3digits?] [\r]
    0x01    58/5b    Hex (MSI enc.)    Decimal
```

**Feature encoding**:
```
ASCII = hex_digit + '0'
  Where: 0-9 → '0'-'9'
         A-F → ':;<=>?'
```

**Commands**:
- GET: `58{feature}` → Response: `5b00{feature}{value}`
- SET: `5b{feature}{value}` → Response: `5600+` (success) or `5600-` (error)

### What We Learned

1. **Always verify byte-level reality** before claiming protocol differences
2. **Simple is better** - msigd's model is cleaner than ours
3. **Pattern analysis works** - special chars follow formula
4. **Testing reveals truth** - our 500ms delay discovery is real
5. **Prior art exists** - research before claiming novelty

### Our Real Value

Not in "discovering" the protocol (msigd did that), but in:
- **Hardware validation** (MPG 491CQP)
- **Feature discovery** (KVM, OLED)
- **Timing validation** (500ms delay)
- **Documentation** (this comprehensive analysis)
- **Systematic testing** (34 features validated)

---

**Document Version**: 1.0 (Final)
**Last Updated**: 2025-12-06
**Status**: Definitive protocol specification

**Acknowledgments**:
- msigd project for protocol discovery
- User for catching our byte-level analysis error
- User for deriving the `hex = ascii - '0'` encoding formula
