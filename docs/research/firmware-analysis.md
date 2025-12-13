# MSI MPG 491CQP Firmware Analysis

**Firmware Version:** FW.027 (71DA)  
**File:** MSI_MPG_491CQP_QD-OLED_FW.027_71DA.bin  
**Size:** 2,522,624 bytes (2.41 MB)  
**Analysis Date:** 2024-12-12

## Executive Summary

This document contains the results of reverse engineering the MSI MPG 491CQP monitor firmware to understand the USB HID protocol implementation.

### Key Findings

1. **Processor Architecture**: Novatek NT68500 scaler chip with:
   - Intel 8051 STBC (Standby Controller) for power management
   - Dual Leon2 (SPARC V8) CPUs for main processing
   - Faraday FOTG210 USB OTG controller

2. **Feature Codes**: 143 unique feature codes identified in firmware
   - Stored at offset 0x266C30 (GET command table)
   - Default values at offset 0x267040 (response templates)

3. **Protocol Confirmed**: The ASCII-based HID protocol matches our implementation
   - GET: `58{feature}\r` → Response: `5b{feature}{value}\r`
   - SET: `5b{feature}{value}\r` → Response: `5600+\r` (success) or `5600-\r` (error)

4. **Internal Codename**: "FALCON"

---

## Hardware Architecture

### Novatek NT68500 Scaler Chip

| Component | Architecture | Purpose |
|-----------|-------------|---------|
| STBC | Intel 8051 | Standby Controller - power management, wake-on-USB |
| Main CPU | Leon2 (SPARC V8) | Video processing, OSD, main application logic |
| Sub CPU | Leon2 (SPARC V8) | Secondary processing tasks |
| USB OTG | Faraday FOTG210 | USB device/host controller |

### USB Controller (Faraday FOTG210)

The FOTG210 is an On-The-Go USB controller supporting:
- **Device mode**: HID interface for PC control (our use case)
- **Host mode**: For KVM keyboard/mouse passthrough
- **Transfer types**: Interrupt, bulk, and isochronous
- **DMA**: High-speed data transfer

Debug messages found in firmware:
```
fotg210: cmd error
fotg210: cmd abort
fotg210: reset by host
fotg210: suspend/removed
fotg210: resume
fotg210: dma busy
fotg210: dma fail
fotg210: dma reset by host
```

### Memory Layout (Approximate)

| Offset | Size | Content |
|--------|------|---------|
| 0x000000 | ~128 KB | 8051 STBC code |
| 0x020000 | ~1.3 MB | Leon2 main/sub code |
| 0x200000 | ~200 KB | String tables, configuration |
| 0x266C30 | ~2 KB | Feature code table |
| 0x267040 | ~1.5 KB | Default value table |

---

## USB HID Protocol Details

### Command Format (Confirmed)

**GET Command** (read feature value):
```
58{feature_code_5chars}\r
```
Example: `5800400\r` reads brightness (0x0400)

**SET Command** (write feature value):
```
5b{feature_code_5chars}{value_3digits}\r
```
Example: `5b0040075\r` sets brightness to 75

**Response Format**:
- GET success: `5b{feature_code}{value}\r`
- SET success: `5600+\r`
- SET error: `5600-\r`

### Feature Code Encoding

Feature codes are 16-bit values encoded as 5 ASCII characters:

| Hex Value | ASCII Char | Notes |
|-----------|-----------|-------|
| 0-9 | '0'-'9' | Standard digits |
| A (10) | ':' | 0x3A |
| B (11) | ';' | 0x3B |
| C (12) | '<' | 0x3C |
| D (13) | '=' | 0x3D |
| E (14) | '>' | 0x3E |
| F (15) | '?' | 0x3F |

**Examples:**
- 0x0400 → `"00400"` (Brightness)
- 0x08E0 → `"008>0"` (KVM Mode)
- 0x0B00 → `"00;00"` (OLED Care)

---

## Complete Feature Code Registry

### Table Locations

- **Feature Code Table**: 0x266C30
  - Format: 7-byte ASCII + 0x0D delimiter
  - Example: `5800100\r` (GET command for feature 0x0100)

- **Default Value Table**: 0x267040
  - Format: `5b00{feature_3}{default}\r`
  - Example: `5b0010000\r` (feature 0x0100, default "00")

### Feature Codes by Category


#### 0x01xx - System Info

*Model, serial number, firmware version, etc.*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0100 | `5800100` | 00 | |
| 0x0102 | `-` | 00 | |
| 0x0110 | `5800110` | 00 | |
| 0x0120 | `5800120` | - | |
| 0x0130 | `5800130` | - | |
| 0x0131 | `5800131` | - | |
| 0x0140 | `5800140` | - | |
| 0x0150 | `5800150` |  | |
| 0x0155 | `-` | 00 | |
| 0x0160 | `5800160` | - | |
| 0x0170 | `5800170` | - | |
| 0x0180 | `5800180` | - | |
| 0x0190 | `5800190` | - | |
| 0x01B0 | `58001;0` | - | |
| 0x01C0 | `58001<0` | - | |
| 0x01F0 | `58001?0` | - | |

