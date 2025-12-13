---
name: MSI MPG 491CQP USB HID Protocol Reverse Engineering
description: Linux/macOS/Windows controller for MSI MPG 491CQP monitor via USB HID protocol
version: Rust implementation - 66 features validated
---

# Agent Guide - MSI MPG 491CQP Control

## Project Overview

USB HID protocol reverse engineering project for the **MSI MPG 491CQP monitor**. This project provides cross-platform control of monitor features (KVM switching, brightness, gaming modes, RGB, etc.) via direct USB HID communication, bypassing the Windows-only Gaming Intelligence software.

**Current Status:** Rust implementation complete with 66 features working

**Tech Stack:**
- Rust (Edition 2024)
- `hidapi` crate for cross-platform USB HID communication
- `dioxus` for GUI (cross-platform desktop)
- `clap` for CLI
- USB device: VID `0x1462`, PID `0x3FA4` (MSI Gaming Controller)

## Project Structure

```
msi-mpg-491cqp-control/
├── Cargo.toml                           # Workspace configuration
├── AGENTS.md                            # This file - agent context
├── README.md                            # User documentation
├── KNOWN_ISSUES.md                      # Known bugs and limitations
│
├── crates/                              # Rust workspace members
│   ├── msi-core/                        # Core library
│   │   └── src/
│   │       ├── lib.rs                   # Public API
│   │       ├── device/hid.rs            # USB HID communication
│   │       ├── features/                # Feature registry (66 features)
│   │       │   ├── code.rs              # FeatureCode type
│   │       │   ├── registry.rs          # Feature metadata
│   │       │   └── value.rs             # Constraints & validation
│   │       ├── monitor/monitor.rs       # High-level monitor API
│   │       ├── protocol/                # USB HID protocol
│   │       │   ├── command.rs           # Command building
│   │       │   └── response.rs          # Response parsing
│   │       └── types.rs                 # Newtypes (VendorId, etc.)
│   │
│   ├── msi-cli/                         # Command-line interface
│   │   └── src/main.rs
│   │
│   ├── msi-gui/                         # Desktop GUI (Dioxus)
│   │   └── src/
│   │       ├── main.rs
│   │       ├── components/              # UI components
│   │       ├── io_thread.rs             # Background I/O
│   │       ├── polling.rs               # Response handling
│   │       └── state.rs                 # Application state
│   │
│   └── msi-integration-tests/           # Hardware integration tests
│
├── docs/                                # Documentation
│   ├── protocol/                        # Protocol specifications
│   │   ├── usb-hid-reference.md         # Complete protocol spec
│   │   ├── usb-hid-command-reference.md
│   │   ├── kvm-control.md
│   │   └── validated-commands.md
│   ├── research/                        # Research notes
│   │   ├── protocol-specification.md
│   │   └── prior-art.md
│   └── guides/                          # User guides
│       ├── usage.md
│       └── troubleshooting.md
│
├── scripts/                             # Analysis scripts (Python)
│   ├── analysis/                        # USB capture analysis
│   └── exploratory/                     # Protocol exploration
│
├── tests/                               # Python test scripts (legacy)
├── tools/                               # Python tools (legacy)
│
├── data/                                # Research data
│   ├── captures/                        # USB packet captures
│   ├── test-results/                    # Test output JSON
│   └── vendor/                          # Vendor reference data
│
└── config/udev/                         # Linux udev rules
    └── 99-msi-monitor.rules
```

## Development Commands

### Build & Test
```bash
# Build all crates
cargo build --release

# Run unit tests
cargo test --lib

# Run CLI
cargo run --bin msi-cli -- --help

# Run GUI
cargo run --bin msi-gui

# Check for errors
cargo clippy
```

### CLI Usage
```bash
# List monitors
cargo run --bin msi-cli -- list

# Get feature value
cargo run --bin msi-cli -- get brightness

# Set feature value
cargo run --bin msi-cli -- set brightness 75

# List all features
cargo run --bin msi-cli -- features

# JSON output
cargo run --bin msi-cli -- --json get brightness
```

## USB HID Protocol - Critical Details

### Command Format

**GET commands** (read feature value):
```
Format: 58{feature_5chars}\r
Example: 5800400\r  (Read brightness)
Response: 5b00400070\r  (Value: 70)
```

**SET commands** (write feature value):
```
Format: 5b{feature_5chars}{value_3digits}\r
Example: 5b00400075\r  (Set brightness to 75)
Response: 5600+\r  (Success) or 5600-\r  (Error)
```

### USB HID Report Format

```rust
// Outgoing (commands to monitor)
let mut report = [0u8; 65];
report[0] = 0x01;  // Report ID (CRITICAL!)
report[1..9].copy_from_slice(b"5800400\r");

// Incoming (responses)
let mut response = [0u8; 65];
device.read(&mut response)?;
// response[0] is Report ID, skip it when parsing ASCII
```

### Timing Requirements

- **Response timeout:** 1000ms
- **No required delay** between commands (monitor handles pacing)

### Feature Code Encoding

Feature codes are 16-bit values encoded as 5 ASCII characters:
- Each hex digit → ASCII 0x30-0x3F
- Hex A-F use `:;<=>?` instead of letters
- Example: 0x08E0 → `"008>0"` (KVM mode)

## Code Style

### Rust Conventions
- Follow standard Rust idioms
- Use `thiserror` for error types
- Use `tracing` for logging
- Type-safe wrappers where beneficial (but don't over-engineer)

### Key Abstractions

**FeatureCode**: Type-safe feature code with compile-time constants
```rust
let code = FeatureCode::BRIGHTNESS;  // 0x0400
let bytes = code.as_bytes();  // b"00400"
```

**Monitor**: High-level API with validation
```rust
let monitor = Monitor::open(DeviceIndex::new(0))?;
monitor.set_feature_by_name("brightness", 75)?;
```

**Constraint**: Value validation
```rust
Constraint::Range { min: 0, max: 100 }
Constraint::Enum { values: &[0, 1, 2], names: &["Auto", "Upstream", "Type-C"] }
```

## Boundaries

### ✅ Always Do
1. Run `cargo test` before committing
2. Document protocol discoveries in `docs/protocol/`
3. Use Report ID `0x01` in all HID reports
4. Validate values against feature constraints

### ⚠️ Ask First
1. Testing unknown feature codes (could have side effects)
2. Adding new dependencies
3. Major architectural changes

### 🚫 Never Do
1. Use Report ID `0x00` (fails silently)
2. Commit large binary files (captures, etc.)
3. Guess at protocol details (verify from captures)

## Hardware Requirements

- MSI MPG 491CQP monitor connected via USB
- Linux: udev rules in `config/udev/99-msi-monitor.rules`
- macOS: No special setup required
- Windows: May need HID driver (usually automatic)

## Common Pitfalls

1. **Report ID must be 0x01** - 0x00 fails silently
2. **Feature codes are 5 chars** - e.g., `"00400"` not `"400"`
3. **Values are 3-digit decimal** - e.g., `"075"` not `"75"`
   - Some features use 4-digit decimal for values >= 1000 (e.g., `"3001"`)
4. **Special hex encoding** - A-F use `:;<=>?` characters
5. **Response timeout** - Use 1000ms, not shorter

---

**Last Updated:** 2025-12-08
**Tech Stack:** Rust (hidapi, dioxus, clap)
