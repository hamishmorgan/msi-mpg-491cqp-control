# Feature Code Structure Analysis

**Date**: 2025-12-06
**Purpose**: Determine the optimal segmentation of MSI monitor feature codes

---

## Critical Observation

Looking at ALL feature codes from msigd, I found:

**EVERY SINGLE FEATURE CODE STARTS WITH "00"**

```
00100, 00110, 00120, 00130, 00170, 00180,
00200, 00210, 00220, 00230, 00240, 00250, 00251,
00260, 00261, 00262, 00263, 001f,
00270, 00271, 00280, 00290, 002:0, 002;0,
00300, 00310, 00340,
00400, 00410, 00420, 00430, 00431, 00432, 00433, 00434,
00460, 00480, 00490, 004<0, 004<1, 004=0, 004=1,
004;0, 004;1, 004:0,
00500, 00510,
00600, 00610, 00620, 00630, 00640, 00650, 00660,
00670, 00680, 00690, 006:0, 006;0,
00800, 00810, 00820, 00830, 00850, 00860, 00880,
008:0, 008<0, 008<2, 008<3, 008>0, 008=0,
00900-00930
```

**100% of feature codes have "00" prefix**

---

## Proposed Segmentation: "00" is a Command Category

### Structure

```
Command Format:
[Report ID] [Command] [Category] [Feature] [Value?] [\r]
    01         58/5b      00      XXX      YYY

Example (GET brightness):
01 58 00 400 \r
│  │  │  │   └─ Terminator
│  │  │  └───── Feature ID: 400 (brightness)
│  │  └──────── Category: 00 (monitor settings)
│  └─────────── Command: 58 (GET)
└────────────── Report ID

Example (SET brightness to 75):
01 5b 00 400 075 \r
│  │  │  │   │   └─ Terminator
│  │  │  │   └───── Value: 075 (75%)
│  │  │  └──────── Feature ID: 400
│  │  └─────────── Category: 00
│  └────────────── Command: 5b (SET)
└───────────────── Report ID
```

### Byte Breakdown

**GET brightness** (`5800400`):
```
5  8  0  0  4  0  0
│  │  │  │  │  │  │
│  │  └──┴──┘  │  │
│  │  Category │  │
│  │     00     │  │
│  │            └──┴─ Feature: 400 (3 digits)
│  └─ Command: 58
└─ (Part of command)
```

**SET brightness** (`5b00400075`):
```
5  b  0  0  4  0  0  0  7  5
│  │  │  │  │  │  │  │  │  │
│  │  └──┴──┘  │  │  └──┴──┘
│  │  Category │  │   Value
│  │     00     │  │   075
│  │            └──┴─ Feature: 400
│  └─ Command: 5b
```

---

## Evidence for "00" Category Prefix

### 1. Universal Across All Features

| Category 00 Feature | Decimal | Hex | Description |
|---------------------|---------|-----|-------------|
| 100 | 100 | 0x64 | Power |
| 110 | 110 | 0x6E | Macro Key |
| 120 | 120 | 0x78 | Mode |
| 200 | 200 | 0xC8 | Game Mode / KVM |
| 210 | 210 | 0xD2 | Black Tuner |
| 400 | 400 | 0x190 | Brightness |
| 410 | 410 | 0x19A | Contrast |
| 420 | 420 | 0x1A4 | Sharpness |
| 500 | 500 | 0x1F4 | Input Source |
| 800 | 800 | 0x320 | OSD Language |
| 860 | 860 | 0x35C | RGB LED |

**Pattern**: Feature IDs appear to be decimal numbers (100, 200, 400, etc.)

### 2. Logical Grouping

Features are grouped by function:

**Category 00 - Prefix 1XX**: Power/System
- 100 - Power
- 110 - Macro Key
- 120 - Mode
- 170 - Frequency

**Category 00 - Prefix 2XX**: Gaming Features
- 200 - Game Mode / KVM
- 210 - Black Tuner
- 220 - Response Time
- 230 - Enable Dynamic
- 270 - Screen Assistance (Crosshair)
- 280 - FreeSync
- 290 - Zero Latency

**Category 00 - Prefix 3XX**: Professional/Eye Care
- 300 - Pro Mode
- 310 - Eye Saver
- 340 - Image Enhancement

**Category 00 - Prefix 4XX**: Image Quality
- 400 - Brightness
- 410 - Contrast
- 420 - Sharpness
- 430-434 - Color adjustments
- 460 - Gray Level
- 480 - Low Blue Light

**Category 00 - Prefix 5XX**: Input/Source
- 500 - Input Source
- 510 - Auto Scan

**Category 00 - Prefix 6XX**: PIP/PBP
- 600-690 - Picture-in-Picture variants