#### 0x02xx - Gaming

*Response time, refresh rate, gaming OSD features*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0200 | `5800200` | 00 | |
| 0x0210 | `5800210` | 0 | |
| 0x0220 | `5800220` | 00 | |
| 0x0230 | `5800230` | 00 | |
| 0x0240 | `5800240` | 00 | |
| 0x0250 | `5800250` | 00 | |
| 0x0251 | `5800251` | 00 | |
| 0x0260 | `5800260` | 00 | |
| 0x0261 | `5800261` | 00 | |
| 0x0262 | `5800262` |  | |
| 0x0263 | `5800263` | 00 | |
| 0x0270 | `5800270` | 00 | |
| 0x0271 | `5800271` | 00 | |
| 0x0280 | `5800280` | 00 | |
| 0x0290 | `5800290` | 00 | |
| 0x02A0 | `58002:0` | 00 | |
| 0x02B0 | `58002;0` | 00 | |
| 0x02D0 | `-` | 00 | |

#### 0x03xx - Picture

*Picture modes, aspect ratio*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0300 | `5800300` | 00 | |
| 0x0310 | `5800310` | 00 | |
| 0x0340 | `5800340` | 00 | |
| 0x0350 | `5800350` | 00 | |

#### 0x04xx - Brightness/Color

*Brightness, contrast, color temperature, RGB gain*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0400 | `5800400` |  | |
| 0x0404 | `5800404` | - | |
| 0x040A | `580040:` | - | |
| 0x0410 | `5800410` |  | |
| 0x0414 | `5800414` | - | |
| 0x0415 | `5800415` | - | |
| 0x0416 | `5800416` | - | |
| 0x0420 | `5800420` |  | |
| 0x0430 | `5800430` | 00 | |
| 0x0431 | `5800431` |  | |
| 0x0432 | `5800432` |  | |
| 0x0433 | `5800433` |  | |
| 0x0434 | `5800434` |  | |
| 0x0435 | `5800435` | - | |
| 0x0440 | `-` | 00 | |
| 0x0460 | `5800460` |  | |
| 0x0480 | `5800480` | 00 | |
| 0x0490 | `5800490` | 00 | |
| 0x04A0 | `58004:0` | 00 | |
| 0x04B0 | `58004;0` |  | |
| 0x04B1 | `58004;1` |  | |
| 0x04C0 | `58004<0` |  | |
| 0x04C1 | `58004<1` |  | |
| 0x04D0 | `58004=0` | 00 | |
| 0x04D1 | `58004=1` | 00 | |
| 0x04E0 | `58004>0` | 00 | |

#### 0x05xx - PBP/PIP

*Picture-by-Picture, Picture-in-Picture*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0500 | `5800500` | 00 | |
| 0x0510 | `5800510` | 00 | |

#### 0x06xx - RGB Lighting

*Mystic Light RGB LED control*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0600 | `5800600` | 00 | |
| 0x0604 | `-` | 00 | |
| 0x0605 | `-` | 001 | |
| 0x0610 | `5800610` | 00 | |
| 0x0611 | `5800611` | 00 | |
| 0x0612 | `5800612` | 000 | |
| 0x0613 | `-` | 000 | |
| 0x0614 | `-` | 001 | |
| 0x0619 | `-` | 001 | |
| 0x0620 | `5800620` | 00 | |
| 0x0625 | `-` | 000 | |
| 0x0626 | `-` | 00 | |
| 0x0627 | `-` | 00 | |
| 0x0628 | `-` | 001 | |
| 0x0629 | `-` | 00 | |
| 0x0630 | `5800630` | 00 | |
| 0x0640 | `5800640` | 00 | |
| 0x0650 | `-` | 00 | |
| 0x0660 | `-` | 00 | |
| 0x0670 | `-` | 0 | |
| 0x06D0 | `58006=0` | 00 | |
| 0x06E0 | `-` | 00 | |

#### 0x07xx - Reserved

*Unknown purpose*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0740 | `5800740` |  | |

#### 0x08xx - Input/KVM

*Input source, KVM switching, USB routing*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0800 | `5800800` | 00 | |
| 0x0810 | `5800810` | 00 | |
| 0x0820 | `5800820` | 0 | |
| 0x0830 | `5800830` | 00 | |
| 0x0840 | `-` | 001 | |
| 0x0850 | `5800850` | 00 | |
| 0x0860 | `5800860` | 00 | |
| 0x0870 | `5800870` | 00 | |
| 0x0880 | `5800880` | 00 | |
| 0x0890 | `5800890` | 00 | |
| 0x08A0 | `58008:0` | 00 | |
| 0x08B0 | `58008;0` | 00 | |
| 0x08C0 | `58008<0` | 00 | |
| 0x08C1 | `58008<1` | 00 | |
| 0x08C2 | `58008<2` | 00 | |
| 0x08C3 | `58008<3` |  | |
| 0x08D0 | `58008=0` | 00 | |
| 0x08E0 | `58008>0` | 00 | |
| 0x08F0 | `58008?0` | 00 | |

