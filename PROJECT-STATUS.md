# Project Status Summary

## Goal
Reverse engineer MSI MPG 491CQP monitor KVM control to enable Linux/macOS switching without Windows utility.

## Status: ✅ SUCCESS - Working Solution

---

## What Works

### 1. Video Input Switching ✅
```bash
uv run msi-kvm switch hdmi1    # Switch to HDMI-1
uv run msi-kvm switch hdmi2    # Switch to HDMI-2
uv run msi-kvm switch dp1      # Switch to DisplayPort-1
uv run msi-kvm switch dp2      # Switch to DisplayPort-2
```

**Method:** Standard DDC/CI VCP code 0x60 (Input Source)
**Status:** Fully working, identical to Windows utility

### 2. USB Device Switching ✅
**Method:** Monitor's built-in KVM Auto mode
**Setup:** One-time OSD setting (KVM Mode → Auto)
**Behavior:** USB automatically follows video input
**Status:** Fully working

### 3. Wake-on-LAN Integration ✅
```bash
uv run msi-kvm-wake hdmi2  # Wakes computer, then switches
```

**Purpose:** Solve the sleeping computer problem
**Status:** Working solution implemented

### 4. KVM Mode Control ✅
```bash
uv run msi-kvm kvm auto        # Auto-switch USB with video (recommended)
uv run msi-kvm kvm upstream    # Lock USB to upstream port
uv run msi-kvm kvm typec       # Lock USB to Type-C port
```

**Method:** USB HID custom protocol (reverse engineered)
**Device:** MSI Gaming Controller (1462:3fa4)
**Protocol:** ASCII commands over HID endpoint
**Status:** Fully working - all three modes confirmed

---

## What Doesn't Work (By Design)

None! All KVM functionality has been successfully reverse engineered and implemented.

---

## Investigation Summary

### Methods Used

1. ✅ **DDC/CI Analysis**
   - Identified all supported VCP codes via `ddcutil capabilities`
   - Tested input switching (VCP 0x60) - works
   - Probed vendor codes (0xE6, 0xF1, 0xF4, 0xFE, 0xFF) - read-only

2. ✅ **USB HID Investigation**
   - Found USB device (1462:3fa4) at /dev/hidraw2
   - Tested HID feature reports - none supported
   - Listened for HID events - only status reports
   - Created test tools (hid-probe, test-hid-commands)

3. ✅ **Windows Utility Capture**
   - **USB traffic:** Wireshark + USBPcap capture
   - **Result:** Only 3 packets (device enumeration)
   - **Conclusion:** Windows utility uses DDC/CI, not USB

4. ✅ **Windows Registry/Config Analysis**
   - Captured Process Monitor log (Logfile.XML)
   - Extracted MSI tool config (MPG491CQP_QD_OLED_Standard.json)
   - **Key finding:** KVM settings have `"CmdByte": null`
   - **Interpretation:** No DDC/CI mapping exists for KVM mode

5. ✅ **Direct VCP Code Testing**
   - Tested codes from JSON (0x5C, 0x69, 0x83-0x87)
   - All returned "Unsupported feature code"
   - Attempted force write - still failed
   - **Conclusion:** These codes don't exist as VCP features

### Key Discovery

**All KVM-related settings in MSI's JSON config have `"CmdByte": null`:**
```json
"Autoscan": {
    "CmdType": 92,
    "CmdValue": 1,
    "CmdByte": null    // ← No DDC/CI code mapping
}
```

This definitively proves **KVM mode cannot be controlled via DDC/CI**.

---

## Files Created

### Working Tools
- `src/msi_mpg_control/msi_kvm.py` - Main DDC/CI control library
- `src/msi_mpg_control/kvm_with_wake.py` - Wake-on-LAN integration
- `99-msi-monitor.rules` - udev rules for HID access
- `pyproject.toml` - Python project configuration

