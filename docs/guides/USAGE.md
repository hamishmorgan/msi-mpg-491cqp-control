# MSI MPG 491CQP Control - Usage Guide

Quick start guide for controlling your MSI MPG 491CQP ultrawide monitor programmatically.

---

## What Can You Control?

✅ **Video Input Switching** - Switch between DP1, DP2, HDMI1, HDMI2
✅ **KVM Mode** - Control USB keyboard/mouse switching
✅ **Display Settings** - Brightness, contrast, sharpness (via DDC/CI)
✅ **Gaming Features** - Game mode, black equalizer, response time

---

## Installation

### 1. Install Dependencies

```bash
# System packages
sudo apt install ddcutil i2c-tools python3-pip

# Python package
pip install hidapi
```

### 2. Set Up Permissions

**I2C Access** (for video input switching):
```bash
sudo usermod -a -G i2c $USER
sudo modprobe i2c-dev
echo "i2c-dev" | sudo tee -a /etc/modules
```

**USB HID Access** (for KVM control):
```bash
sudo tee /etc/udev/rules.d/99-msi-monitor.rules << 'EOF'
SUBSYSTEM=="usb", ATTR{idVendor}=="1462", ATTR{idProduct}=="3fa4", MODE="0666"
SUBSYSTEM=="hidraw", ATTRS{idVendor}=="1462", ATTRS{idProduct}=="3fa4", MODE="0666"
EOF

sudo udevadm control --reload-rules
sudo udevadm trigger
```

**Log out and back in** for group changes to take effect.

### 3. Install This Project

```bash
git clone https://github.com/username/msi-mpg-491cqp-control.git
cd msi-mpg-491cqp-control
pip install -e .
```

### 4. Verify Setup

```bash
# Test DDC/CI
ddcutil detect

# Test Python import
python3 -c "from msi_mpg_control.msi_kvm import MSI_MPG_491CQP; print('✓ OK')"
```

---

## Command-Line Usage

### Check Status

```bash
msi-kvm status
# Output: Current input: DP1
```

### Switch Video Input

```bash
# Switch to DisplayPort 1
msi-kvm switch dp1

# Switch to HDMI 2
msi-kvm switch hdmi2

# All options: dp1, dp2, hdmi1, hdmi2
```

### Control KVM (USB Switching)

```bash
# Auto-switch USB with video input (default)
msi-kvm kvm auto

# Lock USB to upstream port
msi-kvm kvm upstream

# Lock USB to Type-C port
msi-kvm kvm typec
```

### Read Vendor Codes

```bash
msi-kvm vendor
# Shows manufacturer-specific VCP codes
```

---

## Python API Usage

### Basic Example

```python
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input, KVMMode

# Initialize
monitor = MSI_MPG_491CQP()

# Check current input
current = monitor.get_input()
print(f"Current: {current.name}")  # e.g., "DP1"

# Switch input
monitor.set_input(Input.HDMI1)

# Control KVM
monitor.set_kvm_mode(KVMMode.AUTO)
```

### Full API Documentation

See **[API Documentation](../../src/msi_mpg_control/README.md)** for complete reference.

---

## Common Use Cases

### 1. Dual-PC Setup (Work + Gaming)

**Goal**: One monitor, two PCs, easy switching

```python
#!/usr/bin/env python3
"""
Quick toggle between Work PC (DP1) and Gaming PC (HDMI1)
Bind this to a hotkey!
"""
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input

monitor = MSI_MPG_491CQP()
current = monitor.get_input()

if current == Input.DP1:
    print("→ Switching to Gaming PC")
    monitor.set_input(Input.HDMI1)
else:
    print("→ Switching to Work PC")
    monitor.set_input(Input.DP1)
```

**Usage**:
```bash
# Save as ~/scripts/toggle-pc.py
chmod +x ~/scripts/toggle-pc.py

# Bind to hotkey (e.g., Super+F12) in your DE
```

### 2. Share Keyboard/Mouse Across PCs

**Goal**: Use one keyboard/mouse for multiple PCs connected to monitor

**Option A**: Auto-follow video input (default)
```bash
msi-kvm kvm auto
# USB switches when you change video input
```

**Option B**: Lock USB to main PC
```bash
msi-kvm kvm upstream
# Video switches, but keyboard/mouse stay on main PC
```

**Use case**: Watch video on secondary PC while typing on main PC

### 3. Automated Input Switching

**Goal**: Auto-switch based on PC activity

```python
#!/usr/bin/env python3
"""
Monitor PC activity and auto-switch inputs.
Switch to gaming PC when game launches.
"""
import psutil
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input

monitor = MSI_MPG_491CQP()

while True:
    # Check if game is running
    if "steam" in (p.name().lower() for p in psutil.process_iter()):
        monitor.set_input(Input.HDMI1)  # Gaming PC
    else:
        monitor.set_input(Input.DP1)    # Work PC

    time.sleep(10)
```

