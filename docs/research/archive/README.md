# Archived Research Documents

This directory contains historical research documents that have been superseded by consolidated documentation.

## Why Archived?

These documents contain valuable research but have been merged into **[PROTOCOL-FINAL-ANALYSIS.md](../PROTOCOL-FINAL-ANALYSIS.md)** for easier reference. They are preserved here for historical record and detailed context.

## Archived Documents

### Protocol Analysis (Merged → PROTOCOL-FINAL-ANALYSIS.md)

- **PROTOCOL-BYTE-ANALYSIS.md** (435 lines)
  - Byte-level comparison showing our protocol and msigd are identical
  - **Now in**: PROTOCOL-FINAL-ANALYSIS.md § "Protocol Structure" and "What We Got Wrong"

- **MSIGD-COMPARISON.md** (694 lines)
  - Detailed comparison with msigd implementation
  - **Now in**: PROTOCOL-FINAL-ANALYSIS.md § "Comparison: Our Model vs msigd Model"

- **FEATURE-CODE-ANALYSIS.md** (442 lines)
  - Analysis of all 100+ feature codes from msigd
  - **Now in**: PROTOCOL-FINAL-ANALYSIS.md § "Feature Code Map"

- **SPECIAL-CHARS-EXPLAINED.md** (230 lines)
  - Explanation of `:;<=>?` character encoding
  - **Now in**: PROTOCOL-FINAL-ANALYSIS.md § "Feature Code Encoding"

### Historical Investigation

- **windows-usb-capture-howto.md** (394 lines)
  - How to capture USB traffic on Windows (Phase 1 work)
  - Still useful for reference, but methodology now documented elsewhere

- **windows-ddc-investigation.md** (312 lines)
  - Early DDC/CI investigation attempts
  - Historical context for why we switched to USB HID

- **usb-capture-analysis.md** (156 lines)
  - Initial USB capture analysis
  - Findings incorporated into protocol spec

- **usb-hid-investigation.md** (106 lines)
  - Early USB HID exploration
  - Techniques documented in protocol spec

## Should I Read These?

**For most users: No** - Read **[PROTOCOL-FINAL-ANALYSIS.md](../PROTOCOL-FINAL-ANALYSIS.md)** instead.

**Read these if you want:**
- Historical context on how the protocol was discovered
- Detailed step-by-step investigation process
- Multiple perspectives on the same findings
- Background on mistakes we made and corrected

## What Changed?

### Key Corrections Made

1. **GET/SET Asymmetry** (WRONG)
   - Old claim: GET uses 3-char codes, SET uses 2-char codes
   - Reality: Both use 5-char codes, we just segmented bytes incorrectly
   - Documented in: PROTOCOL-BYTE-ANALYSIS.md

2. **Protocol Variants** (WRONG)
   - Old claim: Our implementation and msigd use different protocols
   - Reality: Identical bytes on wire, different mental models
   - Documented in: MSIGD-COMPARISON.md

3. **Special Character Interpretation** (CONFUSED)
   - Initially thought `:;<=>?` were arbitrary special characters
   - User derived correct formula: `ASCII = hex_digit + '0'`
   - Documented in: SPECIAL-CHARS-EXPLAINED.md

### Credits

The user caught our byte segmentation error and derived the correct encoding formula. These archived docs show both our mistakes and corrections - valuable learning material!

---

**Archived**: 2025-12-06
**Superseded by**: [PROTOCOL-FINAL-ANALYSIS.md](../PROTOCOL-FINAL-ANALYSIS.md)
