# MSI MPG 491CQP Control - Troubleshooting Guide

Common issues and solutions for monitor control via DDC/CI and USB HID.

---

## Quick Diagnostics

Run these commands first to identify the problem:

```bash
# Check if monitor detected via DDC/CI
ddcutil detect

# Check USB HID device
lsusb | grep 1462

# Check I2C permissions
ls -la /dev/i2c-*

# Check hidraw permissions
ls -la /dev/hidraw*

# Test basic HID communication
cd tests && python test_single_set.py 008>0 0
```

---

## DDC/CI Issues (Video Input Switching)

### Issue: `ddcutil detect` shows "No displays found"

**Causes**:
1. I2C/DDC not enabled in monitor OSD
2. Wrong video cable (USB-C may not support DDC)
3. I2C modules not loaded
4. Wrong I2C bus

**Solutions**:

```bash
# 1. Load I2C kernel modules
sudo modprobe i2c-dev
echo "i2c-dev" | sudo tee -a /etc/modules

# 2. Check all I2C buses
ddcutil detect --verbose

# 3. Try specific bus
ddcutil --bus 0 detect
ddcutil --bus 1 detect

# 4. Check dmesg for I2C errors
dmesg | grep i2c
```

**Monitor Settings**:
- Check OSD → Settings → DDC/CI → Ensure **enabled**
- Try different video cable (DisplayPort usually works best)

### Issue: "Permission denied" accessing `/dev/i2c-*`

**Solution**: Add user to `i2c` group

```bash
# Add current user to i2c group
sudo usermod -a -G i2c $USER

# Verify membership
groups $USER

# Create i2c group if it doesn't exist
sudo groupadd i2c
sudo usermod -a -G i2c $USER

# Set I2C device permissions
sudo chmod a+rw /dev/i2c-*

# Log out and back in for group changes to take effect
```

**Permanent fix** (udev rule):
```bash
sudo tee /etc/udev/rules.d/45-i2c.rules << 'EOF'
KERNEL=="i2c-[0-9]*", GROUP="i2c", MODE="0660"
EOF

sudo udevadm control --reload-rules
sudo udevadm trigger
```

### Issue: `ddcutil` commands very slow

**Expected behavior**: DDC/CI is inherently slow
- Each command takes 200-1000ms
- This is normal for DDC/CI protocol

**If slower than 2 seconds**:
```bash
# Check for I2C bus errors
dmesg | grep -i i2c | tail -20

# Try faster retries
ddcutil --sleep-multiplier 0.5 getvcp 0x60
```

### Issue: Monitor disconnects after DDC command

**Cause**: Some monitors briefly disconnect when switching inputs

**Solution**: Wait 3-5 seconds after input switch
```python
monitor.set_input(Input.HDMI1)
time.sleep(3)  # Wait for monitor to stabilize
```

---

## USB HID Issues (KVM Control)

### Issue: `hidapi` import fails

**Error**: `ModuleNotFoundError: No module named 'hid'`

**Solutions**:
```bash
# Install hidapi
pip install hidapi

# Or for system-wide install
sudo apt install python3-hid

# Verify installation
python3 -c "import hid; print(hid.__version__)"
```

### Issue: "Failed to connect" to USB HID device

**Causes**:
1. Monitor USB not connected to PC
2. USB permissions issue
3. Wrong USB device
4. Device in use by another process

**Diagnostics**:
```bash
# 1. Check if device exists
lsusb | grep "1462:3fa4"
# Should show: "Bus XXX Device XXX: ID 1462:3fa4 Micro Star ..."

# 2. Find hidraw device
ls -la /dev/hidraw*

# 3. Check which hidraw is MSI monitor
for dev in /dev/hidraw*; do
    sudo udevadm info --query=all --name=$dev | grep -i "1462.*3fa4" && echo $dev
done

# 4. Test with sudo (permission test)
sudo python test_single_set.py 008>0 0
```

**Solutions**:

#### A. USB Permissions (udev rule)

