# Windows USB Traffic Capture Guide

Complete guide to capturing USB traffic from MSI's Windows KVM utility to reverse engineer the HID commands.

## Overview

We'll capture the exact USB HID commands the Windows utility sends to control the KVM, then replicate them on Linux.

## Prerequisites

- Windows PC with monitor connected (or Windows VM with USB passthrough)
- MSI's Windows utility installed
- Administrator access
- ~500MB free space for Wireshark

---

## Step 1: Install Required Software

### A. Install Wireshark with USBPcap

1. **Download Wireshark:**
   - Go to: https://www.wireshark.org/download.html
   - Download Windows Installer (64-bit)
   - Version 4.x or newer recommended

2. **Run Installer:**
   - Double-click downloaded file
   - **IMPORTANT:** During installation, check "USBPcap" option
   - Complete installation
   - Reboot if prompted

### B. Verify USBPcap Installation

1. Open Wireshark
2. You should see "USBPcap1" (and possibly USBPcap2, 3, etc.) in interface list
3. If not, reinstall and ensure USBPcap is selected

---

## Step 2: Identify the Monitor USB Device

1. **Open Device Manager:**
   - Press `Win+X` → Device Manager
   - Or: Right-click Start → Device Manager

2. **Find MSI Monitor:**
   - Expand "Human Interface Devices"
   - Look for "MSI Gaming Controller" or similar
   - **Note the device name**

3. **Find USB Hub Details:**
   - Expand "Universal Serial Bus controllers"
   - Look for "USB Composite Device" or hub associated with monitor
   - Right-click → Properties → Details tab
   - Select "Hardware Ids" from dropdown
   - Should see: `VID_1462&PID_3FA4`
   - **Confirm this is the correct device**

---

## Step 3: Start USB Capture

1. **Launch Wireshark as Administrator:**
   - Right-click Wireshark icon
   - "Run as administrator" (required for USBPcap)

2. **Select USB Interface:**
   - Double-click "USBPcap1" in interface list
   - **If you have multiple USBPcap interfaces:** Try USBPcap1 first; if MSI device doesn't appear, try others

3. **Start Capture:**
   - Click the blue shark fin icon (Start capturing packets)
   - Packets will start scrolling

---

## Step 4: Filter for MSI Device

1. **Apply Display Filter:**
   - In filter bar at top, enter:
     ```
     usb.idVendor == 0x1462 && usb.idProduct == 0x3fa4
     ```
   - Press Enter

2. **Verify Device Traffic:**
   - You should see packets from the MSI device
   - If nothing appears:
     - Try a different USBPcap interface
     - Verify monitor USB is connected
     - Try unplugging/replugging monitor USB

3. **Refine Filter (Optional):**
   - To see only outgoing data (commands):
     ```
     usb.idVendor == 0x1462 && usb.idProduct == 0x3fa4 && usb.endpoint_address.direction == 0
     ```

---

## Step 5: Capture KVM Switch Commands

### Prepare for Capture

