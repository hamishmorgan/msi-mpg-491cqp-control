# MSI MPG 491CQP - Complete Feature Code Reference

**Monitor:** MSI MPG 491CQP QD-OLED Ultra-Wide (5120x1440, 144Hz)  
**Serial:** FA8T034100037  
**Firmware:** v13 (FW.027)  
**UART Version:** 107 (0x9B)  
**Display Controller:** Novatek NT68400 with Faraday FOTG210 USB  
**Panel Model:** SDC QMC490EE01_D01  
**USB HID VID/PID:** 0x1462 / 0x3FA4  
**Scan Date:** December 2024

---

## ⚠️ Protocol Note

This document describes the **ASCII/UART protocol** used by this project for USB HID communication.
The monitor firmware also implements a separate **binary USB HID protocol** (DDC/CI VCP codes).
Both protocols coexist on the same USB HID interface:

| Protocol | This Project | Binary DDC/CI |
|----------|--------------|---------------|
| Format | ASCII commands | Binary HID reports |
| GET | `58{code_5chars}\r` | Report ID 0x01, cmd byte 0x01 |
| SET | `5b{code_5chars}{value}\r` | Report ID 0x02/0x03, cmd byte 0x02 |
| Feature Codes | 16-bit (5 ASCII chars) | 8-bit VCP codes |
| Error | `5600-\r` | Status byte in response |

See `docs/protocol/usb-hid-binary-protocol.md` for the binary protocol reference.

---

## Summary

| Source | Count | Notes |
|--------|-------|-------|
| Responding to GET (live scan) | 83 | Tested on actual hardware |
| In Firmware Feature Table | 107 | Extracted from 0x266C30 |
| DDC/CI VCP Codes (firmware) | 37 | Extracted from 0x2012C8 |
| Dangerous Codes (Avoid) | 2 | 0x960, 0x40A |

---

## Protocol Format

### GET Command
```
58{code_5chars}\r  →  5b{code_5chars}{value}\r  (success)
                  →  5600-\r                     (error)
```

### SET Command  
```
5b{code_5chars}{value}\r  →  5600+\r  (success)
                          →  5600-\r  (error)
```

Notes:
- Most numeric values are **zero-padded decimal** with **3 digits** (`000`–`999`)
- Values **≥ 1000** are sent as **4 digits** (`1000`–`9999`)

### Feature Code Encoding
Feature codes are 5-hex-digit values (5 nibbles, up to 0xFFFFF) encoded as 5 ASCII characters using MSI’s custom nibble encoding:
- Digits 0-9 → ASCII `0x30-0x39` ('0'-'9')
- Hex A-F → ASCII `0x3A-0x3F` (':'-'?')

Examples:
- `0x0400` → `"00400"` (Brightness)
- `0x08E0` → `"008>0"` (KVM Mode) - note `>` = 0xE
- `0x02A0` → `"002:0"` (Aspect Ratio) - note `:` = 0xA
- `0x0B00` → `"00;00"` (Pixel Shift) - note `;` = 0xB

---

## Firmware Analysis

### Hardware Architecture (from firmware binary)

| Component | Details | Status |
|-----------|---------|--------|
| Main Controller | Novatek NT68400 | ✅ Confirmed |
| USB Controller | Faraday FOTG210 (USB 2.0) | ✅ Confirmed |
| CPU | 8051 microcontroller (boot + main control) | ✅ Confirmed |
| USB Class | Billboard Device (0x11) | ✅ Confirmed |
| DDC/CI | MCCS 2.0 compatible | ✅ Confirmed |
| Model Name | "FALCON" (internal codename) | ✅ Confirmed |

### Firmware Memory Map

| Region | Address | Contents | Status |
|--------|---------|----------|--------|
| 8051 Boot Code | 0x000000-0x018EB | Main controller code | ✅ Analyzed |
| USB Descriptors | 0x027F00-0x028200 | Device/config descriptors, strings | ✅ Confirmed |
| DDC/CI Capabilities | **0x2012C8** | MCCS capability string | ✅ **Verified** |
| HID Feature Table | **0x266C30** | 107 GET command patterns | ✅ **Verified** |
| Default Value Table | **0x267040** | SET templates with defaults | ✅ **Verified** |
| EDID Profiles | 0x118000 | 36 EDID blocks | ✅ Confirmed |
| MSI Mystic Light | 0x252650 | RGB control strings | ✅ Confirmed |
| OLED Panel Strings | 0x230000+ | Panel protection messages | ✅ Extracted |

### DDC/CI Capabilities (from firmware)

