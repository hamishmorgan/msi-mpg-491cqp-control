# Project Status Summary

## Goal
Provide cross-platform control of the **MSI MPG 491CQP** monitor via its **USB HID** interface (no MSI software required).

## Status (2025-12)
- ✅ **Rust implementation**: 66 features validated on MPG 491CQP (`msi-core`)
- ✅ **CLI / GUI**: `msi-cli` and `msi-gui`
- ✅ **Protocol framing docs**: `docs/protocol/usb-hid-reference.md`
- ⚠️ **Known issues / unknown features**: `KNOWN_ISSUES.md` and `docs/research/open-questions.md`

---

## What Works

### 1. Video Input Switching ✅
```bash
# Input source: 0=HDMI1, 1=HDMI2, 2=DisplayPort, 3=Type‑C
msi-cli set input_source 0
msi-cli set input_source 2
```

**Method:** USB HID (`input_source`)
**Status:** Working (causes the expected brief black screen while switching)

### 2. USB Device Switching ✅
**Method:** Monitor's built-in KVM Auto mode
**Setup:** One-time OSD setting (KVM Mode → Auto)
**Behavior:** USB automatically follows video input
**Status:** Fully working

### 3. Wake-on-LAN Integration ✅
See `docs/hardware/sleep-workarounds.md` for a practical setup and scripts.

### 4. KVM Mode Control ✅
```bash
# 0=Auto, 1=Upstream, 2=Type‑C
msi-cli set kvm_mode 0
msi-cli set kvm_mode 1
msi-cli set kvm_mode 2
```

**Method:** USB HID custom protocol (reverse engineered)
**Device:** MSI Gaming Controller (1462:3fa4)
**Protocol:** ASCII commands over HID endpoint
**Status:** Fully working - all three modes confirmed

---

## Protocol Summary (USB HID ASCII protocol)

The authoritative protocol framing documentation is in `docs/protocol/usb-hid-reference.md`. In brief:

**Command types:**
- `58{feature_5chars}\r` → GET
- `5b{feature_5chars}{value}\r` → SET

**Responses:**
- GET response: `5b{feature_5chars}{value}\r`
- SET acknowledgment: `5600+\r` (success) / `5600-\r` (rejected) / `5600{digit}\r` (not supported)

**Transport:**
- HID report ID **0x01** (critical; other IDs are ignored)
- 65-byte reports (1 byte report ID + 64 byte payload)

**Values:**
- Feature-dependent (decimal, multi-field decimals ≥1000, strings, base-208, etc.)
- This project’s single source of truth is the `msi-core` feature registry / `ValueSpec`.

### Features Validated

**99 SET Commands with Safe Value Ranges:**
- Display settings: Brightness, Contrast, Sharpness, Color Temperature
- Gaming features: Gaming Mode, Black Equalizer, Response Time
- Special features: Crosshair (7 styles), OptixScope, Night Vision, AI Vision
- PIP/PBP: Complete multi-input display configuration
- RGB Lighting: Mystic Light (12 effects), Ambient RGB
- OLED Protection: Pixel Shift, Logo Detection, Screen Dimming
- Audio: Volume, Sound Tune, Audio Source
- Power: ECO Mode, DPMS, Type-C PD Charge

**See:** `docs/protocol/validated-commands.md` (Windows-capture-derived value samples) and `msi-cli features` (current supported features/ranges).

---

## What Doesn't Work (By Design)

None! All KVM functionality has been successfully reverse engineered and implemented.

**Full Protocol:** 36 commands unsupported on this specific monitor (likely for other MSI models)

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

### Code
- `crates/msi-core/` - Core library (protocol, feature registry, value decoding/validation)
- `crates/msi-cli/` - CLI tool (scripting + JSON output)
- `crates/msi-gui/` - Desktop GUI (Dioxus)
- `crates/msi-hwtest/` - Hardware validation / interactive test harness
- `scripts/` - Analysis / exploratory scripts (supporting reverse engineering)
- `config/udev/99-msi-monitor.rules` - Linux permissions helper for HID access

### Documentation

**Project Root:**
- `README.md` - Project overview and quick start
- `AGENTS.md` - Agent instructions and workflows
- `docs/README.md` - Documentation index

**Protocol Specifications** (docs/protocol/):
- `usb-hid-reference.md` - Complete USB HID protocol spec
- `usb-hid-command-reference.md` - Legacy command list / reverse engineering notes
- `MPG491CQP-feature-codes.md` - Feature code reference for this monitor
- `validated-commands.md` - Windows-capture-derived value samples / ranges
- `kvm-control.md` - KVM switching protocol
- `vcp-ddc-reference.md` - DDC/CI protocol reference

**User Guides** (docs/guides/):
- `usage.md` - Usage examples and workflows
- `troubleshooting.md` - Common issues and solutions
- `usb-capture-guide.md` - How to capture USB traffic

**Hardware** (docs/hardware/):
- `hardware-kvm-mod.md` - Physical KVM button design
- `sleep-workarounds.md` - Wake-on-LAN setup guide

**Research** (docs/research/):
- `protocol-specification.md` - Definitive protocol analysis
- `status.md` - This file (project status)
- `prior-art.md` - Community research and existing projects
- `encoding-rationale.md` - Protocol design rationale
- `open-questions.md` - Unknown features to investigate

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

See `USB-CAPTURE-ANALYSIS.md` and `kvm-control.md` for complete technical details.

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
   - See `hardware-kvm-mod.md`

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
- See `hardware-kvm-mod.md`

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

**Phase 1 Status:** ✅ COMPLETE - KVM Control Fully Working
**Phase 2 Status:** ⏳ 75% COMPLETE - Full Protocol Documented & Validated

### Phase 1 Achievements ✅ (KVM Control)

Successfully reverse engineered ALL monitor KVM functionality and created a complete Linux/macOS solution:

- ✅ Video input switching via DDC/CI (VCP 0x60)
- ✅ USB switching via monitor's Auto mode
- ✅ **KVM mode control via USB HID protocol** (Auto/Upstream/Type-C)
- ✅ Wake-on-LAN integration for sleeping computers
- ✅ **Complete feature parity with Windows utility**
- ✅ **Superior functionality** (Wake-on-LAN support that Windows lacks)

### Phase 2 Achievements ✅ (Full Protocol)

Comprehensive reverse engineering of entire USB HID protocol:

1. **Complete Command Discovery** - Decompiled .NET library, extracted all 253 commands
2. **Response Format Discovery** - Systematically tested and documented response protocol
3. **GET Command Testing** - Tested all 125 GET commands, 89 working (71%)
4. **Windows Capture Analysis** - Analyzed 30-minute testing session with 9,871 USB commands
5. **Value Range Validation** - Extracted safe ranges for 99 SET commands from official software
6. **Protocol Documentation** - Created comprehensive specifications for reimplementation

### Technical Breakthrough

The monitor uses a **custom ASCII protocol over USB HID** with three command types:

**Device:** MSI Gaming Controller (1462:3fa4)

**Command Formats:**
- GET: `5800{feature}\r` → Response: `5b00{feature}{value}\r`
- SET: `5b00{feature}{value}\r` → No response
- STATUS: `6800;30\r` → Response: `6b00;30000\r`
- ERROR: Any unsupported command → `5600-\r`

**Critical Discovery:** Report ID must be 0x01 (not 0x00!)

### Next Steps

**Ready for Phase 4:** Linux SET command testing with validated safe value ranges from Windows capture.

All 99 SET commands have confirmed safe values - ready to test on Linux with human verification.