#### 0x09xx - Audio

*Volume, mute, audio source*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0900 | `5800900` | 0 | |
| 0x0910 | `5800910` | 0 | |
| 0x0920 | `5800920` | 0 | |
| 0x0930 | `5800930` | 0 | |
| 0x0940 | `5800940` | 00 | |
| 0x0950 | `5800950` | 00 | |
| 0x0960 | `5800960` | 00 | |
| 0x0970 | `5800970` | 00 | |

#### 0x0Bxx - OLED Care

*Pixel refresh, screen saver, panel protection*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0B00 | `5800;00` | 00 | |
| 0x0B10 | `5800;10` | 00 | |
| 0x0B11 | `5800;11` | 00 | |
| 0x0B20 | `5800;20` | 00 | |
| 0x0B21 | `5800;21` | 00 | |
| 0x0B22 | `5800;22` | 00 | |
| 0x0B23 | `5800;23` | 00 | |
| 0x0B30 | `5800;30` | 00 | |
| 0x0B40 | `5800;40` | 0 | |
| 0x0B41 | `5800;41` | 0 | |
| 0x0B42 | `5800;42` | - | |
| 0x0B50 | `5800;50` | 00 | |
| 0x0B51 | `5800;51` | 00 | |
| 0x0B60 | `5800;60` | 00 | |
| 0x0B61 | `5800;61` | 00 | |
| 0x0B70 | `5800;70` | 00 | |
| 0x0B71 | `5800;71` | 00 | |
| 0x0B90 | `5800;90` | 00 | |

#### 0x0Cxx - Reserved

*Unknown purpose*

| Code | GET Command | Default | Notes |
|------|-------------|---------|-------|
| 0x0C00 | `-` | 00 | |
| 0x0C10 | `-` | 00 | |


---

## DDC/CI Implementation

The firmware also supports DDC/CI (Display Data Channel Command Interface) for monitor control over I2C.

### Handler Locations

| Function | Address |
|----------|---------|
| DDCCi_SetVCP_Feature | 0x201288 |
| GetVCP | 0x2012B9 |
| Capabilities String | 0x2012C8 |

### Capabilities String

```
(prot(monitor)type(lcd)model(FALCON)
 cmds(01 02 03 07 0C 4E F3 E3)
 vcp(02 04 05 06 08 0B 0C 0E 10 12 
     14(01 04 05 06 07 08 0A 0B) 
     16 18 1A 1E 20 30 3E 
     6C 6E 70 AC AE B6 C0 C6 C8 C9 CA 
     CC(00 02 03 04 05 08 09 0A 0D) 
     D6(01 04) DC(00 01 02 03 04) DF 
     60(01 03) 62 8D FF)
 mswhql(1)
 mccs_ver(2.0)
 asset_eep(32)
 mpu_ver(01))
```

This reveals:
- **Internal Model**: FALCON
- **MCCS Version**: 2.0
- **Standard VCP codes** supported: 0x10 (Brightness), 0x12 (Contrast), 0x60 (Input Select), etc.

---

## New Feature Codes Discovered

These codes were found in firmware but are not yet in our implementation:

| Code | Category | Potential Purpose |
|------|----------|-------------------|
| 0x0131 | System Info | Unknown |
| 0x0180 | System Info | Unknown |
| 0x0190 | System Info | Unknown |
| 0x01B0 | System Info | Unknown |
| 0x01C0 | System Info | Unknown |
| 0x01F0 | System Info | Unknown |
| 0x02B0 | Gaming | Unknown gaming feature |
| 0x0350 | Picture | Unknown picture setting |
| 0x040A | Brightness/Color | Unknown color setting |
| 0x0460-0x04E0 | Brightness/Color | Advanced color calibration? |
| 0x06D0 | RGB Lighting | Unknown lighting mode |
| 0x0740 | Reserved | Unknown |
| 0x0830-0x08D0 | Input/KVM | Extended KVM/input features |
| 0x0940-0x0970 | Audio | Extended audio features |
| 0x0B11-0x0B90 | OLED Care | Extended OLED protection features |

---

## Implementation Recommendations

1. **Test New Feature Codes**: Query all 143 codes to discover their current values and behavior

2. **Document Response Formats**: Some features return multi-byte values (RGB, strings)

3. **Consider DDC/CI Fallback**: For systems without HID driver support

4. **USB Host Mode**: The FOTG210 OTG controller suggests potential for advanced KVM features

---

## Analysis Tools Used

- **binwalk**: Initial structure analysis
- **strings**: String extraction
- **Capstone**: SPARC disassembly
- **Custom Python scripts**: Feature code extraction, table parsing

## Files

- Firmware: `temp/firmware_extracted/MSI_MPG_491CQP_QD-OLED_FW.027_71DA.bin`
- Analysis scripts: `temp/firmware_extracted/` (Python venv with Capstone)

---

*Analysis performed on 2024-12-12*  
*Firmware: MSI MPG 491CQP QD-OLED FW.027 (71DA)*