```
(prot(monitor)type(lcd)model(FALCON)cmds(01 02 03 07 0C 4E F3 E3)
vcp(02 04 05 06 08 0B 0C 0E 10 12 14(01 04 05 06 07 08 0A 0B) 16 18 1A 1E 20 30 3E 
    6C 6E 70 AC AE B6 C0 C6 C8 C9 CA CC(00 02 03 04 05 08 09 0A 0D) D6(01 04) 
    DC(00 01 02 03 04) DF 60(01 03) 62 8D FF)
mswhql(1)mccs_ver(2.0)asset_eep(32)mpu_ver(01))
```

### DDC/CI VCP Codes (with enum values)

| VCP Code | MCCS Name | Valid Values |
|----------|-----------|--------------|
| 0x14 | Color Preset | 1, 4, 5, 6, 7, 8, 10, 11 |
| 0x60 | Input Select | 1, 3 |
| 0xCC | OSD Language | 0, 2, 3, 4, 5, 8, 9, 10, 13 |
| 0xD6 | Power Mode | 1, 4 |
| 0xDC | Display Mode | 0, 1, 2, 3, 4 |

---

## Complete Feature Code Table

### System Information (0x100-0x1F0)

| Code | Name | Value (Factory) | Type | FW Default | Notes |
|------|------|-----------------|------|------------|-------|
| 0x100 | POWER_STATUS | 1 | R (W?) | 00 | Power state: 1=on, 0=standby |
| 0x110 | UNKNOWN_110 | 0 | R/O | 00 | Unknown system code |
| 0x120 | CUR_MODE | 17 | R/O | - | Current picture mode |
| 0x130 | SERIAL_NUMBER | "FA8T034100037" | R/O | - | ASCII serial number |
| 0x131 | SERIAL_WITH_CHK | "FA8T034100037" + 0xD5 | R/O | - | Serial + checksum byte |
| 0x140 | UART_VERSION | 107 (0x9B) | R/O | - | UART firmware version |
| 0x150 | DISPLAY_CONTROLLER | "V59" | R/O | - | Display controller ID |
| 0x160 | FREESYNC_STATUS | 0 | R/O | - | VRR status (0=inactive) |
| 0x170 | INFORMATION | 144 | R/O | - | System info (refresh rate) |
| 0x180 | UNKNOWN_180 | ? | ? | - | **FW** - In firmware, not tested |
| 0x190 | HDR_STATUS | 0 | R/O | - | HDR mode (0=SDR) |
| 0x1B0 | UNKNOWN_1B0 | 15 (0x0F) | R/O | - | Unknown (encoded as 0x3F) |
| 0x1C0 | FW_VERSION | 13 | R/O | - | Firmware version |
| 0x1F0 | PANEL_MODEL | "SDC QMC490EE01_D01" | R/O | - | Panel manufacturer/model |

### Gaming Features (0x200-0x2B0)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x200 | GAMING_MODE | 5 | 0-5 | 00 | User/FPS/Racing/RTS/RPG/Premium Color |
| 0x210 | BLACK_EQUALIZER | 9 | 0-20 | 0 | Shadow detail (len=1 in FW) |
| 0x220 | RESPONSE_TIME | 1 | 0-2 | 00 | Normal/Fast/Fastest |
| 0x230 | MOTION_BLUR_FREE | 0 | 0-1 | 00 | Backlight strobing |
| 0x240 | HDCR | 0 | 0-1 | 00 | Dynamic contrast |
| 0x250 | FPS_COUNTER | 0 | 0-1 | 00 | On-screen FPS display |
| 0x251 | FPS_COUNTER_POS | 0 | 0-3 | 00 | TL/TR/BL/BR position |
| 0x260 | GAME_TIMER | 0 | 0/3000-3004 | 00 | Off or position |
| 0x261 | GAME_TIMER_261 | 0 | ? | 00 | Timer sub-setting |
| 0x262 | GAME_TIMER_262 | 108 (0x6C) | ? | - | Timer sub-setting |
| 0x263 | GAME_TIMER_263 | 0 | ? | 00 | Timer sub-setting |
| 0x270 | CROSSHAIR | 0 | 0-6 | 00 | Off or Style 1-6 |
| 0x271 | CROSSHAIR_COLOR | 2 | 0-2 | 00 | White/Red/Auto |
| 0x280 | ADAPTIVE_SYNC | 0 | 0-1 | 00 | VRR enable |
| 0x290 | UNKNOWN_290 | 1 | ? | 00 | Unknown gaming feature |
| 0x2A0 | ASPECT_RATIO | 0 | 0,1,2,3,6 | 00 | Auto/4:3/16:9/1:1/32:9 |
| 0x2B0 | NIGHT_VISION | 0 | 0-4 | 00 | Off/Normal/Strong/Strongest/AI |

