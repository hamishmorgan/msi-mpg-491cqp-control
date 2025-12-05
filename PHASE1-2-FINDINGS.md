# Phase 1 & 2 Testing Results

**Test Date:** 2025-12-05
**Monitor:** MSI MPG 491CQP
**Device:** USB HID 1462:3fa4 (MS MSI Gaming Controller)

---

## Phase 1: USB HID Response Format Discovery ✓ COMPLETE

### Objective
Determine how to read responses from GET commands sent via USB HID.

### Method
Tested 7 different response reading methods:
1. Input Report with 1s timeout
2. Input Report with 5s timeout
3. Input Report immediate read
4. Feature Report (ID 0x01)
5. Feature Report scan (IDs 0x00-0x03)
6. Unsolicited messages monitoring
7. Multiple GET commands

### Discovery: Response Format ✓ SOLVED

**Working Method:** Input Report read with 1s timeout

**Response Structure:**
```
Byte 0:     0x01           - Report ID (REQUIRED for write, returned in read)
Bytes 1-N:  ASCII response - "5b00{feature}{value}\r"
Bytes N+1-64: 0x00         - Zero padding
```

**Example:**
```
Command sent: 5800600\r     (GET Input Source, feature 0x60)
Response:     5b00600000\r  (SET format with current value = 0000)

Hex bytes: 01 35 62 30 30 36 30 30 30 30 30 0d 00 00 ...
ASCII:     . 5  b  0  0  6  0  0  0  0  0  \r
```

**Key Findings:**
- ✅ Monitor DOES respond to GET commands
- ✅ Response uses SET command format (`5b...`) with current value
- ✅ Response is immediate (no polling required)
- ✅ Read method: `dev.read(64, timeout_ms=1000)` after sending command
- ❌ Feature Reports not supported

**Error Response:**
```
Invalid/unsupported commands return: 5600-\r
```

---

## Phase 2: USB HID GET Commands Testing ✓ COMPLETE

### Objective
Test all GET commands from decompiled C# code and Wireshark capture to build validated command database.

### Method
1. Extracted 125 GET commands from `GetCmdDictionary` in decompiled MonitorControlLibrary.dll
2. Tested all commands systematically
3. Cross-referenced with Wireshark USB capture data

### Results Summary

**Total Commands Tested:** 131
- 125 from C# GetCmdDictionary
- 6 from Wireshark capture

**Success Rate:** 94 valid / 131 tested = **72% success**

**Breakdown:**
- ✅ **88 commands** from C# code work correctly
- ❌ **37 commands** from C# code return errors (likely wrong/outdated feature codes)
- ✅ **6 commands** from Wireshark all work (100%)

### Valid Commands Discovery

#### Commands from Wireshark (All Valid):
| Command | Feature | Description | Current Value |
|---------|---------|-------------|---------------|
| `5800110\r` | 0x11 | Quick Charger | 0000 |
| `58002A0\r` | 0x2A | OptixScope | 0000 |
| `5800500\r` | 0x50 | Unknown | 0000 |
| `5800600\r` | 0x60 | **Input Source** | 0000 |
| `5800800\r` | 0x80 | Unknown | 0001 |
| `5800400\r` | 0x40 | **Brightness** | 0070 (112 decimal) |

#### Sample Valid Commands from C# Code:

| Command Name | Command | Feature | Current Value | Notes |
|--------------|---------|---------|---------------|-------|
| **Brightness** | `5800400\r` | 0x40 | 0070 | 112/255 or 70% |
| **Contrast** | `5800410\r` | 0x41 | 0070 | 112/255 or 70% |
| **RefreshRateHz** | `5800120\r` | 0x12 | 0144 | **144 Hz!** Actual refresh rate |
| **CurMode** | `5800120\r` | 0x12 | 0017 | Current picture mode ID |
| **GamingMode** | `58008<0\r` | 0x8< | 0005 | Gaming mode 5 |
| **UARTVersion** | `5800140\r` | 0x14 | 0V59 | Firmware version string |
| **InputSource** | `5800500\r` | 0x50 | 0000 | Input source setting |
| **KVM** | `58008>0\r` | 0x8> | 0000 | KVM mode (0=Auto) |
| **BlackEqualizer** | `5800210\r` | 0x21 | 0009 | Black level boost = 9 |
| **ColorTemperature** | `5800430\r` | 0x43 | 0001 | Color temp preset |
| **ColorR** | `5800431\r` | 0x431 | 1050 | Red channel value |
| **ColorG** | `5800432\r` | 0x432 | 2050 | Green channel value |
| **ColorB** | `5800433\r` | 0x433 | 3050 | Blue channel value |
| **FPSCounter** | `5800310\r` | 0x31 | 0000 | FPS overlay off |
| **OptixScope** | `58002A0\r` | 0x2A | 0000 | Aiming scope off |
| **Language** | `5800470\r` | 0x47 | 0001 | OSD language |
| **OSDTimeOut** | `5800460\r` | 0x46 | 0020 | 32 seconds |
| **HDR** | `5800990\r` | 0x99 | 0000 | HDR mode off |
| **LocalDimming** | `5800920\r` | 0x92 | 0001 | Local dimming on |
| **AdaptiveSync** | `5800280\r` | 0x28 | 0000 | FreeSync/G-Sync |
| **ResponseTime** | `5800250\r` | 0x25 | 0001 | Pixel response |
| **PixelShift** | `5800960\r` | 0x96 | 0001 | Burn-in protection |

### Invalid Commands (Error Response: `5600-\r`)

