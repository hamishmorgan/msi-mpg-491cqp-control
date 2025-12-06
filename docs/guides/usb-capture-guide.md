# USB Traffic Capture Guide

Complete guide to capturing USB HID traffic from MSI monitor control software for protocol reverse engineering.

---

## Prerequisites

- Windows PC with monitor connected (or Windows VM with USB passthrough)
- MSI Gaming Intelligence software installed
- Administrator access
- ~500MB free space for Wireshark

---

## Step 1: Install Wireshark with USBPcap

### Download and Install

1. **Download Wireshark:**
   - Visit: https://www.wireshark.org/download.html
   - Download Windows Installer (64-bit)
   - Version 4.x or newer recommended

2. **Run Installer:**
   - Double-click downloaded file
   - **CRITICAL:** During installation, check "USBPcap" option
   - Complete installation
   - Reboot if prompted

### Verify Installation

1. Open Wireshark
2. You should see "USBPcap1" (and possibly USBPcap2, 3, etc.) in interface list
3. If not present, reinstall and ensure USBPcap checkbox is selected

---

## Step 2: Identify the MSI Monitor Device

### In Device Manager

1. **Open Device Manager:**
   - Press `Win+X` → Device Manager
   - Or: Right-click Start → Device Manager

2. **Find MSI Monitor HID device:**
   - Expand "Human Interface Devices"
   - Look for "MSI Gaming Controller" or similar
   - Note the device name

3. **Verify Hardware IDs:**
   - Expand "Universal Serial Bus controllers"
   - Find "USB Composite Device" or hub for monitor
   - Right-click → Properties → Details tab
   - Select "Hardware Ids" from dropdown
   - Should show: `VID_1462&PID_3FA4`
   - Confirm this is the correct device

### Optional: Find All Related Devices

**For comprehensive capture**, identify ALL MSI/monitor devices:

1. **In Device Manager:**
   - View → Show Hidden Devices
   - Check under all USB categories
   - Note all devices with VID_1462

2. **Via PowerShell (as Administrator):**
   ```powershell
   Get-PnpDevice | Where-Object {$_.InstanceId -like "*1462*"} | Format-List
   ```

---

## Step 3: Capture USB Traffic

### Method 1: Basic Capture (Start Here)

**For first-time capture - straightforward approach:**

1. **Launch Wireshark as Administrator:**
   - Right-click Wireshark icon
   - Select "Run as administrator" (required for USBPcap)

2. **Select USB Interface:**
   - Double-click "USBPcap1" in interface list
   - If multiple USBPcap interfaces exist, try USBPcap1 first

3. **Start Capture:**
   - Click blue shark fin icon (Start capturing packets)
   - Packets will begin scrolling

4. **Apply Display Filter:**
   - In filter bar at top, enter:
     ```
     usb.idVendor == 0x1462 && usb.idProduct == 0x3fa4
     ```
   - Press Enter
   - You should see packets from MSI device

5. **Trigger Monitor Action:**
   - Open MSI Gaming Intelligence
   - Perform the action you want to capture (e.g., change KVM mode, adjust brightness)
   - Watch for new packets in Wireshark

6. **Stop and Save:**
   - Click red square to stop capture
   - File → Save As → `msi-monitor-capture.pcapng`

### Method 2: Capture Everything (No Filter)

**If Method 1 misses traffic - cast a wide net:**

1. **Start capture WITHOUT filters:**
   - Open Wireshark as Administrator
   - Select USBPcap interface
   - **Don't apply any filters**
   - Click "Start"

2. **Create baseline and perform action:**
   - Let run 10 seconds (baseline)
   - Open MSI Gaming Intelligence
   - Perform action (e.g., KVM mode change)
   - Wait 5 seconds
   - Stop capture

3. **Save complete capture:**
   - File → Save As → `msi-complete-capture.pcapng`