### Professional/Display (0x300-0x350)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x300 | PROFESSIONAL_MODE | 7 | 0-7 | 00 | User/Anti-Blue/Movie/Office/sRGB/AdobeRGB/P3/Eco |
| 0x310 | EYE_CARE | 0 | 0-1 | 00 | Blue light filter |
| 0x340 | CONTRAST_ENHANCE | 0 | 0-4 | 00 | Enhancement levels |
| 0x350 | UNKNOWN_350 | ? | ? | 00 | **FW** - In firmware |

### Core Display Settings (0x400-0x4F0)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x400 | BRIGHTNESS | 70 | 0-100 | - | Panel brightness |
| 0x404 | UNKNOWN_404 | ? | ? | - | **FW** - In firmware |
| 0x40A | **DANGEROUS** | - | - | - | ⚠️ Causes device hang |
| 0x410 | CONTRAST | 70 | 0-100 | - | Contrast ratio |
| 0x414 | UNKNOWN_414 | ? | ? | - | **FW** - In firmware |
| 0x415 | UNKNOWN_415 | 1 | ? | - | Unknown display setting |
| 0x416 | UNKNOWN_416 | ? | ? | - | **FW** - In firmware |
| 0x420 | SHARPNESS | 0 | 0-5 | - | Edge enhancement |
| 0x430 | COLOR_TEMP | 1 | 0-3 | 00 | Cool/Normal/Warm/Custom |
| 0x431 | COLOR_R | 50 | 0-100 | - | Red gain |
| 0x432 | COLOR_G | 50 | 0-100 | - | Green gain |
| 0x433 | COLOR_B | 50 | 0-100 | - | Blue gain |
| 0x434 | UNKNOWN_434 | "bbb" | ? | - | ASCII "bbb" (0x62 0x62 0x62) |
| 0x435 | UNKNOWN_435 | ? | ? | - | **FW** - In firmware |
| 0x460 | UNKNOWN_460 | ? | ? | - | **FW** - In firmware |
| 0x480 | UNKNOWN_480 | ? | ? | 00 | **FW** - In firmware |
| 0x490 | UNKNOWN_490 | 1 | ? | 00 | Unknown display setting |
| 0x4A0 | DISPLAY_HDR | 0 | 0-1 | 00 | HDR processing mode |
| 0x4B0 | UNKNOWN_4B0 | ? | ? | - | **FW** - In firmware |
| 0x4B1 | UNKNOWN_4B1 | ? | ? | - | **FW** - In firmware |
| 0x4C0 | UNKNOWN_4C0 | ? | ? | - | **FW** - In firmware |
| 0x4C1 | UNKNOWN_4C1 | ? | ? | - | **FW** - In firmware |
| 0x4D0 | UNKNOWN_4D0 | ? | ? | 00 | **FW** - In firmware |
| 0x4D1 | UNKNOWN_4D1 | ? | ? | 00 | **FW** - In firmware |
| 0x4E0 | UNKNOWN_4E0 | ? | ? | 00 | **FW** - In firmware |

### Input Source (0x500-0x510)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x500 | INPUT_SOURCE | 3 | 0-3 | 00 | HDMI1/HDMI2/DP/Type-C |
| 0x510 | AUTO_SCAN | 1 | 0-1 | 00 | Auto input detection |

### PIP/PBP Configuration (0x600-0x6D0)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x600 | PIP_PBP_MODE | 0 | 0-2 | 00 | Off/PIP/PBP |
| 0x610 | UNKNOWN_610 | 0 | ? | 00 | PIP/PBP related |
| 0x611 | PBP_SOURCE | 3 | 0-3 | 00 | Secondary source |
| 0x612 | UNKNOWN_612 | 0 | ? | 000 | PIP/PBP (len=3 in FW) |
| 0x620 | PIP_SOURCE | 0 | 0-3 | 00 | Main source |
| 0x630 | PIP_SIZE | 1 | 0-2 | 00 | Small/Medium/Large |
| 0x640 | PIP_LOCATION | 0 | 0,1,2,4 | 00 | TL/TR/BL/BR |
| 0x6D0 | AUDIO_PICTURE_MODE | 0 | 0-2 | 00 | Combined A/V preset |

### Unknown (0x700)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x740 | UNKNOWN_740 | ? | ? | - | **FW** - In firmware |