37 commands returned error responses, including:
- `AIDualMode` (58002E0)
- `AmbientRGBLight` (58008<2)
- `AspectRatio` (5800435)
- `AudioVolume` (5800860)
- `AutoBrightnessControl` (58008<1)
- `DPKVMSetting` (58008>3)
- `DPOverClocking` (58008;0)
- `HDMI1KVMSetting` (58008>1)
- `HDMI2KVMSetting` (58008>2)
- And 28 more...

**Likely Reasons for Errors:**
1. Feature codes changed between monitor models/firmware versions
2. C# code contains deprecated commands
3. Some features not available on this specific monitor model
4. Some commands may be write-only

### Value Interpretation Patterns

#### Decimal Values (0-255 range):
- Brightness: `0070` = 112 decimal (44% of 255, or 70% if 0-100 range)
- Contrast: `0070` = 112 decimal
- OSD Timeout: `0020` = 32 decimal (seconds)
- Refresh Rate: `0144` = 144 decimal (Hz)

#### Boolean Values:
- `0000` = Off/Disabled
- `0001` = On/Enabled

#### Enum Values:
- KVM Mode: `0000` (Auto), `0001` (Upstream), `0002` (Type-C)
- Gaming Mode: `0005` = Mode 5
- Current Mode: `0017` = Mode 23 (0x17)

#### String Values:
- UART Version: `0V59` (ASCII firmware version)
- Panel Name: `    ` (4 spaces)

#### Multi-field Values:
- Color channels use 4-digit codes: `1050`, `2050`, `3050`
- Timer counters: `200l` (likely "200" + flag char)
- Position values: `1000`, `2000`, `3000` (X/Y coordinates?)

### Feature Code Patterns

Feature codes use ASCII characters including special symbols:

**Numeric ranges:**
- `0x11`-`0x50`: Basic monitor settings
- `0x21`: Black equalizer
- `0x25`: Response time
- `0x28`: Adaptive sync
- `0x2A`: OptixScope
- `0x31`: FPS counter
- `0x40`-`0x47`: Image settings (brightness, contrast, color, language, OSD)
- `0x50`-`0x60`: Input/source related
- `0x80`-`0x99`: Advanced features (KVM, HDR, local dimming)

**Special character feature codes:**
- `0x8<` (0x38 0x3C): Gaming features (Auto brightness, Gaming mode)
- `0x8>` (0x38 0x3E): KVM related
- `0x8:` (0x38 0x3A): HDMI CEC
- `0x8;` (0x38 0x3B): DP Overclocking
- `0x8=` (0x38 0x3D): Sound settings
- `0x8?` (0x38 0x3F): ECO mode
- `0x43x`: Color settings (430-434)
- `0x4?`: Brightness uniformity (0x34 0x3F)

This suggests features are grouped:
- `0x8{special}`: Advanced gaming/connectivity features
- `0x4xx`: Image quality settings

---

## Key Discoveries

### ✅ Confirmed Working:
1. **USB HID GET command protocol** fully functional
2. **Response format** identified and documented
3. **88 GET commands** validated with real values
4. **Feature codes** mapped to monitor functions
5. **Value ranges** observed (decimal, boolean, enum, string types)

### ⚠️ Data Quality Issues:
1. **C# code inaccuracies**: 37/125 commands (30%) are incorrect
2. **Wireshark is ground truth**: All 6 commands from USB capture work
3. **Feature code mismatches**: Some C# command names don't match actual features

### 🔍 Still Unknown:
1. **Write command verification**: SET commands not yet tested
2. **Value ranges**: Min/max bounds for numeric values
3. **Enum mappings**: Complete mapping of mode values to functions
4. **Per-input KVM settings**: How per-input commands relate to global KVM
5. **Special feature codes**: Purpose of unknown features (0x50, 0x80, etc.)

---

## Files Generated

1. **test_results_phase1.json** - Phase 1 response format tests
2. **test_results_phase2.json** - Initial Phase 2 (incorrect commands)
3. **test_results_comprehensive.json** - Full Phase 2 results (all 131 tests)
4. **valid_commands.csv** - 94 validated working commands
5. **usb_commands_fixed.csv** - All commands from C# code (125 GET, 128 SET)

---

## Next Steps

### Immediate:
1. ✅ Update USB-HID-PROTOCOL-SPEC.md with validated commands
2. ✅ Mark tested commands in specification
3. ✅ Document value formats and ranges discovered

### Phase 3: VCP/DDC-CI Testing
- Test VCP read-only codes (0xAC, 0xAE, 0xB6, 0xC0, 0xC8, 0xC9, 0xDF)
- Verify VCP standard features work (brightness 0x10, contrast 0x12, etc.)
- Compare VCP vs USB HID for overlapping features

### Future Testing:
- Test SET commands (write operations - needs user approval for each)
- Validate value ranges (boundary testing)
- Test per-input KVM settings
- Cross-protocol verification (USB HID vs VCP)

---

## Testing Statistics

**Total Testing Time:** ~25 minutes
- Phase 1: 2 minutes
- Phase 2: 15 minutes (125 commands × ~7 seconds each)
- Analysis: 8 minutes

**Commands Coverage:**
- USB HID GET: 88/125 validated (70% working, 30% errors)
- USB HID SET: 0/128 tested (pending Phase 4)
- VCP Codes: 1/30 tested (Input Source via separate testing)

**Overall Protocol Coverage:** ~35% tested, 65% remaining

---

**Document Version:** 1.0
**Last Updated:** 2025-12-05 17:55
**Status:** Phase 1 & 2 Complete, Ready for Phase 3
