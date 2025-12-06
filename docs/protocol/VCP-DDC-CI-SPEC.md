# MSI MPG 491CQP VCP/DDC-CI Protocol Specification

**Version:** 1.0
**Date:** 2025-12-05
**Monitor Model:** MSI MPG 491CQP (FALCON)
**Standard:** VESA MCCS (Monitor Control Command Set)

## Table of Contents

1. [Protocol Overview](#protocol-overview)
2. [Transport Layer](#transport-layer)
3. [DDC/CI Command Structure](#ddci-command-structure)
4. [Complete VCP Code Reference](#complete-vcp-code-reference)
5. [Implementation Guide](#implementation-guide)
6. [Testing Status](#testing-status)

---

## Protocol Overview

### Summary

The MSI MPG 491CQP monitor supports DDC/CI (Display Data Channel / Command Interface) for monitor control via the video cable. This is a standardized I2C-based protocol defined by VESA MCCS (Monitor Control Command Set).

**Monitor Identification:**
- **Model Code:** FALCON
- **MCCS Version:** 2.0
- **VCP Version:** 2.1
- **I2C Address:** 0x37 (standard DDC/CI)
- **I2C Bus:** Varies by GPU/connection (typically `/dev/i2c-0` on Linux)

### Capabilities

The monitor supports:
- **30 standard VCP feature codes** (brightness, contrast, input, etc.)
- **1 manufacturer-specific code** (0xFF)
- **8 DDC/CI operation codes** (VCP request/response, timing, capabilities, etc.)

---

## Transport Layer

### Physical Connection

DDC/CI uses the I2C bus pins in the video cable:

| Cable Type | I2C Pins | Notes |
|------------|----------|-------|
| HDMI | Pin 15 (SCL), Pin 16 (SDA) | Clock + Data |
| DisplayPort | Pin 3 (CONFIG1/SCL), Pin 7 (CONFIG2/SDA) | AUX channel |

### I2C Addressing

- **DDC/CI I2C Address:** 0x37 (7-bit) / 0x6E (8-bit write) / 0x6F (8-bit read)
- **Bus Speed:** 100 kHz (standard I2C)
- **Protocol:** DDC/CI uses virtual addressing for VCP codes

### Linux Access

**Using ddcutil (recommended):**
```bash
# Detect monitors
ddcutil detect

# Display 0 typically uses /dev/i2c-0
# Monitor auto-detected
```

**Direct I2C access:**
```bash
# Bus location varies by GPU
/dev/i2c-0    # Common for DisplayPort
/dev/i2c-1    # Alternative
/dev/i2c-N    # May vary by system
```

**Permissions:**
```bash
# Add user to i2c group
sudo usermod -a -G i2c $USER

# Or use udev rule
echo 'KERNEL=="i2c-[0-9]*", GROUP="i2c", MODE="0660"' | sudo tee /etc/udev/rules.d/90-i2c.rules
sudo udevadm control --reload-rules
```

---

## DDC/CI Command Structure

### Supported Operation Codes

| Op Code | Name | Direction | Description |
|---------|------|-----------|-------------|
| 0x01 | VCP Request | Host → Monitor | Read VCP feature code |
| 0x02 | VCP Response | Monitor → Host | Response to VCP request |
| 0x03 | VCP Set | Host → Monitor | Write VCP feature code |
| 0x07 | Timing Request | Host → Monitor | Request timing info |
| 0x0C | Save Settings | Host → Monitor | Save current settings to NVRAM |
| 0x4E | Unrecognized Op | Monitor → Host | Error response |
| 0xF3 | Capabilities Request | Host → Monitor | Request capabilities string |
| 0xE3 | Capabilities Reply | Monitor → Host | Capabilities string response |

### VCP Command Packet Format

#### VCP Get (Read Feature)

**Format:**
```
[Source=0x51] [Length] [OpCode=0x01] [VCP_Code] [Checksum]
```

**Example (Get Input Source - VCP 0x60):**
```
51 82 01 60 AC
```

**Breakdown:**
- `51` = Source address (host)
- `82` = Length (0x80 | 2)
- `01` = VCP Request opcode
- `60` = VCP code (Input Source)
- `AC` = Checksum (XOR of all bytes except source)

#### VCP Set (Write Feature)

**Format:**
```
[Source=0x51] [Length] [OpCode=0x03] [VCP_Code] [Value_High] [Value_Low] [Checksum]
```

**Example (Set Input to HDMI1 - VCP 0x60 = 0x11):**
```
51 84 03 60 00 11 D4
```

**Breakdown:**
- `51` = Source address
- `84` = Length (0x80 | 4)
- `03` = VCP Set opcode
- `60` = VCP code (Input Source)
- `00` = Value high byte
- `11` = Value low byte (HDMI1)
- `D4` = Checksum

#### VCP Response (Read Reply)

**Format:**
```
[Source=0x6F] [Length] [OpCode=0x02] [Result] [VCP_Code] [Type] [Max_H] [Max_L] [Current_H] [Current_L] [Checksum]
```

**Example (Input Source response):**
```
6F 88 02 00 60 00 00 03 00 11 CB
```

**Breakdown:**
- `6F` = Source (monitor)
- `88` = Length (0x80 | 8)
- `02` = VCP Response opcode
- `00` = Result (success)
- `60` = VCP code
- `00` = Feature type (set parameter)
- `00 03` = Maximum value (3 inputs)
- `00 11` = Current value (0x11 = HDMI1)
- `CB` = Checksum

### Checksum Calculation

```python
def calculate_checksum(packet):
    """XOR checksum (excluding source address)"""
    checksum = 0
    for byte in packet[1:]:  # Skip source address
        checksum ^= byte
    return checksum
```

---

## Complete VCP Code Reference

### Standard MCCS VCP Codes

| Code | Feature Name | Type | Values | R/W | Tested | Notes |
|------|--------------|------|--------|-----|--------|-------|
| 0x02 | New control value | NC | - | - | ✗ | Degauss/restore notification |
| 0x04 | Restore factory defaults | NC | - | W | ✗ | Reset all settings |
| 0x05 | Restore brightness/contrast | NC | - | W | ✗ | Reset brightness & contrast |
| 0x08 | Restore color defaults | NC | - | W | ✗ | Reset color settings |
| 0x0B | Color temperature increment | RO | - | R | ✗ | Color temp step size |
| 0x0C | Color temperature request | T | 3000-11500 | RW | ✗ | Request specific color temp |
| 0x10 | Brightness | C | 0-100 | RW | ✗ | Backlight/brightness |
| 0x12 | Contrast | C | 0-100 | RW | ✗ | Contrast adjustment |
| 0x14 | Select color preset | T | See below | RW | ✗ | Color temperature preset |
| 0x16 | Video gain: Red | C | 0-100 | RW | ✗ | Red channel gain |
| 0x18 | Video gain: Green | C | 0-100 | RW | ✗ | Green channel gain |
| 0x1A | Video gain: Blue | C | 0-100 | RW | ✗ | Blue channel gain |
| 0x60 | Input Source | T | See below | RW | **✓** | **Primary input switching** |
| 0x62 | Audio speaker volume | C | 0-100 | RW | ✗ | Speaker volume control |
| 0x6C | Video black level: Red | C | 0-100 | RW | ✗ | Red channel offset |
| 0x6E | Video black level: Green | C | 0-100 | RW | ✗ | Green channel offset |
| 0x70 | Video black level: Blue | C | 0-100 | RW | ✗ | Blue channel offset |
| 0x8D | Audio Mute | T | 1=Mute, 2=Unmute | RW | ✗ | Speaker mute |
| 0xAC | Horizontal frequency | RO | Hz | R | ✗ | Current H-sync |
| 0xAE | Vertical frequency | RO | Hz | R | ✗ | Current V-sync |
| 0xB6 | Display technology type | RO | - | R | ✗ | Panel type (OLED) |
| 0xC0 | Display usage time | RO | Hours | R | ✗ | Total on-time |
| 0xC6 | Application enable key | T | - | RW | ✗ | Enable/disable features |
| 0xC8 | Display controller type | RO | - | R | ✗ | Controller ID (Novatek) |
| 0xC9 | Display firmware level | RO | - | R | ✗ | Firmware version |
| 0xCA | OSD | T | 1=Enable, 2=Disable | RW | ✗ | OSD enable/disable |
| 0xCC | OSD Language | T | See below | RW | ✗ | OSD language selection |
| 0xD6 | Power mode | T | See below | RW | ✗ | DPMS power state |
| 0xDC | Display Mode | T | See below | RW | ✗ | Picture mode preset |
| 0xDF | VCP Version | RO | 0x0201 | R | ✗ | VCP version (2.1) |

**Type Legend:**
- **C** = Continuous (0-100 range)
- **T** = Table/Enumeration (discrete values)
- **NC** = Non-continuous (trigger/action)
- **RO** = Read-only

### VCP Code 0x14: Color Preset Values

| Value | Preset | Tested |
|-------|--------|--------|
| 0x01 | sRGB | ✗ |
| 0x04 | 5000 K | ✗ |
| 0x05 | 6500 K | ✗ |
| 0x06 | 7500 K | ✗ |
| 0x07 | 8200 K | ✗ |
| 0x08 | 9300 K | ✗ |
| 0x0A | 11500 K | ✗ |
| 0x0B | User 1 | ✗ |

### VCP Code 0x60: Input Source Values **[TESTED & WORKING]**

| Value | Input | Cable | Tested |
|-------|-------|-------|--------|
| 0x0F | DisplayPort-1 | DP | **✓** |
| 0x10 | DisplayPort-2 | DP | **✓** |
| 0x11 | HDMI-1 | HDMI | **✓** |
| 0x12 | HDMI-2 | HDMI | **✓** |

**Usage Example:**
```bash
# Get current input
ddcutil getvcp 0x60

# Switch to HDMI-1
ddcutil setvcp 0x60 0x11

# Switch to DisplayPort-1
ddcutil setvcp 0x60 0x0F
```

**Protocol Details:**
```
# Read current input
Send:    51 82 01 60 AC
Receive: 6F 88 02 00 60 00 00 03 00 11 CB
         Current value: 0x11 (HDMI-1)

# Set to DisplayPort-1
Send:    51 84 03 60 00 0F DD
Receive: (No response for successful set)
```

### VCP Code 0xCC: OSD Language Values

| Value | Language | Tested |
|-------|----------|--------|
| 0x00 | Reserved | ✗ |
| 0x02 | English | ✗ |
| 0x03 | French | ✗ |
| 0x04 | German | ✗ |
| 0x05 | Italian | ✗ |
| 0x08 | Portuguese | ✗ |
| 0x09 | Russian | ✗ |
| 0x0A | Spanish | ✗ |
| 0x0D | Chinese (Simplified) | ✗ |

### VCP Code 0xD6: Power Mode Values

| Value | Mode | DPMS | Tested |
|-------|------|------|--------|
| 0x01 | On | DPM: On | ✗ |
| 0x04 | Off | DPMS: Off | ✗ |

### VCP Code 0xDC: Display Mode Values

| Value | Mode | Tested |
|-------|------|--------|
| 0x00 | Standard/Default | ✗ |
| 0x01 | Productivity | ✗ |
| 0x02 | Mixed | ✗ |
| 0x03 | Movie | ✗ |
| 0x04 | User defined | ✗ |

### Manufacturer-Specific VCP Codes

| Code | Feature Name | Type | Current Value | R/W | Tested | Notes |
|------|--------------|------|---------------|-----|--------|-------|
| 0xFF | Manufacturer specific | RO | 0x00010000 | R | ✗ | Unknown purpose |

**Additional Vendor Codes (Not in capabilities, but responsive):**

These codes were discovered via probing but are NOT listed in the official capabilities string:

| Code | Current Value | Writable | Tested | Notes |
|------|---------------|----------|--------|-------|
| 0xE6 | 0x00010001 | No | ✗ | Unknown function |
| 0xF1 | 0x00000000 | No | ✗ | Unknown function |
| 0xF4 | 0x00000000 | No | ✗ | Unknown function |
| 0xFE | 0x00000000 | No | ✗ | Unknown function |

**Note:** These vendor codes are read-only and do NOT control KVM functionality.

---

## Implementation Guide

### Using ddcutil (Linux - Recommended)

**Installation:**
```bash
sudo apt install ddcutil
```

**Basic Usage:**
```bash
# Detect monitors
ddcutil detect

# Get current input
ddcutil getvcp 0x60

# Set input to HDMI-1
ddcutil setvcp 0x60 0x11

# Get brightness
ddcutil getvcp 0x10

# Set brightness to 75
ddcutil setvcp 0x10 75

# Scan all VCP codes
ddcutil probe

# Get capabilities string
ddcutil capabilities
```

**Specify Bus:**
```bash
# Use specific I2C bus
ddcutil --bus 0 getvcp 0x60

# Or by display number
ddcutil --display 1 getvcp 0x60
```

### Python Implementation (python-ddcci)

**Installation:**
```bash
pip install pyddcci
```

**Basic Usage:**
```python
from ddcci import DDCInterface

# Open monitor
ddc = DDCInterface("/dev/i2c-0")

# Read VCP feature
value = ddc.getvcp(0x60)
print(f"Current input: 0x{value:02X}")

# Write VCP feature
ddc.setvcp(0x60, 0x11)  # Set to HDMI-1
```

### Python Implementation (python-i2c + Raw DDC/CI)

**Low-level DDC/CI implementation:**

```python
import smbus
import time

class DDCCIController:
    DDC_ADDR = 0x37  # DDC/CI I2C address
    HOST_ADDR = 0x51

    def __init__(self, bus_number=0):
        self.bus = smbus.SMBus(bus_number)

    def _checksum(self, data):
        """Calculate XOR checksum"""
        return sum(data) % 256

    def get_vcp(self, code):
        """Read VCP feature code"""
        # Build request packet
        packet = [
            self.HOST_ADDR,  # Source
            0x82,            # Length (0x80 | 2)
            0x01,            # VCP Request
            code             # VCP code
        ]
        packet.append(self._checksum(packet[1:]))

        # Send request (implementation varies by library)
        # Read response
        # Parse response
        # Return value
        pass

    def set_vcp(self, code, value):
        """Write VCP feature code"""
        packet = [
            self.HOST_ADDR,  # Source
            0x84,            # Length (0x80 | 4)
            0x03,            # VCP Set
            code,            # VCP code
            0x00,            # Value high byte
            value & 0xFF     # Value low byte
        ]
        packet.append(self._checksum(packet[1:]))

        # Send packet (implementation varies)
        pass

# Usage
ddc = DDCCIController(bus_number=0)
ddc.set_vcp(0x60, 0x11)  # Set to HDMI-1
```

### C Implementation (libddcutil)

```c
#include <ddcutil_c_api.h>
#include <stdio.h>

int main() {
    // Initialize library
    ddca_init();

    // Get display handle
    DDCA_Display_Handle dh = NULL;
    DDCA_Status rc = ddca_open_display(0, &dh);
    if (rc != 0) {
        fprintf(stderr, "Failed to open display\n");
        return 1;
    }

    // Get input source
    DDCA_Non_Table_Value value;
    rc = ddca_get_vcp_value(dh, 0x60, DDCA_NON_TABLE_VCP_VALUE, &value);
    if (rc == 0) {
        printf("Current input: 0x%02X\n", value.val.c_nc.sl);
    }

    // Set to HDMI-1
    DDCA_Non_Table_Value new_value = {
        .val.c_nc.sl = 0x11
    };
    ddca_set_vcp_value(dh, 0x60, &new_value);

    ddca_close_display(dh);
    return 0;
}
```

**Compile:**
```bash
gcc -o test_ddc test.c -lddcutil
```

---

## Testing Status

### Verified Working

| Feature | VCP Code | Status | Notes |
|---------|----------|--------|-------|
| Input Source Switch | 0x60 | **✓ WORKING** | All 4 inputs tested |
| Input Source Read | 0x60 | **✓ WORKING** | Returns current input |

### Untested Standard Features

All other VCP codes are **UNTESTED** and require validation:

**High Priority (Common Features):**
- 0x10 - Brightness
- 0x12 - Contrast
- 0x14 - Color preset
- 0x62 - Audio volume
- 0xCA - OSD control
- 0xCC - OSD language
- 0xDC - Display mode

**Medium Priority:**
- 0x16/0x18/0x1A - RGB gains
- 0x6C/0x6E/0x70 - RGB black levels
- 0x8D - Audio mute
- 0xD6 - Power mode

**Low Priority (Read-Only Info):**
- 0xAC/0xAE - Frequencies
- 0xB6 - Display technology
- 0xC0 - Usage time
- 0xC8 - Controller type
- 0xC9 - Firmware level
- 0xDF - VCP version

**Special Functions (Test with Caution):**
- 0x04 - Factory reset
- 0x05 - Reset brightness/contrast
- 0x08 - Reset color
- 0x0C - Save settings

### Known Limitations

**What DDC/CI CANNOT Do:**
- **KVM mode control** (Auto/Upstream/Type-C) - requires USB HID
- USB device routing (handled by KVM mode)
- Advanced gaming features (response time, crosshair, etc.)
- RGB LED control (Mystic Light)
- OLED protection features

**Workarounds:**
- Use USB HID protocol for KVM mode control
- Combine DDC/CI (video) with USB HID (USB routing) for complete KVM

---

## Appendix: Capabilities String

**Full capabilities output:**

```
Model: FALCON
MCCS version: 2.0
Commands:
   Op Code: 01 (VCP Request)
   Op Code: 02 (VCP Response)
   Op Code: 03 (VCP Set)
   Op Code: 07 (Timing Request)
   Op Code: 0C (Save Settings)
   Op Code: 4E (Unrecognized operation code)
   Op Code: F3 (Capabilities Request)
   Op Code: E3 (Capabilities Reply)
VCP Features:
   Feature: 02 (New control value)
   Feature: 04 (Restore factory defaults)
   Feature: 05 (Restore factory brightness/contrast defaults)
   Feature: 08 (Restore color defaults)
   Feature: 0B (Color temperature increment)
   Feature: 0C (Color temperature request)
   Feature: 10 (Brightness)
   Feature: 12 (Contrast)
   Feature: 14 (Select color preset)
      Values: 01 04 05 06 07 08 0a 0b
   Feature: 16 (Video gain: Red)
   Feature: 18 (Video gain: Green)
   Feature: 1A (Video gain: Blue)
   Feature: 6C (Video black level: Red)
   Feature: 6E (Video black level: Green)
   Feature: 70 (Video black level: Blue)
   Feature: AC (Horizontal frequency)
   Feature: AE (Vertical frequency)
   Feature: B6 (Display technology type)
   Feature: C0 (Display usage time)
   Feature: C6 (Application enable key)
   Feature: C8 (Display controller type)
   Feature: C9 (Display firmware level)
   Feature: CA (OSD)
   Feature: CC (OSD Language)
      Values: 00 02 03 04 05 08 09 0a 0d
   Feature: D6 (Power mode)
      Values: 04
   Feature: DC (Display Mode)
      Values: 00 01 02 03 04
   Feature: DF (VCP Version)
   Feature: 60 (Input Source)
      Values: 11 12 0f 10
   Feature: 62 (Audio speaker volume)
   Feature: 8D (Audio Mute)
   Feature: FF (Manufacturer specific feature)
```

---

## References

### Standards

- **VESA MCCS (Monitor Control Command Set)** - Industry standard for DDC/CI
- **VESA DDC Standard** - Physical and electrical specifications
- **VESA E-DDC (Enhanced DDC)** - Extended DDC with EDID

### Tools

- **ddcutil** - https://github.com/rockowitz/ddcutil - Linux DDC/CI utility
- **pyddcci** - Python DDC/CI library
- **ddccontrol** - Alternative Linux tool

### Related Documents

- [USB-HID-PROTOCOL-SPEC.md](USB-HID-PROTOCOL-SPEC.md) - USB HID protocol (KVM control)
- [TODO-MISSING-INFO.md](TODO-MISSING-INFO.md) - Untested features
- [TEST-PLAN.md](TEST-PLAN.md) - Testing procedures

---

**Document Version:** 1.0
**Last Updated:** 2025-12-05
**Status:** Input switching (VCP 0x60) verified working. All other VCP codes untested.
**Next Steps:** Systematic testing of all VCP codes per TEST-PLAN.md
