# Prior Art Analysis - MSI Monitor USB HID Control

**Date**: 2025-12-06
**Research Focus**: Existing projects, standards, and community work related to MSI monitor USB HID control

---

## Executive Summary

**Key Finding**: There is one significant prior art project (`msigd`) that controls MSI monitors using the **exact same USB device** (VID `0x1462`, PID `0x3fa4`), but our project provides novel contributions in:

1. **KVM switching control** (not documented in msigd)
2. **Comprehensive protocol documentation** with GET/SET feature code asymmetry discovery
3. **MPG 491CQP specific support** (not listed in msigd)
4. **Systematic validation** of 99 feature codes with detailed test results

MSI uses a **proprietary USB HID protocol** instead of industry-standard DDC/CI or USB Monitor Control Class, which is why standard Linux tools (ddcutil, etc.) don't work.

---

## 1. Direct Prior Art: msigd Project

### Overview

**Project**: [msigd - MSI Gaming Device control application](https://github.com/couriersud/msigd)
**Author**: couriersud
**Language**: C++
**License**: Not specified in search results

### Technical Details

**USB Device Identification**:
- Vendor ID: `0x1462` (Micro Star International) ✅ **SAME AS OUR PROJECT**
- Product ID: `0x3fa4` ✅ **SAME AS OUR PROJECT**

**Communication Method**:
- USB HID interface (libusb or libhidapi backend)
- Default: libhidapi (recommended)
- Alternative: libusb backend

**Supported Platforms**:
- Linux (including WSL2)
- Windows (with caveats - conflicts with MSI Gaming Intelligence)
- macOS (limited - native HID driver claims interface)

### Supported MSI Monitor Models

msigd documents 40+ MSI gaming monitors:

**MAG Series**:
- MAG241C, MAG241CP, MAG241CR, MAG241CV
- MAG271C, MAG271CR, MAG271CRX, MAG271R, MAG271VC
- MAG272, MAG272C, MAG272CQP, MAG272CQR, MAG272QP, MAG272QR
- MAG274QRF, MAG274QRF-QD, MAG274R, MAG274R2, MAG274UPF
- MAG321CURV, MAG321CQR, MAG322CQR, MAG322CQRV
- MAG251RX

**MPG Series**:
- MPG27CQ
- MPG273CQR
- MPG341CQR (Work in Progress)

**Other Series**:
- PS341WU
- MD272QP (partial support)

**❌ MPG 491CQP NOT LISTED** - Our project may be first to document this model.

### Controllable Features (msigd)

**Confirmed Supported**:
- Input source selection (DisplayPort, HDMI 1/2, Type-C)
- Brightness adjustment
- Eye saver mode
- Image enhancement
- Color temperature/presets
- Mystic Light RGB LED control (group-based, model-dependent)
- Refresh rate settings

**Explicitly Unsupported**:
- Screen size settings (4:3 vs 16:9) - documented as crashing USB interface

**❌ No KVM Control Mentioned** - Our project's primary focus.

### Platform-Specific Limitations

**Linux**:
- Requires root privileges OR udev configuration
- Recommended: Add user to `plugdev` group with udev rules
- Dependencies: `libusb-dev`, `libhidapi-dev`

**macOS**:
- No elevated privileges required for HID access
- **Major limitation**: Native macOS HID driver claims USB interface
- Conflicts with libusb backend - no easy workaround documented

**Windows**:
- Requires MinGW-w64 compiler
- **Conflicts with MSI Gaming Intelligence software**
- Must terminate `MonitorMicroKeyDetector.exe` or uninstall Gaming Intelligence

### Protocol Documentation (msigd)

**What's Documented**:
- USB VID/PID identification
- Command-line interface with `--debug` and `--query` flags
- Service menu access instructions
- Firmware version dependencies

**What's NOT Documented**:
- ❌ Detailed USB HID packet format
- ❌ Feature code mappings
- ❌ GET vs SET command differences
- ❌ Timing requirements
- ❌ Response format specifications

**Reverse Engineering Approach**: Community-driven testing across firmware versions.

---

## 2. Industry Standards (VESA/USB-IF)

MSI monitors appear to **ignore industry standards** and use a proprietary protocol.

### 2.1 DDC/CI (Display Data Channel / Command Interface)

**Standard**: [VESA DDC/CI 1.1](https://glenwing.github.io/docs/VESA-DDCCI-1.1.pdf)

**What It Is**:
- Industry standard for monitor control via I2C bus
- Uses VCP (Virtual Control Panel) codes defined in MCCS
- Communication over DDC (I2C) instead of USB

**Linux Support**:
- Primary tool: [ddcutil](https://github.com/rockowitz/ddcutil)
- Kernel driver: `ddcci` for /sys/class/backlight integration
- Mature, well-documented, widely supported

**Why MSI Doesn't Use It**:
- Proprietary control desired
- Windows Gaming Intelligence integration
- RGB LED control non-standard

### 2.2 MCCS (Monitor Control Command Set)

**Standard**: VESA MCCS v2.2a (January 2011)

**What It Defines**:
- VCP codes for monitor features (brightness, contrast, input, etc.)
- Continuous vs non-continuous values
- Standard response formats
- Capabilities string format

**VCP Code Examples**:
- `0x10` - Brightness (continuous)
- `0x12` - Contrast (continuous)
- `0x60` - Input Source (non-continuous)
- `0xD6` - Power Mode (non-continuous)

**MSI Protocol Comparison**:
- MSI uses ASCII commands (`5800`, `5b00`) instead of binary VCP codes
- MSI feature codes (e.g., `40` for brightness) don't match VCP codes (`0x10`)
- MSI uses custom response format (`5b00400064\r` vs binary VCP responses)

### 2.3 USB Monitor Control Class Specification

**Standard**: [USB Monitor Control Class v1.0 (1998)](https://usb.org/sites/default/files/usbmon10.pdf)

**What It Defines**:
- HID Usage Page `0x80` - USB Monitor
- HID Usage Page `0x81` - USB Enumerated Values
- HID Usage Page `0x82` - VESA Virtual Controls (VCP codes over USB)
- HID Usage Page `0x83` - Reserved

**Usage Page 0x80 Values**:
- `01h` - Monitor Control (USB Monitor Control HID Device)
- `02h` - EDID Information
- `03h` - VDIF Information
- `04h` - VESA Version

**MSI Implementation**:
- Uses HID interface but **NOT standard usage pages**
- Custom ASCII protocol instead of VESA VCP over USB
- No MCCS capabilities string support

**Why Standard Tools Don't Work**:
- `ddcutil` expects VCP codes over I2C or USB usage page 0x82
- MSI uses entirely different command structure
- No standard HID report descriptor for monitor control

---

## 3. Related Linux Monitor Control Projects

### 3.1 General Purpose Tools

**[ddcutil](https://github.com/rockowitz/ddcutil)** - Most comprehensive Linux monitor control
- **Protocol**: DDC/CI (I2C) and USB Monitor Control Class (usage page 0x82)
- **What it does**: Brightness, contrast, color, input switching for standard monitors
- **MSI compatibility**: ❌ Does not work - wrong protocol
- **Status**: Actively maintained, gold standard for DDC/CI

**[usbmonctl](https://github.com/ondrej-zary/usbmonctl)** - USB HID monitor control
- **Protocol**: USB Monitor Control Class (standard HID usage pages)
- **Platform**: Linux (hiddev interface)
- **MSI compatibility**: ❌ Does not work - expects standard USB monitor HID
- **Features**: Brightness control for USB-connected monitors (Apple, Eizo ColorEdge)

**[monitor-commander](https://pypi.org/project/monitor-commander/)** - Python DDC/CI wrapper
- **Protocol**: DDC/CI via I2C
- **Language**: Python (PyPI package)
- **MSI compatibility**: ❌ Does not work - DDC/CI only

### 3.2 Platform-Specific GUIs

**[ddcui](https://www.ddcutil.com/)** - Qt GUI for ddcutil
- Linux desktop application
- Requires ddcutil backend
- ❌ Won't work with MSI proprietary protocol

**[ddcci-plasmoid](https://github.com/davidhi7/ddcci-plasmoid)** - KDE Plasma widget
- Brightness control for multiple external monitors
- Uses ddcci kernel driver (DDC/CI)
- ❌ Won't work with MSI

### 3.3 Cross-Platform Alternatives

**macOS**: `ddcctl` - DDC/CI control for macOS
**Windows**: `ClickMonitorDDC`, `Monitorian`, `NirCmd` - All use DDC/CI

**Common Theme**: All standard tools use DDC/CI or USB Monitor Control Class. **None support MSI's proprietary protocol.**

---

## 4. Community Complaints & Issues

### 4.1 MSI Gaming Intelligence Software (Windows-Only)

**Official Software**: [MSI Gaming Intelligence](https://www.msi.com/support/technical_details/MNT_SW_MSI_Preloaded_Software) (formerly Gaming OSD)

**What It Does**:
- Control monitor settings via mouse/keyboard instead of physical buttons
- Requires USB Type-B to Type-A cable connection
- Windows-only application

**Documented Problems**:

1. **Installation Failures**:
   - [Windows 11 install errors](https://forum-en.msi.com/index.php?threads/gaming-intelligence-windows-11-install-error.408350/)
   - [Software will not install](https://forum-en.msi.com/index.php?threads/gaming-intelligence-software-will-not-install.388262/)

2. **Monitor Recognition Issues**:
   - [Not recognizing monitor despite USB connection](https://linustechtips.com/topic/1584338-msi-gaming-intelligence-app-not-recognizing-monitor/)
   - Windows shows "device safe to remove" notification

3. **Model-Specific Problems**:
   - [MPG321QRF-QD issues](https://forum-en.msi.com/index.php?threads/gaming-intelligence-software-mpg321qrf-qd.383184/)
   - [MAG 401QR problems](https://forum-en.msi.com/index.php?threads/msi-mag-401qr-and-gaming-intelligence-problem.407290/)

**Platform Limitations**:
- ❌ No Linux support
- ❌ No macOS support
- Even on Windows, reliability issues are common

### 4.2 MSI Monitor Built-in KVM Issues

Multiple users report **KVM functionality problems** across MSI gaming monitor lineup:

**Documented Issues**:

1. **[MSI MPG 321URX - KVM doesn't wake PC](https://forum-en.msi.com/index.php?threads/my-msi-mpg-321urx-does-not-wake-pc-with-kvm.398030/)**
   - Monitor fails to wake connected PC when switching KVM

2. **[MSI Optix MPG321UR-QD - KVM not working as intended](https://forum-en.msi.com/index.php?threads/optix-mpg321ur-qd-kvm-not-working-as-intended.399820/)**
   - General KVM malfunction reports

3. **[MSI MEG 342C QD OLED - KVM not working](https://forum-en.msi.com/index.php?threads/kvm-with-msi-meg-342c-qd-oled-not-working.401481/)**
   - KVM feature completely non-functional

4. **[MPG321QRF-QD - KVM problems](https://forum-en.msi.com/index.php?threads/kvm-problems-with-mpg321qrf-qd.373823/)**
   - Various KVM-related complaints

**Pattern**: MSI's built-in KVM switching is **unreliable across multiple high-end models**. This validates the need for software-based KVM control.

### 4.3 General KVM Switch Compatibility

**Generic KVM switch problems** (not MSI-specific):
- Many external KVM switches fail with dual monitors or 4K@60Hz
- Wake-from-sleep issues common with KVM switches
- [Linux-specific KVM HDMI boot issues](https://forums.linuxmint.com/viewtopic.php?t=345984)

---

## 5. USB HID Reverse Engineering Resources

The broader open-source community has documented USB HID reverse engineering:

### General Guides

1. **[How to reverse engineer USB HID on Linux](https://popovicu.com/posts/how-to-reverse-engineer-usb-hid-on-linux/)**
   - Using `/dev/hidraw` for raw HID access
   - HID report descriptor parsing
   - Linux-specific tools and techniques

2. **[Hackaday USB Reverse Engineering: A Universal Guide](https://hackaday.com/2018/05/25/usb-reverse-engineering-a-universal-guide/)**
   - Comprehensive methodology
   - Tools: Wireshark, usbmon, VirtualBox
   - Protocol analysis techniques

3. **[OpenRGB USB Protocol Reverse Engineering (Linux)](https://gitlab.com/santeri.pikarinen/OpenRGB/-/wikis/Reverse-engineering-a-new-USB-protocol-(Linux))**
   - Reverse engineering **MSI RGB devices** (related hardware!)
   - VirtualBox + Windows + usbmon technique
   - Similar vendor (MSI), similar approach

### Tools

**[hidviz](https://github.com/hidviz/hidviz)** - USB HID device analysis
- In-depth communication analysis
- Reverse engineering and device development
- HID descriptor inspection

**Linux Kernel Documentation**:
- [Care and feeding of HID devices](https://docs.kernel.org/hid/hiddev.html)
- [USB HID gadget driver](https://docs.kernel.org/usb/gadget_hid.html)

**Wireshark**:
- USB capture via usbmon kernel module
- Filter: `usb.addr == "X.Y.Z"` for specific device

---

## 6. What Makes Our Project Unique

### Novel Contributions (Not in msigd or Other Projects)

✅ **1. KVM Switching Control**
- First documented USB HID control of MSI monitor KVM functionality
- Feature codes `0x20` (KVM mode), `0x21` (HDMI1/2 KVM), `0x27` (Type-C KVM)
- Complete protocol specification for all KVM modes (Auto, HDMI1, HDMI2, Type-C)

✅ **2. GET vs SET Feature Code Asymmetry Discovery**
- **Critical finding**: GET uses 3-character feature codes (e.g., `400`)
- SET uses 2-character feature codes (e.g., `40`)
- This is **not documented anywhere** in msigd or online resources
- Explains why naive protocol reverse engineering fails

✅ **3. Comprehensive Protocol Documentation**
- Complete command format specification:
  - GET: `5800{feature3}\r`
  - SET: `5b00{feature2}{value4}\r`
- Response formats: `5b00{feature}{value}\r` (success), `5600+\r` (SET ack), `5600-\r` (error)
- Timing requirements: 0.5s post-SET delay, 50ms inter-command interval
- Report ID requirement: `0x01` (not `0x00` - critical!)

✅ **4. Systematic Feature Code Validation**
- Tested all 99 feature codes from Windows USB capture
- 34 confirmed working commands on Linux
- Detailed test results with JSON output
- Phase-based testing methodology documented

✅ **5. MPG 491CQP Specific Support**
- Not listed in msigd's supported monitors
- Complete validation of features for 49" ultrawide OLED
- Model-specific quirks documented

✅ **6. Modern Python Implementation**
- msigd: C++ (requires compilation, platform-specific builds)
- Our project: Python 3.8+ with `hidapi`, `uv` package manager
- Easier installation, cross-platform compatibility
- Test scripts, CLI tools, and protocol validation suite

✅ **7. OLED-Specific Features Validated**
- OLED protection features (codes `0x81`-`0x93`)
- Pixel shift, logo dimming, screen saver
- Unique to OLED panels, not in most msigd-supported monitors

### Comparison Table: Our Project vs msigd

| Feature | Our Project | msigd |
|---------|-------------|-------|
| **USB Device** | VID 0x1462, PID 0x3fa4 | VID 0x1462, PID 0x3fa4 |
| **Platform** | Linux, macOS (Python) | Linux, Windows, macOS (C++) |
| **Language** | Python | C++ |
| **KVM Control** | ✅ Yes (primary focus) | ❌ No mention |
| **Protocol Docs** | ✅ Complete specification | ❌ Limited/none |
| **GET/SET Asymmetry** | ✅ Documented (3-char vs 2-char) | ❌ Not documented |
| **Timing Requirements** | ✅ Documented (0.5s delay) | ❓ Unknown |
| **MPG 491CQP** | ✅ Validated | ❌ Not listed |
| **Test Coverage** | ✅ 99 features, 34 validated | ❓ Community-driven |
| **OLED Features** | ✅ Validated (0x81-0x93) | ❓ Unknown |
| **Installation** | `uv sync` (simple) | Compilation required |
| **Dependencies** | hidapi (Python) | libusb/libhidapi (C) |

---

## 7. Standards Compliance Analysis

### What MSI Should Be Using (But Isn't)

**For General Monitor Control**:
- ✅ **DDC/CI over I2C**: Industry standard, supported everywhere
- ✅ **USB Monitor Control Class**: Standard HID usage pages for USB monitors
- ✅ **MCCS VCP Codes**: Defined by VESA, widely recognized

**What MSI Actually Uses**:
- ❌ Proprietary ASCII-based USB HID protocol
- ❌ Non-standard feature codes
- ❌ Custom command format (`5800`, `5b00` prefixes)

### Why MSI Chose Proprietary Protocol (Speculation)

**Possible Reasons**:
1. **RGB LED Control**: Mystic Light isn't part of MCCS standard
2. **Gaming Features**: Gaming modes, crosshairs, OptixScope not in VCP codes
3. **Windows Integration**: Tight coupling with Gaming Intelligence software
4. **Vendor Lock-in**: Prevent third-party software control (failed - msigd exists!)
5. **Legacy**: Protocol may predate USB Monitor Control Class adoption

### Consequences of Non-Standard Protocol

**For Users**:
- ❌ Standard Linux tools (ddcutil) don't work
- ❌ Windows-only official software
- ❌ Reverse engineering required for cross-platform support

**For Developers**:
- ✅ Forces open-source community to reverse engineer (our project!)
- ✅ Creates opportunity for better software (msigd, our project)
- ❌ Fragmentation across MSI monitor models (firmware dependencies)

---

## 8. Potential Collaboration & Integration

### With msigd Project

**Opportunities**:
1. **Share MPG 491CQP support**: Add our monitor to msigd compatibility list
2. **Contribute protocol documentation**: Our GET/SET asymmetry findings
3. **KVM control patches**: Add KVM switching to msigd
4. **Cross-validate feature codes**: Compare our 34 validated commands with msigd's

**Challenges**:
- Different languages (Python vs C++)
- Different architectures (CLI tool vs library)
- Potential licensing compatibility issues

### With ddcutil Project

**Opportunities**:
1. **Document MSI as non-compliant**: Help users understand why ddcutil won't work
2. **Custom backend**: Implement MSI proprietary protocol as ddcutil backend
3. **USB HID monitoring**: Share findings on USB HID monitor control

**Challenges**:
- ddcutil focuses on standards-compliant monitors
- Adding proprietary protocol support may be out of scope

### With OpenRGB Project

**Note**: OpenRGB reverse engineers MSI RGB devices (likely related USB protocols)

**Opportunities**:
1. **Protocol comparison**: Compare MSI RGB protocol with monitor protocol
2. **Mystic Light integration**: Our project could control monitor RGB
3. **Shared MSI expertise**: Community overlap

---

## 9. Research Gaps & Future Work

### What We Still Don't Know

**Protocol Details**:
- ❓ Full list of all possible feature codes (we found 99, but are there more?)
- ❓ Hidden/undocumented features (service menu access?)
- ❓ Firmware update mechanism via USB
- ❓ Why exactly GET uses 3-char and SET uses 2-char codes (protocol design rationale)

**Hardware Details**:
- ❓ Microcontroller used in monitor (what processes USB HID?)
- ❓ Relationship between USB HID and DDC/CI (are they independent?)
- ❓ Firmware version differences across MSI monitor lineup

**Compatibility**:
- ❓ Do all MSI gaming monitors use identical protocol?
- ❓ Differences between MAG, MPG, MEG, Optix series?
- ❓ Non-gaming MSI monitors (business/professional line)?

### Suggested Future Research

1. **Comparative Analysis**: Test our protocol on other MSI monitors (MAG, MPG, MEG series)
2. **Firmware Analysis**: Extract and reverse engineer monitor firmware
3. **Service Menu**: Investigate service menu access codes (mentioned in msigd)
4. **Windows Driver**: Reverse engineer Gaming Intelligence .exe for complete protocol
5. **DDC/CI Interaction**: Test if USB HID and DDC/CI can be used simultaneously

---

## 10. References & Links

### Prior Art Projects

- [msigd - MSI Gaming Device control](https://github.com/couriersud/msigd)
- [ddcutil - DDC/CI and USB monitor control](https://github.com/rockowitz/ddcutil)
- [usbmonctl - USB HID monitor control](https://github.com/ondrej-zary/usbmonctl)
- [monitor-commander - Python DDC/CI](https://pypi.org/project/monitor-commander/)
- [ddcci-plasmoid - KDE brightness widget](https://github.com/davidhi7/ddcci-plasmoid)
- [OpenRGB - RGB device control](https://gitlab.com/CalcProgrammer1/OpenRGB)

### Standards & Specifications

- [VESA DDC/CI Standard v1.1 (PDF)](https://glenwing.github.io/docs/VESA-DDCCI-1.1.pdf)
- [USB Monitor Control Class Specification v1.0 (PDF)](https://usb.org/sites/default/files/usbmon10.pdf)
- [VESA MCCS Standard (PDF)](https://milek7.pl/ddcbacklight/mccs.pdf)
- [Monitor Control Command Set - Wikipedia](https://en.wikipedia.org/wiki/Monitor_Control_Command_Set)
- [USB HID Usage Tables v1.4 (PDF)](https://www.usb.org/sites/default/files/hut1_4.pdf)

### Reverse Engineering Resources

- [How to reverse engineer USB HID on Linux](https://popovicu.com/posts/how-to-reverse-engineer-usb-hid-on-linux/)
- [Hackaday USB Reverse Engineering Guide](https://hackaday.com/2018/05/25/usb-reverse-engineering-a-universal-guide/)
- [OpenRGB USB Protocol Reverse Engineering](https://gitlab.com/santeri.pikarinen/OpenRGB/-/wikis/Reverse-engineering-a-new-USB-protocol-(Linux))
- [hidviz - USB HID analysis tool](https://github.com/hidviz/hidviz)

### Community Discussions

- [MSI Gaming Intelligence Issues (MSI Forums)](https://forum-en.msi.com/)
- [MSI Monitor KVM Issues - Multiple Threads](https://forum-en.msi.com/)
- [Gaming Intelligence not recognizing monitor (Linus Tech Tips)](https://linustechtips.com/topic/1584338-msi-gaming-intelligence-app-not-recognizing-monitor/)

---

## Conclusion

**Our project fills a critical gap**: While msigd provides basic MSI monitor control, it lacks KVM switching support, comprehensive protocol documentation, and MPG 491CQP validation. The combination of our systematic testing, detailed protocol specifications, and focus on KVM functionality makes this project a valuable contribution to the MSI monitor control ecosystem.

**Key Takeaway**: MSI's proprietary protocol is a deliberate departure from industry standards (DDC/CI, USB Monitor Control Class), necessitating reverse engineering efforts like ours and msigd. The discovery of GET/SET feature code asymmetry and comprehensive KVM control documentation are novel contributions not found elsewhere.

---

**Document Version**: 1.0
**Last Updated**: 2025-12-06
**Related Documents**:
- `USB-HID-PROTOCOL-SPEC.md` - Our protocol specification
- `VALIDATED-SET-COMMANDS.md` - Our validated feature codes
- `PHASE4-BREAKTHROUGH.md` - GET/SET asymmetry discovery
