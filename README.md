# MSI MPG 491CQP Monitor Control

Linux/macOS controller for the MSI MPG 491CQP monitor's KVM functionality.

## Quick Start - KVM Control

### Switch Video + USB Together (Recommended)
```bash
# First, enable Auto mode (USB follows video input)
uv run msi-kvm kvm auto

# Then switch inputs (video + USB automatically follow)
uv run msi-kvm switch hdmi1    # Switch to HDMI-1 (video + USB)
uv run msi-kvm switch hdmi2    # Switch to HDMI-2 (video + USB)
uv run msi-kvm switch dp1      # Switch to DisplayPort-1 (video + USB)
uv run msi-kvm switch dp2      # Switch to DisplayPort-2 (video + USB)
```

### Manual KVM Mode Control
```bash
uv run msi-kvm kvm auto        # Auto-switch USB with video (recommended)
uv run msi-kvm kvm upstream    # Lock USB to upstream port
uv run msi-kvm kvm typec       # Lock USB to Type-C port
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

## How It Works

### Video Input Switching
Uses standard DDC/CI VCP code **0x60** (Input Source) to switch monitor video input.

### USB Switching
Monitor has built-in **KVM Auto mode** that automatically switches USB devices to follow the active video input. No additional USB commands needed.

**One-time setup:** Set "KVM Mode" to "Auto" in monitor OSD (Settings → KVM → Mode → Auto)

### Sleeping Computers
For switching to sleeping/powered-off computers, use the Wake-on-LAN integration:
```bash
uv run msi-kvm-wake hdmi2  # Wakes computer via WoL, then switches
```

See `SLEEP-WORKAROUNDS.md` for setup details.

## Investigation Results

Extensive reverse engineering successfully completed:

✅ **Video switching** - VCP 0x60 works perfectly
✅ **USB switching** - Works via monitor's Auto mode
✅ **KVM mode control** - USB HID protocol reverse engineered and working!
✅ **Windows utility** - Uses DDC/CI for video switching (VCP 0x60)
✅ **Wake-on-LAN** - Solves sleeping computer issue

### What We Tested

1. **USB HID** - Wireshark capture confirmed Windows utility doesn't use USB HID (only 3 enumeration packets)
2. **Vendor VCP codes** - Tested 0xE6, 0xF1, 0xF4, 0xFE, 0xFF - all read-only or non-functional
3. **JSON config analysis** - MSI tool's config shows KVM settings have no DDC/CI mapping (`CmdByte: null`)
4. **Direct code testing** - Codes 0x5C, 0x69, 0x83-0x87 all return "unsupported"
5. **Manual analysis** - Confirmed three KVM modes (Auto/Upstream/Type C)

### Protocol Discovery

**Method:** Reverse engineering via:
1. Decompiled MSI Gaming Intelligence .NET application
2. Windows USB packet capture (Wireshark/USBPcap)
3. Protocol analysis and testing

**Discovery:** Monitor uses custom ASCII protocol over USB HID device (1462:3fa4):
- **Report ID:** 0x01 (critical - 0x00 doesn't work!)
- **Command format:** `5b008>VVVV\r` where VVVV = mode (0000=Auto, 0001=Upstream, 0002=Type-C)
- **Transport:** USB HID interrupt endpoint, 65-byte reports

See `USB-CAPTURE-ANALYSIS.md` and `KVM-PROTOCOL-DISCOVERED.md` for complete technical details.

## Manufacturer-Specific VCP Codes

Probing revealed **5 responsive vendor codes:**

| Code | Current Value | Writable | Notes |
|------|---------------|----------|-------|
| 0xE6 | `0x00010001` | No | Unknown function |
| 0xF1 | `0x00000000` | No | Unknown function |
| 0xF4 | `0x00000000` | No | Unknown function |
| 0xFE | `0x00000000` | No | Unknown function |
| 0xFF | `0x00010000` | No | Listed in capabilities, read-only |

**None of these control KVM mode.** Tested exhaustively - all are either read-only or have no effect on KVM functionality.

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
