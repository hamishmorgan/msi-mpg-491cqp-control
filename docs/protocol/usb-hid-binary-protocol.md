# MSI MPG 491CQP - USB HID Binary Protocol Reference

**Document Version**: 1.0  
**Analysis Source**: Firmware binary FW.027 (2.52 MB)  
**Last Updated**: December 2024

---

## ⚠️ Protocol Note

This document describes the **binary USB HID protocol** discovered through firmware analysis.
The MSI MPG 491CQP exposes **two protocols** on the same USB HID interface:

| Protocol | Document | Status |
|----------|----------|--------|
| ASCII/UART | `MPG491CQP-feature-codes.md` | **Used by this project** (validated) |
| Binary DDC/CI | This document | Firmware analysis only (not implemented) |

**This project uses the ASCII protocol.** This document is for reference only.

---

## Hardware Architecture

| Component | Details | Confirmed |
|-----------|---------|-----------|
| Main Controller | **Novatek NT68400** display scaler | ✅ Firmware strings |
| USB Controller | **Faraday FOTG210** USB 2.0 | ✅ Debug strings |
| CPU | **8051** microcontroller | ✅ Opcode analysis |
| USB Class | **Billboard Device (0x11)** | ✅ Descriptor |
| DDC/CI | **MCCS 2.0** compatible | ✅ Capability string |

### USB Device Information

| Field | Firmware Default | Live Device |
|-------|------------------|-------------|
| VID | 0x0603 (Faraday) | **0x1462** (MSI) |
| PID | 0x1234 (test) | **0x3FA4** |
| Class | 0x11 (Billboard) | 0x11 |
| USB Version | 2.01 | 2.01 |

Note: The firmware contains placeholder VID/PID. The actual device uses MSI's vendor ID.

---

## DDC/CI Capability String

Found at firmware address **0x2012C8**:

```
(prot(monitor)type(lcd)model(FALCON)cmds(01 02 03 07 0C 4E F3 E3)
vcp(02 04 05 06 08 0B 0C 0E 10 12 14(01 04 05 06 07 08 0A 0B) 16 18 1A 1E 20 30 3E 
    6C 6E 70 AC AE B6 C0 C6 C8 C9 CA CC(00 02 03 04 05 08 09 0A 0D) D6(01 04) 
    DC(00 01 02 03 04) DF 60(01 03) 62 8D FF)
mswhql(1)mccs_ver(2.0)asset_eep(32)mpu_ver(01))
```

### Standard VCP Codes (DDC/CI)

| VCP Code | MCCS Name | Type | Notes |
|----------|-----------|------|-------|
| 0x02 | New Control Value | R | Unsolicited feature change |
| 0x04 | Restore Factory Defaults | W | Reset all settings |
| 0x05 | Restore Factory Luminance | W | Reset brightness/contrast |
| 0x06 | Restore Factory Geometry | W | Reset geometry |
| 0x08 | Restore Factory Color | W | Reset color settings |
| 0x0B | Color Temperature Increment | R | Temperature step size |
| 0x0C | Color Temperature Request | R/W | Request specific temperature |
| 0x0E | Clock | R/W | Pixel clock phase |
| **0x10** | **Brightness** | R/W | 0-100% luminance |
| **0x12** | **Contrast** | R/W | 0-100% contrast |
| 0x14 | Color Preset | R/W | (01 04 05 06 07 08 0A 0B) |
| 0x16 | Video Gain Red | R/W | Red channel gain |
| 0x18 | Video Gain Green | R/W | Green channel gain |
| 0x1A | Video Gain Blue | R/W | Blue channel gain |
| 0x1E | Auto Size Center | W | Trigger auto-adjust |
| 0x20 | Horizontal Position | R/W | Image position |
| 0x30 | Vertical Position | R/W | Image position |
| 0x3E | Clock Phase | R/W | Fine phase adjust |
| **0x60** | **Input Select** | R/W | (01=VGA, 03=DVI) |
| 0x62 | Audio Speaker Volume | R/W | 0-100% |
| 0x6C | Video Black Level Red | R/W | Red offset |
| 0x6E | Video Black Level Green | R/W | Green offset |
| 0x70 | Video Black Level Blue | R/W | Blue offset |
| 0x8D | Blank Screen | R/W | Blank display |
| 0xAC | Horizontal Frequency | R | Current H-freq |
| 0xAE | Vertical Frequency | R | Current V-freq |
| 0xB6 | Display Technology Type | R | LCD/OLED/etc |
| 0xC0 | Usage Time | R | Hours of operation |
| 0xC6 | Application Enable | R/W | Application key |
| 0xC8 | Display Controller Type | R | Controller ID |
| 0xC9 | Display Firmware Level | R | Firmware version |
| 0xCA | OSD | R/W | OSD enable/disable |
| 0xCC | OSD Language | R/W | (00 02 03 04 05 08 09 0A 0D) |
| 0xD6 | Power Mode | R/W | (01=On, 04=Standby) |
| 0xDC | Display Mode | R/W | (00 01 02 03 04) |
| 0xDF | VCP Version | R | MCCS version |
| 0xFF | Manufacturer Specific | R/W | MSI extensions |

