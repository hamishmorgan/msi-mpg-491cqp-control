---
name: MSI MPG 491CQP USB HID Protocol Reverse Engineering
description: Linux/macOS controller for MSI MPG 491CQP monitor via USB HID protocol
version: Phase 4 - Comprehensive SET command testing complete
---

# Agent Guide - MSI MPG 491CQP Control

## Project Overview

USB HID protocol reverse engineering project for the **MSI MPG 491CQP monitor**. This project provides Linux/macOS control of monitor features (KVM switching, brightness, gaming modes, RGB, etc.) via direct USB HID communication, bypassing the Windows-only Gaming Intelligence software.

**Current Status:** Phase 4 complete - 34/99 SET commands validated and working on Linux

**Tech Stack:**
- Python 3.8+ (tested on Python 3.14)
- `hidapi>=0.14.0` for USB HID communication
- USB device: VID `0x1462`, PID `0x3FA4` (MSI Gaming Controller)
- Package manager: `uv` (modern Python package manager)
- Build system: Hatchling

## Project Structure

```
msi-mpg-491cqp-control/
├── README.md, AGENTS.md                 # User/agent documentation
├── pyproject.toml                       # Package configuration
│
├── src/msi_mpg_control/                 # Production code ONLY
│   ├── msi_kvm.py                       # KVM switching CLI
│   ├── kvm_with_wake.py                 # KVM with wake support
│   └── utils/                           # Utility modules
│       ├── hid_probe.py                 # Device detection
│       └── watch_kvm_codes.py           # Real-time monitoring
│
├── tests/                               # Protocol validation tests
│   ├── test_single_set.py               # Single command tester (PRIMARY)
│   ├── test_all_validated_commands.py   # Batch tester
│   ├── test_set_commands.py             # Interactive SET testing
│   └── test_usb_*.py                    # Protocol discovery
│
├── tools/                               # Development tools (not installed)
│   ├── test_kvm_control.py              # KVM testing tool
│   └── test_hid_commands.py             # HID command tester
│
├── docs/                                # Documentation (organized)
│   ├── README.md                        # Documentation guide (START HERE!)
│   ├── protocol/                        # Protocol specifications
│   │   ├── USB-HID-PROTOCOL-SPEC.md
│   │   ├── usb-hid-command-reference.md # Complete command reference
│   │   ├── KVM-PROTOCOL-DISCOVERED.md
│   │   ├── VCP-DDC-CI-SPEC.md
│   │   └── VALIDATED-SET-COMMANDS.md
│   ├── hardware/                        # Hardware documentation
│   │   ├── HARDWARE-KVM-SWITCHER.md
│   │   └── SLEEP-WORKAROUNDS.md
│   ├── research/                        # Research & investigation
│   │   ├── PROTOCOL-FINAL-ANALYSIS.md   # Definitive protocol spec (MAIN DOC)
│   │   ├── PRIOR-ART-ANALYSIS.md        # Survey of existing projects
│   │   ├── ENCODING-CONTEXT.md          # Why MSI uses this encoding
│   │   ├── PROJECT-STATUS.md
│   │   ├── TODO-MISSING-INFO.md
│   │   ├── phases/                      # Phase documentation
│   │   │   ├── PHASE1-2-FINDINGS.md
│   │   │   ├── PHASE4-BREAKTHROUGH.md
│   │   │   ├── PHASE4-SESSION-SUMMARY.md
│   │   │   └── PHASE4-TEST-RESULTS.md
│   │   └── archive/                     # Historical/superseded docs
│   │       ├── README.md                # Why archived + what changed
│   │       ├── PROTOCOL-BYTE-ANALYSIS.md
│   │       ├── MSIGD-COMPARISON.md
│   │       └── [other historical docs]
│   └── guides/                          # User guides
│       ├── USAGE.md                     # User guide (quick start)
│       ├── TROUBLESHOOTING.md           # Common issues & solutions
│       ├── usb-capture-guide.md         # USB capture instructions
│       └── wireshark-filters.txt        # Wireshark filter reference
│
├── scripts/                             # Development scripts
│   ├── analysis/                        # Windows capture analysis
│   │   ├── analyze_pcap.py
│   │   ├── extract_all_commands.py
│   │   └── parse_transcript.py
│   ├── exploratory/                     # Exploratory/legacy tests
│   │   ├── test_kvm_fixed.py
│   │   └── test_*.py
│   └── shell/                           # Shell utility scripts
│       ├── monitor-vendor-codes.sh
│       └── test-switch.sh
│
├── data/                                # Research data & results
│   ├── captures/                        # USB/network captures
│   │   └── wireshark_comprehensive_analysis.json
│   ├── test-results/                    # Test outputs (organized by phase)
│   │   ├── phase1/
│   │   ├── phase2/
│   │   │   └── results.csv              # Phase 2 test results
│   │   ├── phase4/                      # Current results
│   │   └── comprehensive/
│   ├── analysis/                        # Analysis outputs
│   │   ├── command_usage_analysis.csv
│   │   └── video_timeline.json
│   └── vendor/                          # Vendor reference data
│       └── MPG491CQP_QD_OLED_Standard.json
│
├── artifacts/                           # Binary artifacts (Git-ignored)
│   ├── windows-software/                # Extracted Windows software
│   ├── firmware/                        # Firmware files
│   ├── manuals/                         # PDF manuals
│   └── logs/                            # Log files
│
└── config/                              # Configuration files
    └── udev/                            # udev rules
        └── 99-msi-monitor.rules
```