### OSD & System (0x800-0x8F0)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x800 | UNKNOWN_800 | 1 | ? | 00 | OSD or system setting |
| 0x810 | OSD_TRANSPARENCY | 2 | 0-5 | 00 | Menu transparency |
| 0x820 | OSD_TIMEOUT | 20 | 5,10,15,20,25,30 | 0 | Auto-hide seconds (len=1) |
| 0x830 | DISPLAY_INFO | 0 | 0-1 | 00 | Info overlay toggle |
| 0x850 | AUDIO_SELECT | 1 | 0-3 | 00 | Audio source |
| 0x860 | MYSTIC_LIGHT | 1 | 0-1 | 00 | RGB enable (N/A on this model) |
| 0x870 | UNKNOWN_870 | ? | ? | 00 | **FW** - In firmware |
| 0x880 | DEEP_SLEEP | 0 | 0-1 | 00 | Low power mode |
| 0x890 | UNKNOWN_890 | ? | ? | 00 | **FW** - In firmware |
| 0x8A0 | HDMI_CEC | 0 | 0-1 | 00 | CEC control |
| 0x8B0 | HDMI_21_FEATURES | - | - | 00 | **FW** - May timeout on device |
| 0x8C0 | TYPEC_PD_CHARGE | - | - | 00 | **FW** - May timeout on device |
| 0x8C1 | UNKNOWN_8C1 | ? | ? | 00 | **FW** - In firmware |
| 0x8C2 | UNKNOWN_8C2 | ? | ? | 00 | **FW** - In firmware |
| 0x8C3 | UNKNOWN_8C3 | ? | ? | - | **FW** - In firmware |
| 0x8D0 | UNKNOWN_8D0 | ? | ? | 00 | **FW** - In firmware |
| 0x8E0 | KVM_MODE | 0 | 0-2 | 00 | Auto/Upstream/Type-C |
| 0x8F0 | UNKNOWN_8F0 | 0 | ? | 00 | Possibly related to KVM |

### RGB/LED Features (0x900-0x970)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0x900 | MYSTIC_LIGHT_MODE | 2 | ? | 0 | RGB effect (len=1 in FW) |
| 0x910 | RGB_BRIGHTNESS | 3 | ? | 0 | LED brightness (len=1) |
| 0x920 | LOCAL_DIMMING | 11 | 0/1/11 | 0 | Off/On/Custom (len=1) |
| 0x930 | UNKNOWN_930 | 5 | ? | 0 | Unknown (len=1) |
| 0x940 | UNKNOWN_940 | ? | ? | 00 | **FW** - In firmware |
| 0x950 | UNKNOWN_950 | ? | ? | 00 | **FW** - In firmware |
| 0x960 | **DANGEROUS** | - | - | 00 | ⚠️ Causes USB disconnect |
| 0x970 | UNKNOWN_970 | ? | ? | 00 | **FW** - In firmware |

### OLED Protection (0xB00-0xB90)

| Code | Name | Value (Factory) | Range | FW Default | Notes |
|------|------|-----------------|-------|------------|-------|
| 0xB00 | PIXEL_SHIFT | 1 | 0-2 | 00 | Slow/Normal/Fast |
| 0xB10 | UNKNOWN_B10 | 1 | ? | 00 | OLED protection related |
| 0xB11 | UNKNOWN_B11 | 1 | ? | 00 | OLED protection related |
| 0xB20 | ALARM_CLOCK | 0 | Multi-value | 00 | Timer system |
| 0xB21 | ALARM_B21 | 0 | ? | 00 | Timer sub-setting |
| 0xB22 | ALARM_B22 | 0 | ? | 00 | Timer sub-setting |
| 0xB23 | ALARM_B23 | 3 | ? | 00 | Timer sub-setting |
| 0xB30 | UNKNOWN_B30 | 0 | ? | 00 | Unknown |
| 0xB40 | UNKNOWN_B40 | ? | ? | 0 | **FW** - In firmware (len=1) |
| 0xB50 | MULTI_LOGO_DETECT | 0 | 0-1 | - | Multi-logo detection (not in FW) |
| 0xB51 | MULTI_LOGO_LEVEL | 0 | 0-1 | - | Detection intensity (not in FW) |
| 0xB60 | LOGO_DETECTION | 0 | 0,1,1000-1002 | - | Logo burn-in protection (not in FW) |
| 0xB61 | LOGO_B61 | 0 | ? | - | Logo sub-setting (not in FW) |
| 0xB70 | BOUNDARY_DETECT | 0 | 0,1,1000-1002 | - | Letterbox detection (not in FW) |
| 0xB71 | BOUNDARY_B71 | 0 | ? | - | Boundary sub-setting (not in FW) |
| 0xB90 | TASKBAR_DETECT | 0 | 0-1 | - | Windows taskbar protection (not in FW) |

