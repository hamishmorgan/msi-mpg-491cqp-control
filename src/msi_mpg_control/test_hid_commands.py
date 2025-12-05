#!/usr/bin/env python3
"""
Test sending commands to MSI HID device to find KVM control.

The Windows utility likely sends HID output reports or feature reports.
Let's try common patterns and see what happens.
"""

import hid
import time
import sys


VENDOR_ID = 0x1462
PRODUCT_ID = 0x3FA4


# Common HID report patterns for KVM controls
TEST_COMMANDS = [
    # Pattern: Report ID, Command/Mode byte, Value, Padding...

    # Try report ID 0x01 with different commands
    ([0x01, 0x00, 0x00] + [0x00] * 61, "Report 1: All zeros"),
    ([0x01, 0x01, 0x00] + [0x00] * 61, "Report 1: Cmd 0x01"),
    ([0x01, 0x02, 0x00] + [0x00] * 61, "Report 1: Cmd 0x02"),
    ([0x01, 0x03, 0x00] + [0x00] * 61, "Report 1: Cmd 0x03"),

    # Try report ID 0x02
    ([0x02, 0x00, 0x00] + [0x00] * 61, "Report 2: All zeros"),
    ([0x02, 0x01, 0x00] + [0x00] * 61, "Report 2: Cmd 0x01"),
    ([0x02, 0x02, 0x00] + [0x00] * 61, "Report 2: Cmd 0x02"),

    # Pattern from other KVM switches: Magic header + command
    ([0x5A, 0xA5, 0x01, 0x00] + [0x00] * 60, "Magic 0x5AA5 + Port 1"),
    ([0x5A, 0xA5, 0x02, 0x00] + [0x00] * 60, "Magic 0x5AA5 + Port 2"),
    ([0x5A, 0xA5, 0x03, 0x00] + [0x00] * 60, "Magic 0x5AA5 + Port 3"),

    # MSI-specific magic numbers (from MSI RGB controllers)
    ([0x52, 0x01, 0x00, 0x00] + [0x00] * 60, "MSI Magic 0x52 + Port 1"),
    ([0x52, 0x02, 0x00, 0x00] + [0x00] * 60, "MSI Magic 0x52 + Port 2"),

    # Simple port selection
    ([0x01] + [0x00] * 63, "Port 1 (0x01)"),
    ([0x02] + [0x00] * 63, "Port 2 (0x02)"),
    ([0x03] + [0x00] * 63, "Port 3 (0x03)"),
]


def send_command(device, command, description):
    """Send command to HID device and check for response"""
    print(f"\nTesting: {description}")
    print(f"  Sending: {' '.join(f'{b:02x}' for b in command[:16])}...")

    try:
        # Send as output report
        bytes_written = device.write(bytes(command))
        print(f"  ✓ Sent {bytes_written} bytes")

        # Try to read response
        time.sleep(0.1)
        response = device.read(64, timeout_ms=500)
        if response:
            print(f"  Response: {' '.join(f'{b:02x}' for b in response[:16])}")

        return True
    except Exception as e:
        print(f"  ✗ Error: {e}")
        return False


def main():
    print("="*70)
    print("MSI MPG 491CQP - HID Command Testing")
    print("="*70)
    print("\nAttempting to send commands to HID device to trigger KVM switch")
    print("\n⚠️  WATCH YOUR MONITOR!")
    print("⚠️  Look for KVM mode changes or input switches")
    print()

    # Open device
    try:
        device = hid.device()
        device.open(VENDOR_ID, PRODUCT_ID)
        print(f"✓ Connected to: {device.get_manufacturer_string()}")
        print(f"  Product: {device.get_product_string()}")
        print(f"  Serial: {device.get_serial_number_string()}")
    except Exception as e:
        print(f"✗ Failed to open device: {e}")
        print("\nMake sure:")
        print("  1. udev rules are installed")
        print("  2. Monitor USB is connected")
        return 1

    print("\n" + "="*70)
    print("Starting command tests...")
    print("="*70)

    input("\nPress Enter to begin (Ctrl+C to abort)...")

    try:
        for command, description in TEST_COMMANDS:
            send_command(device, command, description)

            # Ask after each command
            response = input("  Did anything change? (y/n/s=stop): ").lower()
            if response == 'y':
                print(f"\n{'!'*70}")
                print(f"!!! FOUND IT! Command: {description}")
                print(f"!!! Bytes: {' '.join(f'{b:02x}' for b in command[:16])}")
                print(f"{'!'*70}")

                # Save to file
                with open('kvm_command_found.txt', 'w') as f:
                    f.write(f"Command: {description}\n")
                    f.write(f"Bytes: {bytes(command).hex()}\n")
                print("\nSaved to kvm_command_found.txt")
                break
            elif response == 's':
                print("\nStopping tests.")
                break

            time.sleep(0.5)  # Brief pause between commands

    except KeyboardInterrupt:
        print("\n\nTest interrupted.")
    finally:
        device.close()
        print("\nDevice closed.")

    print("\n" + "="*70)
    print("Test complete.")
    print("="*70)
    print("\nIf nothing worked, next step: Capture Windows utility USB traffic")

    return 0


if __name__ == "__main__":
    sys.exit(main())
