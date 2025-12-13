# MSI MPG 491CQP Monitor Control

**Complete monitor control for Linux, macOS, and Windows via USB HID protocol.**

Control all aspects of your MSI MPG 491CQP monitor: display settings, gaming features, KVM switching, RGB lighting, OLED protection, and more—all from the command line or GUI.

## Features

- 🖥️ **GUI Application** - Modern, responsive interface for all monitor controls
- ⌨️ **CLI Tool** - Full-featured command-line interface with JSON output
- 🎮 **66 Features** - Complete control over display, gaming, KVM, audio, RGB, and OLED settings
- 🔄 **KVM Control** - Switch inputs and USB devices programmatically
- 🚀 **Fast & Lightweight** - Native Rust implementation, small binaries
- 📊 **Real-time Monitoring** - Live feature values with auto-refresh
- 🌍 **Cross-platform** - Works on Linux, macOS, and Windows

## Quick Start

### GUI Application

```bash
# Build and run the GUI
cargo run --release --bin msi-gui

# Or install system-wide
cargo install --path crates/msi-gui
msi-gui
```

### CLI Usage

```bash
# List detected monitors
cargo run --bin msi-cli -- list

# Get monitor information
cargo run --bin msi-cli -- info

# Get current brightness
cargo run --bin msi-cli -- get brightness

# Set brightness to 75%
cargo run --bin msi-cli -- set brightness 75

# List all available features
cargo run --bin msi-cli -- features

# Filter by category
cargo run --bin msi-cli -- features --category gaming

# Show only writable features
cargo run --bin msi-cli -- features --writable

# JSON output for scripting
cargo run --bin msi-cli -- --json get brightness
cargo run --bin msi-cli -- --json features
```

### KVM Control Examples

```bash
# Switch to HDMI-1
cargo run --bin msi-cli -- set input_source 0  # HDMI1

# Switch to DisplayPort
cargo run --bin msi-cli -- set input_source 2  # DisplayPort

# Enable KVM Auto mode (USB follows video input)
cargo run --bin msi-cli -- set kvm_mode 0  # Auto

# Gaming mode profiles
cargo run --bin msi-cli -- set gaming_mode 1   # FPS
cargo run --bin msi-cli -- set gaming_mode 4   # RPG
cargo run --bin msi-cli -- set fps_counter on
```

## Installation

### Prerequisites

**Linux:**
```bash
# Debian/Ubuntu
sudo apt install libusb-1.0-0-dev pkg-config libudev-dev

# Fedora
sudo dnf install systemd-devel libusb-devel

# Arch
sudo pacman -S libusb systemd
```

**macOS:**
```bash
# Install Homebrew if needed
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# Install libusb
brew install libusb
```

**Windows:**
- No additional dependencies required
- May need to install USB HID driver (usually automatic)

### Build from Source

```bash
# Clone repository
git clone https://github.com/hamishmorgan/msi-mpg-491cqp-control
cd msi-mpg-491cqp-control

# Build release binaries
cargo build --release

# Binaries will be in target/release/
# - msi-cli (CLI)
# - msi-gui (GUI)
```

### USB Permissions (Linux)

To access the monitor without sudo:

```bash
# Copy udev rule
sudo cp config/udev/99-msi-monitor.rules /etc/udev/rules.d/

# Reload udev rules
sudo udevadm control --reload-rules
sudo udevadm trigger

# Add your user to plugdev group
sudo usermod -a -G plugdev $USER

# Log out and back in, or reboot
```

## Available Features

The canonical list of features (including allowed ranges / enum values) lives in the `msi-core`
feature registry and is surfaced via the CLI:

```bash
cargo run --bin msi-cli -- features
```

Examples of commonly used features (not exhaustive):

### Display
- **brightness**, **contrast**, **sharpness**
- **color_temperature**, **color_red**, **color_green**, **color_blue**

### Gaming
- **gaming_mode**, **black_equalizer**, **response_time**, **motion_blur_free**
- **fps_counter**, **crosshair**, **game_timer**, **adaptive_sync**, **night_vision**

### Input / multi-input
- **input_source**, **auto_scan**
- **pip_pbp_mode**, **pip_source**, **pip_size**, **pip_location**, **pbp_split**

### KVM
- **kvm_mode** (Auto / Upstream / Type-C)

### Audio
- **audio_select**, **audio_volume**, **audio_picture_mode**

### RGB
- **mystic_light**, **mystic_light_mode**, **rgb_brightness**

### OLED protection
- **pixel_shift**, **logo_detection**, **multi_logo_detection**

### System information
- **serial_number**, **display_controller**, **uart_version**, **fw_version**

Run `msi-cli features` for the full list and current values.

## Architecture

```
┌─────────────────────────────────────────┐
│         msi-gui (GUI App)               │
│   Dioxus-based desktop interface        │
│    Async I/O, real-time updates         │
└──────────────┬──────────────────────────┘
               │
┌──────────────┴──────────────────────────┐
│      msi-cli (CLI Tool)                  │
│   Command-line interface with JSON      │
└──────────────┬──────────────────────────┘
               │
┌──────────────┴──────────────────────────┐
│         msi-core (Library)              │
│  - Monitor abstraction                  │
│  - USB HID protocol implementation      │
│  - Feature registry (66 features)       │
│  - Type-safe feature codes              │
└──────────────┬──────────────────────────┘
               │
┌──────────────┴──────────────────────────┐
│         USB HID Device                  │
│    VID: 1462 (MSI)                      │
│    PID: 3FA4 (MPG 491CQP)               │
└─────────────────────────────────────────┘
```

