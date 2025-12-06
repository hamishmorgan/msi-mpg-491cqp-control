# MSI MPG 491CQP Control Library - API Documentation

Python library for controlling the MSI MPG 491CQP ultrawide monitor via DDC/CI and USB HID protocols.

---

## Installation

```bash
# From source
git clone https://github.com/username/msi-mpg-491cqp-control.git
cd msi-mpg-491cqp-control
pip install -e .

# Dependencies
sudo apt install ddcutil i2c-tools
pip install hidapi
```

### Permissions Setup

**I2C (DDC/CI) Access**:
```bash
# Add user to i2c group
sudo usermod -a -G i2c $USER

# Load i2c-dev module
sudo modprobe i2c-dev
echo "i2c-dev" | sudo tee -a /etc/modules
```

**USB HID Access**:
```bash
# Create udev rule
sudo tee /etc/udev/rules.d/99-msi-monitor.rules << 'EOF'
# MSI Gaming Controller (USB HID for KVM control)
SUBSYSTEM=="usb", ATTR{idVendor}=="1462", ATTR{idProduct}=="3fa4", MODE="0666"
SUBSYSTEM=="hidraw", ATTRS{idVendor}=="1462", ATTRS{idProduct}=="3fa4", MODE="0666"
EOF

# Reload rules
sudo udevadm control --reload-rules
sudo udevadm trigger
```

---

## Quick Start

### Basic Usage

```python
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input, KVMMode

# Initialize monitor control
monitor = MSI_MPG_491CQP(i2c_bus="/dev/i2c-0")

# Check current video input
current_input = monitor.get_input()
print(f"Current input: {current_input.name}")  # e.g., "DP1"

# Switch video input
monitor.set_input(Input.HDMI1)

# Set KVM mode
monitor.set_kvm_mode(KVMMode.AUTO)
```

### Command-Line Interface

```bash
# Check status
msi-kvm status

# Switch video input
msi-kvm switch dp1
msi-kvm switch hdmi2

# Control KVM switching
msi-kvm kvm auto      # Auto-follow video input
msi-kvm kvm upstream  # Lock to upstream USB port
msi-kvm kvm typec     # Lock to Type-C USB port

# Read vendor codes
msi-kvm vendor
```

---

## API Reference

### `MSI_MPG_491CQP` Class

Main controller class for monitor operations.

#### Constructor

```python
MSI_MPG_491CQP(i2c_bus: str = "/dev/i2c-0")
```

**Parameters**:
- `i2c_bus`: I2C device path (default: `/dev/i2c-0`)

**Example**:
```python
# Find your I2C bus
# Run: ddcutil detect
monitor = MSI_MPG_491CQP(i2c_bus="/dev/i2c-0")
```

#### Device Constants

```python
MSI_MPG_491CQP.USB_VID  # 0x1462 (MSI vendor ID)
MSI_MPG_491CQP.USB_PID  # 0x3FA4 (MSI Gaming Controller)
```

---

### Video Input Control

#### `get_input() -> Input`

Get current video input source.

**Returns**: `Input` enum value (`DP1`, `DP2`, `HDMI1`, `HDMI2`)

**Example**:
```python
current = monitor.get_input()
print(f"Current input: {current.name}")  # "DP1"
print(f"VCP code: 0x{current.value:02X}")  # "0x0F"
```

**VCP Code**: `0x60` (standard DDC/CI input select)

#### `set_input(input: Input)`

Switch to specified video input.

**Parameters**:
- `input`: Target input source (from `Input` enum)

**Example**:
```python
from msi_mpg_control.msi_kvm import Input

monitor.set_input(Input.DP1)    # DisplayPort 1
monitor.set_input(Input.DP2)    # DisplayPort 2
monitor.set_input(Input.HDMI1)  # HDMI 1
monitor.set_input(Input.HDMI2)  # HDMI 2
```

**Note**: Monitor takes ~2 seconds to switch inputs.

---

### KVM Control

