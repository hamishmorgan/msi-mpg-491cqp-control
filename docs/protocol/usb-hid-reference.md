# MSI MPG 491CQP USB HID Protocol Specification

**Version:** 1.0
**Date:** 2025-12-05
**Monitor Model:** MSI MPG 491CQP (FALCON)
**Device:** MSI Gaming Controller

## Table of Contents

1. [Protocol Overview](#protocol-overview)
2. [Transport Layer](#transport-layer)
3. [Command Protocol](#command-protocol)
4. [Complete Command Reference](#complete-command-reference)
5. [Response Format](#response-format)
6. [Implementation Guide](#implementation-guide)
7. [Error Handling](#error-handling)

---

## Protocol Overview

### Summary

The MSI MPG 491CQP monitor uses a custom ASCII-based protocol over USB HID for advanced control features not available via DDC/CI. The protocol consists of:

- **Transport:** USB HID interrupt endpoint
- **Format:** ASCII text commands
- **Encoding:** 7-bit ASCII with carriage return terminator
- **Packet Size:** 65 bytes (1 byte Report ID + 64 bytes payload)
- **Command Types:** GET (query), SET (write), STATUS (monitoring)

### Discovery Method

This protocol was reverse engineered through:
1. **Decompilation** - MSI Gaming Intelligence .NET application (MonitorControlLibrary.dll)
2. **USB Packet Capture** - Wireshark/USBPcap analysis
3. **Protocol Analysis** - Command format extraction and testing

---

## Transport Layer

### USB Device Information

```
Vendor ID:  0x1462 (Micro-Star International)
Product ID: 0x3FA4
Device Class: HID (Human Interface Device)
Interface: 0
Device Name: "MSI Gaming Controller"
```

### HID Report Descriptor

The device uses a simple HID report structure:
- **Report ID:** 0x01 (CRITICAL - must be 0x01, not 0x00!)
- **Report Type:** Output Report (host to device)
- **Report Size:** 64 bytes payload
- **Endpoint:** Interrupt OUT (endpoint 2)
- **Transfer Type:** URB_INTERRUPT (0x01)

### Device Permissions (Linux)

The device requires HID access permissions. Create udev rule:

```udev
# /etc/udev/rules.d/99-msi-monitor.rules
SUBSYSTEM=="hidraw", ATTRS{idVendor}=="1462", ATTRS{idProduct}=="3fa4", MODE="0666"
SUBSYSTEM=="usb", ATTRS{idVendor}=="1462", ATTRS{idProduct}=="3fa4", MODE="0666"
```

### Opening the Device

**Linux (hidapi):**
```c
hid_device *device = hid_open(0x1462, 0x3FA4, NULL);
```

**Python (hidapi):**
```python
import hid
device = hid.device()
device.open(0x1462, 0x3FA4)
```

**Windows:**
Device path: `\\?\hid#vid_1462&pid_3fa4#...`

---

## Command Protocol

### Packet Structure

Every packet is 65 bytes:

```
Byte 0:     Report ID (0x01)
Bytes 1-N:  ASCII command string with \r terminator
Bytes N+1-64: Zero padding
```

**Example (KVM Auto mode):**
```
Offset  Hex                                              ASCII
------  -----------------------------------------------  ---------------
0x00    01                                               . (Report ID)
0x01    35 62 30 30 38 3e 30 30 30 30 0d                5b008>0000\r
0x0c    00 00 00 00 00 00 00 00 00 00 00 00 00 ...     (padding)
```

### Command Format

Commands use an ASCII text protocol with three primary formats:

#### 1. GET Commands (Query)

**Format:** `58{feature_5chars}\r`

- `58` = ASCII "58" (GET command)
- `{feature_5chars}` = Feature code encoded as **5 ASCII characters** (MSI nibble encoding)
- `\r` = Carriage return terminator (0x0D)

**Common pitfall:** because most feature codes begin with `00`, many commands look like `5800...` on the wire. That `00` is part of the **feature code**, not a fixed prefix.

**Examples:**
```
5800110\r  - GET feature 0x11 (current mode)
5800600\r  - GET feature 0x60 (input source)
5800190\r  - GET feature 0x19
```

**Feature Code Encoding:**
Feature codes are encoded as ASCII characters, NOT binary. The characters may represent:
- Hex digits: 0-9, A-F
- Special symbols: `<`, `>`, `:`, `;`, `=`, `?` (ASCII 0x3A-0x3F)

#### 2. SET Commands (Write)

**Format:** `5b{feature_5chars}{value}\r`

- `5b` = ASCII "5b" (SET command)
- `{feature_5chars}` = Feature code encoded as **5 ASCII characters**
- `{value}` = Feature value bytes (feature-dependent)
  - Most numeric features use **ASCII decimal**, usually **3 digits** (`000`–`999`)
  - Some features use **4 digits** for values **≥ 1000** (e.g. `3001`)
- `\r` = Carriage return terminator (0x0D)

**Examples:**
```
5b008>0000\r  - SET KVM mode to Auto (0)
5b008>0001\r  - SET KVM mode to Upstream (1)
5b008>0002\r  - SET KVM mode to Type-C (2)
5b00270000\r  - SET Crosshair Enable to 0000
```

**Special SET Format (Variable Values):**

Some feature codes include `>` because MSI encodes hex `E` as `>` (each nibble is encoded as `digit + 0x30`).
For example, the KVM mode feature is `008>0` (hex `0x08E0`).

These are normal SET commands; the `>` is part of the **feature code**, not a delimiter.
```
5b008>0VVV\r - KVM mode (VVV = 000/001/002)
5b008>1VVV\r - HDMI1 KVM setting (VVV = 000-999)
5b008>2VVV\r - HDMI2 KVM setting (VVV = 000-999)
5b008>3VVV\r - DP KVM setting (VVV = 000-999)
```

#### 3. STATUS/OTHER Commands

**Format:** Variable

Some commands don't follow GET/SET format:

**Example (Periodic Polling):**
```
6800;30\r  - Unknown status/keepalive command (observed every ~1 second)
```

### Command Sending

**Low-Level (C/hidapi):**
```c
uint8_t report[65] = {0};
report[0] = 0x01;  // Report ID
memcpy(&report[1], "5b008>0001\r", 11);  // Command
int result = hid_write(device, report, 65);
```

**Python Example:**
```python
def send_command(device, command_str):
    """Send ASCII command via HID"""
    report = bytearray(65)
    report[0] = 0x01  # Report ID
    cmd_bytes = (command_str + '\r').encode('ascii')
    report[1:1+len(cmd_bytes)] = cmd_bytes
    device.write(bytes(report))
```

### Command Timing

From captured traffic analysis:
- **Periodic polling:** Every ~1 second
- **Command spacing:** ~10-50ms between commands
- **Pre-command sequence:** Multiple GETs before SET (see below)

**Typical Command Sequence (KVM Mode Change):**
```
Time(ms)   Command        Purpose
--------   -----------    -------------------------
0          5800190\r      GET feature 0x19
10         5800280\r      GET feature 0x28
20         58002A0\r      GET feature 0x2A
30         5800500\r      GET feature 0x50
40         5800600\r      GET feature 0x60
50         58002A0\r      GET feature 0x2A (again)
60         5b008>0001\r   SET KVM to Upstream
```

**Note:** The preliminary GET sequence may not be strictly required, but mimics Windows behavior.

---

## Complete Command Reference

### Command Categories

| Category | Count | Description |
|----------|-------|-------------|
| GET | 125 | Query monitor state |
| SET | 18 | Change monitor settings |
| STATUS | 1 | Monitoring/keepalive |
| **Total** | **144** | **All documented commands** |

### GET Commands (Query Monitor State)

Format: `58{feature_5chars}\r`

| Command Name | ASCII String | Hex Bytes | Feature | Tested | Notes |
|--------------|--------------|-----------|---------|--------|-------|
| AdaptiveSync | `5800280\r` | 35 38 30 30 32 38 30 0d | 0x28 | ✓ | In capture |
| AI_Vision | `58002B0\r` | 35 38 30 30 32 42 30 0d | 0x2B | ✗ | |
| AIDualMode | `58002E0\r` | 35 38 30 30 32 45 30 0d | 0x2E | ✗ | |
| AudioSelect | `5800850\r` | 35 38 30 30 38 35 30 0d | 0x85 | ✗ | |
| AudioVolume | `5800870\r` | 35 38 30 30 38 37 30 0d | 0x87 | ✗ | |
| AutoBrightnessControl | `58008<1\r` | 35 38 30 30 38 3c 31 0d | 0x8<1 | ✗ | 3c = '<' |
| AutoBrightnessCustom | `58008<3\r` | 35 38 30 30 38 3c 33 0d | 0x8<3 | ✗ | |
| AutoScan | `5800510\r` | 35 38 30 30 35 31 30 0d | 0x51 | ✗ | |
| BlackEqualizer | `5800210\r` | 35 38 30 30 32 31 30 0d | 0x21 | ✗ | |
| BoundaryDetection | `5800;70\r` | 35 38 30 30 3b 37 30 0d | 0x;7 | ✗ | 3b = ';' |
| BoundaryDetectionReducingLevel | `5800;71\r` | 35 38 30 30 3b 37 31 0d | 0x;71 | ✗ | |
| Brightness | `5800400\r` | 35 38 30 30 34 30 30 0d | 0x40 | ✗ | Likely maps to VCP 0x10 |
| BrightnessUniformity | `58004?0\r` | 35 38 30 30 34 3f 30 0d | 0x4? | ✗ | 3f = '?' |
| Color | `5800434\r` | 35 38 30 30 34 33 34 0d | 0x434 | ✗ | |
| ColorB | `5800433\r` | 35 38 30 30 34 33 33 0d | 0x433 | ✗ | Blue gain |
| ColorG | `5800432\r` | 35 38 30 30 34 33 32 0d | 0x432 | ✗ | Green gain |
| ColorR | `5800431\r` | 35 38 30 30 34 33 31 0d | 0x431 | ✗ | Red gain |
| ColorTemperature | `5800430\r` | 35 38 30 30 34 33 30 0d | 0x430 | ✗ | |
| Contrast | `5800410\r` | 35 38 30 30 34 31 30 0d | 0x41 | ✗ | Likely maps to VCP 0x12 |
| ContrastEnhance | `5800340\r` | 35 38 30 30 33 34 30 0d | 0x34 | ✗ | |
| Crosshair | `5800270\r` | 35 38 30 30 32 37 30 0d | 0x27 | ✗ | |
| CurMode | `5800120\r` | 35 38 30 30 31 32 30 0d | 0x12 | ✗ | Current picture mode |
| DeepSleep | `5800880\r` | 35 38 30 30 38 38 30 0d | 0x88 | ✗ | |
| DisplayHDR | `58004:0\r` | 35 38 30 30 34 3a 30 0d | 0x4: | ✗ | 3a = ':' |
| DPKVMSetting | `58008>3\r` | 35 38 30 30 38 3e 33 0d | 0x8>3 | **✓** | DisplayPort KVM |
| HDMI2_1 | `58008;0\r` | 35 38 30 30 38 3b 30 0d | 0x8; | ✗ | HDMI 2.1 mode |
| DSC | `58002D0\r` | 35 38 30 30 32 44 30 0d | 0x2D | ✗ | Display Stream Compression |
| ECOFriendly | `5800890\r` | 35 38 30 30 38 39 30 0d | 0x89 | ✗ | |
| ECOMode | `58008?0\r` | 35 38 30 30 38 3f 30 0d | 0x8? | ✗ | |
| EyeCare | `5800310\r` | 35 38 30 30 33 31 30 0d | 0x31 | ✗ | |
| FPSCounter | `5800220\r` | 35 38 30 30 32 32 30 0d | 0x22 | ✗ | Frame counter overlay |
| FPSCounterLoc | `5800220\r` | 35 38 30 30 32 32 30 0d | 0x22 | ✗ | Frame counter position |
| Gamma | `5800476\r` | 35 38 30 30 34 37 36 0d | 0x476 | ✗ | |
| GameLatencyFree | `5800260\r` | 35 38 30 30 32 36 30 0d | 0x26 | ✗ | |
| GamingMode | `5800200\r` | 35 38 30 30 32 30 30 0d | 0x20 | ✗ | |
| GameTimer | `5800240\r` | 35 38 30 30 32 34 30 0d | 0x24 | ✗ | |
| HDCR | `5800250\r` | 35 38 30 30 32 35 30 0d | 0x25 | ✗ | High Dynamic Contrast Ratio |
| HDMI1KVMSetting | `58008>1\r` | 35 38 30 30 38 3e 31 0d | 0x8>1 | **✓** | HDMI1 KVM |
| HDMI2KVMSetting | `58008>2\r` | 35 38 30 30 38 3e 32 0d | 0x8>2 | **✓** | HDMI2 KVM |
| HDMICEC | `58008:0\r` | 35 38 30 30 38 3a 30 0d | 0x8: | ✗ | CEC control |
| HDR | `5800300\r` | 35 38 30 30 33 30 30 0d | 0x30 | ✗ | |
| Hotkey | `5800160\r` | 35 38 30 30 31 36 30 0d | 0x16 | ✗ | |
| ImageAntiBlur | `5800330\r` | 35 38 30 30 33 33 30 0d | 0x33 | ✗ | |
| Information | `5800830\r` | 35 38 30 30 38 33 30 0d | 0x83 | ✗ | Monitor info |
| InputSource | `5800150\r` | 35 38 30 30 31 35 30 0d | 0x15 | ✗ | Current input (may differ from VCP 0x60) |
| KVM | `58008>0\r` | 35 38 30 30 38 3e 30 0d | 0x8> | **✓** | KVM mode |
| KVMSettingChanged | `5800190\r` | 35 38 30 30 31 39 30 0d | 0x19 | ✓ | In capture |
| Language | `5800170\r` | 35 38 30 30 31 37 30 0d | 0x17 | ✗ | OSD language |
| LocalDimming | `5800490\r` | 35 38 30 30 34 39 30 0d | 0x49 | ✗ | |
| MotionBlurFree | `5800230\r` | 35 38 30 30 32 33 30 0d | 0x23 | ✗ | Response time |
| MysticLight | `5800860\r` | 35 38 30 30 38 36 30 0d | 0x86 | ✗ | RGB LED control |
| Nightvision | `5800290\r` | 35 38 30 30 32 39 30 0d | 0x29 | ✗ | |
| OptixScope | `58002A0\r` | 35 38 30 30 32 41 30 0d | 0x2A | ✓ | In capture |
| OptixScopeRatio | `58002A2\r` | 35 38 30 30 32 41 32 0d | 0x2A2 | ✗ | |
| OptixScopeSize | `58002A1\r` | 35 38 30 30 32 41 31 0d | 0x2A1 | ✗ | |
| OSDTimeOut | `5800190\r` | 35 38 30 30 31 39 30 0d | 0x19 | ✓ | In capture |
| PBPMode | `58006=0\r` | 35 38 30 30 36 3d 30 0d | 0x6= | ✗ | Picture-by-Picture |
| PBPSource1 | `58006=1\r` | 35 38 30 30 36 3d 31 0d | 0x6=1 | ✗ | |
| PBPSource2 | `58006=2\r` | 35 38 30 30 36 3d 32 0d | 0x6=2 | ✗ | |
| Perfessional | `5800320\r` | 35 38 30 30 33 32 30 0d | 0x32 | ✗ | Professional mode |
| PIPSize | `5800640\r` | 35 38 30 30 36 34 30 0d | 0x64 | ✗ | Picture-in-Picture size |
| PixelShift | `58009000\r` | 35 38 30 30 39 30 30 30 0d | 0x900 | ✗ | OLED protection |
| PowerLED | `5800350\r` | 35 38 30 30 33 35 30 0d | 0x35 | ✗ | Power LED control |
| QuickCharger | `5800110\r` | 35 38 30 30 31 31 30 0d | 0x11 | ✓ | In capture (periodic) |
| RefreshRateHz | `5800130\r` | 35 38 30 30 31 33 30 0d | 0x13 | ✗ | Current refresh rate |
| ResponseTime | `5800230\r` | 35 38 30 30 32 33 30 0d | 0x23 | ✗ | Response time setting |
| RGBBrightness | `5800740\r` | 35 38 30 30 37 34 30 0d | 0x74 | ✗ | RGB LED brightness |
| RGBLED | `5800280\r` | 35 38 30 30 32 38 30 0d | 0x28 | ✗ | |
| Saturation | `5800470\r` | 35 38 30 30 34 37 30 0d | 0x47 | ✗ | |
| ScreenSize | `5800600\r` | 35 38 30 30 36 30 30 0d | 0x60 | ✓ | In capture |
| Sharpness | `5800420\r` | 35 38 30 30 34 32 30 0d | 0x42 | ✗ | |
| SmartCrosshairColor | `5800271\r` | 35 38 30 30 32 37 31 0d | 0x271 | ✗ | |
| SoundTune | `58008=0\r` | 35 38 30 30 38 3d 30 0d | 0x8= | ✗ | Audio presets |
| StaticScreenDetection | `5800920\r` | 35 38 30 30 39 32 30 0d | 0x92 | ✗ | OLED burn-in protection |
| StaticScreenDetectionReducingLevel | `5800923\r` | 35 38 30 30 39 32 33 0d | 0x923 | ✗ | |
| StaticScreenDetectionStartin | `5800921\r` | 35 38 30 30 39 32 31 0d | 0x921 | ✗ | |
| StaticScreenDetectionTimerequired | `5800922\r` | 35 38 30 30 39 32 32 0d | 0x922 | ✗ | |
| Transparency | `5800180\r` | 35 38 30 30 31 38 30 0d | 0x18 | ✗ | OSD transparency |
| TypeCKVMSetting | `58008>4\r` | 35 38 30 30 38 3e 34 0d | 0x8>4 | **✓** | Type-C KVM |
| TypeCPDCharge | `58008A0\r` | 35 38 30 30 38 41 30 0d | 0x8A | ✗ | Type-C power delivery |
| UARTVersion | `5800140\r` | 35 38 30 30 31 34 30 0d | 0x14 | ✗ | Firmware version |

*(Additional GET commands exist - see full CSV for complete list)*

### SET Commands (Change Settings)

Format: `5b{feature_5chars}{value}\r`

| Command Name | ASCII Template | Hex Bytes | Feature | Value Format | Tested | Notes |
|--------------|----------------|-----------|---------|--------------|--------|-------|
| KVM | `5b008>0VVV\r` | 35 62 30 30 38 3e ... 0d | 0x8> | 000-002 | **✓** | 0=Auto, 1=Upstream, 2=Type-C |
| HDMI1KVMSetting | `5b008>1VVV\r` | 35 62 30 30 38 3e 31 ... 0d | 0x8>1 | 000-999 | ✗ | Per-input KVM |
| HDMI2KVMSetting | `5b008>2VVV\r` | 35 62 30 30 38 3e 32 ... 0d | 0x8>2 | 000-999 | ✗ | |
| DPKVMSetting | `5b008>3VVV\r` | 35 62 30 30 38 3e 33 ... 0d | 0x8>3 | 000-999 | ✗ | |
| TypeCKVMSetting | `5b008>4VVV\r` | 35 62 30 30 38 3e 34 ... 0d | 0x8>4 | 000-999 | ✗ | |
| CrosshairEnable | `5b00270000\r` | 35 62 30 30 32 37 30 30 30 30 0d | 0x27 | 0000/0001 | ✗ | On/Off |
| AlarmClockCustomPosition | `5b002>????` | 35 62 30 30 32 3e | 0x2> | Variable | ✗ | Position data |
| RefreshRateCustomPosition | `5b002?????` | 35 62 30 30 32 3f | 0x2? | Variable | ✗ | |
| SetSpecialStaticScreenDetection | `5b001n????` | 35 62 30 30 31 6e | 0x1n | Variable | ✗ | OLED protection |
| PIPCustomPosition | `5b006<????` | 35 62 30 30 36 3c | 0x6< | Variable | ✗ | |

*(Additional SET commands exist - see full CSV for complete list)*

### STATUS/OTHER Commands

| Command | ASCII String | Hex Bytes | Observed | Purpose |
|---------|--------------|-----------|----------|---------|
| Unknown Keepalive | `6800;30\r` | 36 38 30 30 3b 33 30 0d | Every ~1s | Status/keepalive? |

---

## Response Format

### Response Mechanism

**Status**: ✅ **DOCUMENTED** (verified 2025-12-06)

Responses use HID Input Reports:
- **Report ID**: 0x01 (same as output)
- **Data Format**: ASCII text with `\r` terminator
- **Timing**: Immediate response (~200-250ms per command)
- **Read Method**: `device.read(65, timeout_ms=1000)`

### Response Types

#### GET Response (Query Feature Value)

Format: `5b{feature}{value}\r`

**Structure**:
- Prefix: `5b` (fixed)
- Feature code: 5 ASCII characters (hex-encoded)
- Value: variable length, feature-dependent (often 3-digit ASCII decimal)
- Terminator: `\r` (0x0D)

**Example**:
```python
# Query brightness (feature 00400)
Command:  "5800400\r"
Response: "5b00400070\r"  # Brightness = 70

# Parsed:
# 5b       - Response prefix
# 00400    - Feature code (brightness)
# 070      - Value (70)
# \r       - Terminator
```

#### SET Response (Acknowledgment)

Format: `5600+\r`

**Structure**:
- Prefix: `5600` (fixed)
- Status: `+` (success) or `-` (error)
- Terminator: `\r`

**Example**:
```python
# Set brightness to 50 (feature 00400)
Command:  "5b00400050\r"
Response: "5600+\r"  # Success acknowledgment

# Error response would be:
# "5600-\r"  # Command rejected
```

**IMPORTANT**: SET commands do NOT return the feature code or value, only an acknowledgment.

### Response Timing

From empirical testing:
- **Single command**: ~200–250ms typical processing time
- **Back-to-back commands**: The protocol does not require a fixed inter-command delay (this project does not enforce one), but some settings may apply asynchronously
- **Read timeout**: 1000ms recommended
- **Verification**: Prefer “SET → re-read” and allow a short pause before visually checking changes; when scanning unknown codes, use conservative timeouts and pacing

---

## Implementation Guide

### Basic Command Sending (Python)

```python
#!/usr/bin/env python3
import hid

# Open device
dev = hid.device()
dev.open(0x1462, 0x3FA4)

# Send command
def send_cmd(command_str):
    report = bytearray(65)
    report[0] = 0x01  # Report ID
    cmd = (command_str + '\r').encode('ascii')
    report[1:1+len(cmd)] = cmd
    dev.write(bytes(report))

# Example: Set KVM to Auto mode
send_cmd("5b008>0000")

dev.close()
```

### Reading Responses

```python
def read_response(dev):
    """Read and parse HID response"""
    response = dev.read(65, timeout_ms=1000)
    if not response:
        return None

    # Convert to ASCII string (strip null padding and whitespace)
    response_str = bytes(response).decode('ascii', errors='ignore').strip('\x00').strip()
    return response_str

def parse_get_response(response_str):
    """Parse GET response: '5b{feature}{value}\r'"""
    if not response_str.startswith('5b') or response_str.startswith('5600'):
        return None

    # Extract value (last 3-4 digits before \r)
    value_str = response_str[7:-1]  # Skip '5b{feature}' and '\r'
    return int(value_str)

def parse_set_response(response_str):
    """Parse SET response: '5600+\r' or '5600-\r'"""
    if response_str.startswith('5600+'):
        return True  # Success
    elif response_str.startswith('5600-'):
        return False  # Error
    return None  # Unknown response

# Example usage:
response = read_response(dev)
if response:
    if response.startswith('5b') and not response.startswith('5600'):
        value = parse_get_response(response)
        print(f"Value: {value}")
    elif response.startswith('5600'):
        success = parse_set_response(response)
        print(f"Success: {success}")
```

### Complete Example (KVM Control)

```python
#!/usr/bin/env python3
"""MSI MPG 491CQP KVM Control via USB HID"""
import hid
import time

class MSI_HID_Controller:
    VID = 0x1462
    PID = 0x3FA4

    def __init__(self):
        self.dev = hid.device()
        self.dev.open(self.VID, self.PID)

    def send_command(self, cmd):
        """Send ASCII command to monitor"""
        report = bytearray(65)
        report[0] = 0x01
        cmd_bytes = (cmd + '\r').encode('ascii')
        report[1:1+len(cmd_bytes)] = cmd_bytes
        self.dev.write(bytes(report))

    def read_response(self):
        """Read and parse response"""
        response = self.dev.read(65, timeout_ms=1000)
        if response:
            return bytes(response).decode('ascii', errors='ignore').strip('\x00').strip()
        return None

    def set_kvm_mode(self, mode):
        """Set KVM mode: 0=Auto, 1=Upstream, 2=Type-C"""
        self.send_command(f"5b008>0{mode:03d}")
        response = self.read_response()
        if response and response.startswith('5600+'):
            return True  # Success
        return False  # Error

    def get_feature(self, feature_code):
        """Query feature value"""
        self.send_command(f"58{feature_code}")
        response = self.read_response()
        if response and response.startswith('5b') and not response.startswith('5600'):
            value_str = response[7:-1]  # Extract value
            return int(value_str)
        return None

    def close(self):
        self.dev.close()

# Usage
if __name__ == '__main__':
    ctrl = MSI_HID_Controller()

    # Set KVM to Auto mode
    ctrl.set_kvm_mode(0)
    time.sleep(1)

    # Set to Upstream
    ctrl.set_kvm_mode(1)
    time.sleep(1)

    ctrl.close()
```

### C/C++ Implementation Outline

```c
#include <hidapi/hidapi.h>
#include <string.h>
#include <stdio.h>

#define VID 0x1462
#define PID 0x3FA4

int send_command(hid_device *dev, const char *cmd) {
    unsigned char report[65] = {0};
    report[0] = 0x01;  // Report ID

    int cmd_len = strlen(cmd);
    memcpy(&report[1], cmd, cmd_len);
    report[1 + cmd_len] = 0x0D;  // \r

    return hid_write(dev, report, 65);
}

int main() {
    hid_device *dev = hid_open(VID, PID, NULL);
    if (!dev) {
        fprintf(stderr, "Failed to open device\n");
        return 1;
    }

    // Set KVM to Auto
    send_command(dev, "5b008>0000");

    hid_close(dev);
    return 0;
}
```

---

## Error Handling

### Known Error Conditions

1. **Device Not Found**
   - VID/PID mismatch
   - Device not connected
   - USB enumeration failed

2. **Access Denied**
   - Insufficient permissions (Linux)
   - Device in use by another process
   - Driver not installed (Windows)

3. **Write Failures**
   - Invalid Report ID
   - Packet too large
   - Device disconnected mid-transfer

4. **Command Failures** (Silent)
   - Invalid command format
   - Unsupported feature code
   - Out-of-range values
   - **Note:** Monitor silently ignores invalid commands!

### Error Detection

**Problem:** Monitor provides NO error feedback for invalid commands.

**Implications:**
- Commands with wrong Report ID (0x00 instead of 0x01) are silently ignored
- Invalid feature codes cause no errors
- Malformed commands are dropped

**Best Practices:**
1. Always use Report ID 0x01
2. Validate command format before sending
3. Test commands with known-working values first
4. Use capture data as reference for correct format

### Debugging

**Check device access:**
```bash
# Linux
ls -l /dev/hidraw*
lsusb -d 1462:3fa4 -v

# Check permissions
udevadm info /dev/hidraw2 | grep DEVNAME
```

**Verify packet format:**
```python
# Log packet before sending
report = bytearray(65)
report[0] = 0x01
report[1:12] = b'5b008>0000\r'
print(f"Packet: {report[:15].hex(' ')}")
# Should be: 01 35 62 30 30 38 3e 30 30 30 30 0d 00 00 00
```

**Test with known-working command:**
```python
# KVM Auto mode is verified working
send_command("5b008>0000")  # Should work if setup is correct
```

---

## Appendix: Protocol Discovery Details

### Decompiled Source Files

- **MonitorControlLibrary.dll** - Main protocol implementation
  - `CommandType.cs` - Enum of all 207 commands (lines 1-207)
  - `Nuvoton.cs` - Command byte array dictionary (lines 500-1500)
  - Protocol implementation using MSILedDll.dll (Nuvoton HID library)

### USB Capture Analysis

**File:** `USBPcap3.pcapng` (2.8 MB, 44,079 packets, 90.1 seconds)

**Key Findings:**
- Frame 5648: `5b008>0001\r` (KVM Upstream) - **VERIFIED WORKING**
- Frame 5954: `5b008>0000\r` (KVM Auto) - **VERIFIED WORKING**
- Periodic polling: `6800;30\r` and `5800110\r` every ~1 second
- Pre-command sequence: 6 GET commands before each SET

**Critical Discovery:**
Report ID must be 0x01. Original tests with 0x00 failed silently due to this single-byte difference.

### References

- [USB-CAPTURE-ANALYSIS.md](USB-CAPTURE-ANALYSIS.md) - Complete packet analysis
- [kvm-control.md](kvm-control.md) - Initial protocol documentation
- `usb_commands_complete.csv` - Full command database (144 commands)
- `gaming-intelligence-extracted/decompiled/` - Full decompiled source code

---

**Document Version:** 1.0
**Last Updated:** 2025-12-05
**Status:** Tested commands verified working. Response format and untested commands require validation.
**Next Steps:** See [open-questions.md](open-questions.md) for remaining testing tasks
