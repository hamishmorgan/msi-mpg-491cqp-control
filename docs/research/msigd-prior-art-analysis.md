# msigd Prior Art Analysis

<!-- markdownlint-disable MD013 -->

**Source:** [couriersud/msigd](https://github.com/couriersud/msigd/blob/master/src/msigd.cpp)
**Version Analyzed:** 0.17
**Date:** December 2025

This document catalogs all feature codes and technical information extracted
from the msigd project, which provides USB HID control for MSI gaming monitors.

---

## Table of Contents

1. [USB Device Identification](#usb-device-identification)
2. [Supported Monitor Models](#supported-monitor-models)
3. [Protocol Details](#protocol-details)
4. [Feature Code Reference](#feature-code-reference)
5. [LED Control](#led-control)
6. [Value Encoding](#value-encoding)
7. [Technical Notes](#technical-notes)

---

## USB Device Identification

| Property     | Value                   |
| ------------ | ----------------------- |
| Vendor ID    | `0x1462`                |
| Product ID   | `0x3fa4`                |
| Product Name | "MSI Gaming Controller" |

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

### Monitor Groups

| Group           | Included Series                                                                            |
| --------------- | ------------------------------------------------------------------------------------------ |
| MAG241GRP       | MAG241C, MAG241CR, MAG271CR                                                                |
| MAG274GRP       | MAG274QRFQD, MAG274QRFQD16, MAG274QRFQD20, MAG274R                                         |
| MAG272GRP       | MAG272, MAG272CQR, MAG272QP, MAG272QR                                                      |
| MAG             | MAG321CURV, MAG321CQR, MAG272GRP, MAG271CQR, MAG241GRP, MAG274GRP                          |
| MPG             | MPG273CQR, MPG341CQR, MPG27CQ                                                              |
| HAS_LED_SETTING | MAG321CURV, MAG321QR, MAG321CQR, MAG272CQR, MAG272QR, MAG271CQR, MAG241CR, MAG271CR, etc.  |

### Model Identification Codes

Models are identified by two parameters returned from feature codes
`0x0140` (p140) and `0x0150` (p150):

| Model          | p140 (ASCII) | p140 (Hex) | p150 | LED Type    |
| -------------- | ------------ | ---------- | ---- | ----------- |
| MAG321CURV     | `00;`        | 0x00B      | V18  | Mystic      |
| MAG321CURV     | `00;`        | 0x00B      | V43  | Mystic      |
| MAG321CQR      | `00:`        | 0x00A      | V18  | Mystic      |
| MAG321QR       | `00{`        | 0x04B      | V51  | None        |
| MAG241C        | `002`        | 0x002      | V18  | None        |
| MAG241C        | `002`        | 0x002      | V49  | None        |
| MAG241CR       | `004`        | 0x004      | V18  | Mystic      |
| MAG271CR       | `005`        | 0x005      | V18  | Mystic      |
| MAG271CQR      | `006`        | 0x006      | V19  | Mystic      |
| MAG272CQR      | `00E`        | 0x015      | V18  | Mystic      |
| MAG272CQR      | `00E`        | 0x015      | V41  | Mystic      |
| MAG272QR       | `00G`        | 0x017      | V18  | None        |
| MAG272         | `00L`        | 0x01C      | V18  | None        |
| MAG272QP       | `00O`        | 0x01F      | V18  | Mystic      |
| MPG27CQ        | `001`        | 0x001      | V18  | Steel       |
| MPG273CQR      | `00[`        | 0x02B      | V51  | MysticOptix |
| MPG341CQR      | `00>`        | 0x00E      | V09  | Steel       |
| MAG274R        | `00Z`        | 0x02A      | V41  | MysticOptix |
| MAG251RX       | `00B`        | 0x012      | V18  | Mystic      |
| MAG274QRF-QD   | `00e`        | 0x035      | V43  | MysticOptix |
| MAG274QRF-QD   | `00e`        | 0x035      | V48  | MysticOptix |
| MAG274QRF-QD   | `00e`        | 0x035      | V56  | MysticOptix |
| PS341WU        | `00?`        | 0x00F      | V06  | None        |
| MAG274QRX      | `00\|`       | 0x04C      | V43  | MysticOptix |
| MD272QP        | `00\x85`     | 0x055      | V51  | None        |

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

Commands are sent with Report ID `0x01`:

```cpp
std::string cmd("\001" + prefix + "\r");
```

---

## Feature Code Reference

### Access Types

| Symbol | Meaning        |
| ------ | -------------- |
| R      | Read only      |
| W      | Write only     |
| RW     | Read and Write |

### System/Identification Features

| Hex    | ASCII   | Name             | Access | Type   | Values/Range      | Monitors    |
| ------ | ------- | ---------------- | ------ | ------ | ----------------- | ----------- |
| 0x0100 | `00100` | power            | W      | Enum   | off, -on          | MAG321CURV  |
| 0x0110 | `00110` | macro_key        | R      | Enum   | off, pressed      | ALL         |
| 0x0130 | `00130` | serial           | R      | String | 13 chars          | ALL         |
| 0x0140 | `00140` | (identity p140)  | R      | String | Model identifier  | ALL         |
| 0x0150 | `00150` | (identity p150)  | R      | String | Firmware version  | ALL         |
| 0x0170 | `00170` | frequency        | R      | String | e.g., "060"       | ALL         |
| 0x0180 | `00180` | quick_charge     | R      | Enum   | off, on           | PS341WU     |

### Mode Selection

| Hex    | ASCII   | Name | Access | Values                                | Monitors            |
| ------ | ------- | ---- | ------ | ------------------------------------- | ------------------- |
| 0x0120 | `00120` | mode | RW     | user, fps, racing, rts, rpg, mode5-9  | MAG321CURV/CQR      |
| 0x0120 | `00120` | mode | R      | user, fps, racing, rts, rpg, HDR, ... | MAG272GRP           |
| 0x0120 | `00120` | mode | RW     | user, anti_blue, movie, srgb, eco     | MPG273CQR, MAG321QR |

### Game Settings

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

### Picture Settings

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
| 0x04C0 | `004<0` | hue_rgb        | RW     | Triple                    | PS341WU  |
| 0x04C1 | `004<1` | hue_cmy        | RW     | Triple                    | PS341WU  |
| 0x04D0 | `004=0` | zoom           | RW     | off, on                   | PS341WU  |
| 0x04D1 | `004=1` | zoom_location  | RW     | center, left_top, etc.    | PS341WU  |
| 0x04B0 | `004;0` | saturation_rgb | RW     | Triple                    | PS341WU  |
| 0x04B1 | `004;1` | saturation_cmy | RW     | Triple                    | PS341WU  |
| 0x04A0 | `004:0` | gamma          | RW     | 1.8, 2, 2.2, 2.4, 2.6     | PS341WU  |

### Input Selection

| Hex    | ASCII   | Name      | Access | Values                    | Monitors        |
| ------ | ------- | --------- | ------ | ------------------------- | --------------- |
| 0x0500 | `00500` | input     | RW     | hdmi1, hdmi2, dp, usbc    | MAG321, MAG272  |
| 0x0500 | `00500` | input     | RW     | hdmi1, dp, usbc           | MD272QP         |
| 0x0500 | `00500` | input     | RW     | hdmi1, hdmi2, dp          | MAG321CQR, etc. |
| 0x0510 | `00510` | auto_scan | RW     | off, on                   | MPG273, MAG321QR|

### PIP/PBP (Picture-in-Picture / Picture-by-Picture)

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

### OSD Settings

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
| 0x08E0 | `008>0` | kvm                      | RW     | auto, upstream, type_c| MPG273, MAG321QR|
| 0x08D0 | `008=0` | sound_tune               | RW     | off, on               | MPG273CQR       |

### Navigation Key Shortcuts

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

**MAG272GRP Navigation Values:** off, brightness, game_mode, screen_assistance,
alarm_clock, refresh_rate, info

---

## LED Control

### LED Types

| Type            | Description       | Monitors                                         |
| --------------- | ----------------- | ------------------------------------------------ |
| LT_NONE         | No LED support    | MAG241C, MAG272, MAG272QR, PS341WU, MAG321QR     |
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

**LED Group Data Structure:**

```cpp
struct led_group_data {
    uint8_t mode       = 0x00;    // LED mode
    uint8_t r          = 0xff;    // Red
    uint8_t g          = 0xff;    // Green
    uint8_t b          = 0xff;    // Blue
    uint8_t speed      = 0x01;    // Animation speed
    uint8_t brightness = 0x64;    // Brightness (100)
    uint8_t c6         = 0x00;
    uint8_t c7         = 0xff;
    uint8_t c8         = 0x00;
    uint8_t mode_flag  = 0x80;    // Mode-dependent flag
    uint8_t c10        = 0x00;
};
```

### USB Control Messages for LEDs

**Write LED:**

```cpp
control_msg_write(0x21, 0x09, val, 0, &data, sizeof(T), 1000);
```

**Read LED:**

```cpp
control_msg_read(0xa1, 0x01, val, 0, &data, sizeof(T), 1000, retsize);
```

---

## Value Encoding

### Standard Integer Encoding

- Values are encoded as 3-digit ASCII strings
- Base 10 by default
- Example: brightness 75 → `"075"`

### Custom Base Encoding (base -100)

Used for `black_tuner` (MAG271CQR, MAG241GRP, MPG27CQ) and `osd_language`:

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

### MSI String-to-Unsigned Conversion

```cpp
// Decode MSI encoded string to unsigned
static unsigned msi_stou(std::string s, std::size_t *idx, int base) {
    // For negative base: uses 256-'0' for all but last digit, |base| for last
    // For positive base: standard conversion
}

// Encode unsigned to MSI string
static std::string msi_utos(unsigned v, int base, int width) {
    // Produces width-character string using base encoding
}
```

---

## Technical Notes

### Special Commands

| Command               | Description          | Notes                      |
| --------------------- | -------------------- | -------------------------- |
| `\x01\xb0`            | Debug/info command   | Used during device init    |
| `\x01\xb4`            | Debug/info command   | Used during device init    |
| `\x01\xd0b00100000\r` | Special query        | Post-MSI app, times out    |

### Known Quirks

1. **Alarm clock (0x0260):** Does not properly set return buffer
2. **Game mode (0x0200):** On MPG341CQR always returns `5b00000`
3. **OSD language (0x0800):** Writing wrong values can harm monitor (read-only)
4. **Screen info (0x0830):** MPG341CQR returns `__0`
5. **Reset (0x0840):** Considered dangerous, completely disabled in msigd
6. **Power (0x0100):** Only verified on MAG321CURV
7. **alarm4x (`001f`):** ⚠️ Almost certainly an error in msigd.cpp. This is the ONLY
   4-character command (all others are 5 chars), and uses lowercase 'f' (0x66) which
   doesn't match BCD-ASCII encoding ('f' should be '?' = 0x3F). Present since original
   commit (Feb 2020), never changed. Given this is an obscure write-only feature on a
   single monitor model (MAG321CURV), likely never tested on actual hardware. Ignore
   until verified. May be typo for `0026?` (0x26F) to fit with alarm features (0x260-0x263).

### Response Parsing Notes

Response starts with `5b` followed by feature code and value:

```text
Response: 5b{feature_code}{value}\r
Example:  5b0040070\r  (brightness = 70)
```

For some features, response may contain null bytes that need to be handled:

- PS341WU: positions 5,6,7 may be null bytes
- MPG341CQR: game_mode returns `5b00000`, language positions 5,6 are null

### SteelSeries LED Control

For MPG27CQ and MPG341CQR with SteelSeries LEDs:

| Command             | Description                     |
| ------------------- | ------------------------------- |
| global_illumination | Set global brightness (0-255)   |
| write_led           | Set single LED color            |
| write_all_leds      | Set all LEDs to same color      |
| write_led_range     | Set LED range to color          |
| colorshift_all_leds | Enable/disable color shift      |
| flush               | Send pending commands           |
| persist             | Save settings                   |

LED groups for SteelSeries:

| Group | LED Range   |
| ----- | ----------- |
| G1    | 0x00-0x07   |
| G2    | 0x08-0x0f   |
| G3    | 0x10-0x17   |
| G4    | 0x18-0x1f   |
| G5    | 0x20-0x27   |
| G6    | 0x28-0x3e   |
| G7    | 0x3f-0x66   |

---

## Feature Code Summary by Hex Range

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

## Comparison with MPG 491CQP

**Key Observations:**

1. The msigd project does not include the MPG 491CQP in its known models
2. The MPG 491CQP uses the same USB VID/PID (0x1462/0x3FA4)
3. Many feature codes overlap, particularly:
   - Basic picture settings (0x0400-0x04FF) ✅ Verified
   - Input selection (0x0500) ✅ Verified
   - Response time (0x0220) ✅ Verified
   - Game mode settings (0x0200) ✅ Verified
   - KVM features (0x08E0) ✅ Verified
4. **LED control: LT_NONE** - The MPG 491CQP has no RGB LEDs (confirmed via testing)
5. **Model identification:** s140=`0x9B`, s150=`V59` (places it in the QD-OLED range)

**MPG 491CQP-Specific Features:**

The MPG 491CQP has unique OLED protection features NOT present in msigd:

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

**QD-OLED Family Monitors (from GitHub issues):**

| Monitor | Model ID (s140) | Firmware (s150) |
|---------|-----------------|-----------------|
| MPG 491CQP | 0x9B | V59 |
| MEG 342C QD-OLED | 0x8B (0x5B) | V58 |
| MPG 321URX QD-OLED | 0x9F (0x6F) | V21 |
| MPG 271QRX QD-OLED | 0x9F (0x6F) | V22 |

---

## Updates from GitHub Analysis (December 2025)

### New Monitor Models Discovered

From issues #55-#65 and PRs #53-#64:

| Model | s140 | s150 | LED Type | Status |
|-------|------|------|----------|--------|
| MAG271C | 003 | V18 | None | PR #53 |
| MAG301RF | 00n | V43 | None | #55 |
| MAG281URF | 00\x87 | V61 | None | #59 |
| MD272XP | 00\x96 | V52 | None | #61 |
| MPG321URX QD-OLED | 00\x9F | V21 | ? | #62 |
| MPG341CQPX QD-OLED | ? | V20 | ? | #65 |
| MEG342C QD-OLED | 00\x8B | V58 | None | #56 |
| MPG271QRX QD-OLED | 00\x9F | V22 | ? | PR #64 |

### New Debug Commands

The following debug commands appear in all msigd outputs but aren't documented:

```
\x01\xb0 → Hardware identifier (16 bytes)
\x01\xb4 → Firmware identifier (16 bytes)
\x01\xd0 b00100000\r → Special query (may timeout)
```

### Navigation Key Errors

Some monitors (MD272QP) return different codes for navigation:
- 0x0960, 0x0970 instead of expected 0x0900-0x0930
- This may indicate remapped codes on newer monitors

### Critical Note: Reset Command

Code 0x0840 is **DANGEROUS** and completely disabled in msigd:
> "Writing a wrong value can harm the monitor"

Our scan confirmed 0x0840 is NOT in the live response set (good - avoided).

---

Document generated from msigd v0.17 source code analysis + GitHub issues/PRs analysis (December 2025)