```bash
# Create udev rule
sudo tee /etc/udev/rules.d/99-msi-monitor.rules << 'EOF'
# MSI Gaming Controller (USB HID for KVM control)
SUBSYSTEM=="usb", ATTR{idVendor}=="1462", ATTR{idProduct}=="3fa4", MODE="0666"
SUBSYSTEM=="hidraw", ATTRS{idVendor}=="1462", ATTRS{idProduct}=="3fa4", MODE="0666"
EOF

# Reload rules
sudo udevadm control --reload-rules

# Trigger udev
sudo udevadm trigger

# Unplug and replug monitor USB (or reboot)
```

**Verify**:
```bash
ls -la /dev/hidraw*
# Should show 0666 permissions (rw-rw-rw-)
```

#### B. Physical USB Connection

1. **Check cable**: Monitor USB upstream must be connected to controlling PC
2. **Try different USB port**: Some ports may have power issues
3. **Check OSD**: Settings → USB → Check upstream port setting

### Issue: KVM command works but USB doesn't switch

**Causes**:
1. Wrong KVM mode
2. USB hub not connected
3. Monitor OSD settings

**Solutions**:

```bash
# 1. Verify KVM mode set correctly
msi-kvm kvm auto

# 2. Check monitor OSD
# Settings → KVM → Ensure enabled
# Settings → USB → Check routing

# 3. Test with different mode
msi-kvm kvm upstream  # Lock to upstream
msi-kvm kvm typec     # Lock to Type-C
msi-kvm kvm auto      # Auto-follow video
```

**Physical check**:
- Downstream USB devices plugged into monitor's USB hub?
- Upstream USB cable connected to PC?
- Try plugging keyboard/mouse directly into monitor

### Issue: `RuntimeError: HID command failed`

**Error details**: Check exception message

**Common causes**:

1. **Device busy**:
   ```bash
   # Check if another process using device
   lsof | grep hidraw

   # Kill competing process
   pkill -f msi-kvm
   ```

2. **Wrong Report ID**:
   - This is a code bug
   - Report ID must be 0x01 (not 0x00!)
   - Check code: `report[0] = 0x01`

3. **USB power save**:
   ```bash
   # Disable USB autosuspend for MSI device
   echo 'on' | sudo tee /sys/bus/usb/devices/*/power/level
   ```

---

## Command-Specific Issues

### Issue: SET commands don't change monitor settings

**Diagnostics**:

```python
# Test with known-working command (brightness)
python test_single_set.py 00400 75

# Check response
# Should see: "SET response: 5600+"
# Readback should show: "0075"
```

**Common problems**:

1. **Wrong feature code**:
   - Must be 5 characters: `"00400"` not `"400"`
   - Special chars for A-F: `:;<=>?`
   - Example KVM: `"008>0"` (where `>` = hex `E`)

2. **Wrong value format**:
   - Must be 3 digits: `"075"` not `"75"` or `"0075"`
   - Decimal, not hex

3. **Value out of range**:
   - Check [VALIDATED-SET-COMMANDS.md](../protocol/VALIDATED-SET-COMMANDS.md)
   - Example: Brightness 0-100, not 0-255

4. **Timing issue**:
   - Add 500ms delay after SET: `time.sleep(0.5)`
   - Critical for settings to apply

### Issue: GET commands return wrong values

**Problem**: Response parsing error

**Check response format**:
```python
response = "5b0040000075\r"  # Expected format
# Breakdown:
# 5b00  - Response prefix
# 40000 - Feature echo (5 chars)
# 0075  - Value (4 chars)
# \r    - Terminator
```

**Parse correctly**:
```python
# Value is last 4 characters before \r
value = response.split('\r')[0][-4:]
```

### Issue: Special characters in feature codes

**Question**: What is `008>0`?

**Answer**: MSI hex encoding where `>` = hex digit `E`

| Hex | Char | Explanation |
|-----|------|-------------|
| 0-9 | '0'-'9' | Standard |
| A | ':' | ASCII 0x3A = 0x0A + 0x30 |
| B | ';' | ASCII 0x3B = 0x0B + 0x30 |
| C | '<' | ASCII 0x3C = 0x0C + 0x30 |
| D | '=' | ASCII 0x3D = 0x0D + 0x30 |
| E | '>' | ASCII 0x3E = 0x0E + 0x30 |
| F | '?' | ASCII 0x3F = 0x0F + 0x30 |