---

## Firmware vs Live Device Comparison

| Category | Firmware Table | Live Scan | Notes |
|----------|----------------|-----------|-------|
| Total Codes | 107 | 83 | 30 unique to firmware |
| OLED Protection | 0xB00-0xB40 | 0xB00-0xB90 | Some codes work live but not in FW |
| Display Settings | 0x4xx range | 0x4xx range | FW has more undocumented codes |
| Timeout Codes | Present in FW | 0x8B0, 0x8C0 | These may be unsafe |

### Codes in Firmware but NOT Responding on Device

These codes are in the firmware feature table but were not tested or don't respond:

| Code | FW Default | Notes |
|------|------------|-------|
| 0x180 | - | System info range |
| 0x350 | 00 | Professional range |
| 0x404, 0x414, 0x416, 0x435 | - | Display calibration? |
| 0x460, 0x480, 0x4B0-0x4E0 | varies | Extended display settings |
| 0x740 | - | Unknown category |
| 0x870, 0x890 | 00 | OSD/system |
| 0x8C1, 0x8C2, 0x8C3, 0x8D0 | 00 | USB-C/charging? |
| 0x940, 0x950, 0x970 | 00 | RGB/LED extended |
| 0xB40 | 0 | OLED protection |

### Codes Responding on Device but NOT in Firmware Table

These work on the actual device but aren't in the firmware GET command table:

| Code | Notes |
|------|-------|
| 0xB50, 0xB51 | Multi-logo detection |
| 0xB60, 0xB61 | Logo detection |
| 0xB70, 0xB71 | Boundary detection |
| 0xB90 | Taskbar detection |

---

## Dangerous Codes - DO NOT ACCESS

| Code | Effect | In Firmware |
|------|--------|-------------|
| 0x960 | Causes USB disconnect, requires monitor power cycle | Yes |
| 0x40A | Causes device to stop responding, requires reboot | Yes |
| 0x8B0 | Timeout - may be dangerous | Yes (default: 00) |
| 0x8C0 | Timeout - may be dangerous | Yes (default: 00) |

---

## Value Length Type Inference (from Firmware)

The firmware default values indicate likely types:

| Length | Count | Likely Type | Examples |
|--------|-------|-------------|----------|
| 1 digit | 9 | Boolean or small enum (0-9) | 0x210, 0x820, 0x900-0x930, 0xB40 |
| 2 digits | 91 | Numeric 0-99 or enum | Most settings |
| 3 digits | 1 | Numeric 0-100 or 0-255 | 0x612 |
| Variable | 6 | String or special format | Serial, controller ID, etc. |

---

## Special Value Encodings

### BCD-ASCII Extended Bytes
Some responses include raw bytes > 0x39:
- 0x140: Returns `30 30 9b` → Value 107 (0x00 0x00 0x6B)
- 0x262: Returns `30 30 6c` → Value 108 (raw byte, not ASCII)

### String Values
Some codes return ASCII strings:
- 0x130/0x131: Serial number "FA8T034100037"
- 0x150: Controller "V59"
- 0x1F0: Panel model with binary prefix

### Checksum (0x131)
Serial number checksum = sum of ASCII bytes mod 256:
- 'F'(70) + 'A'(65) + '8'(56) + 'T'(84) + '0'(48) + '3'(51) + '4'(52) + '1'(49) + '0'(48) + '0'(48) + '0'(48) + '3'(51) + '7'(55) = 725
- 725 mod 256 = 213 = 0xD5 ✓

---

## Model-Specific Notes (MPG 491CQP)

1. **No RGB LEDs**: Codes 0x860, 0x900, 0x910 exist but have no visible effect
2. **OptixScope**: Feature exists in OSD but code NOT FOUND via USB HID GET commands
3. **QD-OLED Panel**: All OLED protection codes (0xB00-0xB90) are functional
4. **32:9 Aspect Ratio**: Supported via 0x2A0 value 6

---

## Version History

- 2024-12-13: Verified DDC/CI capability string, feature tables at claimed addresses
- 2024-12-13: Added protocol clarification (ASCII vs binary), created `usb-hid-binary-protocol.md`
- 2024-12-12: Added firmware analysis (FW.027), cross-referenced with live scan
- 2024-12-12: Initial complete scan and documentation
- Based on firmware extraction + 4 live scans