## Key Documentation Files

**Protocol Specifications** (docs/protocol/):
- `USB-HID-PROTOCOL-SPEC.md` - Complete USB HID protocol reference
- `KVM-PROTOCOL-DISCOVERED.md` - KVM switching protocol
- `VCP-DDC-CI-SPEC.md` - DDC/CI protocol details
- `VALIDATED-SET-COMMANDS.md` - All validated SET commands

**Phase Documentation** (docs/research/phases/):
- `PHASE4-BREAKTHROUGH.md` - SET command discovery (GET vs SET feature codes)
- `PHASE4-SESSION-SUMMARY.md` - Current testing status (34 working commands)
- `PHASE4-TEST-RESULTS.md` - Detailed test results

**Test Results** (data/test-results/phase4/):
- `comprehensive_test_results.json` - Batch test results

**Prior Art & Research** (docs/research/):
- `PRIOR-ART-ANALYSIS.md` - Comprehensive survey of existing MSI monitor control projects
- `MSIGD-COMPARISON.md` - Detailed protocol comparison with msigd project
- `usb-capture-analysis.md` - USB capture findings
- `windows-usb-capture-howto.md` - Windows capture guide

**Planning & Status** (docs/research/):
- `PROJECT-STATUS.md` - Overall project status
- `TODO-MISSING-INFO.md` - Known gaps and next steps
- `TEST-PLAN.md` - Testing methodology

## Development Commands

### Setup
```bash
# Install dependencies (creates .venv automatically)
uv sync

# Install in development mode
uv pip install -e .
```

### Testing USB HID Commands

**Primary testing tool:**
```bash
# Test a single SET command (interactive)
uv run python tests/test_single_set.py

# Examples:
# - Feature: 40 (Brightness)
# - Value: 0075 (75%)
```

**Batch testing:**
```bash
# Test all validated commands from Windows capture
uv run python tests/test_all_validated_commands.py
```

**USB monitoring:**
```bash
# Watch real-time USB HID traffic (requires device)
uv run watch-kvm-codes
```

### Device Detection
```bash
# Probe for MSI monitor HID device
uv run hid-probe

# Expected output: VID=1462 PID=3fa4
```

### Running Installed Commands
```bash
# KVM switching (requires monitor connected)
uv run msi-kvm switch hdmi1
uv run msi-kvm kvm auto

# Test KVM control
uv run test-kvm-control
```

## USB HID Protocol - Critical Details

### Command Format

**GET commands** (read feature value):
```
Format: 58{feature5}\r
Example: 5800400\r  (Read brightness - feature code is 5 chars: "00400")
Response: 5b0040000064\r  (Feature echo + Value: 0064 = 64%)
```

