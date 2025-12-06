# Special Characters in Feature Codes - CORRECTED

**Date**: 2025-12-06
**Status**: Correcting my earlier misunderstanding

---

## The Truth: They're Just ASCII Characters

**I was wrong about hex encoding.** The special characters (`:`, `;`, `<`, `=`, `>`) are **literal ASCII characters** used in feature code strings.

### What msigd Actually Does

```cpp
// Feature code with special character
setting.m_cmd = "008>0";  // Literal string

// Command construction
std::string cmd = "5b" + setting.m_cmd + value;
// Result: "5b008>0075" - sent as-is, no conversion!

// Sent over USB as ASCII bytes:
35 62 30 30 38 3e 30 30 37 35
5  b  0  0  8  >  0  0  7  5
```

**No hex conversion happens.** The `>` character (ASCII 0x3E) is sent literally.

---

## Why Use `:;<=>` Instead of Letters?

**Theory 1: Avoiding Confusion**
- Letters A-F could be confused with hex values in other parts of protocol
- Using punctuation makes it clear these are identifiers, not hex

**Theory 2: Character Set Constraint**
- Maybe the monitor's firmware only accepts certain ASCII ranges
- Characters `:` through `?` (ASCII 0x3A - 0x3F) come right after digits
- Easier to parse: "digit or these 6 special chars"

**Theory 3: Visual Distinction**
- Makes feature codes visually distinct from pure numeric codes
- `00400` vs `008>0` - immediately recognizable as different categories

**Theory 4: Extended Namespace**
- With digits 0-9, you get 100,000 possible 5-digit codes (00000-99999)
- Adding 6 more characters increases the namespace significantly
- But they didn't need millions of codes, so this seems unlikely

---

## ASCII Character Analysis

Looking at the ASCII table around digits:

```
Dec  Hex  Char  Note
48   30   '0'   Start of digits
...
57   39   '9'   End of digits
58   3A   ':'   ← First special char used
59   3B   ';'   ← Second special char
60   3C   '<'   ← Third special char
61   3D   '='   ← Fourth special char
62   3E   '>'   ← Fifth special char
63   3F   '?'   ← Not seen yet, but would be next
64   40   '@'   Not used
65   41   'A'   Start of uppercase letters
```

**Pattern**: MSI is using the 6 ASCII characters **immediately after '9'** (before 'A').

This suggests a simple parser implementation:
```c
if (c >= '0' && c <= '?') {
    // Valid feature code character
    // Covers: 0-9 : ; < = > ?
}
```

---

## Feature Code Examples

### Standard Numeric Codes
```
00100 - Power
00400 - Brightness
00410 - Contrast
00800 - Language
```

These are straightforward numeric identifiers.

### Codes with Special Characters

```
002:0 - screen_size      (: at position 3)
002;0 - night_vision     (; at position 3)
004:0 - gamma            (: at position 3)
004;0 - saturation_rgb   (; at position 3)
004;1 - saturation_cmy   (; at position 3)
004<0 - hue_rgb          (< at position 3)
004<1 - hue_cmy          (< at position 3)
004=0 - zoom             (= at position 3)
004=1 - zoom_location    (= at position 3)
006:0 - pbp_input4       (: at position 3)
006;0 - pbp_sound_source (; at position 3)
008:0 - hdmi_cec         (: at position 3)
008<0 - ambient_brightness (< at position 3)
008<2 - ambient_rgb      (< at position 3)
008<3 - ambient_brightness_custom (< at position 3)
008>0 - kvm              (> at position 3)
008=0 - sound_tune       (= at position 3)
```

**Pattern**: Special characters appear in **position 3** (4th character of the 5-char code).

---

## The Real Structure

### Hypothesis: Position-Based Encoding

```
Position: [0] [1] [2] [3] [4]
Example:   0   0   4   <   0
           │   │   │   │   │
           └───┴───┘   │   └─ Sub-feature (0-9)
               │       └───── Extended range (0-9:;<=>?)
               └───────────── Feature group (00-99)
```

**Interpretation**:
- Positions 0-1: Always "00" (category or reserved)
- Position 2: Feature group (0, 1, 2, 4, 6, 8, 9 seen)
- Position 3: Feature variant (0-9 or :;<=>?)
- Position 4: Sub-feature (0-4 seen, usually 0)

### Why Position 3 Uses Special Chars

When position 3 = digit (0-9), that gives 10 variants.
If you need MORE than 10 variants in a group, use special characters:

```
00400, 00410, 00420, 00430, ... 00490  (10 codes, digits only)
004:0, 004;0, 004<0, 004=0, 004>0      (5 more codes, special chars)
```

This extends the namespace from 10 to 16 variants per feature group!

---

## Confirmation: No Hex Conversion

Looking at actual bytes sent for KVM feature (`008>0`):

```
Command: 5b008>0001  (SET kvm to value 001)

Bytes sent:
35 62 30 30 38 3e 30 30 30 31 0d
│  │  │  │  │  │  │  │  │  │  └─ \r (CR)
│  │  │  │  │  │  │  │  │  └──── '1'
│  │  │  │  │  │  │  │  └─────── '0'
│  │  │  │  │  │  │  └────────── '0'
│  │  │  │  │  │  └───────────── '0'
│  │  │  │  │  └──────────────── '>' (ASCII 0x3E)
│  │  │  │  └─────────────────── '8'
│  │  │  └────────────────────── '0'
│  │  └───────────────────────── '0'
│  └──────────────────────────── 'b'
└─────────────────────────────── '5'
```

The `>` is sent as literal ASCII byte `0x3E`, not converted to hex `E` or `14`.

---

## Why This Makes Sense

**Simpler Implementation**:
- No hex parsing needed in monitor firmware
- Just ASCII string matching
- Feature code `"008>0"` is stored and compared as-is

**Human Readability**:
- Feature codes are somewhat readable in USB captures
- `5b008>0` is clearer than binary encodings

**Extensibility**:
- Easy to add new feature codes
- No complex encoding rules
- Just pick the next available ASCII string

---

## Corrected Feature Code Table

| Feature | Code (ASCII) | Description |
|---------|--------------|-------------|
| Brightness | `00400` | Standard numeric code |
| Contrast | `00410` | Standard numeric code |
| Screen Size | `002:0` | Uses `:` for extended range |
| Night Vision | `002;0` | Uses `;` for extended range |
| Gamma | `004:0` | Uses `:` |
| Hue RGB | `004<0` | Uses `<` |
| Zoom | `004=0` | Uses `=` |
| KVM | `008>0` | Uses `>` |
| HDMI CEC | `008:0` | Uses `:` |

---

## Conclusion

**No hex encoding.** The characters `:;<=>` are just part of MSI's feature code alphabet.

They chose to use:
- **Base characters**: `0-9` (10 options)
- **Extended characters**: `:;<=>?` (6 more options)
- **Total**: 16 possible values per position

This gives them a larger namespace without using letters A-F, probably to avoid confusion with hex notation elsewhere in the protocol.

**Simple rule**: Feature codes are 5-character ASCII strings where each character can be `0-9:;<=>?`.

---

**My apologies for the hex interpretation confusion!** The actual answer is much simpler - they're just ASCII characters MSI chose for their feature code namespace.
