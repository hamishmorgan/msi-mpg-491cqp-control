# Investigation Findings

## KVM Control Mechanism Discovery

### Test: HID Event Monitoring
**Date:** 2025-12-05
**Method:** Used `hid-probe listen` while manually switching KVM modes

**Result:** USB device **physically disconnects and reconnects** during KVM switch.

### Kernel Evidence
```
[  724.933679] usb 5-2.3: USB disconnect, device number 12
[  729.923712] usb 5-2.3: New USB device found, idVendor=1462, idProduct=3fa4
```

All USB devices on the hub disconnect for ~5 seconds, then reconnect.

## Conclusion: Hardware KVM Switch

The KVM is a **physical USB switch**, not software-controlled:

### How It Works
- Monitor has multiple USB upstream ports (one per video input)
- KVM electronically switches which upstream port connects to the internal USB hub
- During switch: all USB devices disconnect/reconnect (like unplugging/replugging)

### KVM Modes
1. **Auto** - Likely follows video input (VCP 0x60) or detects USB activity
2. **Upstream (this computer)** - Forces USB to current video input's upstream port
3. **Type-C** - Forces USB to Type-C upstream port

### HID Device Purpose
The USB HID device (1462:3fa4 "MSI Gaming Controller") is:
- ✗ NOT for controlling KVM switches (it disconnects during switching!)
- ? Possibly for reading monitor state
- ? Possibly for controlling RGB/profiles/other features
- Need to investigate what it actually does

## Next Investigation Steps

### Option 1: DDC/CI Control
Test if there's a DDC/CI command that triggers KVM switching:
- VCP 0x60 controls video input
- Could there be a separate VCP code for "USB follows video"?
- Could one of the vendor codes (0xE6, 0xF1, 0xF4, 0xFE, 0xFF) control KVM mode?

### Option 2: Auto Mode Analysis
If KVM "Auto" mode follows video input:
- Switching video via `ddcutil setvcp 60 0x11` should auto-switch USB
- This would give us KVM control via DDC/CI alone
- Need to test with actual USB devices connected

### Option 3: Accept Physical-Only KVM
If no software control exists:
- KVM can only be controlled via monitor OSD
- Focus on DDC/CI for video switching only
- Document that USB switching is automatic or manual-only

## Test Results

**Test: Auto Mode behavior**
1. Set KVM to "Auto" mode in monitor OSD ✓
2. Connect USB devices to monitor's USB ports ✓
3. Use DDC/CI to switch video inputs: `ddcutil setvcp 60 0x11` ✓
4. Check if USB devices follow video input automatically ✓

**Result: SUCCESS!** USB devices follow video input when KVM is in Auto mode.

## Final Solution

### KVM Control Method
**DDC/CI (VCP 0x60) + Auto Mode**

1. **One-time setup:** Set monitor KVM to "Auto" mode via OSD
2. **Control:** Use DDC/CI to switch video inputs
3. **Result:** USB automatically follows video input

### Commands
```bash
uv run msi-kvm switch hdmi1    # Full KVM switch to HDMI-1
uv run msi-kvm switch hdmi2    # Full KVM switch to HDMI-2
uv run msi-kvm switch dp1      # Full KVM switch to DP-1
uv run msi-kvm switch dp2      # Full KVM switch to DP-2
```

### How It Works
- **VCP 0x60** switches video input via DDC/CI over HDMI
- **Auto mode** makes USB follow video input automatically
- **Physical switch** happens ~5 seconds after video switch (USB disconnects/reconnects)
- **No USB HID control needed** - the HID device is not involved in KVM switching

### Limitations
- Requires KVM set to "Auto" mode (cannot programmatically change KVM mode)
- USB switching has ~5 second delay (physical disconnect/reconnect)
- If KVM is set to manual mode (Upstream/Type-C), USB won't follow video