## USB HID Protocol

The MSI MPG 491CQP uses a custom ASCII-based protocol over USB HID:

### Protocol Specification

- **USB Device:** VID=0x1462, PID=0x3FA4
- **Report ID:** 0x01 (critical - 0x00 doesn't work!)
- **Report Size:** 65 bytes (1 byte Report ID + 64 byte data)
- **Feature code encoding:** 5 ASCII chars where each nibble is encoded as `digit + 0x30` (so hex A-F become `:;<=>?`)
- **Value encoding:** Feature-dependent (usually ASCII decimal; sometimes strings or non-ASCII bytes)

### Command Format

**GET Command:**
```
[58][feature_5chars]\r
```

**SET Command:**
```
[5b][feature_5chars][value]\r
```

**Examples:**
```
GET brightness: 5800400\r
SET brightness: 5b00400075\r  (sets to 75; values are zero-padded decimal: 075)
```

### Feature Code Encoding

Feature codes are 5-hex-digit values (5 nibbles, up to 0xFFFFF) encoded as 5 ASCII characters:
- Each hex digit encoded as ASCII 0x30-0x3F (offset by 0x30)
- Example: Feature 0x0400 (brightness) → "00400"
  - 0x0 → '0' (0x30)
  - 0x4 → '4' (0x34)
  - 0x0 → '0' (0x30)
  - 0x0 → '0' (0x30)

### Response Format

**GET Response:**
```
[5b][feature_5chars][value]\r
```

**SET Response:**
```
5600+\r  (success)
5600-\r  (failure)
```

See **[docs/protocol/usb-hid-reference.md](docs/protocol/usb-hid-reference.md)** for complete protocol documentation.

## Hardware Details

- **Model:** MSI MPG 491CQP QD-OLED
- **USB VID:PID:** 1462:3FA4
- **Panel:** 49" QD-OLED, 5120x1440, 144Hz
- **Aspect Ratio:** 32:9 (super ultrawide)
- **Inputs:** 2× DisplayPort 1.4, 2× HDMI 2.1, 1× USB-C (DP Alt Mode)
- **USB Hub:** Built-in KVM with auto-switching
- **DDC/CI:** Supported (VCP 2.1, MCCS 2.0)

## Documentation

### User Guides
- **[Usage](docs/guides/usage.md)** - CLI/GUI usage and examples
- **[Troubleshooting](docs/guides/troubleshooting.md)** - Common issues
- **[USB Capture Guide](docs/guides/usb-capture-guide.md)** - Capture and analyze Windows USB traffic
- **[Wireshark Filters](docs/guides/wireshark-filters.txt)** - Handy filters for USB HID analysis

### Developer Documentation
- **[USB HID Protocol](docs/protocol/usb-hid-reference.md)** - Complete protocol spec
- **[Feature Codes](docs/protocol/MPG491CQP-feature-codes.md)** - MPG 491CQP feature code reference
- **[Validated Commands](docs/protocol/validated-commands.md)** - Tested command reference
- **[API Documentation](crates/msi-core/README.md)** - Rust library API

### Hardware Modifications
- **[KVM Hardware Mod](docs/hardware/hardware-kvm-mod.md)** - Physical button modification
- **[Sleep Workarounds](docs/hardware/sleep-workarounds.md)** - USB power management

See **[docs/README.md](docs/README.md)** for complete documentation index.

## Protocol Discovery

This project builds on extensive reverse engineering work:

### Method
1. Analysis of [msigd](https://github.com/couriersud/msigd) open-source project
2. Windows USB packet capture (Wireshark/USBPcap)
3. Protocol analysis and extensive testing
4. Comprehensive validation on MPG 491CQP hardware

### Discoveries
- ✅ **USB HID Protocol** - Complete ASCII protocol reverse-engineered
- ✅ **66 Features** - Full feature set documented and validated
- ✅ **KVM Control** - USB switching modes (Auto/Upstream/Type-C)
- ✅ **OLED Protection** - Pixel shift, screensaver, OLED care features
- ✅ **Timing Notes** - Typical responses are ~200ms; library uses a 1000ms read timeout and does not enforce a fixed inter-command delay
- ✅ **Response Parsing** - GET and SET response formats documented

## Credits & Prior Art

**Protocol Foundation:**
- **[msigd](https://github.com/couriersud/msigd)** by couriersud - Original MSI monitor control (40+ models)
- Protocol encoding scheme and feature code structure

**Our Contributions:**
- Complete Rust implementation with type safety
- GUI application with async I/O
- CLI tool with JSON output and filtering
- Full feature registry (66 features documented)
- KVM control protocol documentation
- OLED protection feature discovery
- Comprehensive protocol testing and validation
- Cross-platform support (Linux, macOS, Windows)

**Tools:**
- **[ddcutil](https://www.ddcutil.com/)** - DDC/CI reference implementation
- **Wireshark/USBPcap** - USB packet capture and analysis
- MSI Gaming Intelligence (Windows utility) - Reverse engineering target

## Contributing

Contributions welcome! Areas of interest:
- Testing on other MSI monitor models
- Additional feature discovery
- GUI improvements
- Platform-specific enhancements
- Documentation improvements

## License

MIT License - See [LICENSE](LICENSE) for details.

---

## Support

- **Issues:** [GitHub Issues](https://github.com/hamishmorgan/msi-mpg-491cqp-control/issues)
- **Documentation:** [docs/](docs/)
- **Protocol Specs:** [docs/protocol/](docs/protocol/)

**Note:** This is an unofficial, community-developed tool. Not affiliated with or endorsed by MSI.