### 4. Stream Deck / Macro Pad Integration

**Goal**: Physical buttons to switch inputs

```python
#!/usr/bin/env python3
"""
Stream Deck button handler
Usage: streamdeck-ui → Custom Command → python3 switch-hdmi1.py
"""
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input

monitor = MSI_MPG_491CQP()
monitor.set_input(Input.HDMI1)
print("✓ Switched to HDMI1")
```

Create separate scripts for each input, bind to Stream Deck buttons.

### 5. Lock USB While Watching Content

**Goal**: Watch Netflix on laptop, but use keyboard on desktop

```bash
# 1. Lock USB to desktop (upstream)
msi-kvm kvm upstream

# 2. Switch video to laptop (HDMI)
msi-kvm switch hdmi2

# Now: Video shows laptop, keyboard/mouse control desktop
```

**Restore**:
```bash
msi-kvm kvm auto      # Auto-follow again
msi-kvm switch dp1    # Back to desktop
```

---

## Hotkey Setup (Linux)

### GNOME/Ubuntu

1. Settings → Keyboard → Custom Shortcuts
2. Add new shortcut:
   - Name: "Toggle Monitor Input"
   - Command: `/path/to/toggle-pc.py`
   - Shortcut: `Super+F12` (or your choice)

### KDE Plasma

1. System Settings → Shortcuts → Custom Shortcuts
2. New → Global Shortcut → Command/URL
3. Configure trigger and command

### i3/Sway

Add to config:
```
bindsym $mod+F12 exec /path/to/toggle-pc.py
```

---

## Troubleshooting

### "Permission denied" errors
→ Check you're in `i2c` group and have udev rules set up
→ See **[Troubleshooting Guide](TROUBLESHOOTING.md)**

### Input switching is slow (2-3 seconds)
→ **Normal!** Monitor physically switches inputs, takes time
→ DDC/CI protocol is also inherently slow

### KVM mode not working
→ Ensure monitor's USB upstream cable connected to your PC
→ Check monitor OSD: Settings → KVM → Enabled
→ Test with: `python test_single_set.py 008>0 0`

### Commands work but monitor doesn't change
→ Check feature code format (5 chars: `"00400"` not `"400"`)
→ Check value range (see [VALIDATED-SET-COMMANDS.md](../protocol/VALIDATED-SET-COMMANDS.md))
→ Add delay: `time.sleep(0.5)` after SET commands

**Full troubleshooting**: See **[TROUBLESHOOTING.md](TROUBLESHOOTING.md)**

---

## Safety Notes

✅ **Safe Commands** (Read-only):
- `get_input()` - Check current input
- `get_vcp()` - Read any setting

⚠ **Use Carefully**:
- `set_kvm_mode()` - Can switch USB away from current PC!
- `set_vcp()` - Can change display settings

💡 **Best Practice**:
- Test with `test_single_set.py` first
- Read current value before changing
- Use validated value ranges

---

## Examples Directory

See **[tests/](../../tests/)** for more examples:

- `test_single_set.py` - Test individual commands
- `test_set_commands.py` - Interactive testing with verification
- `test_all_validated_commands.py` - Batch testing

---

## Advanced: Direct USB HID Control

For features not in the API, use the protocol directly:

```python
import hid

# Open device
dev = hid.device()
dev.open(0x1462, 0x3FA4)

# Build command: SET brightness (feature 00400) to 75
cmd = "5b00400075\r"
report = bytearray(65)
report[0] = 0x01  # Report ID
report[1:1+len(cmd)] = cmd.encode('ascii')

# Send
dev.write(bytes(report))
dev.close()
```

**Protocol**: See **[USB HID Protocol Spec](../protocol/USB-HID-PROTOCOL-SPEC.md)**

---

## What's Next?

### Learn More
- **[Protocol Documentation](../protocol/)** - Understand how it works
- **[Hardware Mods](../hardware/)** - Physical KVM button mod
- **[API Reference](../../src/msi_mpg_control/README.md)** - Complete API

### Contribute
- Found a new feature? Document it!
- Created a cool script? Share it!
- See [PROJECT-STATUS.md](../research/PROJECT-STATUS.md) for TODOs

---

## Quick Reference Card

```bash
# Status
msi-kvm status

# Switch Input
msi-kvm switch dp1|dp2|hdmi1|hdmi2

# KVM Mode
msi-kvm kvm auto|upstream|typec

# Python
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input, KVMMode
m = MSI_MPG_491CQP()
m.get_input()              # Check current
m.set_input(Input.HDMI1)   # Switch input
m.set_kvm_mode(KVMMode.AUTO)  # Control USB
```

---

**Need Help?** See **[TROUBLESHOOTING.md](TROUBLESHOOTING.md)**

**Last Updated**: 2025-12-06