#### `set_kvm_mode(mode: KVMMode)`

Set KVM (keyboard/mouse) switching mode.

**Parameters**:
- `mode`: KVM mode (from `KVMMode` enum)

**Modes**:
- `KVMMode.AUTO` (0): USB follows active video input (default)
- `KVMMode.UPSTREAM` (1): USB fixed to upstream port
- `KVMMode.TYPEC` (2): USB fixed to Type-C port

**Example**:
```python
from msi_mpg_control.msi_kvm import KVMMode

# Auto-switch USB with video input (default behavior)
monitor.set_kvm_mode(KVMMode.AUTO)

# Lock USB to upstream port (doesn't switch with video)
monitor.set_kvm_mode(KVMMode.UPSTREAM)

# Lock USB to Type-C port
monitor.set_kvm_mode(KVMMode.TYPEC)
```

**⚠ Warning**: If you switch USB to a different computer, this function may lose access to the monitor's USB HID device!

**Protocol**: Uses USB HID feature code `008>0` (0x08E0)
- Command format: `[5b][008>0][mode_3digits]`
- Character `>` represents hex digit `E` (ASCII 0x3E = 0x0E + 0x30)

---

### VCP Feature Access (Advanced)

#### `get_vcp(code: int) -> dict`

Read VCP (VESA Control Protocol) feature code.

**Parameters**:
- `code`: VCP feature code (0x00-0xFF)

**Returns**: Dictionary with keys `code`, `mh`, `ml`, `sh`, `sl`

**Example**:
```python
# Read brightness (VCP 0x10)
result = monitor.get_vcp(0x10)
brightness = result['sl']  # Current brightness
max_brightness = result['ml']  # Maximum value

print(f"Brightness: {brightness}/{max_brightness}")
```

#### `set_vcp(code: int, value: int)`

Write VCP feature code.

**Parameters**:
- `code`: VCP feature code (0x00-0xFF)
- `value`: Value to set (0x00-0xFF)

**Example**:
```python
# Set brightness to 75
monitor.set_vcp(0x10, 75)

# Set contrast to 80
monitor.set_vcp(0x12, 80)
```

#### Vendor-Specific VCP Codes

```python
# Read manufacturer-specific codes
code_e6 = monitor.get_vendor_code_e6()  # VCP 0xE6
code_f1 = monitor.get_vendor_code_f1()  # VCP 0xF1
code_f4 = monitor.get_vendor_code_f4()  # VCP 0xF4
code_fe = monitor.get_vendor_code_fe()  # VCP 0xFE
code_ff = monitor.get_vendor_code_ff()  # VCP 0xFF
```

**Note**: Purpose of vendor codes unknown - documented for reference.

---

## Enums

### `Input`

Video input sources.

| Value | VCP Code | Description |
|-------|----------|-------------|
| `Input.DP1` | 0x0F | DisplayPort 1 |
| `Input.DP2` | 0x10 | DisplayPort 2 |
| `Input.HDMI1` | 0x11 | HDMI port 1 |
| `Input.HDMI2` | 0x12 | HDMI port 2 |

### `KVMMode`

USB keyboard/mouse switching modes.

| Value | Mode | Description |
|-------|------|-------------|
| `KVMMode.AUTO` | 0 | USB follows active video input |
| `KVMMode.UPSTREAM` | 1 | USB fixed to upstream port |
| `KVMMode.TYPEC` | 2 | USB fixed to Type-C port |

---

## Protocol Details

### DDC/CI (I2C)
- Used for video input switching and VCP features
- Standard VESA MCCS protocol
- Requires `ddcutil` and I2C permissions

### USB HID
- Used for KVM mode control
- MSI Gaming Controller device (VID 0x1462, PID 0x3FA4)
- Custom ASCII protocol over HID reports
- Requires USB permissions (udev rule)