4. **Filter after capture:**
   ```
   # In Wireshark display filter:
   usb.idVendor == 0x1462
   ```

   If nothing shows, try:
   ```
   usb.data_len > 0 && usb.endpoint_address.direction == 0
   ```

### Method 3: Advanced - Capture All HID Traffic

**If the device is being missed by VID/PID filters:**

1. **Capture all HID interrupt transfers:**
   ```
   usb.transfer_type == 0x01
   ```

2. **Or capture all HID class traffic:**
   ```
   usb.bInterfaceClass == 0x03
   ```

3. **Check for control transfers:**
   ```
   usb.transfer_type == 0x02
   ```
   (HID Set_Report/Get_Report requests)

---

## Step 4: Analyze Captured Data

### Find Relevant Packets

**What to look for:**

1. **URB_INTERRUPT_OUT** - Commands sent TO device
   - Filter: `usb.transfer_type == 0x01 && usb.endpoint_address.direction == 0`

2. **HID Set_Report packets:**
   - Filter: `usbhid.setup.bRequest == 0x09`

3. **Packets with data payload:**
   - Filter: `usb.data_len > 0`

### Extract HID Report Data

1. **Select a packet** from when the action occurred

2. **Expand packet details:**
   - Click to expand "USB URB"
   - Expand "URB setup" if present
   - Expand "HID Data" or "Leftover Capture Data"

3. **Copy the data bytes:**
   - Right-click on data field
   - "Copy → ...as Hex Stream"
   - Paste into text file

### Identify Command Pattern

**MSI monitors use ASCII protocol. Look for:**
```
Hex:   35 62 30 30 34 30 30 30 37 35 0D
ASCII: 5  b  0  0  4  0  0  0  7  5  \r

Pattern:
- Report ID: 0x01 (first byte)
- Command: "5b" (SET) or "58" (GET)
- Feature: 5-character hex code (e.g., "00400")
- Value: 3-digit decimal (e.g., "075")
- Terminator: \r (0x0D)
```

---

## Step 5: Document and Test

### Document Findings

Create a text file with your captures:

```
msi_findings.txt
================

Action: Set brightness to 75%
-----------------------------
Packet #42 at 12:34:56.789
Direction: Host → Device (OUT)
Endpoint: 0x02
Data (hex): 01 35 62 30 30 34 30 30 30 37 35 0D 00 00 00 00 ...
Data (ASCII): [SOH]5b00400075\r

Analysis:
- Report ID: 0x01
- Command: "5b" (SET)
- Feature: "00400" (brightness)
- Value: "075" (75%)
```

### Test on Linux

Transfer `.pcapng` files to Linux and verify:

```bash
# View in Wireshark
wireshark msi-monitor-capture.pcapng

# Or analyze with tshark
tshark -r msi-monitor-capture.pcapng \
  -Y "usb.idVendor == 0x1462" \
  -T fields -e usb.capdata
```

Test captured commands:

```python
import hid

# From your capture
command = b"\x01" + b"5b00400075\r" + b"\x00" * 52

device = hid.device()
device.open(0x1462, 0x3fa4)
device.write(command)
device.close()
```

---

## Troubleshooting

### No Packets Captured

- **Verify USBPcap installed:** Reinstall Wireshark with USBPcap option checked
- **Run as Administrator:** USBPcap requires admin rights
- **Try different interface:** If multiple USBPcap interfaces, try each one
- **Unplug/replug monitor:** Force USB re-enumeration

### Can't Find MSI Device

- **Check Device Manager:** Verify VID_1462&PID_3FA4 is present
- **Filter by vendor only:** Try `usb.idVendor == 0x1462` instead of VID+PID
- **Look for composite device:** Monitor may have multiple interfaces
- **Check parent hub:** Traffic might appear under hub device

### Too Many Packets

- **Apply stricter filter:**
  ```
  usb.idVendor == 0x1462 && usb.endpoint_address.direction == 0
  ```
- **Focus on time window:** Capture only during action
- **Stop other USB activity:** Disconnect unnecessary USB devices

