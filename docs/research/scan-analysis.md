# Scan Analysis - MSI MPG 491CQP Feature Codes

**Scan Date:** December 2024  
**Range:** 0x000-0xFFF (4096 codes)  
**Timeout:** 100ms per code

## Statistics

- Total codes scanned: 4096
- Responding codes: **84** (2%)
- Error/timeout codes: ~4010
- Skipped dangerous: 2 (0x40A, 0x960)

## NEW CODES (not in our registry)

### System Info (0x1xx)

| Code | Payload | Decoded | Notes |
|------|---------|---------|-------|
| 0x100 | `30 30 31` | 1 | Power status (1=on) |
| 0x110 | `30 30 30` | 0 | Unknown |
| 0x130 | `46 41 38 54...` | "FA8T034100037" | **Serial number** ✅ CONFIRMED |
| 0x131 | `46 41 38 54... d5` | Serial + 0xD5 | Serial with checksum (see below) |
| 0x1B0 | `30 30 3f` | 15 | Unknown |

#### Serial Number Checksum Analysis

**0x131** returns the serial number with an appended checksum byte:

- Serial: `FA8T034100037`
- Checksum: `0xD5` (213 decimal)
- Algorithm: **Sum of ASCII bytes mod 256**

  ```text
  F(70) + A(65) + 8(56) + T(84) + 0(48) + 3(51) + 4(52) + 1(49) + 
  0(48) + 0(48) + 0(48) + 3(51) + 7(55) = 725
  725 mod 256 = 213 = 0xD5 ✅
  ```

**Open Question:** The physical label shows `Chk: G3p` next to the serial. The relationship
between "G3p" and 0xD5 is unclear - it may use a different encoding or algorithm:

- Not base36/base62 encoding of 213
- Not XOR checksum (that would be 0x59 = 89)
- Possibly a proprietary human-readable checksum format

### Display Settings (0x2xx)

| Code | Payload | Decoded | Notes |
|------|---------|---------|-------|
| 0x261 | `30 30 30` | 0 | Unknown (near HDMI audio 0x260) |
| 0x262 | `30 30 6c` | 108 | Unknown |
| 0x263 | `30 30 30` | 0 | Unknown |

### Image Controls (0x4xx)

| Code | Payload | Decoded | Notes |
|------|---------|---------|-------|
| 0x415 | `30 30 31` | 1 | Unknown (near contrast 0x410) |
| 0x434 | `62 62 62` | "bbb" / RGB? | Unknown (near RGB 0x431-433) |
| 0x490 | `30 30 31` | 1 | Unknown |

### Input/Source (0x6xx)

| Code | Payload | Decoded | Notes |
|------|---------|---------|-------|
| 0x610 | `30 30 30` | 0 | Unknown (near input source 0x600) |
| 0x612 | `30 30 30` | 0 | Unknown |

### PIP/PBP (0x8xx)

| Code | Payload | Decoded | Notes |
|------|---------|---------|-------|
| 0x800 | `30 30 31` | 1 | Unknown (near PIP mode 0x810) |

### KVM/USB (0xBxx)

| Code | Payload | Decoded | Notes |
|------|---------|---------|-------|
| 0xB10 | `30 30 31` | 1 | Unknown (near KVM enable 0xB00) |
| 0xB11 | `30 30 31` | 1 | Unknown |
| 0xB21 | `30 30 30` | 0 | Unknown (near USB hub 0xB20) |
| 0xB22 | `30 30 30` | 0 | Unknown |
| 0xB23 | `30 30 33` | 3 | Unknown |
| 0xB30 | `30 30 30` | 0 | Unknown |
| 0xB61 | `30 30 30` | 0 | Unknown (near type-c settings) |
| 0xB71 | `30 30 30` | 0 | Unknown |

## CODES IN REGISTRY BUT NO RESPONSE

These are model-specific features not present on the MPG 491CQP:

- **Gaming:** 0x2C0, 0x2D0, 0x2F0 (other MSI gaming monitors)
- **Image:** 0x3F0, 0x4F0 (other models)
- **Input:** 0x650, 0x660, 0x6E0, 0x6F0 (other models)
- **PIP:** 0x870, 0x8B0, 0x8C0 (other models)
- **KVM:** 0x8E1, 0x8E2, 0x8E3 (other models)
- **RGB/Lighting:** 0xA00, 0xC00, 0xD00, 0xE00, 0xF00 (no RGB on this model)

## DANGEROUS CODES

| Code | Effect | Recovery |
|------|--------|----------|
| 0x40A | Device stops responding | Monitor power cycle |
| 0x960 | USB disconnect | Reconnect USB cable |

## Notable Findings

### String Responses

1. **0x130/0x131** - Serial number: `FA8T034100037`
2. **0x1F0** - Panel model: `SDC QMC490EE01_D01` (Samsung panel)
3. **0x150** - UART version: `V59`

### OptixScope Investigation - CONCLUSIVE

**OptixScope is NOT accessible via USB HID protocol.**

Three scans were performed:

1. Factory reset (OptixScope off)
2. OptixScope enabled (medium size)
3. OptixScope enabled (large size)

**Result:** All three scans are identical. No feature code changes when OptixScope
is toggled or resized. This confirms:

- OptixScope has no readable GET state in 0x000-0xFFF
- Size changes are not reflected in any code
- The feature is likely handled entirely by the display controller firmware
- May only be accessible via DDC/CI or OSD-internal registers

**Status:** Cannot be controlled via this tool. Feature is OSD-only.

### RGB/Lighting

Codes 0xA00-0xF00 (RGB lighting) did not respond.  
**Reason:** MSI MPG 491CQP does not have RGB lighting - this is a feature on other MSI monitors.

## All Responding Codes (84 total)

```text
0x100, 0x110, 0x120, 0x130, 0x131, 0x140, 0x150, 0x160, 0x170, 0x190,
0x1B0, 0x1C0, 0x1F0, 0x200, 0x210, 0x220, 0x230, 0x240, 0x250, 0x251,
0x260, 0x261, 0x262, 0x263, 0x270, 0x271, 0x280, 0x290, 0x2A0, 0x2B0,
0x300, 0x310, 0x340, 0x400, 0x410, 0x415, 0x420, 0x430, 0x431, 0x432,
0x433, 0x434, 0x490, 0x4A0, 0x500, 0x510, 0x600, 0x610, 0x611, 0x612,
0x620, 0x630, 0x640, 0x6D0, 0x800, 0x810, 0x820, 0x830, 0x850, 0x860,
0x880, 0x8A0, 0x8E0, 0x8F0, 0x900, 0x910, 0x920, 0x930, 0xB00, 0xB10,
0xB11, 0xB20, 0xB21, 0xB22, 0xB23, 0xB30, 0xB50, 0xB51, 0xB60, 0xB61,
0xB70, 0xB71, 0xB90
```
