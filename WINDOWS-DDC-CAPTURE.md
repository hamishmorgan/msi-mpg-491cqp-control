# Windows DDC/CI Traffic Capture

Since USB capture shows NO HID commands, the Windows utility must use DDC/CI.

## Capture DDC/CI Traffic on Windows

### Option 1: Monitor I2C Bus (Requires Hardware)

**Hardware needed:**
- I2C sniffer (e.g., Saleae Logic Analyzer, Bus Pirate)
- Connect to HDMI DDC pins (15=SCL, 16=SDA)

**Not practical for most users**

### Option 2: Hook/Monitor ddcutil-like Calls

Windows likely uses similar DDC/CI mechanism. Try:

1. **Process Monitor (Sysinternals)**
   - Download: https://learn.microsoft.com/en-us/sysinternals/downloads/procmon
   - Run with filter for MSI utility process
   - Look for I/O operations to monitor device
   - Might show VCP code writes

2. **API Monitor**
   - Download: http://www.rohitab.com/apimonitor
   - Monitor MSI utility process
   - Look for display-related API calls

### Option 3: Reverse Engineer the Executable

**Tools:**
- Ghidra: https://ghidra-sre.org/
- IDA Free: https://hex-rays.com/ida-free/
- x64dbg: https://x64dbg.com/

**Look for:**
- Strings like "VCP", "DDC", "I2C", "MCCS"
- Function calls to display APIs
- VCP code values (0x60, etc.)

### Option 4: Test Windows Utility Behavior

**Critical test - does it have same sleep problem?**

1. Put PC2 to sleep
2. Use Windows utility on PC1 to switch to PC2
3. Observe:
   - Does video switch? (should fail - no signal)
   - Does USB switch? (if yes, they solved it somehow!)
   - Does it switch back automatically?

**If Windows utility ALSO fails with sleeping PCs:**
- No magic solution exists
- They rely on computers being awake or Auto mode
- Our solution is equivalent

**If Windows utility DOES work with sleeping PCs:**
- They must be using different DDC/CI codes
- Or some other protocol (CEC?)
- Need deeper reverse engineering

## What We Know

✓ Windows utility does NOT use USB HID
✓ Only USB traffic is device enumeration
✗ Still unknown: How it controls KVM

## Next Steps

1. **Test Windows utility with sleeping PC** (easiest!)
2. Try Process Monitor to see API calls
3. Check if utility has command-line interface
4. Reverse engineer executable as last resort

---

## Alternative Theory: They Don't Control KVM Mode Either

**Possibility:** Windows utility also:
- Just switches video input via DDC/CI
- Relies on "Auto" KVM mode
- Has same sleep computer limitation
- Marketing materials may not mention this limitation

**How to verify:**
Check Windows utility documentation for:
- "KVM must be in Auto mode"
- "Target PC must be awake"
- Known limitations section