### Data Looks Wrong

- **Check for ASCII:** MSI uses ASCII commands, not binary
- **Look for patterns:** Compare multiple captures of same action
- **Verify Report ID:** Should be 0x01 (not 0x00)
- **Check packet direction:** Need OUT (host → device) packets

---

## Advanced Techniques

### Capture Multiple Actions

For systematic reverse engineering:

```
1. Clear capture (File → Close, don't save)
2. Start fresh capture with filter
3. Perform single action
4. Stop and save with descriptive name
5. Repeat for each feature
```

Example captures:
- `brightness_25.pcapng` - Set brightness to 25%
- `brightness_50.pcapng` - Set brightness to 50%
- `brightness_75.pcapng` - Set brightness to 75%
- `kvm_auto.pcapng` - Set KVM to auto mode
- `kvm_upstream.pcapng` - Set KVM to upstream

### Export for Analysis

**Export hex data:**
```
Right-click packet → Copy → "...as Hex Stream"
```

**Export to CSV:**
```
File → Export Packet Dissections → CSV
Select fields: frame.time, usb.capdata
```

**Export filtered packets:**
```
Apply display filter
File → Export Specified Packets → Displayed packets
```

---

## Useful Wireshark Filters

```
# All MSI device traffic
usb.idVendor == 0x1462 && usb.idProduct == 0x3fa4

# Only commands (host → device)
usb.idVendor == 0x1462 && usb.endpoint_address.direction == 0

# Only HID interrupt transfers
usb.transfer_type == 0x01 && usb.endpoint_address.direction == 0

# Only packets with data
usb.data_len > 0

# HID Set_Report requests
usbhid.setup.bRequest == 0x09

# All control transfers
usb.transfer_type == 0x02

# Time window (adjust timestamps)
frame.time >= "2025-12-06 12:00:00" && frame.time <= "2025-12-06 12:01:00"
```

---

## Alternative Tools

If Wireshark is overwhelming:

### USB Device Tree Viewer
- Download: https://www.uwe-sieber.de/usbtreeview_e.html
- Shows device hierarchy and basic info

### Process Monitor
- Download from Microsoft Sysinternals
- Filter by MSI Gaming Intelligence process
- Shows file/device operations

### HID Utilities
- **hid-listen** (PJRC): Real-time HID data viewer
- **Zadig + libusb**: Direct device access

---

## Expected Results

After successful capture, you should have:

1. **Clear command pattern** - ASCII-based HID reports
2. **Feature codes** - 5-character hex identifiers
3. **Value encoding** - 3-digit decimal for SET commands
4. **Verification** - Commands work when tested on Linux

**Success criteria:**
- Can identify command bytes in capture
- Pattern differences visible between actions
- Consistent format across all captures
- Commands replicate successfully on Linux

---

## Resources

- **Wireshark**: https://www.wireshark.org/
- **USBPcap**: https://desowin.org/usbpcap/
- **USB HID Specification**: https://www.usb.org/hid
- **Wireshark USB Guide**: https://wiki.wireshark.org/USB
- **Wireshark Filters**: See `wireshark-filters.txt` in this directory

---

## Quick Reference

### Capture Workflow

```
1. Install Wireshark + USBPcap
2. Identify device in Device Manager (VID_1462&PID_3FA4)
3. Run Wireshark as Administrator
4. Select USBPcap interface
5. Apply filter: usb.idVendor == 0x1462
6. Start capture
7. Perform monitor action
8. Stop capture
9. Export packet data
10. Test on Linux
```

### Command Format

```
[Report ID] [Command] [Feature] [Value?] [\r]
   0x01      "58"/"5b"  5 chars  3 digits  0x0D

Example GET: 01 35 38 30 30 34 30 30 0D
Example SET: 01 35 62 30 30 34 30 30 30 37 35 0D
```

---

**Last Updated**: 2025-12-06
