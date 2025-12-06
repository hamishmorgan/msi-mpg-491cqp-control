# Comprehensive USB Capture Guide - All Traffic Methods

## Problem: We Might Be Missing Traffic

The vendor/product ID filter (`1462:3fa4`) might miss traffic if:
1. Monitor is a USB composite device with multiple interfaces
2. Communication goes through a parent hub device
3. Control transfers show differently in capture
4. Windows driver uses filter/bus driver in between

## Capture Strategy: Cast a Wide Net

### Method 1: Capture EVERYTHING (No Filter)

**Most likely to succeed - captures all USB traffic**

1. **In Windows:**
   - Open Wireshark as Administrator
   - Select USB interface (USBPcap)
   - **Don't apply any filters yet**
   - Click "Start"

2. **During capture:**
   - Let it run for 10 seconds with nothing happening (baseline)
   - Open Gaming Intelligence
   - Change KVM mode (Auto → Upstream)
   - Wait 5 seconds
   - Change back (Upstream → Auto)
   - Wait 5 seconds
   - Close Gaming Intelligence
   - Stop capture

3. **Save as:** `msi-kvm-complete-capture.pcapng`

4. **Filter after capture:**
   ```
   # In Wireshark display filter:
   usb.idVendor == 0x1462
   ```

   If nothing shows, try:
   ```
   usb.device_address == [device_address]
   ```

### Method 2: Find All MSI/Monitor Devices First

**Before capturing, identify ALL related USB devices:**

1. **In Windows Device Manager:**
   - View → Show Hidden Devices
   - Look under:
     - Universal Serial Bus controllers
     - Human Interface Devices
     - Monitors
   - Find ALL devices with:
     - "MSI" in name
     - VID_1462 in Hardware IDs
     - Any monitor-related devices

2. **Note ALL device IDs found:**
   ```
   Examples:
   - VID_1462&PID_3FA4 (MSI Gaming Controller)
   - VID_1462&PID_XXXX (might be other interfaces)
   - Parent hub IDs
   - Bus addresses
   ```

3. **Capture with these IDs in mind**

### Method 3: Capture Specific Device Address

**Use USBPcap's device address instead of VID/PID:**

1. **Find device address:**
   - In Windows, run PowerShell as Admin:
   ```powershell
   Get-PnpDevice | Where-Object {$_.InstanceId -like "*1462*"} | Format-List
   ```

2. **In USBPcap filter:**
   - Instead of filtering by VID/PID
   - Filter by device address: `\\.\USBPcap1` or specific address

### Method 4: Capture All HID Traffic

**Maybe the VID/PID gets lost in HID layer:**

1. **Wireshark capture filter:**
   ```
   usb.transfer_type == 0x01
   ```
   (Captures only HID interrupt transfers)

2. **Or capture all HID:**
   ```
   usb.bInterfaceClass == 0x03
   ```

### Method 5: Look for Control Transfers

**Initialization might use control transfers to endpoint 0:**

1. **Wireshark display filter:**
   ```
   usb.transfer_type == 0x02
   ```
   (Shows only control transfers)

2. **Look for:**
   - HID Set_Report requests
   - HID Get_Report requests
   - Class-specific requests

### Method 6: Check for Composite Device

**Monitor might have multiple interfaces:**

1. **In Device Manager, check monitor properties:**
   - Details → Device Instance Path
   - Note if it shows composite device

2. **Capture might need to include:**
   - Parent device traffic
   - All child interface traffic

## What to Look For in Capture

### Successful Command Looks Like:

You should see packets containing:
```
5b 30 30 38 3e 30 30 30 31 0d
(ASCII: "5b008>0001\r")
```

### Packet Types to Check:

1. **URB_INTERRUPT_OUT** - HID output reports
2. **URB_CONTROL_OUT** - Control transfers
3. **URB_BULK_OUT** - Bulk transfers (unlikely but possible)
4. **HID Set_Report** - HID feature/output reports

### Timeline to Match:

- **T=0s**: Baseline (nothing)
- **T=10s**: Open Gaming Intelligence → look for initialization packets
- **T=15s**: Change KVM mode → **THIS is what we need to find**
- **T=20s**: Change back → duplicate of above
- **T=25s**: Close app → cleanup packets

## Wireshark Tips

### Display Filters to Try:

```
# All MSI vendor traffic
usb.idVendor == 0x1462

# All data going TO device (OUT transfers)
usb.endpoint_address.direction == 0

# Outgoing HID reports
usb.transfer_type == 0x01 && usb.endpoint_address.direction == 0

# Control transfers to any device
usb.transfer_type == 0x02

# Show data payload
usb.data_len > 0

# Show only when Gaming Intelligence is active
frame.time >= "timestamp_start" && frame.time <= "timestamp_end"
```

### Finding Hidden Data:

1. **Right-click packet → Follow → USB Stream**
2. **Expand USB URB details:**
   - CONTROL response data
   - HID Report descriptor
   - Leftover/fragment data

3. **Check parent packets:**
   - Some drivers send via hub parent
   - Check 1-2 layers up in USB tree

## Export for Analysis

Once you find relevant packets:

1. **Export packet bytes:**
   - Right-click → Copy → "...as a Hex Stream"
   - Paste here for analysis

2. **Export entire capture:**
   ```bash
   # If on Linux, analyze with:
   tshark -r capture.pcapng -Y "usb.idVendor == 0x1462" -T json
   ```

3. **Share just the relevant packets:**
   - Apply display filter to show only MSI traffic
   - File → Export Specified Packets → Displayed packets

## If Still Nothing Found

Try these nuclear options:

### 1. Capture on Different Computer
- Maybe specific Windows version matters
- Try Windows 10 vs 11

### 2. Use USB Analyzer Hardware
- Beagle USB analyzer ($300)
- TotalPhase ($500)
- **Cannot be filtered by software**

### 3. Check Windows Event Viewer
```
Event Viewer → Windows Logs → System
Filter by USB during Gaming Intelligence use
```

### 4. Process Monitor
```
- Run Process Monitor (procmon)
- Filter: Process Name is GamingIntelligence.exe
- Capture during KVM mode change
- Look for WriteFile/DeviceIoControl to USB/HID device
```

## Summary: Capture Checklist

- [ ] Capture with NO filters (everything)
- [ ] Verify monitor USB is connected during capture
- [ ] Open Gaming Intelligence during capture
- [ ] Change KVM mode during capture
- [ ] Save complete PCAPNG file
- [ ] Try display filters AFTER capture
- [ ] Check for HID reports in packet details
- [ ] Look for ASCII strings `5b008>` in hex dumps
- [ ] Export and share relevant packets

## Send Me

If you find packets, send:
1. Screenshot of packet list
2. Hex dump of packet data
3. Timestamp of when KVM mode changed
4. Any packets within 5 seconds of that time

We'll analyze together to decode the format!
