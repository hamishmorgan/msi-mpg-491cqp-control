# Protocol Byte-Level Analysis: msigd vs Our Implementation

**Date**: 2025-12-06
**Finding**: The protocols are **IDENTICAL on the wire** - we just segment the bytes differently!

---

## TL;DR

**There is NO protocol difference.** We're sending the exact same bytes as msigd, just with a different mental model:

- **msigd**: Prefix (2 chars) + Feature (5 chars) + Value (3 chars)
- **Ours**: Prefix (4 chars) + Feature (3/2 chars) + Value (4 chars)

The monitor doesn't care about our segmentation - it sees identical byte sequences.

---

## Byte-Level Comparison

### GET Command for Brightness

**msigd code**:
```cpp
std::string cmd("\001" + "58" + "00400" + "\r");
```

**msigd's mental model**:
```
\x01  58  00400  \r
[SOH][Px][Feat5][CR]
```

**Actual bytes sent**:
```
01 35 38 30 30 34 30 30 0D
│  │  │  │  │  │  │  │  └─ \r (CR)
│  │  │  │  │  │  │  └──── '0'
│  │  │  │  │  │  └─────── '0'
│  │  │  │  │  └────────── '4'
│  │  │  │  └───────────── '0'
│  │  │  └──────────────── '0'
│  │  └─────────────────── '8'
│  └────────────────────── '5'
└───────────────────────── SOH (Report ID)
```

**Our code**:
```python
cmd = f"5800{feature}"  # feature = "400"
report[0] = 0x01
report[1:] = (cmd + '\r').encode('ascii')
```

**Our mental model**:
```
0x01  5800  400  \r
[ID ][Pref][Ft3][CR]
```

**Actual bytes sent**:
```
01 35 38 30 30 34 30 30 0D
│  │  │  │  │  │  │  │  └─ \r (CR)
│  │  │  │  │  │  │  └──── '0'
│  │  │  │  │  │  └─────── '0'
│  │  │  │  │  └────────── '4'
│  │  │  │  └───────────── '0'
│  │  │  └──────────────── '0'
│  │  └─────────────────── '8'
│  └────────────────────── '5'
└───────────────────────── Report ID
```

**Result**: **100% IDENTICAL** - Same 9 bytes on the wire!

---

### SET Command for Brightness (75%)

**msigd code**:
```cpp
std::string cmd("\001" + "5b" + "00400" + "075" + "\r");
```

**msigd's mental model**:
```
\x01  5b  00400  075  \r
[SOH][Px][Feat5][Val3][CR]
```

**Actual bytes sent**:
```
01 35 62 30 30 34 30 30 30 37 35 0D
│  │  │  │  │  │  │  │  │  │  │  └─ \r (CR)
│  │  │  │  │  │  │  │  │  │  └──── '5'
│  │  │  │  │  │  │  │  │  └─────── '7'
│  │  │  │  │  │  │  │  └────────── '0'
│  │  │  │  │  │  │  └───────────── '0'
│  │  │  │  │  │  └──────────────── '4'
│  │  │  │  │  └─────────────────── '0'
│  │  │  │  └────────────────────── '0'
│  │  │  └───────────────────────── '8' (wait, no!)
│  │  └──────────────────────────── 'b'
│  └─────────────────────────────── '5'
└────────────────────────────────── SOH
```

Wait, let me recalculate. msigd sends:
- `\x01` = `01`
- `5b` = `35 62`
- `00400` = `30 30 34 30 30`
- `075` = `30 37 35`
- `\r` = `0D`

Total: `01 35 62 30 30 34 30 30 30 37 35 0D` (12 bytes)

**Our code**:
```python
set_feature = feature[:-1]  # "400" -> "40"
value_str = f"{int(75):04d}"  # "0075"
cmd = f"5b00{set_feature}{value_str}"  # "5b00400075"
report[0] = 0x01
report[1:] = (cmd + '\r').encode('ascii')
```

**Our mental model**:
```
0x01  5b00  40  0075  \r
[ID ][Pref][F2][Val4][CR]
```