### Investigation Tools
- `src/msi_mpg_control/hid_probe.py` - USB HID device exploration
- `src/msi_mpg_control/test_kvm_control.py` - Vendor VCP code testing
- `src/msi_mpg_control/test_hid_commands.py` - HID command fuzzing
- `src/msi_mpg_control/watch_kvm_codes.py` - VCP code monitoring
- `test-switch.sh` - Shell-based DDC/CI testing
- `probe-vendor-codes.sh` - VCP code scanning

### Documentation
- `README.md` - Project overview and usage
- `QUICKSTART.md` - Quick setup guide
- `FINDINGS.md` - Technical investigation results
- `USB-HID-INVESTIGATION.md` - USB HID exploration details
- `WINDOWS-USB-CAPTURE-GUIDE.md` - Complete Wireshark capture guide
- `WINDOWS-DDC-CAPTURE.md` - Final findings and conclusions
- `SLEEP-WORKAROUNDS.md` - Wake-on-LAN setup guide
- `HARDWARE-KVM-SWITCHER.md` - Hardware button design (future)

---

## Technical Details

### Monitor Specs
- **Model:** MSI MPG 491C OLED (FALCON)
- **Product Code:** 16296 (0x3fa8)
- **USB HID Device:** 1462:3fa4
- **DDC/CI:** /dev/i2c-0
- **VCP Version:** 2.1 (MCCS 2.0)

### Supported VCP Codes
```
02 04 05 08 0B 0C 10 12 14 16 18 1A 6C 6E 70
AC AE B6 C0 C6 C8 C9 CA CC D6 DC DF 60 62 8D FF
```

### DDC/CI Commands Supported
```
01 (VCP Request)
02 (VCP Response)
03 (VCP Set)
07 (Timing Request)
0C (Save Settings)
4E (Unrecognized operation code)
F3 (Capabilities Request)
E3 (Capabilities Reply)
```

### KVM Behavior
- **Hardware KVM switch** - physical USB disconnect/reconnect
- **Switch time:** ~5 seconds for USB re-enumeration
- **Auto mode:** USB follows active video input
- **No video = no USB** - Auto mode won't switch USB without active video signal

---

## Comparison: Our Tool vs Windows Utility

| Feature | Our Tool | Windows Utility |
|---------|----------|-----------------|
| Video switching | ✅ VCP 0x60 | ✅ VCP 0x60 |
| USB switching | ✅ Auto mode | ✅ Auto mode |
| KVM mode control | ✅ USB HID | ✅ USB HID |
| Sleeping PCs | ✅ Wake-on-LAN | ❌ Doesn't work |
| Platform | ✅ Linux/macOS | Windows only |
| Open source | ✅ Yes | No |

**Our solution provides complete feature parity and is functionally superior (Wake-on-LAN support).**

---

## Protocol Discovery: ✅ COMPLETE

### Discovery Method

Successfully reverse engineered KVM mode control protocol through:

1. **Decompilation** - MSI Gaming Intelligence .NET application
   - Extracted complete source code with ilspycmd
   - Found CommandType enum with 207 commands
   - Discovered ASCII protocol format

2. **USB Packet Capture** - Wireshark/USBPcap on Windows
   - Captured actual KVM mode switches
   - Found commands: `5b008>0000`, `5b008>0001`, `5b008>0002`
   - Confirmed protocol matches decompiled code exactly

3. **Protocol Analysis** - Critical finding
   - **Report ID must be 0x01** (not 0x00!)
   - Transport: USB HID device 1462:3fa4
   - Format: ASCII commands over HID interrupt endpoint

### Why Initial Investigation Failed

**Original capture mistake:** First USB capture had VID/PID filtering that missed the actual device traffic.

**Critical detail:** Report ID 0x01 vs 0x00 - this single byte difference caused all initial Python tests to fail silently.

**Resolution:** Comprehensive USB capture without filtering revealed the complete protocol.

### Protocol Specification

**Device:** MSI Gaming Controller (1462:3fa4)
**Command Format:**
```
Byte 0:     0x01        - Report ID (MUST be 0x01!)
Bytes 1-11: "5b008>VVVV\r" - ASCII command
Bytes 12-64: 0x00       - Zero padding
```

