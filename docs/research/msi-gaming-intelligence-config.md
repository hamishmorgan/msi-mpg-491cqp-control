# MSI Gaming Intelligence Configuration Export Analysis

This document analyzes configuration data exported from MSI Gaming Intelligence,
the official Windows control utility for MSI gaming monitors.

> **Note:** The original JSON export file was removed from this repository for
> licensing reasons. This document preserves our factual observations and analysis.

## Origin

The JSON file was exported from MSI Gaming Intelligence software, which is the official
Windows-only control utility for MSI gaming monitors. It contains:

- Configuration for all 16 preset modes (5 Gaming + 11 Professional)
- Default values for each feature in each mode
- Feature metadata (enabled/visible flags, delay timings)
- Application metadata (model index, version numbers)

## File Structure

The file is a JSON array of 16 mode configurations:

| Index | Type | Mode Category | Mode Name |
|-------|------|---------------|-----------|
| 0 | Gaming Mode 0 | User / Custom | |
| 1 | Gaming Mode 1 | FPS | |
| 2 | Gaming Mode 2 | Racing | |
| 3 | Gaming Mode 3 | RTS | |
| 4 | Gaming Mode 4 | RPG | |
| 5 | Professional Mode 1 | Anti-Blue | |
| 6 | Professional Mode 2 | Movie | |
| 7 | Professional Mode 3 | Office | |
| 8 | Professional Mode 4 | sRGB | |
| 9 | Professional Mode 5 | Adobe RGB | |
| 10 | Professional Mode 6 | DCI-P3 | |
| 11 | Professional Mode 7 | EBU | |
| 12 | Professional Mode 8 | SMPTE-C | |
| 13 | Professional Mode 9 | REC.709 | |
| 14 | Professional Mode 10 | HDR | |
| 15 | Gaming Mode 5 | Reader | (mapped as gaming) |

## CmdType vs USB HID Feature Codes

**Important:** The `CmdType` values in the JSON are **not** the same as our USB HID
feature codes. The CmdType appears to be MSI Gaming Intelligence's internal command
numbering system. Our reverse-engineered USB HID feature codes are completely different.

For example:

- JSON: `CmdType: 16` → `Image.Brightness` (app's internal ID)
- Our USB HID: `FeatureCode::BRIGHTNESS = 0x400` → `"00400"` on the wire

The mapping between CmdType and USB HID codes would require additional research.
However, the feature **names** and **default values** are still valuable references.

## Feature Categories

The configuration groups features into these categories:

### Gaming

| CmdType | Feature Name | Default (Mode 0) |
|---------|--------------|------------------|
| 1 | Mode | 0 |
| 2 | BlackEqualizer | 9 |
| 3 | ResponseTime | 1 |
| 4 | MotionBlurFree | 0 |
| 6 | LatencyFree | 1 |
| 7 | FPSCounter | 0 |
| 8 | GameTimer | 0 |
| 9 | Crosshair | 0 |
| 10 | AdaptiveSync | 1 |
| 27 | FPSCounterLoc | 0 |
| 48 | CrosshairEnable | 0 |
| 77 | Nightvision | 0 |
| 94 | OptixScope | 0 |
| 95 | OptixScopeSize | 1 |
| 96 | OptixScopeRatio | 1 |
| 106 | SmartCrosshairColor | 2 |
| 143 | AI_Vision | 0 |
| 148 | DSC | 0 |

### Professional (Color Modes)

| CmdType | Feature Name | Default |
|---------|--------------|---------|
| 5 | HDCR | 0 |
| 12 | Mode | 0 |
| 13 | EyeCare | 0 |
| 14 | ImageAntiBlur | 0 |
| 15 | ContrastEnhance | 0 |

### Image

| CmdType | Feature Name | Default |
|---------|--------------|---------|
| 11 | ScreenSize | 0 |
| 16 | Brightness | 50 |
| 17 | Contrast | 80 |
| 18 | Sharpness | 1 |
| 19 | ColorTemperauter | 1 |
| 31-33 | ColorR/G/B | 50 each |
| 40 | ColorAll | 50050050 |
| 61 | AspectRatio | 0 |
| 114 | LocalDimming | 1 |
| 121 | DisplayHDR | 0 |
| 155 | HaloDimming | 50 |
| 156 | BrightnessUniformity | 0 |
| 157 | Saturation | 50 |
| 160 | Hue | 50 |
| 163 | Gamma | 2 |

### PIP/PBP (Picture-in-Picture / Picture-by-Picture)

| CmdType | Feature Name | Default |
|---------|--------------|---------|
| 34 | PIPPBPOff | 0 |
| 35 | PBPSource | 0 |
| 36 | PIPSource | 0 |
| 37 | PIPSize | 1 |
| 38 | PIPLoc | 0 |
| 54 | PIPAudioSource | 0 |
| 55 | PBPAudioSource | 0 |
| 57 | DisplaySwitch | 1 |
| 58 | AudioSwitch | 1 |
| 79-82 | P1-P4 Source | 0 |
| 98 | PBPMode | 0 |
| 110-111 | PBPSource1/2 | 0 |
| 142 | PBPCustomizeAdjustment | 0 |

### Global Settings

| CmdType | Feature Name | Default |
|---------|--------------|---------|
| 20 | InputSource | 0 |
| 23 | Language | 0 |
| 24 | Transparency | 1 |
| 25 | OSDTimerOut | 30 |
| 26 | Reset | 0 |
| 39 | Information | 1 |
| 44-47 | FiveWayHotkey (Up/Down/Left/Right) | 2/3/11/5 |
| 49 | AudioSelect | 0 |
| 88 | PowerButton | 1 |
| 89 | ECOFriendly | 0 |
| 90 | AudioVolume | 0 |
| 91 | QuickCharger | 0 |
| 92 | Autoscan | 1 |
| 93 | HDMICEC | 1 |
| 99 | ECOMode | 0 |
| 102 | AutoBrightnessControl | 0 |
| 103 | AmbientRGBLight | 0 |
| 104 | SoundTune | 0 |
| 105 | KVM | 1 |
| 107 | DPOverClocking | 0 |
| 108 | AutoBrightnessCustom | 70 |
| 113 | HDMI2_1 | 0 |
| 119 | MysticLight | 1 |
| 120 | RGBBrightness | 40 |
| 122 | TypeCPDCharge | 1 |
| 131-134 | HDMI1/2/DP/TypeC KVMSetting | 1 |
| 135 | KVMSettingChanged | 0 |
| 149 | PowerLED | 1 |
| 153 | AI_DualMode | 0 |

### MSI OLED Care

| CmdType | Feature Name | Default |
|---------|--------------|---------|
| 115 | PixelShift | 2 |
| 118 | StaticScreenDetection | 0 |
| 123 | StaticScreenDetectionStartin | 0 |
| 124 | StaticScreenDetectionTimerequired | 0 |
| 125 | StaticScreenDetectionReducingLevel | 3 |
| 136 | MultiLogoDetection | 0 |
| 137 | MultiLogoDetectionReducingLevel | 1 |
| 138 | TaskbarDetection | 1 |
| 139 | TaskbarDetectionReducingLevel | 0 |
| 140 | BoundaryDetection | 0 |
| 141 | BoundaryDetectionReducingLevel | 1 |
| 144 | ProtectNotice | 1 |
| 151 | V_SplitDetection | 0 |
| 152 | V_SplitDetectionReducingLevel | 0 |

## Feature Entry Structure

Each feature in the JSON has this structure:

```json
{
  "DelayTime": 200,
  "CmdType": 16,
  "CmdValue": 50,
  "Enabled": true,
  "Visible": true,
  "CmdByte": null,
  "ForCheck": false
}
```

Fields:

- `DelayTime`: Milliseconds delay after sending this command (default 200ms)
- `CmdType`: Internal command ID (NOT the USB HID feature code)
- `CmdValue`: Default value for this mode
- `Enabled`: Whether the feature is enabled in this mode
- `Visible`: Whether the feature is shown in the UI for this mode
- `CmdByte`: Base64-encoded command bytes (rarely used, usually null)
- `ForCheck`: Internal flag for validation

## Mode-Specific Defaults

Different modes have different default values. For example, brightness varies by mode:

| Mode Index | Mode Type | Default Brightness |
|------------|-----------|-------------------|
| 0 | User | 50 |
| 1 | FPS | 90 |
| 2 | Racing | 85 |
| 3 | RTS | 80 |
| 4 | RPG | 80 |
| 5-14 | Professional | 55-70 |
| 15 | Reader | 70 |

## Application Metadata

```json
{
  "ModelIndex": 107,
  "ModeVersion": 59,
  "Version": "0_4"
}
```

- `ModelIndex: 107` - MSI's internal model ID for MPG 491CQP
- `ModeVersion: 59` - Configuration version
- `Version: "0_4"` - Data format version

## Useful Insights

### Discovery of New Features

The JSON reveals features we may not have fully documented:

- **AI_DualMode** (CmdType 153): Undocumented AI mode feature
- **V_SplitDetection** (CmdType 151): Vertical split screen detection
- **HaloDimming** (CmdType 155): OLED halo dimming control
- **Saturation/Hue controls**: Per-channel color adjustments

### Timing Information

The `DelayTime` field shows MSI uses 200ms delay between most commands,
with some exceptions:

- `PanelResolutionType`: 1000ms delay
- Status fields (`FreeSyncStatus`, etc.): 0ms delay (read-only)

This confirms our observation that no post-SET delay is strictly required,
but the app uses 200ms for safety.

### Hidden Features

Some features have `Visible: false`, indicating they exist in the protocol
but are hidden from the standard UI:

- KVMSettingChanged
- Various internal state tracking fields

## Future Research

To map CmdType values to USB HID feature codes, we would need to:

1. Capture USB traffic while Gaming Intelligence changes each setting
2. Correlate the CmdType with the observed USB HID command
3. Build a translation table

For now, this JSON serves as a reference for:

- Feature names and organization
- Default values per mode
- Discovering features we haven't yet validated
