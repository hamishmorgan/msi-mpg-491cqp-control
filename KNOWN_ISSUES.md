# Known Issues

## Features Not Working

### Pixel Shift (0x96)
- **Status**: Not working
- **Symptom**: Accessing this feature via USB HID causes device disconnect/reconnect
- **OSD Values**: Off, Slow, Normal, Fast
- **Notes**: Feature code confirmed as 0x96 (not 0x900). May require different command format or sequence.

## Features Needing Investigation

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

- Brightness
- Contrast
- Sharpness
- Color Temperature (R/G/B)
- Gaming Mode
- Black Equalizer
- Response Time
- FPS Counter + Position
- Crosshair + Style + Color
- Night Vision (5 modes)
- Adaptive Sync
- Input Source
- KVM Mode
- Audio Volume
- HDMI CEC
- Display Info Overlay
- Type-C PD Charge
- And many more...