**SET commands** (write feature value):
```
Format: 5b{feature5}{value3}\r
Example: 5b00400075\r  (Set brightness to 75% - feature code is 5 chars)
Response: 5600+\r  (Success)
         5600-\r  (Error/unsupported)
```

**Important: Both GET and SET use 5-character feature codes** (e.g., `"00400"` for brightness)
- Feature codes are 16-bit hex values encoded as ASCII characters 0x30-0x3F
- Hex digits A-F use special chars: A=`:`, B=`;`, C=`<`, D=`=`, E=`>`, F=`?`
- Formula: `ASCII_char = hex_digit + 0x30`
- Values are 3-digit decimal (not 4!)

### USB HID Report Format

```python
# Outgoing (commands to monitor)
report = bytearray(65)
report[0] = 0x01  # Report ID (CRITICAL - 0x00 fails silently!)
report[1:] = b"5800400\r"  # ASCII command with \r terminator

# Incoming (responses from monitor)
response = device.read(64)  # 64 bytes
response[0] = 0x01  # Report ID byte (skip this when parsing)
response[1:] = b"5b00400064\r"  # ASCII response
```

### Timing Requirements

- **POST-SET delay:** 0.5 seconds after SET command before readback
- **Command interval:** 50ms minimum between commands
- **Response timeout:** 1000ms (1 second)

### Feature Code Examples

| Feature | Feature Code | Value Range | Description |
|---------|--------------|-------------|-------------|
| Brightness | `00400` | 0-100 | Decimal percentage |
| Contrast | `00410` | 0-100 | Decimal percentage |
| KVM Mode | `008>0` | 0-2 | 0=Auto, 1=Upstream, 2=Type-C |
| Gaming Mode | `00200` | 0-5 | 6 preset modes |
| Crosshair | `00270` | 0-6 | 7 styles + off |
| OptixScope | `002:0` | 0-1 | 0=Off, 1=On |
| OLED Protect | `00810`-`00930` | varies | Various protection features |

**All values are 3-digit decimal ASCII** (000-999)
**All feature codes are 5 characters** - no difference between GET and SET!

## Code Style & Conventions

### Python Style
- **Follow PEP 8** conventions
- **Descriptive names:** `get_value()`, `send_command()`, not `gv()`, `sc()`
- **Type hints:** Use for function signatures where practical
- **Docstrings:** Google style for public functions

### USB HID Code Patterns

**Good:**
```python
def set_value(self, feature: str, value: str) -> Tuple[bool, Optional[str]]:
    """Set value for a feature.

    Args:
        feature: 5-character feature code (e.g., "00400" for brightness)
        value: Decimal value (0-999)

    Returns:
        (success, response) tuple

    Protocol:
        SET command format: [5b][feature_5chars][value_3digits]\\r
    """
    value_str = f"{int(value):03d}"  # 3-digit decimal
    cmd = f"5b{feature}{value_str}"
    # ... rest of implementation
```

**Bad:**
```python
def sv(f, v):  # Unclear function name
    c = f"5b00{f}{v:04d}"  # Wrong! Values are 3-digit, not 4!
    # Missing docstring, no type hints
```

### Test Script Conventions

Test scripts should:
1. **Print clear status messages** with ✓, ✗, ⚠ symbols
2. **Always restore original values** after testing
3. **Handle errors gracefully** with informative messages
4. **Save results to JSON** for later analysis

## Git Workflow

### Commit Messages

Use **detailed, multi-line commits** explaining the "why":

**Good:**
```
Complete comprehensive batch testing of all 99 validated SET commands

Phase 4 comprehensive testing completed:
- Created automated batch tester (test_all_validated_commands.py)
- Tested all 99 features from Windows USB capture
- 34/47 valid features working successfully (72% success rate)

Results:
✅ 34 working commands verified on Linux
❌ 13 commands with error responses
🗑️ 44 features were invalid data from Windows capture

🤖 Generated with Claude Code

Co-Authored-By: Claude <noreply@anthropic.com>
```