---

## Binary HID Report Format

### Report Structure (32 bytes)

Based on firmware buffer analysis at 0x08E0 (incoming) and 0x0900 (response):

```
Incoming Report (0x08E0-0x08FF):
  Byte 0:     Report ID (0x01-0x05, 0x10, 0x20)
  Bytes 1-4:  Reserved/padding
  Byte 5:     Control flags (0x08E5 - 20 code reads)
  Bytes 6-7:  Feature code (16-bit big-endian)
  Bytes 8-24: Payload data
  Byte 25:    Command type (0x08F9 - see below)
  Bytes 26-29: Extra parameters
  Bytes 30-31: Checksum (if used)

Response Buffer (0x0900-0x091F):
  Byte 0:     Report ID echo
  Byte 1:     Status code
  Bytes 2-6:  Reserved
  Byte 7:     Data marker (0x0907 - 16 writes)
  Bytes 8-10: Feature code echo (0x0908 - 14 writes)
  Bytes 11+:  Value data
```

### Command Types (Byte 25)

| Code | Name | Description | Firmware Location |
|------|------|-------------|-------------------|
| 0x01 | VCP_GET | Read feature value | 0x25956 |
| 0x02 | VCP_SET | Write feature value | 0x2598B |
| 0x03 | VCP_SET_TIMING | Write with timing control | 0x259C0 |
| 0x04 | CAPABILITIES | Query feature capabilities | 0x259F5 |
| 0x07 | TIMING_REPORT | Timing information | 0x25A2A |
| 0x08 | SAVE_SETTINGS | Persist current settings | - |

### Report IDs

| ID | Usage | Firmware Locations |
|----|-------|-------------------|
| 0x01 | Primary control | 0x235C5, 0x24942, 0x25957 |
| 0x02 | Extended control | 0x2598C, 0x2A14A |
| 0x03 | VCP Set operations | 0x24E38, 0x259C1 |
| 0x04 | Capabilities query | 0x23161, 0x259F6 |
| 0x05 | Special functions | 0x269A9 |
| 0x10 | Brightness control | 0x2773A, 0x2B797 |
| 0x20 | Mode settings | 0x23CC2, 0x2B7DF |

---

## Memory Map

### Firmware Regions

| Address Range | Size | Description | Status |
|---------------|------|-------------|--------|
| 0x000000-0x0018EB | 6.2 KB | Main 8051 boot code | Analyzed |
| 0x020000-0x030000 | 64 KB | USB/HID handler code | Analyzed |
| 0x027F00-0x028200 | ~3 KB | USB descriptors & strings | Confirmed |
| 0x0B0000-0x0D0000 | 128 KB | Font/OSD data | Strings extracted |
| 0x118000-0x128000 | 64 KB | EDID profiles (36 variants) | Confirmed |
| **0x2012C8** | ~350 B | DDC/CI Capability String | **Confirmed** |
| **0x266C30** | ~1 KB | HID Feature Table (GET commands) | **Confirmed** |
| **0x267040** | ~1 KB | Default Value Table (SET templates) | **Confirmed** |

### Runtime Buffers

