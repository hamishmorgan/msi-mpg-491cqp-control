# MSI MPG 491CQP - Complete Feature Code Reference

**Monitor:** MSI MPG 491CQP QD-OLED Ultra-Wide (5120x1440, 144Hz)  
**Serial:** FA8T034100037  
**Firmware:** v13  
**UART Version:** 107 (0x9B)  
**Display Controller:** V59  
**Panel Model:** SDC QMC490EE01_D01  
**USB HID VID/PID:** 0x1462 / 0x3FA4  
**Scan Date:** December 2024

---

## Summary

- **Total Responding Codes:** 83
- **Documented in Registry:** 66
- **Newly Discovered:** 17
- **Dangerous Codes (Avoid):** 2 (0x960, 0x40A)
- **Scan Range:** 0x000 - 0xFFF

---

## Protocol Format

### GET Command
```
58{code_5chars}\r  →  5b{code_5chars}{value}\r  (success)
                  →  5600-\r                     (error)
```

### SET Command  
```
5b{code_5chars}{value_3digits}\r  →  5600+\r  (success)
                                  →  5600-\r  (error)
```

---

## Complete Feature Code Table

### System Information (0x100-0x1F0)

| Code | Name | Value (Factory) | Type | Notes |
|------|------|-----------------|------|-------|
| 0x100 | POWER_STATUS | 1 | R (W?) | Power state: 1=on, 0=standby (presumed). Write untested. |
| 0x110 | UNKNOWN_110 | 0 | R/O | Unknown system code |
| 0x120 | CUR_MODE | 17 | R/O | Current picture mode (17=?) |
| 0x130 | SERIAL_NUMBER | "FA8T034100037" | R/O | ASCII serial number |
| 0x131 | SERIAL_WITH_CHK | "FA8T034100037" + 0xD5 | R/O | Serial + checksum byte (sum mod 256) |
| 0x140 | UART_VERSION | 107 (0x9B) | R/O | UART firmware version |
| 0x150 | DISPLAY_CONTROLLER | "V59" | R/O | Display controller ID |
| 0x160 | FREESYNC_STATUS | 0 | R/O | VRR status (0=inactive) |
| 0x170 | INFORMATION | 144 | R/O | System info (TODO this obviously the refresh rate!) |
| 0x190 | HDR_STATUS | 0 | R/O | HDR mode (0=SDR) |
| 0x1B0 | UNKNOWN_1B0 | 15 (0x0F) | R/O | Unknown (encoded as "00?" = 0x30 0x30 0x3F) |
| 0x1C0 | FW_VERSION | 13 | R/O | Firmware version |
| 0x1F0 | PANEL_MODEL | "SDC QMC490EE01_D01" | R/O | Panel manufacturer/model (binary+ASCII) |

### Gaming Features (0x200-0x2B0)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0x200 | GAMING_MODE | 5 | 0-5 | User/FPS/Racing/RTS/RPG/Premium Color |
| 0x210 | BLACK_EQUALIZER | 9 | 0-20 | Shadow detail enhancement |
| 0x220 | RESPONSE_TIME | 1 | 0-2 | Normal/Fast/Fastest |
| 0x230 | MOTION_BLUR_FREE | 0 | 0-1 | Backlight strobing |
| 0x240 | HDCR | 0 | 0-1 | Dynamic contrast |
| 0x250 | FPS_COUNTER | 0 | 0-1 | On-screen FPS display |
| 0x251 | FPS_COUNTER_POS | 0 | 0-3 | TL/TR/BL/BR position |
| 0x260 | GAME_TIMER | 0 | 0/3000-3004 | Off or position |
| 0x261 | GAME_TIMER_261 | 0 | ? | Timer sub-setting |
| 0x262 | GAME_TIMER_262 | 108 (0x6C) | ? | Timer sub-setting (raw byte 0x6C) |
| 0x263 | GAME_TIMER_263 | 0 | ? | Timer sub-setting |
| 0x270 | CROSSHAIR | 0 | 0-6 | Off or Style 1-6 |
| 0x271 | CROSSHAIR_COLOR | 2 | 0-2 | White/Red/Auto |
| 0x280 | ADAPTIVE_SYNC | 0 | 0-1 | VRR enable |
| 0x290 | UNKNOWN_290 | 1 | ? | Unknown gaming feature |
| 0x2A0 | ASPECT_RATIO | 0 | 0,1,2,3,6 | Auto/4:3/16:9/1:1/32:9 |
| 0x2B0 | NIGHT_VISION | 0 | 0-4 | Off/Normal/Strong/Strongest/AI |