**Bad:**
```
fix tests
```

### Branch Strategy

- **Main branch:** Stable, tested code only
- **No feature branches needed** for this solo reverse engineering project
- **Commit frequently** after each discovery or successful test

### Documentation Updates

**Always update documentation** when:
- New protocol details discovered → Update `docs/protocol/USB-HID-PROTOCOL-SPEC.md`
- Test results change → Update `docs/research/phases/PHASE4-SESSION-SUMMARY.md`
- Features validated → Update `docs/protocol/VALIDATED-SET-COMMANDS.md`

## Boundaries - What to Do, Ask, Never Do

### ✅ Always Do

1. **Test on real hardware** - All USB HID commands require actual monitor
2. **Restore original values** - After testing, restore settings to original state
3. **Document discoveries** - Update protocol specs when finding new commands
4. **Save test results** - Output JSON files for batch tests
5. **Validate feature codes** - Filter out garbage data from Windows captures
6. **Use proper timing** - 0.5s delay after SET commands
7. **Include Report ID** - Always set `report[0] = 0x01` in USB HID reports

### ⚠️ Ask First

1. **Testing unknown commands** - Unknown feature codes might have side effects
2. **Modifying RGB/OLED settings** - Could affect display lifespan
3. **Creating new test scripts** - Confirm scope and purpose first
4. **Restructuring existing code** - Check if refactoring is needed
5. **Adding new dependencies** - Confirm package manager choice (`uv` vs `pip`)

### 🚫 Never Do

1. **Never test commands without validation** - Could damage hardware
2. **Never commit secrets or device IDs** - Sanitize logs before committing
3. **Never skip the 0.5s delay** - Monitor needs time to apply settings
4. **Never use Report ID 0x00** - Fails silently, always use `0x01`
5. **Never delete test results** - Keep JSON files for analysis
6. **Never modify vendor files** - Keep `gaming-intelligence-extracted/` read-only
7. **Never commit large binary files** - Use `.gitignore` for captures
8. **Never use 4-digit values** - Protocol uses 3-digit decimal values (000-999)

## Hardware Requirements

This project **requires physical hardware** to test:
- MSI MPG 491CQP monitor connected via USB
- Linux or macOS system (Windows not supported yet)
- USB permissions configured (see `README.md` for udev rules)

**Without hardware:** You can analyze protocol documentation and write code, but cannot test USB HID commands.

## Testing Philosophy

1. **Safety first** - Test with known-safe values from Windows capture
2. **Verify everything** - Readback after SET to confirm changes
3. **Document failures** - Error responses are valuable data
4. **Incremental testing** - Test one command at a time before batch testing
5. **Visual confirmation** - User should verify display actually changed

## Common Pitfalls

1. **Feature code format** - Must be 5 characters (e.g., `"00400"` not `"400"`)
2. **Special characters** - Hex A-F use `:;<=>?` not standard letters (MSI encoding: char = hex + '0')
3. **Missing Report ID** - Always `report[0] = 0x01`, not `0x00`
4. **Wrong value format** - Values are 3-digit decimal (e.g., `"075"` not `"0075"`)
5. **No delay after SET** - Wait 0.5s before readback (critical!)
6. **Invalid data in Windows capture** - 44% of extracted features were garbage
7. **Response parsing** - Skip first byte (Report ID) when reading ASCII response

## Quick Reference - Testing Workflow

```bash
# 1. Check device is connected
uv run hid-probe

# 2. Test a single command interactively
uv run python tests/test_single_set.py
# Enter feature: 40
# Enter value: 0075

# 3. Verify visually that brightness changed to 75%

# 4. Document results in docs/research/phases/PHASE4-SESSION-SUMMARY.md

# 5. Commit with detailed message
git add -A
git commit -m "Test feature 0x40 (brightness) - working at 75%"
```

---

**Last Updated:** 2025-12-06 (Phase 4 complete - 34 working commands)
**Primary Contact:** See README.md for project maintainer
**Related:** See `.claude/CLAUDE.md` for user's coding preferences
