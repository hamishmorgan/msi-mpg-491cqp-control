# MSI's Hex Encoding in Context - Is It Actually Standard?

**Date**: 2025-12-06
**Question**: Is MSI's `hex_digit + '0'` encoding unique, or is it used elsewhere?

---

## TL;DR

**It's a standard embedded systems pattern!** The `+ 0x30` encoding is commonly used for **BCD to ASCII conversion** in embedded systems, RTCs, and microcontrollers.

MSI's specific application (using 0x30-0x3F for hex digits 0-F) is unusual, but the underlying technique is well-established.

---

## The Standard Pattern: BCD to ASCII

### What It Is

**Binary Coded Decimal (BCD)** stores each decimal digit in a 4-bit nibble:

- Decimal 42 → BCD 0x42 (not 0x2A!)
- Each nibble holds one digit (0-9)

**Converting BCD to ASCII** is done by **adding 0x30**:

```c
ascii_char = bcd_nibble + 0x30;

Examples:
BCD 0x0 + 0x30 = 0x30 = '0'
BCD 0x1 + 0x30 = 0x31 = '1'
BCD 0x9 + 0x30 = 0x39 = '9'
```

### Where It's Used

From the research, this pattern is **extremely common**:

**1. Real-Time Clock (RTC) Chips**

- RTCs store time in BCD format (hours, minutes, seconds)
- Converting to ASCII for display: `digit + 0x30`
- Example: DS1307, PCF8563 RTC chips

**2. LCD Display Controllers**