### Professional/Display (0x300-0x340)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0x300 | PROFESSIONAL_MODE | 7 | 0-7 | User/Anti-Blue/Movie/Office/sRGB/AdobeRGB/P3/Eco |
| 0x310 | EYE_CARE | 0 | 0-1 | Blue light filter |
| 0x340 | CONTRAST_ENHANCE | 0 | 0-4 | Enhancement levels |

### Core Display Settings (0x400-0x4A0)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0x400 | BRIGHTNESS | 70 | 0-100 | Panel brightness |
| 0x410 | CONTRAST | 70 | 0-100 | Contrast ratio |
| 0x415 | UNKNOWN_415 | 1 | ? | **NEW** - Unknown display setting |
| 0x420 | SHARPNESS | 0 | 0-5 | Edge enhancement |
| 0x430 | COLOR_TEMP | 1 | 0-3 | Cool/Normal/Warm/Custom |
| 0x431 | COLOR_R | 50 | 0-100 | Red gain |
| 0x432 | COLOR_G | 50 | 0-100 | Green gain |
| 0x433 | COLOR_B | 50 | 0-100 | Blue gain |
| 0x434 | UNKNOWN_434 | "bbb" | ? | **NEW** - ASCII "bbb" (0x62 0x62 0x62) |
| 0x490 | UNKNOWN_490 | 1 | ? | **NEW** - Unknown display setting |
| 0x4A0 | DISPLAY_HDR | 0 | 0-1 | HDR processing mode |

### Input Source (0x500-0x510)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0x500 | INPUT_SOURCE | 3 | 0-3 | HDMI1/HDMI2/DP/Type-C |
| 0x510 | AUTO_SCAN | 1 | 0-1 | Auto input detection |

### PIP/PBP Configuration (0x600-0x6D0)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0x600 | PIP_PBP_MODE | 0 | 0-2 | Off/PIP/PBP |
| 0x610 | UNKNOWN_610 | 0 | ? | **NEW** - PIP/PBP related |
| 0x611 | PBP_SOURCE | 3 | 0-3 | Secondary source |
| 0x612 | UNKNOWN_612 | 0 | ? | **NEW** - PIP/PBP related |
| 0x620 | PIP_SOURCE | 0 | 0-3 | Main source |
| 0x630 | PIP_SIZE | 1 | 0-2 | Small/Medium/Large |
| 0x640 | PIP_LOCATION | 0 | 0,1,2,4 | TL/TR/BL/BR |
| 0x6D0 | AUDIO_PICTURE_MODE | 0 | 0-2 | Combined A/V preset |

### OSD & System (0x800-0x8F0)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0x800 | UNKNOWN_800 | 1 | ? | **NEW** - OSD or system setting |
| 0x810 | OSD_TRANSPARENCY | 2 | 0-5 | Menu transparency |
| 0x820 | OSD_TIMEOUT | 20 | 5,10,15,20,25,30 | Auto-hide seconds |
| 0x830 | DISPLAY_INFO | 0 | 0-1 | Info overlay toggle |
| 0x850 | AUDIO_SELECT | 1 | 0-3 | Audio source |
| 0x860 | MYSTIC_LIGHT | 1 | 0-1 | RGB enable (N/A on this model) |
| 0x880 | DEEP_SLEEP | 0 | 0-1 | Low power mode |
| 0x8A0 | HDMI_CEC | 0 | 0-1 | CEC control |
| 0x8E0 | KVM_MODE | 0 | 0-2 | Auto/Upstream/Type-C |
| 0x8F0 | UNKNOWN_8F0 | 0 | ? | **NEW** - Possibly related to KVM |

### RGB/LED Features (0x900-0x930)

| Code | Name | Value (Factory) | Notes |
|------|------|-----------------|-------|
| 0x900 | MYSTIC_LIGHT_MODE | 2 | RGB effect (N/A - no RGB on this model) |
| 0x910 | RGB_BRIGHTNESS | 3 | LED brightness (N/A) |
| 0x920 | LOCAL_DIMMING | 11 | 0/1/11 = Off/On/Custom |
| 0x930 | UNKNOWN_930 | 5 | Unknown, possibly HDR/tone mapping |

### OLED Protection (0xB00-0xB90)

