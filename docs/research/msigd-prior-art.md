# msigd Prior Art Analysis

<!-- markdownlint-disable MD013 -->

**Source:** [couriersud/msigd](https://github.com/couriersud/msigd)  
**Version Analyzed:** 0.17  
**Date:** December 2025

This document catalogs all feature codes and technical information extracted
from the msigd project, which provides USB HID control for MSI gaming monitors.
Includes analysis of 23 open issues and 17 PRs.

---

## Table of Contents

1. [USB Device Identification](#usb-device-identification)
2. [Protocol Details](#protocol-details)
3. [Supported Monitor Models](#supported-monitor-models)
4. [Feature Code Reference](#feature-code-reference)
5. [LED Control](#led-control)
6. [Value Encoding](#value-encoding)
7. [Technical Notes](#technical-notes)
8. [Comparison with MPG 491CQP](#comparison-with-mpg-491cqp)
9. [Action Items](#action-items)

---

## USB Device Identification

| Property     | Value                   |
| ------------ | ----------------------- |
| Vendor ID    | `0x1462`                |
| Product ID   | `0x3fa4`                |
| Product Name | "MSI Gaming Controller" |

**Key Finding:** Our MPG 491CQP shares the same USB VID/PID as all MSI gaming
monitors but has a unique model identifier not yet documented in msigd.

---

## Protocol Details

### Feature Code Encoding (BCD-ASCII)

Feature codes are 5 ASCII characters encoding a 20-bit hex value.
Each character encodes one hex nibble by subtracting `'0'` (0x30):

| ASCII     | Hex Nibble |
| --------- | ---------- |
| `0`-`9`   | 0x0-0x9    |
| `:`       | 0xA        |
| `;`       | 0xB        |
| `<`       | 0xC        |
| `=`       | 0xD        |
| `>`       | 0xE        |
| `?`       | 0xF        |

**Decode:** `nibble = ascii_char - 0x30`  
**Encode:** `ascii_char = nibble + 0x30`

**Examples:**

- `"00400"` → 0x00400 (brightness)
- `"008>0"` → 0x008E0 (KVM)
- `"002:0"` → 0x002A0 (screen_size)

### Timing Constants

| Parameter     | Value  | Notes                                 |
| ------------- | ------ | ------------------------------------- |
| Query Delay   | 25ms   | Between queries (may not be required) |
| Wait Delay    | 250ms  | For polling/waiting operations        |
| Read Timeout  | 1000ms | USB read timeout                      |

### Command Format

**GET (Read) Commands:**

```text
Format: 58{feature_code}\r
Example: 5800400\r  (Read brightness, 0x0400)
Response: 5b{feature_code}{value}\r
```

**SET (Write) Commands:**

```text
Format: 5b{feature_code}{value}\r
Example: 5b00400075\r  (Set brightness to 75)
Response: 5600+\r  (Success)
          5600-\r  (Error)
```

### USB HID Report Format

Commands are sent with Report ID `0x01` (byte value `\x01`) prepended to the
ASCII command string, followed by carriage return (`\r`).

---

## Supported Monitor Models

### Monitor Series Enumeration

msigd defines the following monitor series with bitmask identifiers:

| Series ID      | Hex Value    | Monitor Model              |
| -------------- | ------------ | -------------------------- |
| MAG321CURV     | `0x00000001` | MAG321CURV                 |
| MAG321CQR      | `0x00000002` | MAG321CQR                  |
| MAG241C        | `0x00000004` | MAG241C                    |
| MAG241CR       | `0x00000008` | MAG241CR                   |
| MAG271CR       | `0x00000010` | MAG271CR                   |
| MAG271CQR      | `0x00000020` | MAG271CQR                  |
| MAG272         | `0x00000040` | MAG272                     |
| MAG272CQR      | `0x00000080` | MAG272CQR                  |
| MAG272QP       | `0x00000100` | MAG272QP                   |
| MAG272QR       | `0x00000200` | MAG272QR                   |
| MAG274QRFQD    | `0x00000400` | MAG274QRF-QD FW.011        |
| MAG274QRFQD16  | `0x00000800` | MAG274QRF-QD FW.015/FW.016 |
| MAG274QRFQD20  | `0x00001000` | MAG274QRF-QD FW.020        |
| PS341WU        | `0x00002000` | PS341WU                    |
| MPG341CQR      | `0x00004000` | MPG341CQR                  |
| MPG273CQR      | `0x00008000` | MPG273CQR                  |
| MPG27CQ        | `0x00010000` | MPG27CQ                    |
| MAG321QR       | `0x00020000` | MAG321QR                   |
| MAG274R        | `0x00040000` | MAG274R                    |
| MAG251RX       | `0x00080000` | MAG251RX                   |
| MAG274QRX      | `0x00100000` | MAG274QRX                  |
| MD272QP        | `0x00200000` | MD272QP                    |
| QUERYONLY      | `0x01000000` | Unknown (query only)       |
| UNKNOWN        | `0x02000000` | Unknown                    |

### Model Identification Codes

Models are identified by two feature codes: `0x0140` (p140) and `0x0150` (p150).

The s140 third byte encodes the model:

- **0x30-0x39** ('0'-'9'): Direct hex 0-9
- **0x3A-0x3F** (':'-'?'): Hex A-F (BCD-ASCII encoding)
- **0x40-0x7F** ('@'-'~'): Extended range for newer models
- **0x80-0x9F**: High byte range for newest models (QD-OLED)

| Model          | p140 (ASCII) | p140 (Hex) | p150 | LED Type    | Source |
| -------------- | ------------ | ---------- | ---- | ----------- | ------ |
| MAG321CURV     | `00;`        | 0x00B      | V18/V43 | Mystic   | msigd |
| MAG321CQR      | `00:`        | 0x00A      | V18  | Mystic      | msigd |
| MAG321QR       | `00{`        | 0x04B      | V51  | None        | #33 |
| MAG241C        | `002`        | 0x002      | V18/V49 | None     | msigd |
| MAG241CR       | `004`        | 0x004      | V18  | Mystic      | msigd |
| MAG271C        | `003`        | 0x003      | V18  | None        | PR #53 |
| MAG271CR       | `005`        | 0x005      | V18  | Mystic      | msigd |
| MAG271CQR      | `006`        | 0x006      | V19  | Mystic      | msigd |
| MAG272CQR      | `00E`        | 0x015      | V18/V41 | Mystic   | msigd |
| MAG272QR       | `00G`        | 0x017      | V18  | None        | msigd |
| MAG272         | `00L`        | 0x01C      | V18  | None        | msigd |
| MAG272QP       | `00O`        | 0x01F      | V18  | Mystic      | msigd |
| MPG27CQ        | `001`        | 0x001      | V18  | Steel       | msigd |
| MPG273CQR      | `00[`        | 0x02B      | V51  | MysticOptix | msigd |
| MPG341CQR      | `00>`        | 0x00E      | V09  | Steel       | msigd |
| MAG274R        | `00Z`        | 0x02A      | V41  | MysticOptix | msigd |
| MAG251RX       | `00B`        | 0x012      | V18  | Mystic      | msigd |
| MAG274QRF-QD   | `00e`        | 0x035      | V43/V48/V56 | MysticOptix | msigd |
| MAG274QRX      | `00\|`       | 0x04C      | V43/V53 | MysticOptix | #43 |
| PS341WU        | `00?`        | 0x00F      | V06  | None        | msigd |
| MD272QP        | `00\x85`     | 0x055      | V51/V52 | None     | #44, #61 |
| MD272XP        | `00\x96`     | 0x066      | V52  | None        | #61 |
| MAG301CR2      | `00R`        | 0x022      | V49  | None        | #50 |
| MAG301RF       | `00n`        | 0x03E      | V43  | None        | #55 |
| MAG281URF      | `00\x87`     | 0x057      | V61  | None        | #59 |
| MPG321URX      | `00\x9F`     | 0x06F      | V21  | ?           | #62 |
| MPG271QRX      | `00\x9F`     | 0x06F      | V22  | ?           | PR #64 |
| MEG342C QD-OLED | `00\x8B`    | 0x05B      | V58  | None        | #56 |
| MPG341CQPX     | ?            | ?          | V20  | ?           | #65 |
| **MPG 491CQP** | `00\x9B`     | 0x09B      | V59  | None        | **Ours** |

**QD-OLED monitors use high-byte model IDs (≥0x5B).**

---

## Feature Code Reference

### Access Types

| Symbol | Meaning        |
| ------ | -------------- |
| R      | Read only      |
| W      | Write only     |
| RW     | Read and Write |

### System/Identification Features (0x01xx)

| Hex    | ASCII   | Name             | Access | Type   | Values/Range      | Monitors    |
| ------ | ------- | ---------------- | ------ | ------ | ----------------- | ----------- |
| 0x0100 | `00100` | power            | W      | Enum   | off, -on          | MAG321CURV  |
| 0x0110 | `00110` | macro_key        | R      | Enum   | off, pressed      | ALL         |
| 0x0130 | `00130` | serial           | R      | String | 13 chars          | ALL         |
| 0x0140 | `00140` | (identity p140)  | R      | String | Model identifier  | ALL         |
| 0x0150 | `00150` | (identity p150)  | R      | String | Firmware version  | ALL         |
| 0x0170 | `00170` | frequency        | R      | String | e.g., "060"       | ALL         |
| 0x0180 | `00180` | quick_charge     | R      | Enum   | off, on           | PS341WU     |

### Mode Selection (0x0120)

| Hex    | ASCII   | Name | Access | Values                                | Monitors            |
| ------ | ------- | ---- | ------ | ------------------------------------- | ------------------- |
| 0x0120 | `00120` | mode | RW     | user, fps, racing, rts, rpg, mode5-9  | MAG321CURV/CQR      |
| 0x0120 | `00120` | mode | R      | user, fps, racing, rts, rpg, HDR, ... | MAG272GRP           |
| 0x0120 | `00120` | mode | RW     | user, anti_blue, movie, srgb, eco     | MPG273CQR, MAG321QR |

### Game Settings (0x02xx)

| Hex    | ASCII   | Name                  | Access | Values/Range                          | Monitors        |
| ------ | ------- | --------------------- | ------ | ------------------------------------- | --------------- |
| 0x0200 | `00200` | game_mode             | RW     | user, fps, racing, rts, rpg           | Most monitors   |
| 0x0210 | `00210` | black_tuner           | RW     | 0-20 (base -100)                      | MAG271, MPG27CQ |
| 0x0220 | `00220` | response_time         | RW     | normal, fast, fastest                 | ALL             |
| 0x0230 | `00230` | enable_dynamic        | RW     | on, off                               | MAG, MPG341CQR  |
| 0x0240 | `00240` | hdcr                  | RW     | off, on                               | MAG, MPG        |
| 0x0250 | `00250` | refresh_display       | RW     | off, on                               | MAG, MPG        |
| 0x0251 | `00251` | refresh_position      | RW     | left_top, right_top, left/right_bottom| MAG, MPG        |
| 0x0260 | `00260` | alarm_clock           | RW     | off, 1, 2, 3, 4                       | MAG, PS341WU    |
| 0x0261 | `00261` | alarm_clock_index     | RW     | 1-4                                   | MAG321CURV      |
| 0x0262 | `00262` | alarm_clock_time      | RW     | 0-5999 (base -60)                     | MAG321CURV      |
| 0x0263 | `00263` | alarm_position        | RW     | left_top, right_top, etc.             | MAG, MPG27CQ    |
| ⚠️ ?   | `001f`  | alarm4x               | W      | a1,a2,a3,a4,n format                  | MAG321CURV      |
| 0x0270 | `00270` | screen_assistance     | RW     | off, red1-6, white1-6                 | MAG             |
| 0x0270 | `00270` | smart_crosshair_icon  | RW     | off, icon1-6                          | MPG273, MAG321QR|
| 0x0271 | `00271` | smart_crosshair_color | RW     | white, red, auto                      | MPG273, MAG321QR|
| 0x0280 | `00280` | free_sync             | RW     | off, on                               | Most monitors   |
| 0x0290 | `00290` | zero_latency          | RW     | off, on                               | MAG321, MPG341  |
| 0x02A0 | `002:0` | screen_size           | RW     | auto, 4:3, 16:9                       | MAG272, MPG273  |
| 0x02B0 | `002;0` | night_vision          | RW     | off, normal, strong, strongest, ai    | MAG, MPG        |

### Picture Settings (0x03xx-0x04xx)

| Hex    | ASCII   | Name              | Access | Values/Range             | Monitors       |
| ------ | ------- | ----------------- | ------ | ------------------------ | -------------- |
| 0x0300 | `00300` | pro_mode          | RW     | user, reader, cinema     | Various        |
| 0x0310 | `00310` | eye_saver         | RW     | off, on                  | ALL            |
| 0x0340 | `00340` | image_enhancement | RW     | off, weak, medium, etc.  | ALL            |
| 0x0400 | `00400` | brightness        | RW     | 0-100                    | ALL            |
| 0x0410 | `00410` | contrast          | RW     | 0-100                    | ALL            |
| 0x0420 | `00420` | sharpness         | RW     | 0-5                      | ALL            |
| 0x0430 | `00430` | color_preset      | RW     | cool, normal, warm       | MAG, MPG       |
| 0x0431 | `00431` | color_red         | RW     | 0-100                    | MAG, MPG       |
| 0x0432 | `00432` | color_green       | RW     | 0-100                    | MAG, MPG       |
| 0x0433 | `00433` | color_blue        | RW     | 0-100                    | MAG, MPG       |
| 0x0434 | `00434` | color_rgb         | RW     | Triple: v1,v2,v3 (v≤100) | ALL            |

### PS341WU-Specific Picture Settings

| Hex    | ASCII   | Name           | Access | Values/Range              | Monitors |
| ------ | ------- | -------------- | ------ | ------------------------- | -------- |
| 0x0460 | `00460` | gray_level     | RW     | 0-20                      | PS341WU  |
| 0x0480 | `00480` | low_blue_light | RW     | off, on                   | PS341WU  |
| 0x0490 | `00490` | local_dimming  | RW     | off, on                   | PS341WU  |
| 0x04A0 | `004:0` | gamma          | RW     | 1.8, 2, 2.2, 2.4, 2.6     | PS341WU  |
| 0x04B0 | `004;0` | saturation_rgb | RW     | Triple                    | PS341WU  |
| 0x04B1 | `004;1` | saturation_cmy | RW     | Triple                    | PS341WU  |
| 0x04C0 | `004<0` | hue_rgb        | RW     | Triple                    | PS341WU  |
| 0x04C1 | `004<1` | hue_cmy        | RW     | Triple                    | PS341WU  |
| 0x04D0 | `004=0` | zoom           | RW     | off, on                   | PS341WU  |
| 0x04D1 | `004=1` | zoom_location  | RW     | center, left_top, etc.    | PS341WU  |

### Input Selection (0x05xx)

| Hex    | ASCII   | Name      | Access | Values                    | Monitors        |
| ------ | ------- | --------- | ------ | ------------------------- | --------------- |
| 0x0500 | `00500` | input     | RW     | hdmi1, hdmi2, dp, usbc    | MAG321, MAG272  |
| 0x0500 | `00500` | input     | RW     | hdmi1, dp, usbc           | MD272QP         |
| 0x0500 | `00500` | input     | RW     | hdmi1, hdmi2, dp          | MAG321CQR, etc. |
| 0x0510 | `00510` | auto_scan | RW     | off, on                   | MPG273, MAG321QR|

### PIP/PBP (0x06xx)

| Hex    | ASCII   | Name             | Access | Values                   | Monitors      |
| ------ | ------- | ---------------- | ------ | ------------------------ | ------------- |
| 0x0600 | `00600` | pip              | RW     | off, pip, pbp            | MAG321, etc.  |
| 0x0600 | `00600` | pip              | RW     | off, pip, pbp_x2/x3/x4   | PS341WU       |
| 0x0610 | `00610` | pip_input        | RW     | hdmi1, hdmi2, dp, usbc   | MAG321CURV    |
| 0x0620 | `00620` | pbp_input        | RW     | hdmi1, hdmi2, dp, usbc   | MAG321CURV    |
| 0x0630 | `00630` | pip_size         | RW     | small, medium, large     | Various       |
| 0x0640 | `00640` | pip_position     | RW     | left_top, right_top, etc.| Various       |
| 0x0650 | `00650` | toggle_display   | W      | -off, on                 | Various       |
| 0x0660 | `00660` | toggle_sound     | W      | -off, on                 | MAG321, etc.  |
| 0x0660 | `00660` | pip_sound_source | RW     | hdmi1, hdmi2, dp, usbc   | PS341WU       |
| 0x0670 | `00670` | pbp_input1       | RW     | hdmi1, hdmi2, dp, usbc   | PS341WU       |
| 0x0680 | `00680` | pbp_input2       | RW     | hdmi1, hdmi2, dp, usbc   | PS341WU       |
| 0x0690 | `00690` | pbp_input3       | RW     | hdmi1, hdmi2, dp, usbc   | PS341WU       |
| 0x06A0 | `006:0` | pbp_input4       | RW     | hdmi1, hdmi2, dp, usbc   | PS341WU       |
| 0x06B0 | `006;0` | pbp_sound_source | RW     | hdmi1, hdmi2, dp, usbc   | PS341WU       |

### OSD & System Settings (0x08xx)

| Hex    | ASCII   | Name                     | Access | Values/Range          | Monitors        |
| ------ | ------- | ------------------------ | ------ | --------------------- | --------------- |
| 0x0800 | `00800` | osd_language             | R      | 0-19 (base -100)      | MAG             |
| 0x0800 | `00800` | osd_language             | R      | 0-28 (base -100)      | PS341WU         |
| 0x0810 | `00810` | osd_transparency         | RW     | 0-5                   | ALL             |
| 0x0820 | `00820` | osd_timeout              | RW     | 0-30                  | ALL             |
| 0x0830 | `00830` | screen_info              | RW     | off, on               | PS341WU, etc.   |
| 0x0850 | `00850` | sound_enable             | RW     | off, on               | MAG             |
| 0x0850 | `00850` | audio_source             | RW     | analog, digital       | PS341WU, MPG    |
| 0x0860 | `00860` | rgb_led                  | RW     | off, on               | HAS_LED_SETTING |
| 0x0880 | `00880` | power_button             | RW     | off, standby          | MPG273, MAG274  |
| 0x08A0 | `008:0` | hdmi_cec                 | RW     | off, on               | MPG273, MAG274  |
| 0x08C0 | `008<0` | ambient_brightness       | RW     | off, auto, custom     | MPG273CQR       |
| 0x08C2 | `008<2` | ambient_rgb              | RW     | off, on               | MPG273CQR       |
| 0x08C3 | `008<3` | ambient_brightness_custom| RW     | 0-100                 | MPG273CQR       |
| 0x08D0 | `008=0` | sound_tune               | RW     | off, on               | MPG273CQR       |
| 0x08E0 | `008>0` | kvm                      | RW     | auto, upstream, type_c| MPG273, MAG321QR|

### Navigation Key Shortcuts (0x09xx)

| Hex    | ASCII   | Name       | Access | Monitors                                |
| ------ | ------- | ---------- | ------ | --------------------------------------- |
| 0x0900 | `00900` | navi_up    | RW     | Various (monitor-specific values)       |
| 0x0910 | `00910` | navi_down  | RW     | Various (monitor-specific values)       |
| 0x0920 | `00920` | navi_left  | RW     | Various (monitor-specific values)       |
| 0x0930 | `00930` | navi_right | RW     | Various (monitor-specific values)       |

**MPG273CQR Navigation Values:** off, brightness, game_mode, smart_crosshair,
alarm_clock, input, refresh_rate, info, night_vision, kvm

**MAG274QRX Navigation Values:** off, brightness, game_mode, smart_crosshair,
alarm_clock, input, pip_pbp_mode, refresh_rate, info, night_vision, optix_scope, kvm

**MD272QP:** Returns 0x0960/0x0970 instead of expected 0x0900-0x0930 (remapped).

### Feature Code Summary by Hex Range

| Hex Range     | Category                                                |
| ------------- | ------------------------------------------------------- |
| 0x0100-0x01FF | System (power, macro, identity, frequency)              |
| 0x0200-0x02FF | Gaming (game_mode, response, HDCR, refresh, alarms)     |
| 0x0300-0x03FF | Picture modes (pro_mode, eye_saver, image_enhancement)  |
| 0x0400-0x04FF | Picture settings (brightness, contrast, sharpness)      |
| 0x0500-0x05FF | Input (input selection, auto_scan)                      |
| 0x0600-0x06FF | PIP/PBP                                                 |
| 0x0800-0x08FF | OSD & System (language, audio, LED, **KVM**)            |
| 0x0900-0x09FF | Navigation keys                                         |

---

## LED Control

### LED Types

| Type            | Description       | Monitors                                         |
| --------------- | ----------------- | ------------------------------------------------ |
| LT_NONE         | No LED support    | MAG241C, MAG272, MAG272QR, PS341WU, MAG321QR, **MPG 491CQP** |
| LT_MYSTIC       | Mystic Light RGB  | MAG321CURV, MAG241CR, MAG271CR, MAG272CQR, etc.  |
| LT_MYSTIC_OPTIX | Mystic Light Optix| MPG273CQR, MAG274R, MAG274QRF-QD, MAG274QRX      |
| LT_STEEL        | SteelSeries       | MPG27CQ, MPG341CQR                               |

### Mystic LED Modes

| Mode      | Value | Description      |
| --------- | ----- | ---------------- |
| off       | 0x00  | LEDs off         |
| static    | 0x01  | Static color     |
| breathing | 0x02  | Breathing effect |
| blinking  | 0x03  | Blinking effect  |
| flashing  | 0x05  | Flashing effect  |
| blinds    | 0x06  | Blinds effect    |
| meteor    | 0x08  | Meteor effect    |
| rainbow   | 0x1a  | Rainbow effect   |
| random    | 0x1f  | Random effect    |

### LED Data Structures

**Mystic LED (LT_MYSTIC):** Request ID `0x71`, 2 groups, 9 LEDs max  
**Mystic Optix LED (LT_MYSTIC_OPTIX):** Request ID `0x72`, 2 groups, 24 LEDs max

---

## Value Encoding

### Standard Integer Encoding

- Values are encoded as 3-digit ASCII strings
- Base 10 by default
- Example: brightness 75 → `"075"`

### Custom Base Encoding (base -100)

Used for `black_tuner` and `osd_language`:

- Base is 256 - '0' = 208 for all but last digit
- Last digit uses specified base

### Triple Encoding (base 1000)

Used for `color_rgb`, `hue_rgb`, `hue_cmy`, `saturation_rgb`, `saturation_cmy`:

- Three values v1,v2,v3 where each v ≤ 100
- Format: "v1,v2,v3"

### Alarm Time Encoding (base -60)

Used for `alarm_clock_time`:

- Minutes and seconds encoded with base 60
- Format allows times up to 99:59 (5999 seconds)

---

## Technical Notes

### Special Debug Commands

| Command               | Description          | Notes                      |
| --------------------- | -------------------- | -------------------------- |
| `\x01\xb0`            | Hardware identifier  | Used during device init    |
| `\x01\xb4`            | Firmware identifier  | Used during device init    |
| `\x01\xd0b00100000\r` | Special query        | Post-MSI app, times out    |

### Known Quirks

1. **Alarm clock (0x0260):** Does not properly set return buffer
2. **Game mode (0x0200):** On MPG341CQR always returns `5b00000`
3. **OSD language (0x0800):** Writing wrong values can harm monitor (read-only)
4. **Screen info (0x0830):** MPG341CQR returns `__0`
5. **Reset (0x0840):** ⚠️ **DANGEROUS** - completely disabled in msigd
6. **Power (0x0100):** Only verified on MAG321CURV
7. **alarm4x (`001f`):** ⚠️ Almost certainly an error in msigd.cpp. Only 4-char
   command; uses lowercase 'f' which doesn't match BCD-ASCII. Ignore.

### Response Parsing Notes

Response starts with `5b` followed by feature code and value:

```text
Response: 5b{feature_code}{value}\r
Example:  5b0040070\r  (brightness = 70)
```

For some features, response may contain null bytes:

- PS341WU: positions 5,6,7 may be null bytes
- MPG341CQR: game_mode returns `5b00000`, language positions 5,6 are null

---

## Comparison with MPG 491CQP

### What We Verified ✅

| Topic | Our Implementation | msigd | Match |
|-------|-------------------|-------|-------|
| VID/PID | 0x1462/0x3FA4 | 0x1462/0x3FA4 | ✅ |
| Report ID | 0x01 | 0x01 | ✅ |
| GET format | `58{code}\r` | `58{code}\r` | ✅ |
| SET format | `5b{code}{value}\r` | `5b{code}{value}\r` | ✅ |
| Response format | `5b{code}{value}\r` | `5b{code}{value}\r` | ✅ |
| Success/Error | `5600+`/`5600-` | `5600+`/`5600-` | ✅ |
| BCD-ASCII encoding | 0-9='0'-'9', A-F=':'-'?' | Same | ✅ |
| Feature code length | 5 chars | 5 chars | ✅ |
| Value length | 3 digits | 3 digits (usually) | ✅ |
| Response timeout | 1000ms | 1000ms | ✅ |

### MPG 491CQP-Specific Features (Not in msigd)

| Code | Feature | Range | Notes |
|------|---------|-------|-------|
| 0xB00 | PIXEL_SHIFT | 0-2 | Slow/Normal/Fast |
| 0xB10 | OLED_PROTECTION_B10 | 0-1 | Unknown purpose |
| 0xB11 | OLED_PROTECTION_B11 | 0-1 | Unknown purpose |
| 0xB20 | ALARM_CLOCK | Multi | Timer system |
| 0xB50 | MULTI_LOGO_DETECT | 0-1 | Multi-logo detection |
| 0xB51 | MULTI_LOGO_LEVEL | 0-1 | Detection intensity |
| 0xB60 | LOGO_DETECTION | Multi | Logo burn-in protection |
| 0xB70 | BOUNDARY_DETECT | Multi | Letterbox detection |
| 0xB90 | TASKBAR_DETECT | 0-1 | Windows taskbar protection |

### Feature Codes in msigd NOT in Our Implementation

| Code | ASCII | Feature | Notes |
|------|-------|---------|-------|
| 0x0100 | `00100` | power | Write-only, MAG321CURV only |
| 0x0180 | `00180` | quick_charge | PS341WU only |
| 0x0261 | `00261` | alarm_clock_index | MAG321CURV |
| 0x0670-0x06B0 | Various | pbp_inputN | PS341WU only |
| 0x0830 | `00830` | screen_info | Returns broken data |
| 0x0840 | `00840` | reset | **DANGEROUS** |

---

## Action Items

### Immediate Verification

1. **Capture debug commands:**
   - Send `\x01\xb0` and `\x01\xb4` and document responses

2. **Verify model identification:**
   - Confirm s140 returns `00\x9B`
   - Confirm s150 returns `V59`

3. **Test ambient/power features:**
   - 0x08C0 (ambient_brightness)
   - 0x08D0 (sound_tune)
   - 0x0880 (power_button)

### Contributing Back

Consider submitting a PR to msigd with:

- MPG 491CQP support (model ID, supported features)
- QD-OLED specific features (OLED protection codes)

---

*Document generated from msigd v0.17 source code + GitHub issues/PRs (December 2025)*
