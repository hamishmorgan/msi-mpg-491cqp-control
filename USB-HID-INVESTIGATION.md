# USB HID Investigation

## Key Discovery

KVM control is **NOT** via DDC/CI - it uses **USB HID** instead!

### The Device
```
Bus 005 Device 026: ID 1462:3fa4 Micro Star International MSI Gaming Controller
- Vendor ID: 0x1462 (MSI)
- Product ID: 0x3fa4 (matches monitor EDID product code!)
- Interface: HID (Human Interface Device)
- Linux device: /dev/hidraw2
```

### HID Endpoints
- **IN (0x81):** 64-byte interrupt endpoint (device → host)
- **OUT (0x02):** 64-byte interrupt endpoint (host → device)
- **Report Descriptor:** 95 bytes

## Setup

### 1. Install dependencies
```bash
# System packages
sudo apt install libusb-1.0-0-dev libudev-dev

# Python dependencies
uv sync
```

### 2. Configure device permissions
```bash
# Install udev rule for non-root access
sudo cp 99-msi-monitor.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger

# Then unplug/replug monitor USB or reboot
```

## Investigation Tools

### `hid-probe.py` - Direct HID communication

**Get device info:**
```bash
uv run hid-probe info
```

**Probe all feature reports:**
```bash
uv run hid-probe probe
```

**Listen for HID events (while manually switching KVM):**
```bash
uv run hid-probe listen --duration 30
```

**Send test command:**
```bash
uv run hid-probe send --data "01 02 03 04"
```

## Reverse Engineering Strategy

### Option A: Capture Windows Utility Traffic
1. Install Windows in VM
2. Pass through USB device (1462:3fa4) to VM
3. Install USBPcap/Wireshark on Windows
4. Capture USB traffic while using MSI utility
5. Analyze HID reports sent during KVM switching
6. Replicate commands on Linux

### Option B: Monitor HID Events
1. Run `sudo ./hid-probe.py listen --duration 60`
2. Manually switch KVM modes on monitor OSD
3. See if monitor sends HID reports when KVM changes
4. Reverse engineer the protocol from events

### Option C: Systematic Probing
1. Try common HID feature report IDs (probe command)
2. Send test commands and observe behavior
3. Monitor USB with `usbmon` kernel module
4. Brute-force explore command space

## What We Know

### DDC/CI (Video Only)
- VCP 0x60: Input switching (HDMI1/HDMI2/DP1/DP2)
- Works via `/dev/i2c-0`
- **Does NOT control KVM USB switching**

### USB HID (KVM Control)
- Device: `/dev/hidraw2` (1462:3fa4)
- 64-byte packets
- **Controls KVM mode:** Auto / Upstream / Type-C
- Protocol: **Unknown - needs reverse engineering**

## Next Steps

1. **Setup permissions:** Install udev rule (see Setup section)
2. **Run probe:** `uv run hid-probe probe`
3. **Listen for events:** `uv run hid-probe listen` (while switching KVM manually)
4. **If no events:** Need to capture Windows utility USB traffic