| Address | Purpose | Access Count |
|---------|---------|--------------|
| 0x08E0-0x08FF | Incoming HID report | Many reads |
| 0x0900-0x091F | Response preparation | Many writes |
| 0x08E5 | Control byte | 20 reads |
| 0x08F1 | Key data field | 32 reads (highest) |
| 0x08F9 | Command type | 8 reads |
| 0x08FA | Command identifier | 10 reads |
| 0x0907 | Response marker | 16 writes |
| 0x0908 | Feature code echo | 14 writes |
| 0xA4B4 | MSI extension mode | Frequently written |
| 0xD511 | Command state | Many comparisons |

---

## HID Feature Table (0x266C30)

The firmware contains a table of GET command patterns at 0x266C30:

```
5800100  (0x100 - Power Status)
5800110  (0x110 - Unknown)
580040:  (0x40A - DANGEROUS)
5800400  (0x400 - Brightness)
5800410  (0x410 - Contrast)
5800420  (0x420 - Sharpness)
5800430  (0x430 - Color Temp)
5800431  (0x431 - Color R)
...
```

This confirms:
1. The ASCII protocol (`58` = 'X' = GET) is embedded in firmware
2. Feature codes match our documented codes
3. The table includes 107+ entries

---

## Default Value Table (0x267040)

Contains SET command templates with factory defaults:

```
5800;90  (0xB90 - Taskbar Detect)
5b0010000 (SET 0x100 = 00)
5b0050000 (SET 0x500 = 00)
5b0010200 (SET 0x102 = 00)
5b00400   (SET 0x400 - Brightness, value follows)
5b00410   (SET 0x410 - Contrast, value follows)
...
```

---

## Firmware Debug Strings

### USB Controller (FOTG210)

```
fotg210: cx_finish!
fotg210: cx_stall!
fotg210: cx_idle?
fotg210: dma busy
fotg210: dma reset by host
fotg210: dma fail
USB CC Initialize
USBCC_Initial
Fail to Read USB
```

### DDC/CI Functions

```
DDCCi_SetVCP_Feature %d
GetVCP : %d
SetBrightness %d
SetThemeMode = %d -> HDR_Type = %d
```

### OLED Panel Control

```
OLED set Lum %d,(%02x,%02x)
OLED set PixelShift OnOff %d
OLED set PixelShift Speed %d
OLED set Task Bar %d
OLED set MultiLogo %d
OLED set Pillar Box %d
OLED set Screen Saver Range %x %x
```

### Input/Display

```
APPActionDispatcher->DDCCiEvent(%d) Action(%d)
UsbModeSelect = %d
Set_INTERNAL_1_INPUT_Path = %02x
warning: input vfreq(%d) > PANEL_MAX_VFREQ(%d)
```

---

## Command Dispatch Flow

Main dispatch at 0x25953:

```assembly
0x25953: MOV DPTR,#0x08F9    ; Load command type address
0x25956: MOVX A,@DPTR        ; Read command byte
0x25957: CJNE A,#0x01,next   ; Branch if not VCP_GET (0x01)
         ; VCP_GET handler:
         ; - Reads feature code from 0x0908-0x090A
         ; - Calls subroutine at 0x32BD for value lookup
         ; - Writes response to 0x0900 buffer
```

---

## Relationship to ASCII Protocol

The firmware shows both protocols share infrastructure:

| Aspect | ASCII Protocol | Binary Protocol |
|--------|----------------|-----------------|
| Feature Table | Same at 0x266C30 | Same |
| Default Values | Same at 0x267040 | Same |
| Feature Codes | 16-bit (5 ASCII) | 16-bit (binary) |
| Response | ASCII formatted | Binary formatted |
| Buffers | Same 0x08E0/0x0900 | Same |

The ASCII protocol appears to be a wrapper that converts to/from the internal binary representation.

---

## References

- `FIRMWARE_ANALYSIS_REPORT.md` - Complete firmware analysis
- `HID_PROTOCOL_SPECIFICATION.md` - Original protocol spec from firmware
- `DOCUMENT_VALIDATION_REPORT.md` - Cross-validation of claims
- `analysis/extended/` - 0x200000+ region extraction

