# MSI MPG 491CQP Control - Agent Guide

USB HID protocol reverse engineering for the MSI MPG 491CQP monitor.
Cross-platform control of monitor features via direct USB HID communication.

**Status:** Rust implementation with 66 documented features

## Tech Stack

- Rust (Edition 2024), `hidapi`, `dioxus`, `clap`
- USB device: VID `0x1462`, PID `0x3FA4`

## Project Structure

```
msi-mpg-491cqp-control/
├── crates/                     # Rust workspace
│   ├── msi-core/               # Core library (protocol, features)
│   ├── msi-cli/                # CLI tool
│   ├── msi-gui/                # Desktop GUI
│   └── msi-hwtest/             # Hardware tests
├── docs/
│   ├── protocol/               # Protocol specifications
│   ├── guides/                 # User guides
│   └── research/               # Research notes
└── config/udev/                # Linux udev rules
```

## Development Commands

```bash
cargo build --release           # Build all
cargo test --lib                # Unit tests
cargo run --bin msi-cli -- list # Run CLI
cargo run --bin msi-gui         # Run GUI
cargo clippy                    # Lint
just check                      # Full check
```

## Boundaries

### ✅ Always Do
1. Run `cargo test` before committing
2. Document protocol discoveries in `docs/protocol/`
3. Use Report ID `0x01` in all HID reports

### ⚠️ Ask First
1. Testing unknown feature codes (side effects)
2. Adding new dependencies
3. Major architectural changes

### 🚫 Never Do
1. Use Report ID `0x00` (fails silently)
2. Commit large binary files
3. Guess at protocol details

## Hardware

- Linux: install udev rules from `config/udev/`
- macOS: no setup required
- Windows: HID driver usually automatic

## See Also

- `crates/AGENTS.md` - Code patterns and abstractions
- `docs/AGENTS.md` - Documentation maintenance
- `docs/protocol/usb-hid-reference.md` - Protocol specification
