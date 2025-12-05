# Quick Start Guide

## KVM Control Solution ✓

The MSI MPG 491CQP KVM can be fully controlled via DDC/CI when in Auto mode!

## Setup

1. **Install dependencies** (if not done already):
   ```bash
   sudo apt install ddcutil libusb-1.0-0-dev libudev-dev
   uv sync
   ```

2. **Set monitor KVM to "Auto" mode** (via monitor OSD - one time setup)

## Usage

### Full KVM Switching (Video + USB)
```bash
# Check current input
uv run msi-kvm status

# Switch KVM (video + USB automatically follows in Auto mode)
uv run msi-kvm switch hdmi1    # Switch to HDMI-1
uv run msi-kvm switch hdmi2    # Switch to HDMI-2
uv run msi-kvm switch dp1      # Switch to DisplayPort-1
uv run msi-kvm switch dp2      # Switch to DisplayPort-2
```

**Note:** USB switching takes ~5 seconds (physical disconnect/reconnect)

### Monitor VCP Codes
```bash
# Watch for changes (manual testing)
uv run watch-kvm-codes

# With logging
uv run watch-kvm-codes --log kvm-changes.log

# Custom interval
uv run watch-kvm-codes --interval 0.5
```

### HID Device Investigation (Requires udev rule)

**First, install the udev rule for non-root access:**
```bash
sudo cp 99-msi-monitor.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger
# Then unplug/replug monitor USB or reboot
```

**Then use the HID probe tool:**
```bash
# Get device info
uv run hid-probe info

# Probe all HID feature reports
uv run hid-probe probe

# Listen for HID events (try switching KVM manually while this runs)
uv run hid-probe listen --duration 30

# Send test command
uv run hid-probe send --data "01 02 03 04"
```

## Next Investigation Steps

### 1. Test if KVM sends HID events
```bash
uv run hid-probe listen --duration 60
```
While this is running, manually switch KVM modes on the monitor (Auto/Upstream/Type-C).
If events are captured, we can reverse engineer the protocol!

### 2. Probe HID feature reports
```bash
uv run hid-probe probe
```
This scans all possible HID feature report IDs (0x00-0xFF) to see what the device exposes.

### 3. Capture Windows utility traffic (if above fails)
- Set up Windows VM
- Pass through USB device (1462:3fa4)
- Install Wireshark + USBPcap
- Capture USB traffic while using MSI KVM utility
- Analyze HID reports

## Project Structure

```
.
├── src/msi_mpg_control/    # Python package
│   ├── msi_kvm.py          # DDC/CI control (video switching)
│   ├── hid_probe.py        # HID device communication
│   └── watch_kvm_codes.py  # VCP code monitor
├── test-switch.sh          # Quick DDC input switch script
├── probe-vendor-codes.sh   # One-time vendor code scan
├── monitor-vendor-codes.sh # Live vendor code monitor (bash)
├── watch-kvm-codes.sh      # Live vendor code monitor (bash)
├── 99-msi-monitor.rules    # udev rule for HID access
├── pyproject.toml          # Python project config
├── README.md               # Full project documentation
└── USB-HID-INVESTIGATION.md # HID reverse engineering guide
```

## Key Findings So Far

1. **DDC/CI (VCP 0x60)** controls video input switching ONLY
2. **USB HID device** (1462:3fa4 at /dev/hidraw2) likely controls KVM
3. **KVM modes don't trigger VCP code changes** - separate protocol
4. **Need to reverse engineer** the HID protocol used by Windows utility

## Resources

- Main docs: `README.md`
- USB HID investigation: `USB-HID-INVESTIGATION.md`
- VCP capabilities: Run `ddcutil capabilities`