- Seven-segment and character LCDs
- BCD input → ASCII output for display
- Documented in [embedded systems tutorials](https://embedded.fm/blog/2018/6/5/an-introduction-to-bcd)

**3. Microcontroller Programming**

- Common idiom in MSP430, AVR, ARM, PIC firmware
- [TI E2E forums](https://e2e.ti.com/support/microcontrollers/msp430/f/msp-low-power-microcontroller-forum/19069/data-type-conversion) document this pattern
- [EDA Board discussions](https://www.edaboard.com/threads/bcd-to-ascii-conversion-in-c.267338/)

**4. Serial Protocol Implementations**

- NMEA0183 (GPS) - ASCII hex checksums
- Many industrial protocols
- RS-232/UART ASCII text protocols

### Code Examples from the Wild

From [embedded systems forums](https://www.embeddedrelated.com/showthread/lpc2000/18339-1.php):

```c
// Convert BCD byte to two ASCII digits
char bcd_to_ascii_high(uint8_t bcd) {
    return ((bcd >> 4) & 0x0F) + '0';  // Same as + 0x30
}

char bcd_to_ascii_low(uint8_t bcd) {
    return (bcd & 0x0F) + '0';
}

// Example: BCD 0x42 → '4' and '2'
```

---

## EBCDIC: The Mainframe Parallel

### Similar Pattern, Different Base

**EBCDIC** (IBM mainframes) uses the **same concept** with different values:

| Digit | ASCII Hex | EBCDIC Hex |
|-------|-----------|------------|
| 0 | 0x30 | 0xF0 |
| 1 | 0x31 | 0xF1 |
| 2 | 0x32 | 0xF2 |
| ... | ... | ... |
| 9 | 0x39 | 0xF9 |

**EBCDIC formula**: `digit = char - 0xF0`

From [EBCDIC character tables](http://www.simotime.com/datazd01.htm):
> "The digits use x'F0' through x'F9' or b'11110000' through b'11111001' for EBCDIC encoding"

**Zoned Decimal Format** in EBCDIC:

- Zone nibble (high 4 bits) = 0xF for unsigned digits
- Digit nibble (low 4 bits) = 0x0-0x9

This is the **exact same pattern** as ASCII, just with 0xF instead of 0x3!

---

## MSI's Twist: Extending Beyond Digits

### The Standard Use (BCD)

**Everyone else**:

```text
BCD digit (0-9) + 0x30 → ASCII ('0'-'9')
Range: 0x30-0x39 only
```

### MSI's Extension

**MSI**:

```text
Hex digit (0-F) + 0x30 → ASCII ('0'-'9' + ':;<=>?')
Range: 0x30-0x3F (extended to cover A-F!)
```

### Why This is Clever (But Unusual)

**Standard approach** for hex A-F:

- Add different offsets for digits vs letters
- Requires branching: `if (digit < 10) ... else ...`

**MSI's approach**:

- Single formula works for ALL hex digits
- No branching needed: `char = hex + '0'`
- Decoder is equally simple: `hex = char - '0'`

**The trade-off**:

- ✅ Simpler code (no branches)
- ✅ Continuous ASCII range (0x30-0x3F)
- ❌ Unreadable output (`:;<=>?` instead of A-F)
- ❌ Non-standard (confuses humans)

---

## Why MSI Chose This

### Hypothesis 1: Firmware Simplicity

**Simple decoder loop** (no branches):

```c
uint16_t decode_feature(const char *code) {
    uint16_t value = 0;
    for (int i = 0; i < 5; i++) {
        value = (value << 4) | (code[i] - '0');
    }
    return value;
}
```

Compare to standard hex parser:

```c
uint16_t decode_hex(const char *code) {
    uint16_t value = 0;
    for (int i = 0; i < 5; i++) {
        char c = code[i];
        uint8_t digit;
        if (c >= '0' && c <= '9')
            digit = c - '0';        // Branch 1
        else if (c >= 'A' && c <= 'F')
            digit = c - 'A' + 10;   // Branch 2
        else if (c >= 'a' && c <= 'f')
            digit = c - 'a' + 10;   // Branch 3
        else
            return 0;               // Error
        value = (value << 4) | digit;
    }
    return value;
}
```

**MSI's version**: 1 line, no branches, smaller firmware

### Hypothesis 2: Historical/Legacy

Possible scenario:

1. Early MSI monitor used BCD for decimal values
2. Firmware already had `+ '0'` conversion code
3. When they needed hex, they just extended the range
4. "Hey, it works! Ship it!"

### Hypothesis 3: Protocol Simplicity

Benefits of continuous range (0x30-0x3F):

- **Single range check**: `if (c >= '0' && c <= '?')`
- **No case-insensitivity** needed (no 'A' vs 'a')
- **Faster validation** in firmware parser

---

## Comparison with Standards

### DDC/CI and MCCS

**VESA DDC/CI** and **MCCS** use:

- **Binary VCP codes** (not ASCII)
- Feature IDs: Single byte (0x00-0xFF)
- Values: Two bytes, big-endian
- Example: Set brightness (0x10) to 75 → `[0x10, 0x00, 0x4B]`

**No ASCII encoding** - everything is binary!

### USB HID Standard

**USB HID** typically uses:

- **Binary report descriptors**
- Binary report data
- Example: Keyboard sends scan codes (binary)

**MSI's ASCII approach is unusual** for USB HID. Most HID devices use binary protocols.

### Other Monitor Protocols

**I2C/DDC monitors**: Binary (as above)
**HDMI CEC**: Binary commands
**DisplayPort AUX**: Binary
**VGA DDC**: Binary

**MSI is the outlier** using ASCII-encoded commands over USB HID!

---

## Why ASCII at All?

### Theory: Debugging & Development

**ASCII advantages during development**:

- Human-readable in USB captures
- Easy to debug with serial terminal
- Can manually type commands for testing
- Firmware printf debugging works

**Example USB capture**:

```text
MSI (ASCII):  "5b00400075\r"  ← Readable!
Binary:       [0x5B, 0x04, 0x00, 0x00, 0x4B]  ← Not readable
```

### Theory: Legacy Serial Protocol

Maybe MSI originally had a **serial/UART protocol** (RS-232):

- ASCII text is standard for serial protocols
- Later adapted to USB HID
- Kept ASCII for compatibility

Similar to **NMEA0183** ([GPS protocol](https://sleeplessbeastie.eu/2022/10/31/how-to-manage-monitor-using-ddc-ci-protocol/)):

- ASCII text protocol
- Hex checksums using ASCII encoding
- Example: `$GPGGA,...*5E\r\n` (checksum 5E in ASCII)

---

## Conclusion: Not Unique, Just Unusual

### The Encoding Itself: Standard

✅ **`+ 0x30` conversion** is extremely common:

- Used in embedded systems since the 1970s
- Standard BCD to ASCII technique
- Documented in countless textbooks and datasheets
- EBCDIC uses same pattern with 0xF0

### MSI's Application: Unusual

❌ **Extending to hex A-F** with `:;<=>?` is rare:

- No other examples found in search
- Standard practice uses '0'-'9' + 'A'-'F'
- Makes output unreadable to humans

### The Protocol Choice: Unique

❌ **ASCII commands over USB HID** for monitor control:

- Industry uses binary (DDC/CI, MCCS)
- Unusual but not unprecedented
- Probably for development/debugging convenience

### Assessment

**MSI's encoding is**:

- Based on standard embedded technique (BCD + 0x30)
- Extended in a non-standard way (0x30-0x3F)
- Used in an unusual context (USB HID monitor control)
- Probably chosen for firmware simplicity

**It's not "invented by MSI"** - it's a clever application of a standard technique to a new problem, optimizing for simple firmware at the cost of human readability.

---

## References

**BCD to ASCII Conversion**:

- [An Introduction to BCD — Embedded](https://embedded.fm/blog/2018/6/5/an-introduction-to-bcd)
- [BCD to ASCII conversion in C - EDA Board](https://www.edaboard.com/threads/bcd-to-ascii-conversion-in-c.267338/)
- [Data Type Conversion - TI E2E Forums](https://e2e.ti.com/support/microcontrollers/msp430/f/msp-low-power-microcontroller-forum/19069/data-type-conversion)

**EBCDIC Zoned Decimal**:

- [Zoned Decimal Format - SimoTime](http://www.simotime.com/datazd01.htm)
- [EBCDIC Character Set - IBM](https://www.ibm.com/docs/en/zos-basic-skills?topic=mainframe-ebcdic-character-set)
- [EBCDIC - Wikipedia](https://en.wikipedia.org/wiki/EBCDIC)

**Monitor Control Protocols**:

- [DDC/CI Protocol Guide](https://sleeplessbeastie.eu/2022/10/31/how-to-manage-monitor-using-ddc-ci-protocol/)
- [VESA MCCS Standard](https://milek7.pl/ddcbacklight/mccs.pdf)
- [ddcutil Documentation](https://www.ddcutil.com/)

---

**Verdict**: MSI's encoding is a **standard embedded pattern** applied in a **non-standard way** for an **unusual use case**. It's dumb for humans, clever for firmware.