**KVM Mode Values:**
- `5b008>0000\r` - Auto mode
- `5b008>0001\r` - Upstream mode
- `5b008>0002\r` - Type-C mode

See `USB-CAPTURE-ANALYSIS.md` and `KVM-PROTOCOL-DISCOVERED.md` for complete technical details.

---

## Recommendations

### ✅ COMPLETE - All Features Working

All KVM functionality has been successfully implemented:

1. ✅ Video switching via DDC/CI
2. ✅ USB switching via Auto mode
3. ✅ KVM mode control via USB HID
4. ✅ Wake-on-LAN integration for sleeping computers

### Optional Enhancements

**While core functionality is complete, optional improvements:**

1. **Desktop Integration**
   - System tray applet
   - Keyboard shortcuts
   - Per-input hotkeys
   - OSD notifications

2. **Hardware Button Switcher**
   - Physical device with buttons
   - Raspberry Pi Zero W or ESP32
   - See `HARDWARE-KVM-SWITCHER.md`

3. **Package Distribution**
   - Debian/Ubuntu package
   - AUR package (Arch Linux)
   - Homebrew formula (macOS)

---

## Next Steps (Optional)

### 1. Hardware Button Switcher
Build dedicated KVM switching device:
- Raspberry Pi Zero W or ESP32
- Physical buttons for each input
- Sends WoL + DDC/CI commands
- See `HARDWARE-KVM-SWITCHER.md`

### 2. Desktop Integration
Add convenience features:
- System tray applet
- Keyboard shortcuts
- Per-input hotkeys
- OSD notifications

### 3. Package for Distribution
- Debian/Ubuntu package
- AUR package (Arch Linux)
- Homebrew formula (macOS)
- Installation script

---

## Lessons Learned

1. **DDC/CI is standard** - No need for proprietary commands for basic control
2. **Monitor firmware limitations** - Some settings are OSD-only by design
3. **Windows utilities aren't magic** - Often just wrappers around standard protocols
4. **USB HID wasn't used** - Always verify assumptions with captures
5. **JSON config revealed truth** - Internal config files show real capabilities

---

## Project Timeline

1. Initial DDC/CI exploration ✅
2. Input switching implementation ✅
3. USB HID investigation ✅
4. Windows USB capture ✅
5. Vendor VCP code testing ✅
6. JSON config analysis ✅
7. Wake-on-LAN integration ✅
8. Documentation ✅

**Status:** Investigation complete, working solution deployed.

---

## Conclusion

**Project Status:** ✅ COMPLETE - Full Success

### What We've Achieved ✅

Successfully reverse engineered ALL monitor KVM functionality and created a complete Linux/macOS solution:

- ✅ Video input switching via DDC/CI (VCP 0x60)
- ✅ USB switching via monitor's Auto mode
- ✅ **KVM mode control via USB HID protocol** (Auto/Upstream/Type-C)
- ✅ Wake-on-LAN integration for sleeping computers
- ✅ **Complete feature parity with Windows utility**
- ✅ **Superior functionality** (Wake-on-LAN support that Windows lacks)

### Key Achievements

1. **Protocol Discovery** - Decompiled .NET application, found ASCII command format
2. **USB Capture Success** - Identified commands via Wireshark packet analysis
3. **Critical Bug Fix** - Discovered Report ID 0x01 requirement (vs 0x00)
4. **Verified Working** - All three KVM modes tested and confirmed functional

### Technical Breakthrough

The monitor uses a **custom ASCII protocol over USB HID**, not DDC/CI for KVM control:
- Device: MSI Gaming Controller (1462:3fa4)
- Format: `5b008>VVVV\r` where VVVV = mode (0000/0001/0002)
- Critical: Report ID must be 0x01

This was hidden from initial investigation due to USB capture filtering and incorrect Report ID usage.

### Project Complete

All reverse engineering goals met. The solution provides complete programmatic control of the MSI MPG 491CQP monitor's KVM functionality from Linux/macOS without requiring the Windows utility.
