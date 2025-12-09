# Known Issues

## Mode-Dependent Feature Locking

### Professional Mode Color Profiles Lock Settings
- **Affected modes**: sRGB, Adobe RGB, Display P3
- **Locked features**: Contrast, Color Temperature
- **Not locked**: Brightness (still adjustable)
- **Behavior**: Commands return success (5600+) but have no visible effect
- **Solution**: Switch to "User" mode (`msi-monitor set professional_mode 0`) for full control

## Features Not Working

### Unknown Feature 0x96
- **Status**: Broken - causes USB disconnect
- **Symptom**: Accessing this feature via USB HID causes device disconnect/reconnect
- **Notes**: Previously thought to be Pixel Shift, but actual Pixel Shift is at 0xB0. Purpose unknown.

## Features Needing Investigation

### OptixScope (Magnifying Zoom Overlay)
- **Status**: Feature exists, feature code unknown
- **Confirmed**: USB HID controllable (Windows MSI Gaming Intelligence can control it)
- **Tested and ruled out** (MPG 491CQP, 2024-12-09):
  - NOT 0x2A0 (that's ASPECT_RATIO, doesn't change with OptixScope state)
  - NOT 0x2A1, 0x2A2 (return error codes, not supported)
  - NOT 0x290, 0x2B0, 0x2C0, 0x2D0 (tested, no correlation)
- **Documentation confusion**: Docs claimed 0x2A0 with values 1000-1002 (size) and 2000-2002 (aspect), but testing disproved this
- **Real code**: To be discovered via systematic scanning or Windows USB capture analysis
- **Note**: ASPECT_RATIO (0x2A0) is a separate, working feature (values 0-6 for display scaling)

### Unknown Gaming Feature 0x290
- **Status**: Feature exists, responds to queries
- **Observed value**: 0 (consistent across multiple tests)
- **Tested**: Does not correlate with OptixScope state
- **Purpose**: Unknown - needs further investigation

### Unknown Feature 66 (0x66)
- **Status**: Unknown purpose
- **Hypothesis**: Possibly PBP-related

### Unknown Feature 6E (0x6E)
- **Status**: Unknown purpose

### Unknown Feature 93 (0x93)
- **Status**: Unknown purpose
- **Hypothesis**: Possibly HDR or dimming related

## Protocol Issues

### High-byte String Values
- **Issue**: p140 identifier contains high byte (0x9B) that gets filtered
- **Details**: Monitor returns `0x30 0x30 0x9B` for uart_version, but non-ASCII byte is stripped
- **Impact**: Device identification incomplete (shows "00" instead of full 3-byte sequence)

## Verified Working Features

### USB HID Tested and Confirmed (2024-12-09)
- **Aspect Ratio** (0x2A0) - Display scaling modes (Auto, 4:3, 16:9, 1:1, 32:9)
- **AI Vision / Night Vision** (0x2B0) - Image enhancement modes

### Previously Verified
- Brightness
- Contrast
- Sharpness
- Color Temperature (R/G/B)
- Gaming Mode
- Black Equalizer
- Response Time
- FPS Counter + Position
- Crosshair + Style + Color
- Adaptive Sync
- Input Source
- KVM Mode
- Audio Volume
- HDMI CEC
- Display Info Overlay
- Type-C PD Charge
- And many more...
