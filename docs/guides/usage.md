# MSI MPG 491CQP Control — Usage

This repository provides:

- **`msi-cli`**: command-line control (good for scripting)
- **`msi-gui`**: desktop GUI (good for exploring and ad‑hoc changes)

All functionality is implemented via **USB HID** (no MSI software required).

---

## Prerequisites

### Hardware

- Connect the monitor’s **USB upstream** (or USB‑C) to the machine you’re running this on.

### Linux permissions (udev)

If you see permission errors on Linux, install the udev rule shipped with this repo:

```bash
sudo cp config/udev/99-msi-monitor.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger
```

Then unplug/replug the monitor USB cable (or reboot).

---

## Build

```bash
cargo build --release
```

Binaries will be in `target/release/`:

- `msi-cli`
- `msi-gui`

---

## CLI quickstart (`msi-cli`)

### Select a monitor

Most commands default to device index **0**. To target a different device:

```bash
msi-cli --device 1 info
```

### Discover devices

```bash
msi-cli list
msi-cli info
```

### List features

```bash
msi-cli features
msi-cli features --category gaming
msi-cli features --writable
```

### Read a feature

```bash
msi-cli get brightness
msi-cli get fw_version
```

### Set a feature

```bash
msi-cli set brightness 75
msi-cli set brightness 75%
msi-cli set fps_counter on
```

Notes:

- `msi-cli set` accepts **numbers**, **percentages** (for 0–100 ranges), and **on/off** for boolean features.
- For enum-like features, pass the **numeric value** shown by `msi-cli features`.

### JSON output (for scripts)

```bash
msi-cli --json list
msi-cli --json info
msi-cli --json get brightness
msi-cli --json features
```

### KVM and input switching examples

```bash
# KVM mode: 0=Auto, 1=Upstream, 2=Type‑C
msi-cli set kvm_mode 0

# Input source: 0=HDMI1, 1=HDMI2, 2=DisplayPort, 3=Type‑C
msi-cli set input_source 2
```

---

## GUI (`msi-gui`)

```bash
cargo run --release --bin msi-gui
```

The GUI spawns a dedicated blocking I/O thread and continuously refreshes feature state.

---

## Debugging and reverse engineering tools

### HID descriptor and report IDs

```bash
msi-cli hid-debug
```

### Read arbitrary feature codes (⚠️ dangerous)

```bash
# Single code
msi-cli dangerously-read-raw-feature 0x2A0 --compact

# Wildcards / scanning (use conservative timeouts)
msi-cli dangerously-read-raw-feature 0x14? --compact --timeout 200
```

Reading unknown feature codes can have side effects (including disconnects). Prefer scanning **GET** first and keep timeouts low.
