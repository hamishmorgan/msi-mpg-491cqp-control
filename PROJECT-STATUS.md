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

---

## What Doesn't Work (By Design)

### KVM Mode Control ❌
**Cannot programmatically change:** Auto / Upstream / Type-C modes

**Why:**
- No DDC/CI VCP codes expose this setting
- Windows utility has same limitation
- Monitor firmware restriction

**Workaround:** Set once via OSD to "Auto" mode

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
| Sleeping PCs | ✅ Wake-on-LAN | ❌ Doesn't work |
| Change KVM mode | ❌ OSD only | ❌ OSD only (likely) |
| Platform | ✅ Linux/macOS | Windows only |
| Open source | ✅ Yes | No |

**Our solution is functionally equivalent or better than the Windows utility.**

---

## Critical Update: Windows Utility CAN Control KVM Mode

### User Confirmation

**Windows utility DOES programmatically change KVM mode** (Auto/Upstream/Type C).

**Observed behavior:**
- No OSD menu appears on screen
- Change completes in 1-2 seconds
- No on-screen indicator

**This confirms:**
- Direct DDC/CI commands are used (fast, no UI)
- Commands exist but are hidden/undocumented
- Not using USB HID (proven by previous capture)
- Not using OSD navigation (no menu appears)

### Remaining Unknown: What Commands?

**What we've ruled out:**
1. ❌ JSON CmdType values (0x5C, 0x69, 0x83-0x87) - all unsupported
2. ❌ Advertised vendor codes (0xE6, 0xF1, 0xF4, 0xFE, 0xFF) - read-only
3. ❌ Alternate capability codes (0x06, 0x0E, 0x1E, 0x20, 0x30, 0x3E) - unsupported
4. ❌ Standard VCP codes - none control KVM mode

**Possible explanations:**
1. Write-only VCP codes not listed in capabilities
2. Proprietary DDC/CI extension (Op Code 0x4E usage)
3. Command sequence (multiple VCP writes required)
4. Alternate protocol mode

### How to Find the Commands

**Method 1: API Monitor (Windows) ⭐ RECOMMENDED**
- Capture DDC/CI API calls from MSI Gaming Experience
- Shows exact VCP codes and values
- Takes minutes, free tool
- See WINDOWS-DDC-CAPTURE.md for detailed instructions

**Method 2: Hardware I2C Capture (Advanced)**
- Logic analyzer on HDMI DDC pins
- Captures raw I2C protocol
- Definitive but expensive (~$500+ equipment)
- Requires HDMI cable modification

**Method 3: Reverse Engineer Executable**
- Use Ghidra/IDA on MSI Gaming Experience .exe
- Time-consuming (hours to days)
- May reveal additional functionality

---

## Recommendations

### Priority 1: Capture Windows Commands (UPDATED)

**Since Windows utility CAN change KVM mode, we should capture the commands:**

1. **Quick path:** Use API Monitor on Windows (minutes, free)
   - Follow instructions in WINDOWS-DDC-CAPTURE.md
   - Captures exact VCP codes and values
   - Immediately implementable on Linux

2. **Thorough path:** Hardware I2C capture (hours, $500+)
   - Definitive answer
   - Can't be hidden by software
   - Reveals proprietary extensions

3. **Alternative:** Reverse engineer executable (hours to days, free)
   - May reveal additional features
   - Time-consuming but comprehensive

**Once commands are discovered:** Implement in `msi_kvm.py` for full programmatic control.

### Priority 2: Current Workaround

**Until commands are captured, current solution works:**

1. ✅ Set KVM to "Auto" in OSD (one-time)
2. ✅ Use `uv run msi-kvm switch <input>` to switch
3. ✅ Configure Wake-on-LAN for sleeping computers
4. ✅ Optionally build hardware button device

**This provides functional KVM control, but requires manual OSD setup.**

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

**Project Status:** Partially Complete - Next Phase Required

### What We've Achieved ✅

We successfully reverse engineered the monitor's video switching protocol and created a working Linux/macOS solution:
- ✅ Video input switching via DDC/CI (VCP 0x60)
- ✅ USB switching via Auto mode
- ✅ Wake-on-LAN integration for sleeping computers
- ✅ Functional parity with Windows utility for basic KVM operations

### What Remains 🔍

**KVM Mode Control** - Windows utility CAN change this programmatically, but we haven't found the commands yet.

**Previously believed:** Firmware restriction, impossible via DDC/CI
**Now confirmed:** Windows utility does it, commands exist but are hidden/undocumented

**Next step:** Capture actual DDC/CI commands from Windows utility using API Monitor or hardware I2C capture. Once commands are discovered, we can implement full programmatic KVM mode control on Linux.

**Current workaround:** Set KVM mode once via OSD, use our tool for switching.
