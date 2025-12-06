# MSI MPG 491CQP Monitor Control - Documentation Guide

Welcome to the MSI MPG 491CQP monitor control documentation. This guide helps you find the right documentation for your needs.

---

## Quick Start

### For Users
- **[Usage Guide](guides/usb-capture-guide.md)** - How to capture and analyze USB traffic
- **[Wireshark Filters](guides/wireshark-filters.txt)** - Pre-configured filters for USB HID analysis

### For Developers
- **[USB HID Protocol Specification](protocol/USB-HID-PROTOCOL-SPEC.md)** - Complete protocol reference
- **[Command Reference](protocol/usb-hid-command-reference.md)** - All available commands
- **[KVM Protocol](protocol/KVM-PROTOCOL-DISCOVERED.md)** - KVM switching control
- **[API Documentation](../src/msi_mpg_control/README.md)** - Python library API (if exists)

### For Hardware Hackers
- **[Hardware KVM Switcher](hardware/HARDWARE-KVM-SWITCHER.md)** - Physical button mod
- **[Sleep Workarounds](hardware/SLEEP-WORKAROUNDS.md)** - USB power management fixes

---

## Protocol Documentation

### Definitive Specification
**Start here** for comprehensive protocol understanding:

📘 **[Protocol Final Analysis](research/PROTOCOL-FINAL-ANALYSIS.md)** - Definitive USB HID protocol spec
- Complete protocol structure
- Feature code encoding (the "dumb protocol" explained)
- Byte-level examples
- What we got wrong vs. right
- Comparison with msigd implementation
- Timing requirements and quirks

### Supporting Documentation
- **[Prior Art Analysis](research/PRIOR-ART-ANALYSIS.md)** - Community research and existing projects
- **[Encoding Context](research/ENCODING-CONTEXT.md)** - Why MSI uses this hex encoding

---

## Research & Development

### Current Status
- **[Project Status](research/PROJECT-STATUS.md)** - Current capabilities and limitations
- **[TODO: Missing Info](research/TODO-MISSING-INFO.md)** - Unknown features to investigate

### Historical Research (Archive)
Older documents preserved for historical reference:

- **[Archive Directory](research/archive/)** - Superseded protocol analysis docs
  - `PROTOCOL-BYTE-ANALYSIS.md` - Original byte-level analysis (merged into final spec)
  - `MSIGD-COMPARISON.md` - Detailed msigd comparison (merged into final spec)
  - `FEATURE-CODE-ANALYSIS.md` - Feature code patterns (merged into final spec)
  - `SPECIAL-CHARS-EXPLAINED.md` - Character encoding details (merged into final spec)
  - Investigation docs from protocol discovery phase

### Phase Documentation
- **[Phase 1-2 Findings](research/phases/PHASE1-2-FINDINGS.md)** - Initial USB HID discovery
- **[Phase 4 Results](research/phases/)** - GET/SET command testing

---

## Protocol Quick Reference

### Device Identification
```
VID: 0x1462 (MSI)
PID: 0x3FA4 (MSI Gaming Controller)
```

### Command Format
```
GET: [0x01][58][feature_5chars][\r]
SET: [0x01][5b][feature_5chars][value_3digits][\r]
```

### Feature Code Encoding
MSI uses `ASCII_char = hex_digit + 0x30`:
- `0-9` → `'0'-'9'` (standard)
- `A-F` → `':;<=>?'` (non-standard!)

### Common Features
```
00400 - Brightness (0-100)
00410 - Contrast (0-100)
00420 - Sharpness (0-5)
008>0 - KVM Mode (0=Auto, 1=Upstream, 2=Type-C)
```

*Note: `>` represents hex digit `E` (0x3E = 0x0E + 0x30)*

---

## Validated Commands

### SET Commands
- **[Validated SET Commands](protocol/VALIDATED-SET-COMMANDS.md)** - Safe value ranges from Windows capture

### Testing
Results from comprehensive testing:
- **[Test Results](../data/test-results/)** - Command validation results

---

## File Organization

```
docs/
├── README.md (this file)
├── protocol/           # Protocol specifications
│   ├── USB-HID-PROTOCOL-SPEC.md
│   ├── usb-hid-command-reference.md
│   ├── KVM-PROTOCOL-DISCOVERED.md
│   └── VALIDATED-SET-COMMANDS.md
├── hardware/           # Hardware modifications
│   ├── HARDWARE-KVM-SWITCHER.md
│   └── SLEEP-WORKAROUNDS.md
├── guides/             # User guides
│   ├── usb-capture-guide.md
│   └── wireshark-filters.txt
└── research/           # Research & analysis
    ├── PROTOCOL-FINAL-ANALYSIS.md (main spec)
    ├── PRIOR-ART-ANALYSIS.md
    ├── ENCODING-CONTEXT.md
    ├── PROJECT-STATUS.md
    ├── TODO-MISSING-INFO.md
    ├── phases/         # Discovery phase docs
    └── archive/        # Historical/superseded docs
```

---

## Contributing

### Found a New Feature?
1. Test with [test_single_set.py](../tests/test_single_set.py)
2. Document in [VALIDATED-SET-COMMANDS.md](protocol/VALIDATED-SET-COMMANDS.md)
3. Update [TODO-MISSING-INFO.md](research/TODO-MISSING-INFO.md)

### Protocol Questions?
Check **[PROTOCOL-FINAL-ANALYSIS.md](research/PROTOCOL-FINAL-ANALYSIS.md)** first - it's the definitive source.

### Report Issues
See [project repository](https://github.com/username/msi-mpg-491cqp-control) for issue tracker.

---

## Credits

### Prior Art
- **[msigd](https://github.com/couriersud/msigd)** - Original MSI monitor control project (40+ models)
- **ddcutil** - DDC/CI protocol implementation

### Our Contributions
1. **KVM control documentation** - First to document USB HID KVM switching
2. **OLED protection features** - Discovered screen protection settings
3. **Timing requirements** - Identified critical 500ms POST_SET_DELAY
4. **MPG 491CQP validation** - Comprehensive testing on this model
5. **Protocol analysis** - Byte-level documentation and comparison

---

## License

See [LICENSE](../LICENSE) file in project root.

---

**Last Updated**: 2025-12-06
**Status**: Active development