| Code | Name | Value (Factory) | Range | Notes |
|------|------|-----------------|-------|-------|
| 0xB00 | PIXEL_SHIFT | 1 | 0-2 | Slow/Normal/Fast |
| 0xB10 | UNKNOWN_B10 | 1 | ? | **NEW** - OLED protection related |
| 0xB11 | UNKNOWN_B11 | 1 | ? | **NEW** - OLED protection related |
| 0xB20 | ALARM_CLOCK | 0 | Multi-value | Timer system |
| 0xB21 | ALARM_B21 | 0 | ? | Timer sub-setting |
| 0xB22 | ALARM_B22 | 0 | ? | Timer sub-setting |
| 0xB23 | ALARM_B23 | 3 | ? | Timer sub-setting |
| 0xB30 | UNKNOWN_B30 | 0 | ? | **NEW** - Unknown |
| 0xB50 | MULTI_LOGO_DETECT | 0 | 0-1 | Multi-logo detection |
| 0xB51 | MULTI_LOGO_LEVEL | 0 | 0-1 | Detection intensity |
| 0xB60 | LOGO_DETECTION | 0 | 0,1,1000-1002 | Logo burn-in protection |
| 0xB61 | LOGO_B61 | 0 | ? | Logo sub-setting |
| 0xB70 | BOUNDARY_DETECT | 0 | 0,1,1000-1002 | Letterbox detection |
| 0xB71 | BOUNDARY_B71 | 0 | ? | Boundary sub-setting |
| 0xB90 | TASKBAR_DETECT | 0 | 0-1 | Windows taskbar protection |

---

## Dangerous Codes - DO NOT ACCESS

| Code | Effect |
|------|--------|
| 0x960 | Causes USB disconnect, requires monitor power cycle |
| 0x40A | Causes device to stop responding, requires reboot |
| 0x8B0 | Timeout - may be dangerous |
| 0x8C0 | Timeout - may be dangerous |

---

## Registry Codes NOT RESPONDING on MPG 491CQP

These codes are in the feature registry but return errors on this model:

| Code | Registry Name | Result | Notes |
|------|---------------|--------|-------|
| 0x650 | PBP_SPLIT | Error 5600- | PBP split ratio - may require PBP active |
| 0x6E0 | UNKNOWN_6E | Error 5600- | Originally from Windows capture |
| 0x8B0 | HDMI_21_FEATURES | Timeout | May be dangerous - avoid |
| 0x8C0 | TYPEC_PD_CHARGE | Timeout | May be dangerous - avoid |
| 0x8E1 | HDMI1_KVM | Error 5600- | Per-input KVM routing |
| 0x8E2 | HDMI2_KVM | Error 5600- | Per-input KVM routing |
| 0x8E3 | DP_KVM | Error 5600- | Per-input KVM routing |

**Note:** These codes may work on other MSI monitor models or require specific conditions.

---

## Code Ranges Not Responding (0x000-0xFFF)

These ranges returned error responses (`5600-`):

- 0x000-0x0FF: All error (256 codes)
- 0x180, 0x1A0, 0x1D0, 0x1E0: Error
- 0x2C0-0x2FF: Error (except documented)
- 0x350-0x3FF: Error
- 0x440-0x48F: Error
- 0x4B0-0x4FF: Error
- 0x520-0x5FF: Error
- 0x650-0x6CF, 0x6E0-0x7FF: Error
- 0x840, 0x870, 0x890, 0x8B0-0x8DF: Error
- 0x940-0x9FF: Error
- 0xA00-0xAFF: Error
- 0xB40, 0xB80, 0xBA0-0xBFF: Error
- 0xC00-0xFFF: Error

---

## Unknown/Undocumented Codes (17 total)

Codes that respond but purpose is unknown:

| Code | Value | Notes |
|------|-------|-------|
| 0x110 | 0 | System info range |
| 0x1B0 | 15 | System info range |
| 0x261-0x263 | varies | Game timer sub-features |
| 0x290 | 1 | Gaming range |
| 0x415 | 1 | Display range |
| 0x434 | "bbb" | Color calibration? |
| 0x490 | 1 | Display range |
| 0x610, 0x612 | 0 | PIP/PBP sub-features |
| 0x800 | 1 | OSD/system |
| 0x8F0 | 0 | KVM area |
| 0xB10, 0xB11 | 1 | OLED protection |
| 0xB30 | 0 | Unknown |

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

- 2024-12-12: Initial complete scan and documentation
- Based on 4 scans: initial, factory reset, OptixScope enabled, OptixScope large

