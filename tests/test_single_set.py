#!/usr/bin/env python3
"""
Single SET command test - for interactive use

Usage:
  python test_single_set.py <feature> <test_value>

Example:
  python test_single_set.py 400 75  # Test brightness at 75%
"""

import hid
import time
import sys

class MonitorController:
    """USB HID controller for MSI MPG 491CQP monitor"""

    VID = 0x1462
    PID = 0x3FA4
    REPORT_ID = 0x01

    def __init__(self):
        self.dev = None

    def connect(self):
        """Connect to monitor USB HID device"""
        try:
            self.dev = hid.device()
            self.dev.open(self.VID, self.PID)
            print(f"✓ Connected to MSI Gaming Controller ({self.VID:04x}:{self.PID:04x})")
            return True
        except Exception as e:
            print(f"✗ Failed to connect: {e}")
            print(f"\nMake sure:")
            print(f"  - Monitor is powered on")
            print(f"  - USB cable is connected")
            print(f"  - You have udev permissions (check 99-msi-monitor.rules)")
            return False

    def disconnect(self):
        """Disconnect from device"""
        if self.dev:
            self.dev.close()

    def send_command(self, cmd: str) -> bool:
        """Send USB HID command"""
        try:
            report = bytearray(65)
            report[0] = self.REPORT_ID
            cmd_bytes = (cmd + '\r').encode('ascii')
            report[1:1+len(cmd_bytes)] = cmd_bytes
            self.dev.write(bytes(report))
            return True
        except Exception as e:
            print(f"✗ Send failed: {e}")
            return False

    def read_response(self, timeout_ms: int = 1000):
        """Read response from monitor"""
        try:
            time.sleep(0.05)
            response = self.dev.read(64, timeout_ms=timeout_ms)

            if not response:
                return None

            if isinstance(response, list):
                response = bytes(response)

            ascii_data = response.decode('ascii', errors='ignore').rstrip('\x00')
            return ascii_data

        except Exception as e:
            print(f"✗ Read failed: {e}")
            return None

    def get_value(self, feature: str):
        """Get current value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400" for brightness)
        """
        cmd = f"58{feature}"
        print(f"  Sending GET: {cmd}")

        if not self.send_command(cmd):
            return None

        response = self.read_response()

        if not response:
            print(f"  No response")
            return None

        print(f"  Response: {response}")

        # Skip Report ID byte (\x01) at start
        if response and response[0] == '\x01':
            response = response[1:]

        if response.startswith('5600-'):
            print(f"  ✗ Error: Unsupported command")
            return None

        if response.startswith('5b00'):
            # Response format: 5b00{feature}{value}\r
            # Extract everything after 5b00
            data = response[4:].split('\r')[0]  # Remove prefix and \r

            # Value is the last 4 characters
            if len(data) >= 4:
                value = data[-4:]
                return value

        print(f"  ⚠ Unexpected response format")
        return None

    def set_value(self, feature: str, value: str) -> bool:
        """Set value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400" for brightness)
            value: Decimal value (0-999)

        Protocol:
            SET command format: [5b][feature_5chars][value_3digits]\\r
            Feature codes are 5-character hex in MSI encoding (0-9:;<=>?)
        """
        value_str = f"{int(value):03d}"  # 3-digit decimal
        cmd = f"5b{feature}{value_str}"
        print(f"  Sending SET: {cmd}")

        if not self.send_command(cmd):
            return False

        # Read SET response (should be "5600+\r" for success)
        set_response = self.read_response()
        if set_response:
            print(f"  SET response: {set_response.strip()}")

        time.sleep(0.5)  # Wait for setting to fully apply
        return True


def main():
    if len(sys.argv) < 3:
        print("Usage: python test_single_set.py <feature> <test_value>")
        print("\nExamples:")
        print("  python test_single_set.py 00400 75    # Brightness to 75%")
        print("  python test_single_set.py 00410 80    # Contrast to 80%")
        print("  python test_single_set.py 00420 3     # Sharpness to level 3")
        print("  python test_single_set.py 008>0 0     # KVM mode to AUTO")
        print("\nNote: Feature codes are 5 characters (hex in MSI encoding)")
        print("      Special chars :;<=>? represent hex digits A-F")
        sys.exit(1)

    feature = sys.argv[1]
    test_value = int(sys.argv[2])

    print("="*70)
    print(f"Testing SET command: Feature {feature}, Value {test_value:03d}")
    print("="*70)

    controller = MonitorController()
    if not controller.connect():
        sys.exit(1)

    try:
        # Step 1: Get current value
        print("\n[1/4] Getting current value...")
        original = controller.get_value(feature)

        if original is None:
            print("✗ Failed to read current value")
            sys.exit(1)

        print(f"✓ Current value: {original}")

        # Step 2: Set new value
        print(f"\n[2/4] Setting to {test_value:04d}...")
        if not controller.set_value(feature, str(test_value)):
            print("✗ Failed to send SET command")
            sys.exit(1)

        print("✓ SET command sent")

        # Step 3: Read back to verify
        print("\n[3/4] Reading back to verify...")
        readback = controller.get_value(feature)

        if readback is None:
            print("✗ Failed to read back")
        else:
            expected = f"{test_value:04d}"
            if readback == expected:
                print(f"✓ Verified: {readback} (matches expected)")
            else:
                print(f"⚠ Read {readback}, expected {expected}")

        # Step 4: Instructions for user
        print(f"\n[4/4] PLEASE CHECK THE MONITOR:")
        print(f"  → Did the setting change as expected?")
        print(f"  → Check the monitor display or OSD")
        print(f"\n  Original value was: {original}")
        print(f"  Test value set to:  {test_value:04d}")
        print(f"  Readback shows:     {readback}")

        print(f"\n{'='*70}")
        print("Test complete - original value NOT restored")
        print("(Run with original value to restore if needed)")
        print(f"{'='*70}\n")

    finally:
        controller.disconnect()


if __name__ == '__main__':
    main()