1. **Clear Existing Capture:**
   - Click red square (Stop)
   - File → Close (don't save)
   - Start new capture with filter already applied

2. **Open MSI Utility:**
   - Launch the MSI Windows KVM control software
   - **Don't switch yet**

### Capture the Switch

1. **Start Clean Capture:**
   - Wireshark: Start new capture with filter applied
   - Verify packets appear when utility opens

2. **Trigger KVM Switch:**
   - In MSI utility, switch KVM to different input
   - **Watch Wireshark** - new packets should appear

3. **Stop Capture:**
   - Click red square to stop
   - **Note the packet numbers** that appeared during switch

### Repeat for Each Input

Capture switching to each input:
1. Clear capture and restart
2. Switch to HDMI-1 → Save as `kvm_hdmi1.pcapng`
3. Switch to HDMI-2 → Save as `kvm_hdmi2.pcapng`
4. Switch to DP-1 → Save as `kvm_dp1.pcapng`
5. Switch to DP-2 → Save as `kvm_dp2.pcapng`

**File → Save As** for each capture

---

## Step 6: Analyze the Captured Data

### Find the Critical Packets

1. **Look for URB_INTERRUPT_OUT:**
   - These are commands sent TO the device
   - Filter: `usb.transfer_type == 0x01 && usb.endpoint_address.direction == 0`

2. **Or SET_REPORT packets:**
   - HID feature/output reports
   - Filter: `usbhid.setup.bRequest == 0x09`

### Extract HID Report Data

1. **Select a packet** from when KVM switched

2. **Expand packet details:**
   - Click to expand "USB URB"
   - Expand "URB setup" if present
   - Expand "HID Data" or "Leftover Capture Data"

3. **Copy the data bytes:**
   - Right-click on data field
   - "Copy → ...as Hex Stream"
   - Paste into text file

### What to Look For

**Example packet breakdown:**
```
Frame 42: URB_INTERRUPT_OUT
  Endpoint: 0x02 (OUT)
  Data (64 bytes): 5A A5 01 00 00 00 00 00 ...
                   ^^^^^^^^^^
                   This might be the command!
```

**Pattern to find:**
- First few bytes likely command/header
- One byte probably indicates port/input
- Rest may be zeros or checksum

---

## Step 7: Document Findings

Create a text file with your findings:

```
KVM_COMMANDS.txt
================

HDMI-1 Switch:
--------------
Endpoint: 0x02 (OUT)
Data: 5A A5 01 00 00 00 00 00 00 00 00 00 00 00 00 00 ...
      [rest of 64 bytes]

HDMI-2 Switch:
--------------
Endpoint: 0x02 (OUT)
Data: 5A A5 02 00 00 00 00 00 00 00 00 00 00 00 00 00 ...
      [rest of 64 bytes]

DP-1 Switch:
--------------
Endpoint: 0x02 (OUT)
Data: 5A A5 03 00 00 00 00 00 00 00 00 00 00 00 00 00 ...
      [rest of 64 bytes]

Pattern Analysis:
-----------------
Byte 0-1: 5A A5 (Magic header)
Byte 2: Port number (01=HDMI1, 02=HDMI2, 03=DP1, 04=DP2)
Byte 3-63: Zeros (padding)
```

---

## Step 8: Alternative - Use USB Analyzer Tools

If Wireshark is confusing, try these alternatives:

### USB Device Tree Viewer
1. Download: https://www.uwe-sieber.de/usbtreeview_e.html
2. Shows device details and can capture basic data

### HID Utility Tools
1. **hid-listen** (from PJRC): https://www.pjrc.com/teensy/hid_listen.html
   - Shows HID data in real-time
2. **Zadig** + **libusb**: For direct device access

---

## Step 9: Bring Data Back to Linux

### Copy Files

1. **Save capture files** to USB drive or cloud:
   - All `.pcapng` files
   - Your `KVM_COMMANDS.txt` notes

2. **Transfer to Linux** system

### Quick Analysis on Linux

If you saved `.pcapng` files:

```bash
# Install Wireshark on Linux (if not already)
sudo apt install wireshark

# View capture
wireshark kvm_hdmi1.pcapng

# Or use tshark for command-line analysis
tshark -r kvm_hdmi1.pcapng -Y "usb.idVendor == 0x1462" -T fields -e usb.capdata
```

---

## Step 10: Test Commands on Linux

Once you have the command bytes, test them:

```bash
# Create test script
cat > test_found_command.sh << 'EOF'
#!/bin/bash
# Replace XX bytes with your captured data
uv run hid-probe send --data "5A A5 01 00 00 00 00 00 00 00 00 00 00 00 00 00"
EOF

chmod +x test_found_command.sh
./test_found_command.sh
```

Or use Python:

```python
import hid

# Your captured command bytes
command = bytes.fromhex("5AA5010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000")

device = hid.device()
device.open(0x1462, 0x3fa4)
device.write(command)
device.close()
```

---

## Troubleshooting

### "No packets captured"
- Verify USBPcap installed correctly
- Run Wireshark as Administrator
- Try different USBPcap interface (1, 2, 3...)
- Unplug/replug monitor USB

### "Can't find MSI device"
- Check Device Manager for VID_1462&PID_3FA4
- Monitor may enumerate multiple HID devices - note all
- Try filtering for all vendor 1462: `usb.idVendor == 0x1462`

### "Too many packets"
- Apply stricter filter
- Focus on URB_INTERRUPT_OUT only
- Stop all other USB activity during capture

### "Data looks encrypted"
- Unlikely for HID KVM
- Look for patterns across captures
- First/last bytes often important

---

## Expected Results

After analysis, you should have:

1. **Command pattern** identified
2. **Port mapping** understood
3. **Ready to implement** in Linux tool

**Success criteria:**
- Clear hex data from each capture
- Visible pattern differences between inputs
- Consistent format across all captures

---

## Next Steps After Capture

1. **Share findings** in `KVM_COMMANDS.txt`
2. **Test on Linux** using captured commands
3. **Implement in `msi_kvm.py`** if commands work
4. **Document protocol** for others

---

## Quick Reference Commands

### Wireshark Filter Presets

```
# All MSI device traffic
usb.idVendor == 0x1462 && usb.idProduct == 0x3fa4

# Only outgoing (commands)
usb.idVendor == 0x1462 && usb.idProduct == 0x3fa4 && usb.endpoint_address.direction == 0

# HID Set Report
usbhid.setup.bRequest == 0x09

# Interrupt transfers only
usb.transfer_type == 0x01
```

### Export Data

```
# Export packet bytes
Wireshark: Select packet → right-click → "Copy → ...as Hex Stream"

# Export to CSV
File → Export Packet Dissections → CSV

# Export to JSON
File → Export Packet Dissections → JSON
```

---

## Resources

- Wireshark: https://www.wireshark.org/
- USBPcap: https://desowin.org/usbpcap/
- USB HID Spec: https://www.usb.org/hid
- Wireshark USB Guide: https://wiki.wireshark.org/USB

---

## Notes

- Some captures may show USB descriptor requests - ignore these
- Focus on data sent AFTER device is already initialized
- Command likely 64 bytes (standard HID report size)
- First 2-4 bytes usually most important
- Pattern should be obvious when comparing captures

Good luck! The data is in there - just need to find it! 🔍