**Actual bytes sent**:
```
01 35 62 30 30 34 30 30 30 37 35 0D
│  │  │  │  │  │  │  │  │  │  │  └─ \r (CR)
│  │  │  │  │  │  │  │  │  │  └──── '5'
│  │  │  │  │  │  │  │  │  └─────── '7'
│  │  │  │  │  │  │  │  └────────── '0'
│  │  │  │  │  │  │  └───────────── '0'
│  │  │  │  │  │  └──────────────── '4'
│  │  │  │  │  └─────────────────── '0'
│  │  │  │  └────────────────────── '0'
│  │  │  └───────────────────────── '0'
│  │  └──────────────────────────── 'b'
│  └─────────────────────────────── '5'
└────────────────────────────────── Report ID
```

**Result**: **100% IDENTICAL** - Same 12 bytes on the wire!

---

## Different Mental Models, Same Reality

### msigd's Mental Model (Better!)

**Advantages**:
- ✅ Consistent feature codes (always 5 characters)
- ✅ No GET vs SET "asymmetry" (uses `00400` for both)
- ✅ Simpler conceptual model
- ✅ Feature code is just the feature code (no prefix confusion)

**Structure**:
```
GET: [ID] [58] [00400] [\r]
         ^^^^  ^^^^^^^
       prefix  feature (5 chars)

SET: [ID] [5b] [00400] [075] [\r]
         ^^^^  ^^^^^^^  ^^^^^
       prefix  feature  value (3 chars)
```

**Feature code mapping**:
- Brightness: `00400`
- Contrast: `00410`
- Sharpness: `00420`
- Eye Saver: `01000`

All 5 characters, clean and consistent.

### Our Mental Model (Overcomplicated!)

**Disadvantages**:
- ❌ "GET/SET asymmetry" is an artifact of our parsing
- ❌ More complex (different feature lengths for GET vs SET)
- ❌ Harder to explain
- ❌ Created false "discovery" of asymmetry

**Structure**:
```
GET: [ID] [5800] [400] [\r]
         ^^^^^^  ^^^^^
       "prefix"  feature (3 chars)

SET: [ID] [5b00] [40] [0075] [\r]
         ^^^^^^  ^^^^  ^^^^^^
       "prefix"  feat  value (4 chars)
                (2 ch)
```

**What we thought**:
- "GET uses 3-char feature codes!"
- "SET uses 2-char feature codes!"
- "This asymmetry is a critical discovery!"

**Reality**:
- We just included the first two digits of the feature code in our "prefix"
- The feature code is always 5 digits (`00400`)
- We artificially split it: `5800` (prefix) + `400` (feature) = `58` + `00400`

---

## The "GET/SET Asymmetry" Debunked

### What We Thought We Discovered

From our `PHASE4-BREAKTHROUGH.md`:
> **CRITICAL DISCOVERY**: GET commands use 3-character feature codes while SET commands use 2-character feature codes!

**Example**:
- GET brightness: Feature code `400` (3 chars)
- SET brightness: Feature code `40` (2 chars)

### What's Actually Happening

The feature code is **always 5 characters**: `00400`

**GET command**: `58` + `00400` = `5800400`
- We parsed this as: prefix `5800` + feature `400`
- msigd parsed this as: prefix `58` + feature `00400`

**SET command**: `5b` + `00400` + `0075` = `5b0040000075`
- We parsed this as: prefix `5b00` + feature `40` + value `0075`
- msigd parsed this as: prefix `5b` + feature `00400` + value `075`

**The bytes are identical.** We just drew the boundaries differently.

---

## Why msigd's Model is Better

### 1. Consistency
```
msigd:  All features are 5 characters
Ours:   Features are 3 chars (GET) or 2 chars (SET) - confusing!
```

### 2. Simplicity
```python
# msigd approach (cleaner)
def get_value(feature):
    return send("58" + feature)  # feature is always 5 chars

def set_value(feature, value):
    return send("5b" + feature + value)  # feature is always 5 chars

# Our approach (overcomplicated)
def get_value(feature):
    return send("5800" + feature)  # feature is 3 chars

def set_value(feature, value):
    set_feature = feature[:-1]  # Strip last char! Why?
    return send("5b00" + set_feature + value)  # feature is 2 chars
```

### 3. No False Discoveries
msigd's model doesn't create the illusion of GET/SET asymmetry.

---

## Response Differences: Are These Real?

### Our Response Parsing

**GET Response**:
```python
if response.startswith('5b00'):
    # Expected: "5b00400064\r" for brightness 64%
```

