# Hardware KVM Switcher Design

## Goal
Build a small external device with a button that switches KVM inputs without requiring software on each computer.

## Critical Question: DDC/CI on Inactive Inputs?

**Must test:** Can the monitor respond to DDC/CI commands from an HDMI port that is NOT the currently active input?

### Test Procedure

1. **Setup:**
   - Connect test device to HDMI-2 (or DP-1/DP-2)
   - Switch monitor to different input (e.g., HDMI-1)
   - Install ddcutil on test device

2. **Test from inactive input:**
   ```bash
   # From device on HDMI-2 (while HDMI-1 is active)
   ddcutil detect                  # Can we see the monitor?
   ddcutil getvcp 60               # Can we read current input?
   ddcutil setvcp 60 0x12          # Can we switch to HDMI-2?
   ```

3. **Expected Results:**
   - ✓ **Works:** Monitor responds from inactive input → Hardware switcher is viable!
   - ✗ **Fails:** Only active input responds → Need different approach

### Test Results
- [ ] Tested from HDMI-2 while HDMI-1 active
- [ ] Tested from DP-1 while HDMI-1 active
- [ ] Tested from DP-2 while HDMI-1 active

**Outcome:** _[To be filled after testing]_

---

## Hardware Design Options

### If DDC/CI Works on Inactive Inputs

#### Option 1: Raspberry Pi Zero 2 W (Recommended)

**Hardware:**
- Raspberry Pi Zero 2 W (~$15)
- Momentary push button
- Micro HDMI to HDMI cable
- Optional: Case with button

**Connection:**
```
Pi Zero → HDMI Port (any unused port)
Button → GPIO Pin (e.g., GPIO 17 + GND)
Power → USB-C 5V
```

**Software:**
```bash
# Install on Pi
sudo apt update
sudo apt install ddcutil python3

# Python script on Pi
import RPi.GPIO as GPIO
import subprocess

BUTTON_PIN = 17
INPUTS = [0x11, 0x12, 0x0f, 0x10]  # HDMI1, HDMI2, DP1, DP2
current = 0

def switch_input():
    global current
    current = (current + 1) % len(INPUTS)
    subprocess.run(['ddcutil', 'setvcp', '60', hex(INPUTS[current])])

GPIO.setmode(GPIO.BCM)
GPIO.setup(BUTTON_PIN, GPIO.IN, pull_up_down=GPIO.PUD_UP)
GPIO.add_event_detect(BUTTON_PIN, GPIO.FALLING, callback=switch_input, bouncetime=300)

# Keep running
import signal
signal.pause()
```

**Features:**
- Single button cycles through inputs
- Can add WiFi web interface
- Can auto-switch based on network activity detection
- Easy to update/modify

**Pros:**
- Simple, uses existing tools (ddcutil)
- Full Linux environment
- Easy to debug
- WiFi for remote control

**Cons:**
- Overkill (full Linux for button press)
- Uses one HDMI port permanently
- ~5W power draw

---

#### Option 2: ESP32 + HDMI DDC Interface

**Hardware:**
- ESP32 dev board (~$5)
- HDMI female connector or breakout
- 5V ↔ 3.3V level shifter (for DDC I2C)
- Push button
- Small enclosure

**Connection:**
```
HDMI DDC SDA (Pin 16) → Level Shifter → ESP32 GPIO 21
HDMI DDC SCL (Pin 15) → Level Shifter → ESP32 GPIO 22
HDMI +5V (Pin 18) → Level Shifter HV
HDMI GND (Pin 17) → GND
ESP32 3.3V → Level Shifter LV
Button → GPIO 4 + GND
```

**Software:**
- Implement DDC/CI protocol over I2C
- Reference: DDC/CI spec or reverse engineer ddcutil
- Libraries: ESP32 I2C master mode

**Pros:**
- Much smaller and lower power
- Cheaper (~$10 total)
- Can add WiFi/Bluetooth control
- Dedicated device (no OS overhead)

**Cons:**
- Need to implement DDC/CI protocol
- Hardware wiring required (HDMI breakout)
- Voltage level shifting needed
- More complex debugging

---

#### Option 3: Network-Based Switcher (Pi Zero W)

**Concept:**
- Pi connects to network (WiFi) AND monitor (HDMI)
- Web interface or API for control
- Can be triggered from any computer on network

**Use cases:**
- Button on desk (network connected)
- Keyboard shortcut on any computer
- Voice control (Home Assistant integration)
- Auto-switch based on network activity

**Advantage:** Don't need software on each computer, but can still control from them

---

### If DDC/CI Does NOT Work on Inactive Inputs

#### Fallback 1: HDMI CEC (Consumer Electronics Control)

Test if monitor supports CEC:
```bash
sudo apt install cec-utils
cec-client -l        # List devices
echo "scan" | cec-client -s -d 1
```

Some monitors respond to CEC from inactive inputs.

#### Fallback 2: Active HDMI Switcher with DDC Injection

- Build device that acts as active HDMI input
- Receives one "real" input
- Passes through to monitor
- Can inject DDC/CI commands into the HDMI stream
- More complex but guaranteed to work

#### Fallback 3: IR Blaster

- Last resort: Emulate monitor remote control
- IR LED pointed at monitor
- Sends same codes as physical remote
- Works but inelegant

---

## Recommended Development Path

1. **Test DDC/CI on inactive inputs** (see test procedure above)

2. **If it works:**
   - Start with Pi Zero 2 W for proof of concept
   - Simple Python script + button
   - Test and refine
   - Optional: Migrate to ESP32 for smaller/cheaper version

3. **If it doesn't work:**
   - Test HDMI CEC
   - Consider network-based approach
   - Fallback to IR if necessary

4. **Future enhancements:**
   - Multi-button (one per input)
   - LED indicators for current input
   - Web interface
   - Home automation integration
   - Auto-switch on USB activity detection

---

## Power Options

### For Pi Zero
- USB-C power (shared with one computer)
- Monitor USB port (if provides enough power)
- Dedicated power supply

### For ESP32
- USB power from monitor
- CR2032 battery (with deep sleep)
- 5V from HDMI port (risky, not recommended)

---

## Enclosure Ideas

1. **3D printed case**
   - Mounting for Pi/ESP32
   - Button on top
   - HDMI connector on back

2. **HDMI "dongle" style**
   - Plugs directly into monitor HDMI port
   - Button on side
   - Very compact

3. **Desk button box**
   - Large tactile button
   - Cable to monitor
   - Premium feel

---

## Cost Estimates

| Approach | Cost | Complexity | Power |
|----------|------|------------|-------|
| Pi Zero 2 W | $15-25 | Low | ~5W |
| ESP32 Custom | $10-15 | Medium | <1W |
| Network Bridge | $20-30 | Low | ~5W |

---

## Next Steps

1. [ ] Test DDC/CI from inactive HDMI input
2. [ ] Document test results
3. [ ] Choose hardware platform based on results
4. [ ] Order components
5. [ ] Build prototype
6. [ ] Test and iterate