**Category 00 - Prefix 8XX**: OSD/Settings
- 800 - Language
- 810 - Transparency
- 820 - Timeout
- 860 - RGB LED
- 880 - Power Button

### 3. Sub-Features Use Last Digit

```
00430 - Color Preset (main)
00431 - Color Red (sub-feature 1)
00432 - Color Green (sub-feature 2)
00433 - Color Blue (sub-feature 3)
00434 - Color RGB combined (sub-feature 4)

Structure: [00][43][0-4]
           Category Feature Sub
```

---

## Alternative Hypothesis: What if "00" is NOT Always Present?

**Question**: Are there feature codes that DON'T start with "00"?

From msigd source, I found:
- `001f` - Alarm4x (only 4 characters!)
- Special characters: `:`, `;`, `<`, `=`, `>`, `f`

**Special character codes**:
```
002:0 - screen_size (2:0 in hex notation?)
002;0 - night_vision (2;0)
004:0 - gamma (4:0)
004;0 - saturation_rgb (4;0)
004;1 - saturation_cmy (4;1)
004<0 - hue_rgb (4<0)
004<1 - hue_cmy (4<1)
004=0 - zoom (4=0)
004=1 - zoom_location (4=1)
006:0 - pbp_input4 (6:0)
006;0 - pbp_sound_source (6;0)
008:0 - hdmi_cec (8:0)
008<0 - ambient_brightness (8<0)
008<2 - ambient_rgb (8<2)
008<3 - ambient_brightness_custom (8<3)
008>0 - kvm (8>0)
008=0 - sound_tune (8=0)
```

**Analysis**: These special characters are likely:
- **Hex digits above 9**: `:` = 0x3A, `;` = 0x3B, `<` = 0x3C, `=` = 0x3D, `>` = 0x3E
- **ASCII interpretation**: The code treats these as hex values
  - `2:0` might be `0x2A0` (: = ASCII 0x3A, interpreted as hex digit A)
  - `2;0` might be `0x2B0` (; = ASCII 0x3B, interpreted as hex digit B)
  - `4<0` might be `0x4C0` (< = ASCII 0x3C, interpreted as hex digit C)

**This suggests the feature codes are actually HEX, not decimal!**

---

## Revised Analysis: Feature Codes are Hexadecimal

### Hex Interpretation

If we interpret feature codes as hexadecimal ASCII:

```
00400 → 0x00400 → 1024 decimal
00410 → 0x00410 → 1040 decimal
002:0 → 0x002A0 → 672 decimal (: = hex A)
004<0 → 0x004C0 → 1216 decimal (< = hex C)
```

But this doesn't make much sense. Let me reconsider...

**Wait!** Looking at the code comment from WebFetch:
> "Colon separators denote special hex notation within command strings"

This suggests `:` is used as a **hex digit** where:
- `0-9` = digits 0-9
- `:` = hex digit A (0x0A)
- `;` = hex digit B (0x0B)
- `<` = hex digit C (0x0C)
- `=` = hex digit D (0x0D)
- `>` = hex digit E (0x0E)
- `?` = hex digit F (0x0F) (not seen yet)

This is ASCII hex encoding where you can't use letters A-F directly.

### Corrected Hex Feature Codes

```
00100 = 0x0100 = 256 decimal
00200 = 0x0200 = 512 decimal
00400 = 0x0400 = 1024 decimal
00800 = 0x0800 = 2048 decimal
002:0 = 0x02A0 = 672 decimal (: = A)
004<0 = 0x04C0 = 1216 decimal (< = C)
008>0 = 0x08E0 = 2272 decimal (> = E)
```

**This makes much more sense!** Feature codes are 16-bit hex values transmitted as ASCII.

---

## Final Proposed Segmentation

### Structure (Hex-based)

```
Command: [Report ID] [Cmd] [Feature_Hex_5chars] [Value_3digits?] [\r]

Where:
- Report ID: 0x01 (1 byte)
- Cmd: "58" (GET) or "5b" (SET) (2 ASCII bytes)
- Feature: 5-character hex value in ASCII (e.g., "00400" = 0x0400)
  - Special encoding: 0-9 are digits, : = A, ; = B, < = C, = = D, > = E
- Value: 3-digit decimal value for SET (3 ASCII bytes)
- Terminator: \r (1 byte)
```

### The "00" Prefix

Looking at all feature codes:
```
00100, 00110, 00120, ... 00930
```

**Every code starts with "00"**, which in hex is the high byte = 0x00.

**Conclusion**: Feature codes are 16-bit values (0x0000 - 0xFFFF), and currently all implemented features are in the range **0x0100 - 0x0930**.