**Formula**: `ASCII_char = hex_digit + 0x30`

**Examples**:
- `0x0400` → `"00400"`
- `0x08E0` → `"008>0"` (KVM mode)
- `0x0ABC` → `"00:;<"` (hypothetical)

---

## Testing & Validation

### Test USB HID Communication

```bash
cd tests

# Test single feature (brightness)
python test_single_set.py 00400 75

# Test KVM mode
python test_single_set.py 008>0 0  # AUTO
python test_single_set.py 008>0 1  # UPSTREAM
python test_single_set.py 008>0 2  # TYPEC
```

### Test DDC/CI Access

```bash
# Read current input
ddcutil getvcp 0x60

# Set input to HDMI1 (0x11)
ddcutil setvcp 0x60 0x11

# Read brightness
ddcutil getvcp 0x10

# Set brightness to 75
ddcutil setvcp 0x10 75
```

### Verify Permissions

```bash
# I2C test
ddcutil detect --verbose

# USB HID test
python3 << 'EOF'
import hid
try:
    dev = hid.device()
    dev.open(0x1462, 0x3FA4)
    print("✓ HID device opened successfully")
    dev.close()
except Exception as e:
    print(f"✗ Failed: {e}")
EOF
```

---

## Common Error Messages

### `OSError: [Errno 13] Permission denied`
→ See USB Permissions section above

### `RuntimeError: ddcutil failed`
→ Check DDC/CI setup and I2C permissions

### `RuntimeError: HID command failed`
→ Check USB connection and udev rules

### `hid.HIDException: unable to open device`
→ Device in use, wrong VID/PID, or permissions

### `ValueError: Could not parse VCP output`
→ DDC/CI not supported on this connection (try different cable)

---

## Monitor OSD Settings

Some monitor settings affect protocol access:

**Settings → DDC/CI**:
- Must be **enabled** for DDC/CI to work
- Located in Settings or System menu

**Settings → KVM**:
- Enable KVM functionality
- Set USB routing preferences

**Settings → USB**:
- Configure upstream/downstream ports
- Set USB power delivery

**Settings → Input Select**:
- Auto-switch settings
- Input priority

---

## System-Specific Issues

### Wayland vs X11

DDC/CI and USB HID work on both Wayland and X11.

If issues on Wayland:
```bash
# Check session type
echo $XDG_SESSION_TYPE

# Test on X11
# Log out, select "X11" session at login
```

### Laptop Docks / USB-C Hubs

**DDC/CI**: May not work through some USB-C docks
- Use direct DisplayPort/HDMI cable to laptop
- Or dock with DDC/CI passthrough

**USB HID**: Should work if dock passes USB data

### Virtual Machines

**DDC/CI**: Usually doesn't work (no direct GPU access)
**USB HID**: Works if USB device passed through to VM

```bash
# QEMU USB passthrough
-device usb-host,vendorid=0x1462,productid=0x3fa4
```

---

## Getting More Help

### Collect Debug Information

```bash
# System info
uname -a
lsb_release -a

# I2C info
ddcutil detect --verbose
ls -la /dev/i2c-*
dmesg | grep i2c | tail -20

# USB info
lsusb -v -d 1462:3fa4
ls -la /dev/hidraw*

# Python environment
python3 --version
pip list | grep hid
```

### Enable Verbose Logging

```python
# In Python code
import logging
logging.basicConfig(level=logging.DEBUG)

# Test with verbose output
python test_single_set.py 00400 75
```

### Report Issues

Include:
1. Output of diagnostics above
2. Exact error message
3. What you were trying to do
4. Monitor model and firmware version

---

## See Also

- **[API Documentation](../../src/msi_mpg_control/README.md)** - Library usage
- **[Protocol Specification](../protocol/USB-HID-PROTOCOL-SPEC.md)** - Technical details
- **[USB Capture Guide](usb-capture-guide.md)** - How to capture USB traffic

---

**Last Updated**: 2025-12-06