**USB HID Protocol**:
```
Report ID: 0x01
Command:   ASCII string terminated with \r
Format:    [5b][feature_5chars][value_3digits]\r

Feature codes: 5-character hex encoded as ASCII 0x30-0x3F
- Digits 0-9 → '0'-'9' (standard)
- Digits A-F → ':;<=>?' (MSI encoding: hex_digit + '0')
```

See **[USB HID Protocol Spec](../../docs/protocol/USB-HID-PROTOCOL-SPEC.md)** for details.

---

## Examples

### Example 1: Multi-PC KVM Setup

```python
#!/usr/bin/env python3
"""
Auto-switch USB based on active video input.
Useful for dual-PC setups.
"""
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input, KVMMode
import time

monitor = MSI_MPG_491CQP()

# Set to auto-switch mode
monitor.set_kvm_mode(KVMMode.AUTO)
print("KVM set to AUTO mode - USB follows video input")

# Monitor current input
while True:
    current = monitor.get_input()
    print(f"Current input: {current.name}")
    time.sleep(5)
```

### Example 2: Quick Input Switcher

```python
#!/usr/bin/env python3
"""
Quick hotkey to toggle between two PCs.
"""
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input

monitor = MSI_MPG_491CQP()

# Get current input
current = monitor.get_input()

# Toggle between DP1 (work PC) and HDMI1 (gaming PC)
if current == Input.DP1:
    print("Switching to Gaming PC (HDMI1)")
    monitor.set_input(Input.HDMI1)
else:
    print("Switching to Work PC (DP1)")
    monitor.set_input(Input.DP1)
```

### Example 3: Lock USB to Specific Computer

```python
#!/usr/bin/env python3
"""
Lock USB keyboard/mouse to one computer while
switching video between multiple sources.
"""
from msi_mpg_control.msi_kvm import MSI_MPG_491CQP, Input, KVMMode

monitor = MSI_MPG_491CQP()

# Lock USB to upstream port (don't switch with video)
monitor.set_kvm_mode(KVMMode.UPSTREAM)
print("USB locked to upstream port")

# Now you can switch video freely without affecting USB
monitor.set_input(Input.HDMI1)  # Watch a movie
# ... keyboard/mouse still work on upstream PC
```

---

## Troubleshooting

### "Failed to connect" / Permission Denied

**I2C/DDC Issues**:
```bash
# Check if monitor detected
ddcutil detect

# Check I2C permissions
ls -la /dev/i2c-*

# Add user to i2c group
sudo usermod -a -G i2c $USER
# Log out and back in
```

**USB HID Issues**:
```bash
# Check if device exists
lsusb | grep 1462

# Check hidraw permissions
ls -la /dev/hidraw*

# Verify udev rule
cat /etc/udev/rules.d/99-msi-monitor.rules

# Reload udev
sudo udevadm control --reload-rules
sudo udevadm trigger
```

### KVM Control Not Working

1. **Check USB connection**: Ensure monitor's upstream USB is connected
2. **Verify device**: `lsusb | grep 1462:3fa4`
3. **Test basic HID**: Run `tests/test_single_set.py 008>0 0`
4. **Check permissions**: `ls -la /dev/hidraw*` (should show 0666)

### Input Switching Slow

Normal! Monitor takes ~2 seconds to switch inputs. DDC/CI commands may take up to 1 second to execute.

---

## Limitations

- **DDC/CI**: Requires working I2C connection (may not work over USB-C on some systems)
- **USB HID**: Only works when monitor USB upstream is connected to controlling PC
- **KVM control**: Switching USB away from current PC loses access to USB HID device
- **Monitor-specific**: Tested only on MSI MPG 491CQP (may work on other MSI Gaming series)

---

## See Also

- **[Protocol Documentation](../../docs/protocol/)** - Complete protocol specifications
- **[Test Scripts](../../tests/)** - Example code and validation tests
- **[Hardware Mods](../../docs/hardware/)** - Physical KVM button modifications

---

## License

See [LICENSE](../../LICENSE)

---

**Last Updated**: 2025-12-06
**Status**: Stable API
