# MSI MPG 491CQP Monitor Control - Documentation Guide

Welcome to the MSI MPG 491CQP monitor control documentation. This guide helps you find the right documentation for your needs.

---

## Quick Start

### For Users
- **[Usage](guides/usage.md)** - Build and run the CLI/GUI
- **[Troubleshooting](guides/troubleshooting.md)** - Permissions, timeouts, and common gotchas
- **[USB Capture Guide](guides/usb-capture-guide.md)** - How to capture and analyze Windows USB traffic
- **[Wireshark Filters](guides/wireshark-filters.txt)** - Pre-configured filters for USB HID analysis

### For Developers
- **[USB HID Protocol](protocol/usb-hid-reference.md)** - Protocol framing, command formats, response formats
- **[Feature Codes (MPG491CQP)](protocol/MPG491CQP-feature-codes.md)** - Feature code reference for this monitor
- **[Command Reference](protocol/usb-hid-command-reference.md)** - Legacy command list / reverse engineering notes
- **[KVM Protocol](protocol/kvm-control.md)** - KVM switching control
- **[API Documentation](../crates/msi-core/README.md)** - Rust library API

### For Hardware Hackers
- **[Hardware KVM Switcher](hardware/hardware-kvm-mod.md)** - Physical button mod
- **[Sleep Workarounds](hardware/sleep-workarounds.md)** - USB power management fixes

---

## Protocol Documentation

### Definitive Specification
**Start here** for protocol framing and response parsing:

📘 **[USB HID Protocol](protocol/usb-hid-reference.md)** - Canonical protocol framing doc

If you want the deeper reverse-engineering write-up (including historical mistakes and hypotheses), see:

🧪 **[Protocol Analysis Notes](research/protocol-specification.md)** - Narrative analysis and evidence trail

### Supporting Documentation
- **[Prior Art Analysis](research/prior-art.md)** - Community research and existing projects
- **[Encoding Context](research/encoding-rationale.md)** - Why MSI uses this hex encoding

---

## Research & Development

### Current Status
- **[Project Status](research/status.md)** - Current capabilities and limitations
- **[Open Questions](research/open-questions.md)** - Unknown features to investigate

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
SET: [0x01][5b][feature_5chars][value][\r]   (value is feature-dependent)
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
- **[Validated SET Commands](protocol/validated-commands.md)** - Safe value ranges from Windows capture

### Testing
Results from comprehensive testing:
- **[Test Results](../data/test-results/)** - Command validation results

---

## File Organization

```
docs/
├── README.md (this file)
├── protocol/           # Protocol specifications
│   ├── usb-hid-reference.md
│   ├── usb-hid-command-reference.md
│   ├── kvm-control.md
│   └── validated-commands.md
├── hardware/           # Hardware modifications
│   ├── hardware-kvm-mod.md
│   └── sleep-workarounds.md
├── guides/             # User guides
│   ├── usb-capture-guide.md
│   └── wireshark-filters.txt
└── research/           # Research & analysis
    ├── protocol-specification.md (main spec)
    ├── prior-art.md
    ├── encoding-rationale.md
    ├── status.md
    └── open-questions.md
```

---

## Contributing

### Found a New Feature?
1. Use `msi-cli dangerously-read-raw-feature ...` to probe GET responses conservatively (start with shorter timeouts).
2. Validate behaviour on hardware (for writes, consider `msi-hwtest --interactive`).
3. Add/update the feature in `crates/msi-core/src/features/definitions.rs` (constraint + encoding).
4. Document anything user-visible in `KNOWN_ISSUES.md` and protocol notes in `docs/protocol/` and/or `docs/research/`.

### Protocol Questions?
Check **[`protocol/usb-hid-reference.md`](protocol/usb-hid-reference.md)** first - it’s the canonical framing doc.

### Report Issues
See [project repository](https://github.com/hamishmorgan/msi-mpg-491cqp-control) for issue tracker.

---

## Credits

### Prior Art
- **[msigd](https://github.com/couriersud/msigd)** - Original MSI monitor control project (40+ models)
- **ddcutil** - DDC/CI protocol implementation

### Our Contributions
1. **KVM control documentation** - First to document USB HID KVM switching
2. **OLED protection features** - Discovered screen protection settings
3. **Timing notes** - Collected measured response timings and quirks (see protocol docs)
4. **MPG 491CQP validation** - Comprehensive testing on this model
5. **Protocol analysis** - Byte-level documentation and comparison

---

## License

See [LICENSE](../LICENSE) file in project root.

---

**Last Updated**: 2025-12-06
**Status**: Active development
