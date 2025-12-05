# Missing Information & Knowledge Gaps

**Project:** MSI MPG 491CQP Protocol Documentation
**Version:** 1.0
**Date:** 2025-12-05

This document catalogs all missing, unknown, or untested information about the MSI MPG 491CQP monitor control protocols.

---

## Table of Contents

1. [USB HID Protocol Gaps](#usb-hid-protocol-gaps)
2. [VCP/DDC-CI Protocol Gaps](#vcpddc-ci-protocol-gaps)
3. [Cross-Protocol Questions](#cross-protocol-questions)
4. [Priority Ratings](#priority-ratings)

---

## USB HID Protocol Gaps

### 1. Response Format [PRIORITY: CRITICAL]

**Status:** COMPLETELY UNKNOWN

**What We Know:**
- Commands send successfully (write operation works)
- Monitor accepts commands (KVM mode changes prove this)
- No documented response format

**What We Don't Know:**
- **Response Report ID** - Same as command (0x01)? Different?
- **Response Packet Structure** - ASCII? Binary? Fixed length?
- **Response Timing** - Immediate? Polled? Event-driven?
- **Response Content** - Feature value? Status code? Echo?
- **No-Response Cases** - Do all commands respond, or only GETs?

**Example Unknown:**
```python
# Send GET command
send_command("5800600\r")  # Get input source

# How to read response?
response = dev.read(???)  # What parameters?

# What does response look like?
# Option 1: ASCII like "6800600011\r"?
# Option 2: Binary like [0x01, 0x60, 0x00, 0x11, ...]?
# Option 3: No response at all for SET commands?
```

**Impact:**
- Cannot implement GET commands (query monitor state)
- Cannot verify SET command success
- Cannot detect errors

**Testing Strategy:** See TEST-PLAN.md Section 2.1

---

### 2. GET Command Response Values [PRIORITY: HIGH]

**Status:** 139/144 commands untested (96.5%)

For each untested GET command, we need:
- Response format
- Value encoding (decimal? hex? ASCII?)
- Value range
- Units (for numeric values)

**Example Unknowns:**

| Command | Missing Info |
|---------|--------------|
| `5800400\r` (Brightness) | Current value format, range (0-100?), encoding |
| `5800120\r` (CurMode) | Mode values, enum mapping |
| `5800140\r` (UARTVersion) | Version string format |
| `58002A0\r` (OptixScope) | On/off value, or mode enum? |

**Impact:**
- Cannot query monitor state
- Cannot implement read-back verification
- Cannot build complete control applications

**Testing Strategy:** See TEST-PLAN.md Section 2.2

---

### 3. SET Command Value Ranges [PRIORITY: HIGH]

**Status:** Most parameters unknown

**Known SET Commands with Unknown Ranges:**

| Command | Parameter | Unknown |
|---------|-----------|---------|
| `5b008>1VVV\r` | HDMI1 KVM | What do VVV values mean? |
| `5b002>????` | Alarm Clock Position | What's the format? X,Y coords? |
| `5b006<????` | PIP Position | Position format? Offset? Ratio? |

**Questions:**
- Are values decimal (0000-9999)?
- Are values hex encoded as ASCII?
- Are there special characters in values (like `>` in KVM)?
- What happens with out-of-range values?

**Impact:**
- Cannot safely use SET commands
- Risk of invalid values
- Cannot build UIs with proper constraints

**Testing Strategy:** See TEST-PLAN.md Section 2.3

---

### 4. Command Feature Codes [PRIORITY: MEDIUM]

**Status:** Partial understanding

**Known Patterns:**
- `58` = GET prefix
- `5b` = SET prefix
- `00` = Separator
- Next 2-4 characters = Feature code

**Unknown:**
- **Character encoding** - Why `<`, `>`, `:`, `;`, `=`, `?` in feature codes?
- **Hex vs ASCII** - Are these actual hex values or ASCII symbols?
- **Grouping** - Do feature code ranges have meaning? (e.g., 0x20-0x29 = gaming features?)

**Example Mystery:**
```
58008<1\r  - AutoBrightnessControl (0x3C = '<')
58008>0\r  - KVM (0x3E = '>')
58008:0\r  - HDMICEC (0x3A = ':')
58008;0\r  - DPOverClocking (0x3B = ';')
58008=0\r  - SoundTune (0x3D = '=')
58008?0\r  - ECOMode (0x3F = '?')
```

Are these sequential features (0x3A-0x3F), or is there semantic meaning to the symbols?

**Impact:**
- Cannot reverse-engineer unknown commands
- Cannot predict feature code patterns
- Harder to document systematically

**Testing Strategy:** See TEST-PLAN.md Section 2.4

---

### 5. Error Handling & Status Codes [PRIORITY: MEDIUM]

**Status:** Unknown - monitor silently ignores errors

**Known:**
- Invalid Report ID (0x00) = Silent ignore
- Malformed commands = Silent ignore
- Monitor provides NO error feedback

**Unknown:**
- Are there ANY error responses?
- Is there a status query command?
- Can we detect command success/failure?
- Are there error codes embedded in responses?

**Impact:**
- No way to detect command failures
- Debugging is difficult
- Cannot build robust error handling

**Testing Strategy:** See TEST-PLAN.md Section 2.5

---

### 6. Initialization & Handshake [PRIORITY: LOW]

**Status:** Unknown if required

**Observations:**
- Windows sends GET commands before SET
- No obvious handshake in captures
- Commands work without special init

**Unknown:**
- Is initialization required?
- Are there setup commands?
- Is there a capability query?
- Device enumeration sequence?

**Testing Strategy:** See TEST-PLAN.md Section 2.6

---

### 7. Command Timing & Sequencing [PRIORITY: LOW]

**Status:** Basic patterns observed

**Known:**
- Windows waits ~10ms between commands
- Periodic polling every ~1 second
- Pre-SET sequence: 6 GETs, then SET

**Unknown:**
- **Minimum delay** - Can we send commands back-to-back?
- **Rate limiting** - Is there a max commands/second?
- **Response timeout** - How long to wait for response?
- **Command ordering** - Are sequences mandatory or optional?

**Testing Strategy:** See TEST-PLAN.md Section 2.7

---

### 8. Periodic Polling Commands [PRIORITY: LOW]

**Status:** Observed but purpose unknown

**Captured:**
```
6800;30\r  - Every ~1 second
5800110\r  - Every ~1 second (QuickCharger?)
```

**Unknown:**
- What does `6800;30\r` do?
- Why `68` prefix instead of `58`?
- Is polling necessary for operation?
- What do responses contain?

**Impact:**
- Minor - commands work without polling
- May miss status updates

**Testing Strategy:** See TEST-PLAN.md Section 2.8

---

### 9. Per-Input KVM Settings [PRIORITY: MEDIUM]

**Status:** Commands exist but untested

**Commands:**
```
HDMI1KVMSetting: 5b008>1VVV\r
HDMI2KVMSetting: 5b008>2VVV\r
DPKVMSetting:    5b008>3VVV\r
TypeCKVMSetting: 5b008>4VVV\r (Note: 4, not matching Type-C global mode=2)
```

**Unknown:**
- What do these settings control?
- How do they relate to global KVM mode?
- What values are valid?
- Do they override global KVM setting?

**Hypothesis:** These might set per-input defaults or USB routing priorities.

**Testing Strategy:** See TEST-PLAN.md Section 2.9

---

## VCP/DDC-CI Protocol Gaps

### 1. Standard Feature Functionality [PRIORITY: HIGH]

**Status:** 29/30 codes untested

**Verified Working:**
- ✓ VCP 0x60 - Input Source (all 4 inputs tested)

**Untested Standard Features:**

| Category | Codes | Count | Priority |
|----------|-------|-------|----------|
| Image Quality | 0x10, 0x12, 0x14, 0x16, 0x18, 0x1A, 0x6C, 0x6E, 0x70 | 9 | HIGH |
| Audio | 0x62, 0x8D | 2 | MEDIUM |
| OSD | 0xCA, 0xCC | 2 | MEDIUM |
| Display Info | 0xAC, 0xAE, 0xB6, 0xC0, 0xC8, 0xC9, 0xDF | 7 | LOW |
| Reset Functions | 0x04, 0x05, 0x08, 0x0C | 4 | LOW |
| Other | 0x02, 0x0B, 0xC6, 0xD6, 0xDC | 5 | LOW |

**For Each Code, We Need:**
- ✓ Read capability verification
- ✓ Write capability verification
- ✓ Value range confirmation
- ✓ Default value
- ✓ Behavioral testing (does it actually work?)

**Testing Strategy:** See TEST-PLAN.md Section 3.1

---

### 2. Value Range Validation [PRIORITY: HIGH]

**Status:** Only capabilities string values known

**Example Unknowns:**

| Code | Feature | Spec Says | Need to Test |
|------|---------|-----------|--------------|
| 0x10 | Brightness | 0-100 | Actual range? Non-linear? |
| 0x12 | Contrast | 0-100 | Actual range? |
| 0x14 | Color Preset | 0x01,04-08,0a-0b | Do all work? Default? |
| 0x62 | Volume | 0-100 | Actual range? Mute at 0? |
| 0xCC | Language | 0x00,02-05,08-0a,0d | Do all languages work? |

**Testing Strategy:** See TEST-PLAN.md Section 3.2

---

### 3. Vendor Codes Purpose [PRIORITY: MEDIUM]

**Status:** Responsive but function unknown

**Discovered Codes:**

| Code | Value | R/W | Notes |
|------|-------|-----|-------|
| 0xE6 | 0x00010001 | R | Not in capabilities |
| 0xF1 | 0x00000000 | R | Not in capabilities |
| 0xF4 | 0x00000000 | R | Not in capabilities |
| 0xFE | 0x00000000 | R | Not in capabilities |
| 0xFF | 0x00010000 | R | In capabilities |

**Unknown:**
- What do these codes control/report?
- Are they read-only or write-protected?
- Are they related to KVM? (No - tested negative)
- Monitor state? Serial number? Capabilities extension?

**Testing Strategy:** See TEST-PLAN.md Section 3.3

---

### 4. Undocumented Write-Only Codes [PRIORITY: LOW]

**Status:** Theoretical - not confirmed to exist

**Hypothesis:**
Windows utility might use VCP codes not listed in capabilities string (write-only, hidden codes).

**Tested & Ruled Out:**
- JSON config CmdType values (0x5C, 0x69, 0x83-0x87) - All unsupported
- Standard MCCS extension codes (0x02-0xFF scan) - Only documented codes respond

**Possibility:**
- Monitor may accept undocumented write codes
- Cannot be discovered by scanning (write-only, no error response)

**Testing Strategy:** See TEST-PLAN.md Section 3.4

---

### 5. DDC/CI Command Timing [PRIORITY: LOW]

**Status:** Basic usage works

**Unknown:**
- **Minimum delay between commands** - How fast can we send?
- **Command rate limiting** - Max commands per second?
- **NVRAM write cycles** - How often can we write?
- **Save command (0x0C)** - When to use? Required?

**Testing Strategy:** See TEST-PLAN.md Section 3.5

---

## Cross-Protocol Questions

### 1. Feature Overlap & Mapping [PRIORITY: MEDIUM]

**Status:** Some features available in both protocols

**Known Overlaps:**

| Feature | USB HID Command | VCP Code | Which to Use? |
|---------|-----------------|----------|---------------|
| Brightness | `5800400\r` | 0x10 | Unknown |
| Contrast | `5800410\r` | 0x12 | Unknown |
| Input Source | `5800150\r` | 0x60 | VCP confirmed working |

**Unknown:**
- Do USB HID and VCP control the same underlying hardware?
- Which protocol is preferred for overlapping features?
- Do they have different value ranges?
- Can we mix protocols safely?

**Testing Strategy:** See TEST-PLAN.md Section 4.1

---

### 2. Protocol Priority & Conflicts [PRIORITY: LOW]

**Status:** Unknown

**Questions:**
- What happens if we set brightness via VCP, then via USB HID?
- Can both protocols be used simultaneously?
- Is there a priority system?
- Do they conflict or sync?

**Testing Strategy:** See TEST-PLAN.md Section 4.2

---

## Priority Ratings

### Critical (Blocking Basic Functionality)
1. **USB HID Response Format** - Cannot implement GET commands without this
2. **VCP Standard Features** - Need to verify advertised features actually work

### High (Needed for Complete Implementation)
3. **USB HID GET Command Values** - Required for state queries
4. **USB HID SET Value Ranges** - Needed for safe command generation
5. **VCP Value Range Validation** - Ensure safe operation

### Medium (Improves Usability & Documentation)
6. **USB HID Feature Code Meanings** - Better protocol understanding
7. **USB HID Error Handling** - Better error detection
8. **VCP Vendor Codes** - Complete feature documentation
9. **Per-Input KVM Settings** - Advanced KVM control
10. **Protocol Overlap Analysis** - Optimal protocol selection

### Low (Nice to Have)
11. **USB HID Initialization** - May not be required
12. **USB HID Timing Details** - Basic timing works
13. **USB HID Polling Purpose** - Not needed for operation
14. **VCP Undocumented Codes** - Likely don't exist
15. **VCP Command Timing** - Basic usage sufficient
16. **Protocol Conflict Behavior** - Rare edge case

---

## Testing Progress Tracking

### USB HID Protocol

| Category | Items | Tested | Remaining | % Complete |
|----------|-------|--------|-----------|------------|
| Commands | 144 | 5 | 139 | 3.5% |
| Responses | - | 0 | All | 0% |
| Error Handling | - | 0 | All | 0% |

### VCP/DDC-CI Protocol

| Category | Items | Tested | Remaining | % Complete |
|----------|-------|--------|-----------|------------|
| Standard VCP Codes | 30 | 1 | 29 | 3.3% |
| Vendor Codes | 5 | 0 | 5 | 0% |
| Value Ranges | 30 | 1 | 29 | 3.3% |

### Overall Progress

**Total Protocol Coverage:** ~3.4%
**Documented:** 100%
**Tested:** ~3.4%
**Production Ready:** KVM control only

---

## Next Steps

1. **Implement Response Reading** (TEST-PLAN.md Section 2.1)
   - Start with known command (`5800600\r` - input source)
   - Try different read methods (input report, feature report)
   - Document response format

2. **Test High-Priority VCP Codes** (TEST-PLAN.md Section 3.1)
   - Brightness (0x10)
   - Contrast (0x12)
   - Volume (0x62)
   - Verify basic functionality

3. **Systematic USB Command Testing** (TEST-PLAN.md Section 2.2)
   - Test GET commands for all features
   - Document response values
   - Build command reference database

4. **Value Range Discovery** (TEST-PLAN.md Sections 2.3, 3.2)
   - Test boundary values
   - Document valid ranges
   - Identify default values

5. **Error Handling Research** (TEST-PLAN.md Section 2.5)
   - Send intentionally bad commands
   - Look for error responses
   - Document failure modes

---

## Documentation Updates

As gaps are filled, update these documents:

1. **USB-HID-PROTOCOL-SPEC.md**
   - Response format section
   - Complete command reference
   - Value ranges

2. **VCP-DDC-CI-SPEC.md**
   - Mark tested codes
   - Add verified value ranges
   - Document actual behavior

3. **TEST-PLAN.md**
   - Mark completed tests
   - Add test results
   - Update coverage metrics

4. **This Document (TODO-MISSING-INFO.md)**
   - Move items from "Unknown" to "Known"
   - Update testing progress
   - Adjust priorities

---

**Document Version:** 1.0
**Last Updated:** 2025-12-05
**Next Review:** After completing TEST-PLAN.md Phase 1 tests
