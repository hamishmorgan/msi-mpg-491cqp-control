# Factory Default Values - MSI MPG 491CQP

All 84 responding feature codes with their factory reset values.

**Scan Date:** December 2024  
**Method:** Full scan (0x000-0xFFF) after OSD factory reset

## System Information (Read-Only)

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0x100 | 1 | POWER_STATUS | Power on (1=on, 0=standby presumed) |
| 0x110 | 0 | *unknown* | |
| 0x120 | 17 | CUR_MODE | Current picture mode |
| 0x130 | "FA8T034100037" | SERIAL_NUMBER | Device serial |
| 0x131 | serial + 0xD5 | *serial_checksum* | Sum mod 256 checksum |
| 0x140 | 107 | UART_VERSION | UART firmware (0x6B) |
| 0x150 | "V59" | DISPLAY_CONTROLLER_ID | Controller board |
| 0x160 | 0 | FREESYNC_STATUS | FreeSync off |
| 0x170 | 144 | INFORMATION | Max refresh rate (144Hz) |
| 0x190 | 0 | HDR_STATUS | HDR disabled |
| 0x1B0 | 15 | *unknown* | |
| 0x1C0 | 13 | FW_VERSION | Firmware v13 |
| 0x1F0 | "SDC QMC490EE01_D01" | PANEL_INFO | Samsung panel model |

## Gaming Features

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0x200 | 5 | GAME_MODE | User mode |
| 0x210 | 9 | BLACK_TUNER | Mid-range default |
| 0x220 | 1 | ZERO_LATENCY | Enabled |
| 0x230 | 0 | REFRESH_RATE_DISPLAY | Off |
| 0x240 | 0 | ALARM_CLOCK | Off |
| 0x250 | 0 | SCREEN_ASSISTANCE | Off |
| 0x251 | 0 | *unknown* | Related to 0x250? |
| 0x260 | 0 | HDMI_AUDIO | Off |
| 0x261 | 0 | *unknown* | |
| 0x262 | 108 | *unknown* | Value 0x6C |
| 0x263 | 0 | *unknown* | |
| 0x270 | 0 | NIGHT_VISION | Off |
| 0x271 | 2 | *unknown* | Related to 0x270? |
| 0x280 | 0 | SMART_CROSSHAIR | Off |
| 0x290 | 1 | FPS_COUNTER | Enabled by default |
| 0x2A0 | 0 | ASPECT_RATIO | Auto |
| 0x2B0 | 0 | AI_VISION | Off |

## Image Settings

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0x300 | 7 | IMAGE_ENHANCEMENT | |
| 0x310 | 0 | RESPONSE_TIME | Normal |
| 0x340 | 0 | SCREEN_SIZE | Auto |
| 0x400 | 70 | BRIGHTNESS | 70% |
| 0x410 | 70 | CONTRAST | 70% |
| 0x415 | 1 | *unknown* | Near contrast |
| 0x420 | 0 | SHARPNESS | 0 |
| 0x430 | 1 | COLOR_TEMP | Normal |
| 0x431 | 50 | RED_GAIN | 50% |
| 0x432 | 50 | GREEN_GAIN | 50% |
| 0x433 | 50 | BLUE_GAIN | 50% |
| 0x434 | "bbb" | *unknown* | RGB triplet? (0x62,0x62,0x62) |
| 0x490 | 1 | *unknown* | |
| 0x4A0 | 0 | DISPLAY_HDR | Off |

## Input / Source

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0x500 | 3 | INPUT_SELECT | |
| 0x510 | 1 | AUTO_SCAN | Enabled |
| 0x600 | 0 | INPUT_SOURCE | |
| 0x610 | 0 | *unknown* | |
| 0x611 | 3 | HDMI_21_FEATURES | |
| 0x612 | 0 | *unknown* | |
| 0x620 | 0 | HDMI_CEC | Off |
| 0x630 | 1 | DP_VERSION | DP 1.4 |
| 0x640 | 0 | TYPEC_POWER | |
| 0x6D0 | 0 | OSD_LANGUAGE | English |

## PIP/PBP

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0x800 | 1 | *unknown* | Near PIP mode |
| 0x810 | 2 | PIP_MODE | |
| 0x820 | 20 | PIP_SIZE | 20% |
| 0x830 | 0 | PIP_POSITION | Top-left |
| 0x850 | 1 | PIP_SOUND_SOURCE | |
| 0x860 | 1 | PBP_STYLE | |
| 0x880 | 0 | PIP_INPUT | |
| 0x8A0 | 0 | PIP_AUTO_DETECT | Off |
| 0x8E0 | 0 | KVM_MODE | Auto |
| 0x8F0 | 0 | PIP_SCREEN_SWAP | Off |

## OSD Settings

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0x900 | 2 | OSD_TIMEOUT | 20 seconds (index 2) |
| 0x910 | 3 | OSD_TRANSPARENCY | 30% |
| 0x920 | 11 | POWER_BUTTON | |
| 0x930 | 5 | POWER_LED | |

## KVM / USB

| Code | Default | Feature | Notes |
|------|---------|---------|-------|
| 0xB00 | 1 | PIXEL_SHIFT | Enabled |
| 0xB10 | 1 | *unknown* | KVM related |
| 0xB11 | 1 | *unknown* | KVM related |
| 0xB20 | 0 | USB_HUB | Off |
| 0xB21 | 0 | *unknown* | USB related |
| 0xB22 | 0 | *unknown* | USB related |
| 0xB23 | 3 | *unknown* | USB related |
| 0xB30 | 0 | *unknown* | |
| 0xB50 | 0 | TYPEC_SWITCH | |
| 0xB51 | 0 | USB_PASSTHROUGH | Off |
| 0xB60 | 0 | TYPEC_POWER_SELECT | |
| 0xB61 | 0 | *unknown* | |
| 0xB70 | 0 | KVM_ASSIGN_DP | |
| 0xB71 | 0 | *unknown* | |
| 0xB90 | 0 | KVM_AUTO_SWITCH | Off |

## Summary

- **Known features:** 62 of 84 codes mapped
- **Unknown codes:** 22 codes need investigation
- **Notable defaults:**
  - Brightness/Contrast: 70%
  - RGB Gains: 50% each
  - Zero Latency: ON
  - Pixel Shift: ON (burn-in prevention)
  - FPS Counter: ON

