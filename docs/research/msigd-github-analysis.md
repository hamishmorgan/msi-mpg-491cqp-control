# msigd GitHub Issues/PRs Analysis - December 2025

## Summary

Analysis of all 23 open issues and 17 PRs (including closed) from [couriersud/msigd](https://github.com/couriersud/msigd).

**Key Finding:** Our MPG 491CQP monitor shares the same USB VID/PID (`0x1462:0x3FA4`) as all MSI gaming monitors but has a **unique model identifier** not yet documented in msigd.

---

## Model Identification Patterns

All MSI gaming monitors are identified via two feature codes:

| Feature | Code | ASCII | Purpose |
|---------|------|-------|---------|
| p140 (s140) | 0x0140 | `"00140"` | Hardware/model identifier |
| p150 (s150) | 0x0150 | `"00150"` | Firmware version identifier |

### Known Model IDs from Issues

| Monitor | s140 (3 chars) | s140 Hex | s150 | LED Type | Issue/PR |
|---------|----------------|----------|------|----------|----------|
| MAG321CURV | `00;` | 0x00B | V18, V43 | Mystic | - |
| MAG321CQR | `00:` | 0x00A | V18 | Mystic | - |
| MAG321QR | `00{` | 0x04B | V51 | None* | #33 |
| MAG241C | `002` | 0x002 | V18, V49 | None | - |
| MAG241CR | `004` | 0x004 | V18 | Mystic | - |
| MAG271C | `003` | 0x003 | V18 | None | PR #53 |
| MAG271CR | `005` | 0x005 | V18 | Mystic | - |
| MAG271CQR | `006` | 0x006 | V19 | Mystic | - |
| MAG272CQR | `00E` | 0x015 | V18, V41 | Mystic | - |
| MAG272QR | `00G` | 0x017 | V18 | None | - |
| MAG272 | `00L` | 0x01C | V18 | None | - |
| MAG272QP | `00O` | 0x01F | V18 | Mystic | - |
| MPG27CQ | `001` | 0x001 | V18 | Steel | - |
| MPG273CQR | `00[` | 0x02B | V51 | MysticOptix | - |
| MPG341CQR | `00>` | 0x00E | V09 | Steel | - |
| MAG274R | `00Z` | 0x02A | V41 | MysticOptix | - |
| MAG251RX | `00B` | 0x012 | V18 | Mystic | - |
| MAG274QRF-QD | `00e` | 0x035 | V43, V48, V56 | MysticOptix | - |
| MAG274QRX | `00\|` | 0x04C | V43, V53 | MysticOptix | #43 |
| MD272QP | `00\x85` | 0x055 | V51, V52 | None | #44, #61 |
| MD272XP | `00\x96` | 0x066 | V52 | None | #61 |
| MAG301CR2 | `00R` | 0x022 | V49 | None | #50 |
| MAG301RF | `00n` | 0x03E | V43 | None | #55 |
| MAG281URF | `00\x87` | 0x057 | V61 | None | #59 |
| MPG321URX | `00\x9F` | 0x06F | V21 | ? | #62 |
| MPG271QRX | `00\x9F` | 0x06F | V22 | ? | PR #64 |
| MEG342C QD-OLED | `00\x8B` | 0x05B | V58 | None | #56, PR #58 |
| MPG341CQPX | ? | ? | V20 | ? | #65 |

### Pattern Analysis

The s140 third byte encodes the model:
- **0x30-0x39** ('0'-'9'): Direct hex 0-9
- **0x3A-0x3F** (':'-'?'): Hex A-F (BCD-ASCII encoding)
- **0x40-0x7F** ('@'-'~'): Extended range for newer models
- **0x80-0x9F**: High byte range for newest models (MD272QP=0x85, MD272XP=0x96, MPG321URX=0x9F)

### What Our MPG 491CQP Reports

Based on our firmware analysis:
- **s140:** Value 107 (0x9B encoded as `00\x9B`) = `"00;0"` where `;` = 0x0B raw, but we see 0x9B
- **s150:** `"V59"` (from `docs/protocol/MPG491CQP-feature-codes.md`)

**This places our monitor in the HIGH-BYTE range (0x9B > 0x80), alongside:**
- MD272QP (0x85)
- MD272XP (0x96)
- MPG321URX/MPG271QRX (0x9F)

**Our MPG 491CQP identifier is likely: s140=`00\x9B` + s150=`V59`**

---

## New Feature Codes Discovered

### From Issue Discussions

| Code | ASCII | Feature | Source | Status |
|------|-------|---------|--------|--------|
| 0x0271 | `00271` | smart_crosshair_color | MPG273CQR | **Known** |
| 0x0510 | `00510` | auto_scan | MPG273CQR, MAG321QR | **Known** |
| 0x08E0 | `008>0` | kvm | MPG273CQR, MAG321QR | **Known** |
| 0x08C0 | `008<0` | ambient_brightness | MPG273CQR | **New for us** |
| 0x08C2 | `008<2` | ambient_rgb | MPG273CQR | **New for us** |
| 0x08C3 | `008<3` | ambient_brightness_custom | MPG273CQR | **New for us** |
| 0x08D0 | `008=0` | sound_tune | MPG273CQR | **New for us** |
| 0x0880 | `00880` | power_button | MPG273, MAG274 | **New for us** |
| 0x08A0 | `008:0` | hdmi_cec | MPG273, MAG274 | **Known** |
| 0x0096 | `00096` | navi_* error response | MD272QP | **Interesting** |
| 0x0097 | `00097` | navi_* error response | MD272QP | **Interesting** |

### Navigation Key Codes (0x0900-0x0930)

From msigd source, navigation keys have **monitor-specific values**:

**MPG273CQR/MAG321QR values:**
```
off, brightness, game_mode, smart_crosshair, alarm_clock, input, refresh_rate, info, night_vision, kvm
```

**MAG274QRX values (adds more options):**
```
off, brightness, game_mode, smart_crosshair, alarm_clock, input, pip_pbp_mode, refresh_rate, info, night_vision, optix_scope, kvm
```

**MD272QP (commented out, untested):**
```
off, brightness, pro_mode, alarm_clock, input, refresh_rate, info, audio_volume, kvm
```

### LED Control (Mystic Light)

| LED Type | Report ID | Groups | Max LEDs | Monitors |
|----------|-----------|--------|----------|----------|
| LT_MYSTIC | 0x71 | 2 | 9 | MAG321CURV, MAG241CR, MAG271CR, etc. |
| LT_MYSTIC_OPTIX | 0x72 | 2 | 24 | MPG273CQR, MAG274R, MAG274QRF-QD, MAG274QRX |
| LT_STEEL | Control msg | 7 | 103 | MPG27CQ, MPG341CQR |
| LT_NONE | - | - | - | Most productivity monitors |

**Our MPG 491CQP has LT_NONE (no RGB LEDs)** based on our testing.

---

## Critical Debug Commands

From issues and msigd source, there are special debug commands used during init:

```
\x01\xb0 → Returns: 01 5a XX XX XX 00 00 XX XX 00 00 XX XX XX XX 00
\x01\xb4 → Returns: 01 5a XX XX XX XX 00 00 00 00 00 00 00 00 00 00
\x01\xd0 b00100000\r → Returns: 01 d0 36 30 30 2b 0d... (times out on some monitors)
```

The `\x01\xb0` and `\x01\xb4` appear in ALL monitor debug outputs:

| Byte Position | Meaning (inferred) |
|---------------|-------------------|
| [0] | Report ID (0x01) |
| [1] | Command response (0x5a) |
| [2-4] | Hardware identifier? |
| [5-7] | Zeros / Reserved |
| [8-9] | Something unique per model |
| [10-11] | Another identifier |
| [12-15] | Reserved |

**We should capture these on our MPG 491CQP for comparison.**

---

## Errors & Edge Cases

### Navigation Key Errors (MD272QP - Issue #44)

```
msigd: Error querying device on navi_up - got '5b00960004'
msigd: Error querying device on navi_down - got '5b00970008'
```

This shows the MD272QP returns **different feature codes** (0x0960, 0x0970) instead of the expected navigation settings (0x0900-0x0930). This could indicate:
1. Remapped feature codes on newer monitors
2. A different navigation system altogether

**Action:** Check if our MPG 491CQP has any codes in the 0x0960-0x0970 range.

### Serial Number Format

All monitors return a 13-character serial via `00130`:
- Format: `XXXXXXXXXXXX` (13 chars)
- Our serial: `FA8T034100037` (matches pattern)

### The alarm4x Mystery

From msigd source (line ~462 in our analysis doc):
```cpp
// alarm4x is only verified on MAG321CURV, used in Gaming OSD
// Command: "001f" - ONLY 4 chars (all others are 5)
```

This is flagged as a likely bug in msigd - the command `001f` doesn't match the BCD-ASCII encoding pattern (lowercase 'f' should be '?' = 0x3F). This appears to be a typo that was never caught because nobody uses this obscure feature.

---

## Comparison: Our Understanding vs msigd

### What We Got Right ✅

| Topic | Our Doc | msigd | Match |
|-------|---------|-------|-------|
| VID/PID | 0x1462/0x3FA4 | 0x1462/0x3FA4 | ✅ |
| Report ID | 0x01 | 0x01 | ✅ |
| GET format | `58{code}\r` | `58{code}\r` | ✅ |
| SET format | `5b{code}{value}\r` | `5b{code}{value}\r` | ✅ |
| Response format | `5b{code}{value}\r` | `5b{code}{value}\r` | ✅ |
| Success/Error | `5600+`/`5600-` | `5600+`/`5600-` | ✅ |
| BCD-ASCII encoding | 0-9='0'-'9', A-F=':'-'?' | Same | ✅ |
| Feature code length | 5 chars | 5 chars | ✅ |
| Value length | 3 digits | 3 digits (usually) | ✅ |
| Response timeout | 1000ms | 1000ms | ✅ |

### What We Could Add/Fix 🔧

| Topic | Current Understanding | msigd Info | Action |
|-------|----------------------|------------|--------|
| Query delay | "Not required" | 25ms between queries | **Test if needed** |
| Wait delay | - | 250ms for polling | **Add if needed** |
| Model ID (s140) | 107 (0x9B) | Need to verify encoding | **Verify** |
| Firmware ID (s150) | "V59" | Need comparison | **Add to known models** |
| Debug commands | Not documented | 0xB0, 0xB4, 0xD0 | **Test & document** |
| Navigation codes | 0x0900-0x0930 | May be different | **Verify for 491CQP** |
| LED control | "N/A" | Confirm LT_NONE | **Verify** |
| Navi error codes | Not tested | 0x0960/0x0970 | **Check** |

### Feature Codes in msigd NOT in Our Doc

| Code | ASCII | Feature | Notes |
|------|-------|---------|-------|
| 0x0100 | `00100` | power | Write-only, verified on MAG321CURV only |
| 0x0180 | `00180` | quick_charge | PS341WU only |
| 0x0261 | `00261` | alarm_clock_index | MAG321CURV |
| 0x0670 | `00670` | pbp_input1 | PS341WU, MPG341CQR |
| 0x0680 | `00680` | pbp_input2 | PS341WU, MPG341CQR |
| 0x0690 | `00690` | pbp_input3 | PS341WU, MPG341CQR |
| 0x06A0 | `006:0` | pbp_input4 | PS341WU |
| 0x06B0 | `006;0` | pbp_sound_source | PS341WU, MPG341CQR |
| 0x0830 | `00830` | screen_info | PS341WU returns broken data |
| 0x0840 | `00840` | reset | **DANGEROUS - completely disabled in msigd** |

---

## New Monitors with QD-OLED (Relevant to Us)

### MEG 342C QD-OLED (#56, PR #58)

- **Model ID:** s140=`00\x8B` (0x05B), s150=`V58`
- **Frequency:** 175Hz
- **Features:** Same basic codes, limited options
- **LED:** None (like ours)
- **Notes:** Ultra-wide QD-OLED, similar to our 491CQP

### MPG 271QRX QD-OLED (PR #64)

- **Model ID:** s140=`00\x9F` (0x06F), s150=`V21`/`V22`
- **Frequency:** 240Hz
- **Notes:** Also QD-OLED panel, different size

### MPG 321URX QD-OLED (#62)

- **Model ID:** s140=`00\x9F` (0x06F), s150=`V21`
- **Frequency:** 240Hz
- **Notes:** 32" QD-OLED

**Pattern:** QD-OLED monitors use high-byte model IDs (0x5B, 0x6F, 0x9B).

---

## Action Items

### Immediate Verification

1. **Capture debug commands:**
   - Send `\x01\xb0` and `\x01\xb4` and document responses
   - Compare with patterns from other monitors

2. **Verify model identification:**
   - Confirm s140 returns `00\x9B` (or whatever the actual encoding is)
   - Confirm s150 returns `V59`

3. **Test navigation codes:**
   - Check 0x0900-0x0930 for responses
   - Check 0x0960-0x0970 for alternate navigation

4. **Test ambient/power features:**
   - 0x08C0 (ambient_brightness)
   - 0x08C2 (ambient_rgb)
   - 0x08C3 (ambient_brightness_custom)
   - 0x08D0 (sound_tune)
   - 0x0880 (power_button)

### Documentation Updates

1. Add our monitor to the known models table
2. Document the debug command responses
3. Create mapping of our OLED-specific codes (0xB00-0xB90) vs msigd
4. Update prior-art doc with new QD-OLED monitor findings

### Contributing Back

Consider submitting a PR to msigd with:
- MPG 491CQP support (model ID, supported features)
- QD-OLED specific features (OLED protection codes)

---

## Appendix: Raw Issue Data Summary

| Issue # | Monitor | Status | Key Info |
|---------|---------|--------|----------|
| #65 | MPG 341CQPX QD-OLED | Open | No USB device found without sudo |
| #64 | MPG 271QRX QD-OLED | Open PR | FW 0.12 support added |
| #63 | Fedora build | Open | libusb-devel dependency |
| #62 | MPG 321URX QD-OLED | Open | s140=00\x9F, s150=V21 |
| #61 | MD272XP | Open | s140=00\x96, s150=V52 |
| #60 | macOS build | Open | hidapi header not found |
| #59 | MAG281URF | Open | s140=00\x87, s150=V61 |
| #58 | MEG 342C QD-OLED | Open PR | Basic support added |
| #56 | MEG 342C QD-OLED | Open | s140=00\x8B, s150=V58 |
| #55 | MAG301RF | Open | s140=00n, s150=V43 |
| #53 | MAG271C | Open PR | No LEDs |
| #51 | MPG341QR build | Open | cstdint header missing |
| #50 | MAG301CR2 | Open | s140=00R, s150=V49 |
| #44 | MD272QP | Open | Navi errors, s140=00\x85 |
| #43 | MAG274QRX | Closed | Merged in PR #52 |
| #33 | MAG321QR | Closed | Merged in PR #40 |

---

*Generated: December 2025*
*Based on: 23 open issues, 17 PRs, msigd source code v0.17*

