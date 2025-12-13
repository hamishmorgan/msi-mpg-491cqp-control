# MSI MPG 491CQP Control — Troubleshooting

This guide is for the **Rust** tooling in this repo: `msi-cli`, `msi-gui`, and `msi-core`.

---

## Quick diagnostics

1) **Is the monitor’s USB actually connected?**

- The HDMI/DP video cable is not enough. You need the monitor’s **USB upstream** (or USB‑C) connected.

1) **Does the CLI see it?**

```bash
msi-cli list
msi-cli info
```

1) **Sanity-check HID report support**

```bash
msi-cli hid-debug
```

---

## Common failure modes

### “No MSI monitors found”

This means enumeration found no matching MSI HID devices.

- **Check USB enumeration (Linux)**:

```bash
lsusb -d 1462:3fa4
```

- **Check the monitor’s OSD**: ensure USB hub/KVM features are enabled (varies by firmware).
- **Try a different USB cable/port**: some USB‑C cables are power‑only.

### “Permission denied” / HID open fails (Linux)

Install the udev rule shipped with this repo:

```bash
sudo cp config/udev/99-msi-monitor.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger
```

Then unplug/replug the monitor USB cable.

### Timeouts

Timeouts generally mean “no response was read within the configured timeout”.

Typical causes:

- **Invalid/unsupported feature code** (the monitor may ignore it)
- **Monitor is busy** (e.g., during input switching)
- **You’re scanning too aggressively**

Mitigations:

- Verify the path works with a known-good command: `msi-cli get brightness`
- Use `msi-cli dangerously-read-raw-feature ... --timeout <ms>` when scanning (start at 200–500ms)
- Avoid running multiple tools concurrently against the same HID device

### Command acknowledged but nothing changes

You may see `5600+` (ACK) but no visible effect.

Common causes:

- **Mode-dependent locks** — Professional colour modes (sRGB, Adobe RGB, Display P3) lock Contrast and Color Temperature. Brightness is still adjustable. Switch to "User" mode (`msi-cli set professional_mode 0`) for full control.
- **Async apply**: some settings apply after a short delay. Prefer "set → re-read" to confirm, and allow time before visually checking.

### Feature 0x96 causes USB disconnect

Accessing feature code 0x96 via USB HID causes the device to disconnect/reconnect. Avoid this code. Its purpose is unknown (previously thought to be Pixel Shift, but actual Pixel Shift is at 0xB0).

---

## When scanning / reverse engineering

Use the built-in tools:

```bash
msi-cli hid-debug
msi-cli dangerously-read-raw-feature 0x2A0 --compact --timeout 200
```

Safety notes:

- Scanning unknown codes can trigger disconnects (e.g., 0x96).
- Prefer GET-only scans first; only attempt SET once you understand constraints/ranges.
- See `docs/research/open-investigations.md` for codes still being researched.
