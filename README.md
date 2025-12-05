# MSI MPG 491CQP Monitor Control

Linux/macOS controller for the MSI MPG 491CQP monitor's KVM functionality.

## Quick Start - KVM Control

**One-time setup:** Set monitor KVM to "Auto" mode via OSD

**Then control KVM from command line:**
```bash
uv run msi-kvm switch hdmi1    # Switch to HDMI-1 (video + USB)
uv run msi-kvm switch hdmi2    # Switch to HDMI-2 (video + USB)
uv run msi-kvm switch dp1      # Switch to DisplayPort-1 (video + USB)
uv run msi-kvm switch dp2      # Switch to DisplayPort-2 (video + USB)
```

In Auto mode, USB follows video input automatically via DDC/CI control.

## Hardware Details
- **Model:** MSI MPG 491C OLED (Model code: FALCON)
- **Product Code:** 16296 (0x3fa8)
- **DDC/CI:** Supported via I2C bus `/dev/i2c-0`
- **VCP Version:** 2.1 (MCCS 2.0)

## What Works via DDC/CI

### Standard Input Switching
**VCP Code 0x60** (Input Source) - Confirmed working:
- `0x0f` - DisplayPort-1
- `0x10` - DisplayPort-2
- `0x11` - HDMI-1
- `0x12` - HDMI-2

**Usage:**
```bash
./test-switch.sh 0x11  # Switch to HDMI-1
./test-switch.sh 0x10  # Switch to DisplayPort-2
```

### Other Standard Controls
- Brightness (0x10)
- Contrast (0x12)
- Audio volume (0x62)
- Color temperature (0x14, 0x0C)
- RGB gains (0x16, 0x18, 0x1A)
- Power mode (0xD6)
- OSD settings (0xCA, 0xCC)

## Manufacturer-Specific VCP Codes

Probing revealed **5 responsive vendor codes** that may control KVM functionality:

| Code | Current Value | Notes |
|------|---------------|-------|
| 0xE6 | `0x00010001` | Unknown function |
| 0xF1 | `0x00000000` | Unknown function |
| 0xF4 | `0x00000000` | Unknown function |
| 0xFE | `0x00000000` | Unknown function |
| 0xFF | `0x00010000` | Advertised in capabilities |

**Hypothesis:** One or more of these codes likely controls:
- KVM USB switching (independent of video input)
- KVM mode enable/disable
- USB upstream port selection

## Next Steps

### A. Test Input Switching Behavior
1. Connect USB devices to monitor's KVM ports
2. Test if `VCP 0x60` input switching automatically switches USB
3. If yes: **Problem solved** - just use standard DDC/CI
4. If no: Proceed to reverse engineering

### B. Reverse Engineer Windows Utility
**If standard input switching doesn't trigger KVM USB:**

1. **Traffic capture approach:**
   - Install Windows utility on VM
   - Use Wireshark + USBPcap to capture I2C/USB traffic
   - Compare DDC commands when using Windows KVM vs manual input switch
   - Identify vendor-specific VCP commands

2. **Binary analysis approach:**
   - Reverse engineer Windows utility executable
   - Extract command sequences for KVM control
   - Identify VCP write patterns to codes 0xE6/0xF1/0xF4/0xFE/0xFF

3. **Experimentation approach:**
   - Systematically write test values to vendor codes
   - Monitor USB device enumeration while testing
   - Document which values trigger USB switching

### C. Build Native Controller
Once protocol is understood:
- Python library using `ddcutil` or direct I2C
- CLI tool for scripting
- Optional: GUI or system tray applet
- macOS support via DDC APIs

## Tools

- `test-switch.sh` - Switch video inputs via DDC/CI
- `probe-vendor-codes.sh` - Scan for manufacturer-specific VCP codes

## Dependencies

### System packages
```bash
sudo apt install ddcutil ddccontrol libusb-1.0-0-dev libudev-dev
```

### Python dependencies (managed by uv)
```bash
# Install uv if not already installed
curl -LsSf https://astral.sh/uv/install.sh | sh

# Sync dependencies
uv sync
```

### HID device permissions
To access the monitor's HID device without sudo:
```bash
sudo cp 99-msi-monitor.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger
```

Then unplug and replug the monitor's USB cable, or reboot.

## Monitor Capabilities Summary

Full capabilities output available via `ddcutil capabilities`.

Key specs:
- **Controller:** Novatek
- **Display Tech:** Active Matrix LCD (OLED)
- **Usage Time:** Readable via VCP 0xC0
- **Firmware:** Version readable via VCP 0xC9
