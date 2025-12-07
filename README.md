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

![GUI Screenshot](docs/images/gui-screenshot.png)

### CLI Usage

```bash
# List detected monitors
cargo run --bin msi-monitor -- list

# Get monitor information
cargo run --bin msi-monitor -- info

# Get current brightness
cargo run --bin msi-monitor -- get brightness

# Set brightness to 75%
cargo run --bin msi-monitor -- set brightness 75

# List all available features
cargo run --bin msi-monitor -- features

# Filter by category
cargo run --bin msi-monitor -- features --category gaming

# Show only writable features
cargo run --bin msi-monitor -- features --writable

# JSON output for scripting
cargo run --bin msi-monitor -- --json get brightness
cargo run --bin msi-monitor -- --json features
```

### KVM Control Examples

```bash
# Switch to HDMI-1
cargo run --bin msi-monitor -- set video_source 4  # HDMI-1

# Switch to DisplayPort-1
cargo run --bin msi-monitor -- set video_source 1  # DP-1

# Enable KVM Auto mode (USB follows video input)
cargo run --bin msi-monitor -- set kvm_mode 0  # Auto

# Gaming mode profiles
cargo run --bin msi-monitor -- set gaming_mode 1   # FPS
cargo run --bin msi-monitor -- set gaming_mode 4   # RPG
cargo run --bin msi-monitor -- set fps_counter on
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
git clone https://github.com/yourusername/msi-mpg-491cqp-control
cd msi-mpg-491cqp-control

# Build release binaries
cargo build --release

# Binaries will be in target/release/
# - msi-monitor (CLI)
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

### Display Settings (8 features)
- **brightness** - Screen brightness (0-100%)
- **contrast** - Screen contrast (0-100%)
- **sharpness** - Image sharpness (0-5)
- **color_temperature** - Color preset (Normal, Warm, Cool, Custom, sRGB, Adobe RGB)
- **color_red/green/blue** - RGB gains (0-100%)

### Gaming Features (15 features)
- **gaming_mode** - Preset profiles (User, FPS, Racing, RTS, RPG, Reader)
- **black_equalizer** - Shadow detail enhancement (0-20)
- **response_time** - Pixel response (Normal, Fast, Fastest)
- **motion_blur_free** - Motion blur reduction (on/off)
- **fps_counter** - Show FPS overlay (Off, On, Top-Left, Top-Right, etc.)
- **crosshair** - Aiming crosshair styles and colors
- **game_timer** - On-screen timer (Off, Top-Left, Top-Right, etc.)
- **adaptive_sync** - FreeSync/G-Sync Compatible (on/off)
- **optix_scope** - Zoom overlay (Off, On, sizes, aspect ratios)
- **alarm_clock** - Timer alarm (Off, 30min, 1hr, 2hr, 3hr, 4hr)
- **night_vision** - Low-light enhancement (0-20, AI mode)
- **screen_assistance** - Grid overlays (Off, Grid1-5, Border1-5)

### KVM Features (7 features)
- **kvm_mode** - USB switching (Auto, Upstream, Type-C)
- **video_source** - Input selection (DP-1, DP-2, HDMI-1, HDMI-2, Type-C)
- **pip_mode** - Picture-in-Picture (Off, PIP, PBP)
- **pbp_split** - PBP split ratio (1:1, 3:1, 1:3, etc.)
- **pip_input** - PIP video source
- **pip_size/position** - PIP window control

### Audio Features (4 features)
- **audio_volume** - Speaker volume (0-100)
- **audio_select** - Audio source selection
- **audio_mute** - Mute toggle

### RGB Lighting (2 features)
- **mystic_light** - RGB mode (Off, Rainbow, Meteor, Planet, etc.)
- **rgb_color** - RGB color selection

### OLED Protection (6 features)
- **pixel_shift** - Pixel shift amount (0-5)
- **screen_saver** - Screensaver timeout (Off, 5min, 10min, 15min, 30min)
- **logo_brightness** - LED logo brightness (0-100%)
- **oled_care** - OLED maintenance features

### Power & System (24 features)
- **power_led** - Power LED on/off
- **hdmi_21_features** - HDMI 2.1 features
- **eye_saver** - Blue light filter (on/off)
- **refresh_rate** - Current refresh rate (read-only)
- **freesync_status** - FreeSync status (read-only)
- **hdr_status** - HDR mode status (read-only)
- **model_id** - Monitor model identifier (read-only)
- **fw_version** - Firmware version (read-only)
- **uart_version** - UART controller version (read-only)

**Total: 66 features** across 8 categories

See `cargo run --bin msi-monitor -- features` for the complete list with current values.

## Architecture

```
┌─────────────────────────────────────────┐
│         msi-gui (GUI App)               │
│   Dioxus-based desktop interface        │
│    Async I/O, real-time updates         │
└──────────────┬──────────────────────────┘
               │
┌──────────────┴──────────────────────────┐
│      msi-monitor (CLI Tool)             │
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
- **Encoding:** ASCII characters 0x30-0x3F (characters '0' through '?')

### Command Format

**GET Command:**
```
[58][feature_5chars]\r
```

**SET Command:**
```
[5b][feature_5chars][value_5chars]\r
```

**Examples:**
```
Get brightness: 5800400\r
Set brightness: 5b00400064\r  (sets to 100)
```

### Feature Code Encoding

Feature codes are 16-bit values encoded as 5 ASCII characters:
- Each hex digit encoded as ASCII 0x30-0x3F (offset by 0x30)
- Example: Feature 0x0400 (brightness) → "00400"
  - 0x0 → '0' (0x30)
  - 0x4 → '4' (0x34)
  - 0x0 → '0' (0x30)
  - 0x0 → '0' (0x30)

### Response Format

**GET Response:**
```
[5b][feature_5chars][value_5chars]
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
- **[CLI Reference](docs/guides/cli-reference.md)** - Complete CLI documentation
- **[GUI Guide](docs/guides/gui-guide.md)** - GUI features and usage
- **[Feature List](docs/guides/features.md)** - All 66 features explained
- **[Troubleshooting](docs/guides/troubleshooting.md)** - Common issues

### Developer Documentation
- **[USB HID Protocol](docs/protocol/usb-hid-reference.md)** - Complete protocol spec
- **[Feature Codes](docs/protocol/usb-hid-command-reference.md)** - All feature codes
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
- ✅ **Timing Requirements** - Critical 200-500ms delays for SET operations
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

- **Issues:** [GitHub Issues](https://github.com/yourusername/msi-mpg-491cqp-control/issues)
- **Documentation:** [docs/](docs/)
- **Protocol Specs:** [docs/protocol/](docs/protocol/)

**Note:** This is an unofficial, community-developed tool. Not affiliated with or endorsed by MSI.
