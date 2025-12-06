# Sleep Computer Wake-Up Workarounds

## The Problem

**KVM "Auto" mode won't switch USB without active video signal:**

```
Switch to sleeping PC → No video → USB doesn't switch → Can't wake with keyboard → Switches back
```

## Root Cause

- **Auto mode** requires active video before switching USB
- **KVM mode** (Auto/Upstream/Type-C) cannot be controlled via DDC/CI
- **No vendor VCP codes** affect KVM mode (tested 0xE6, 0xF1, 0xF4, 0xFE, 0xFF)

## Solutions

### Option 1: Wake-on-LAN (Recommended)

**Wake computer via network, then switch inputs**

#### Setup

1. **Enable WoL on each computer:**
   ```bash
   # Find network interface
   ip link

   # Enable WoL (replace eth0 with your interface)
   sudo ethtool -s eth0 wol g

   # Make permanent (add to /etc/network/interfaces or systemd)
   ```

2. **Install wakeonlan:**
   ```bash
   sudo apt install wakeonlan
   ```

3. **Get MAC addresses:**
   ```bash
   ip link show | grep ether
   ```

4. **Configure script:**
   Edit `src/msi_mpg_control/kvm_with_wake.py`:
   ```python
   WOL_MACS = {
       Input.HDMI1: "AA:BB:CC:DD:EE:F1",  # Your PC 1 MAC
       Input.HDMI2: "AA:BB:CC:DD:EE:F2",  # Your PC 2 MAC
       Input.DP1: "AA:BB:CC:DD:EE:F3",    # Your PC 3 MAC
   }
   ```

#### Usage

```bash
# Switch with automatic wake
uv run msi-kvm-wake hdmi2

# Switch without wake (if already awake)
uv run msi-kvm-wake hdmi2 --no-wol

# Check current input
uv run msi-kvm-wake status
```

**Pros:**
- Solves the problem completely
- Works reliably
- No manual intervention

**Cons:**
- Requires WoL setup on each PC
- Needs network connectivity
- Doesn't work if PC network is off

---

### Option 2: Manual KVM Mode

**Set KVM to specific upstream port via OSD**

#### When to Use
- One computer is always primary
- Other computers stay awake
- Don't mind occasional OSD adjustments

#### Setup
1. Go into monitor OSD
2. Set KVM to "Upstream" (current port) or "Type-C"
3. USB stays on that port regardless of video

**Pros:**
- No software needed
- Works 100% reliably

**Cons:**
- Have to change via OSD when switching primary computer
- Defeats automatic USB switching

---

### Option 3: Keep Computers Awake

**Disable sleep on all computers**

```bash
# Linux - disable sleep
sudo systemctl mask sleep.target suspend.target

# Or set via power settings
```

**Pros:**
- Simple
- No additional setup

**Cons:**
- Higher power consumption
- Not environmentally friendly
- Doesn't help with shut down computers

---

### Option 4: Hardware KVM Button (Future)

**Build dedicated device that:**
1. Sends WoL packet
2. Waits for wake
3. Switches video via DDC/CI

See `HARDWARE-KVM-SWITCHER.md` for design.

**Pros:**
- One button does everything
- No software on computers
- Elegant solution

**Cons:**
- Requires hardware build
- Still needs WoL on PCs

---

## Recommendation

**For most users: Wake-on-LAN (Option 1)**

1. **One-time setup:**
   - Enable WoL on each PC
   - Configure MAC addresses in script

2. **Daily use:**
   ```bash
   uv run msi-kvm-wake hdmi2  # Just works!
   ```

3. **For hardware button:**
   - Build device with Pi Zero
   - Have it run same WoL + DDC/CI sequence
   - See `HARDWARE-KVM-SWITCHER.md`

---

## Testing WoL Setup

```bash
# Test WoL from command line
wakeonlan AA:BB:CC:DD:EE:FF

# If PC wakes, WoL is working!
# If not, check BIOS settings and network driver
```

### Common WoL Issues

1. **BIOS setting disabled**
   - Enable "Wake on LAN" in BIOS
   - Enable "Resume by PCI/PCIe Device"

2. **Network driver not configured**
   ```bash
   sudo ethtool eth0 | grep Wake-on
   # Should show: Wake-on: g
   ```

3. **Windows fast startup**
   - Disable "Fast Startup" in Windows
   - Network card powered off during fast startup

4. **Switch/router blocks WoL**
   - Some switches filter WoL packets
   - Use broadcast address if needed