**SET Response**:
```python
if response.startswith('5600+'):  # Success
if response.startswith('5600-'):  # Error
```

### msigd Response Parsing

```cpp
// Expects command echo in response
if (ret.substr(0, cmd.size()) == std::string("5b") + setting.m_cmd)
{
    s = ret.substr(cmd.size());  // Extract value
    return 0;
}
```

**msigd expects**: Response echoes the command prefix + feature

**Question**: Do we actually get `5600+` / `5600-` responses, or did we misinterpret?

Let me check our test logs...

---

## Actual Protocol (Corrected Understanding)

### Command Format (Universal)

**Structure**: `[Report ID] [Cmd] [Feature] [Value?] [\r]`

Where:
- **Report ID**: `0x01` (1 byte)
- **Cmd**: `58` (GET) or `5b` (SET) (2 ASCII bytes)
- **Feature**: 5-digit feature code (5 ASCII bytes)
- **Value**: 3-digit value for SET commands (3 ASCII bytes, optional)
- **Terminator**: `\r` (1 byte)

**Examples**:
```
GET brightness:  01 35 38 30 30 34 30 30 0D
                 [  5  8  0  0  4  0  0  ]
                 ID CMD   FEATURE-CODE    CR

SET brightness:  01 35 62 30 30 34 30 30 30 37 35 0D
                 [  5  b  0  0  4  0  0  0  7  5  ]
                 ID CMD   FEATURE-CODE    VALUE   CR
```

### Response Format

**TODO**: Verify actual response format from our test logs!

Do we actually get:
1. `5600+` / `5600-` (our claim), or
2. Command echo `5b00400...` (msigd's expectation)?

---

## Recommendations

### 1. Adopt msigd's Mental Model

**Change our code to**:
```python
class MonitorController:
    FEATURE_BRIGHTNESS = "00400"
    FEATURE_CONTRAST = "00410"
    FEATURE_KVM_MODE = "00200"  # Not "200"!

    def get_value(self, feature):
        """Get value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400")
        """
        cmd = f"58{feature}"
        # ...

    def set_value(self, feature, value):
        """Set value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400")
            value: 3-digit value (e.g., "075" or "100")
        """
        value_str = f"{int(value):03d}"  # 3 digits, not 4!
        cmd = f"5b{feature}{value_str}"
        # ...
```

### 2. Update Documentation

**Remove claims of**:
- ❌ "GET/SET feature code asymmetry"
- ❌ "GET uses 3-char codes, SET uses 2-char codes"
- ❌ "4-digit values required"

**Replace with**:
- ✅ "Feature codes are always 5 characters"
- ✅ "Values are 3 digits (0-999 range)"
- ✅ "Command format: [58/5b] + [5-char feature] + [3-char value?]"

### 3. Validate Response Format

**Test actual monitor responses**:
```python
# Do we actually get explicit success/error codes?
response = set_brightness(75)
print(f"Response: {response.hex()}")

# Or does monitor echo the command?
# Expected (msigd model): "5b00400075\r" or similar
# Expected (our claim): "5600+\r" or "5600-\r"
```

---

## Conclusion

**You were right** - the protocols are identical on the wire. We just segmented the bytes differently, creating the false impression of:
1. Different protocol variants
2. GET/SET asymmetry
3. Novel discoveries

**msigd's model is cleaner**:
- Consistent 5-character feature codes
- No artificial asymmetry
- Simpler to understand and implement

**Our actual contributions**:
- ✅ KVM control feature codes (if not in msigd)
- ✅ OLED protection feature codes
- ✅ 500ms post-SET timing requirement (if validated)
- ✅ MPG 491CQP validation
- ✅ Comprehensive testing (34 features validated)

**Not our contributions**:
- ❌ "GET/SET asymmetry" (artifact of our parsing)
- ❌ "New protocol variant" (same protocol, different mental model)

---

**Action Items**:
1. Refactor code to use 5-character feature codes
2. Update all documentation to remove asymmetry claims
3. Verify actual response format (test logs)
4. Adopt msigd's cleaner mental model
5. Credit msigd for the correct protocol understanding

**Document Version**: 1.0
**Last Updated**: 2025-12-06
**Status**: Humbling realization - we overcomplicated it!