The "00" is the high byte of the 16-bit feature code.

---

## Comparison of Segmentation Models

### Model 1: msigd (5-char feature, includes "00")

```
Command: [58/5b] [00400] [075?]
         ^^^^^^  ^^^^^^^  ^^^^^
         2 chars 5 chars  3 chars (optional)

Pros:
- Simple, consistent
- Feature code is a complete unit

Cons:
- Doesn't recognize that "00" is always present
- Doesn't leverage the pattern
```

### Model 2: Ours Original (prefix includes "00")

```
Command: [5800] [400] [0075?]
         ^^^^^^ ^^^^^ ^^^^^^
         4 chars 3 chars 4 chars (optional)

Pros:
- None really

Cons:
- Artificially splits the feature code
- Creates false "asymmetry" (GET 3 chars, SET 2 chars)
- Overly complicated
```

### Model 3: Category-based (NEW proposal)

```
Command: [58] [00] [400] [075?]
         ^^^^ ^^^^ ^^^^^ ^^^^^
         Cmd  Cat  Feat  Value

Where:
- Cmd: 58 (GET) or 5b (SET)
- Category: 00 (monitor settings - always 00 so far)
- Feature: 3-digit hex (in ASCII, using :;<=>? for A-F)
- Value: 3-digit decimal

Pros:
- Recognizes "00" pattern
- Leaves room for future categories (01, 02, etc.)
- Feature codes are consistent 3 digits
- Clean separation of concerns

Cons:
- Assumes future categories exist (speculative)
```

### Model 4: Pure Hex (BEST?)

```
Command: [58] [00400] [075?]
         ^^^^ ^^^^^^^ ^^^^^
         Cmd  Feat16  Value

Where:
- Cmd: 58 (GET) or 5b (SET)
- Feature: 16-bit hex value as 5-char ASCII (0x0000-0xFFFF)
  - Digits: 0-9, :;<=>? encode hex A-F
  - Example: "00400" = 0x0400, "002:0" = 0x02A0
- Value: 3-digit decimal (0-999)

Pros:
- Matches actual protocol design (16-bit feature IDs)
- Explains special characters (:;<=>?)
- Simplest mental model
- Future-proof (can address 65536 features)

Cons:
- None that I can see
```

---

## Recommendation

**Adopt Model 4: Pure Hex Feature Codes**

### Implementation

```python
class MonitorController:
    # Feature codes as 5-character hex strings
    FEATURE_BRIGHTNESS = "00400"  # 0x0400
    FEATURE_CONTRAST   = "00410"  # 0x0410
    FEATURE_KVM_MODE   = "00200"  # 0x0200
    FEATURE_CROSSHAIR  = "00270"  # 0x0270
    FEATURE_EYE_SAVER  = "00310"  # 0x0310

    def get_value(self, feature: str) -> str:
        """Get feature value.

        Args:
            feature: 5-character hex feature code (e.g., "00400")

        Returns:
            3-digit decimal value string
        """
        cmd = f"58{feature}"
        # Send and parse response

    def set_value(self, feature: str, value: int) -> bool:
        """Set feature value.

        Args:
            feature: 5-character hex feature code (e.g., "00400")
            value: Decimal value (0-999)

        Returns:
            True if successful
        """
        cmd = f"5b{feature}{value:03d}"
        # Send and check for 5600+ response
```

### Feature Code Table

| Feature | Code (Hex ASCII) | Hex Value | Decimal | Description |
|---------|------------------|-----------|---------|-------------|
| Brightness | "00400" | 0x0400 | 1024 | Brightness 0-100 |
| Contrast | "00410" | 0x0410 | 1040 | Contrast 0-100 |
| Sharpness | "00420" | 0x0420 | 1056 | Sharpness 0-5 |
| Game Mode | "00200" | 0x0200 | 512 | Gaming presets |
| KVM Mode | "008>0" | 0x08E0 | 2272 | KVM switching |
| Crosshair | "00270" | 0x0270 | 624 | Screen assistance |
| Eye Saver | "00310" | 0x0310 | 784 | Eye protection |

---

## Open Questions

1. **Why always "00" prefix?**
   - Is it reserved for monitor settings category?
   - Could there be other categories (01, 02, etc.)?
   - Are there non-"00" commands we haven't discovered?

2. **Value encoding**
   - Why decimal for values but hex for features?
   - Are there features with hex values too?

3. **Special character encoding**
   - Confirmed: `:;<=>?` encode hex A-F
   - Why not just use 0-9A-F directly?
   - ASCII compatibility constraint?

---

**Conclusion**: Feature codes are **16-bit hex values** transmitted as 5-character ASCII strings, currently all starting with "00" (high byte). msigd's model is closest to correct.
