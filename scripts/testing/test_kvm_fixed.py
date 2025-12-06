#!/usr/bin/env python3
"""
Test KVM control with CORRECT report ID from USB capture analysis.

Key finding: Windows uses Report ID 0x01, not 0x00!
"""

import hid
import time
import sys

VID = 0x1462
PID = 0x3FA4

def send_command(device, command_str):
    """Send command with Report ID 0x01 (not 0x00!)"""
    cmd_bytes = command_str.encode('ascii')

    # Report structure from capture:
    # Byte 0: Report ID = 0x01
    # Bytes 1-11: Command string (e.g., "5b008>0001\r")
    # Remaining: Zero padding to 64 bytes
    report = bytearray(65)  # Report ID + 64 bytes payload
    report[0] = 0x01  # CRITICAL: Report ID must be 0x01, not 0x00!
    report[1:1+len(cmd_bytes)] = cmd_bytes

    print(f"Sending: {repr(command_str)}")
    print(f"  Hex: {report[:len(cmd_bytes)+1].hex(' ')}")

    try:
        bytes_written = device.write(bytes(report))
        print(f"  ✓ Wrote {bytes_written} bytes")
        return True
    except Exception as e:
        print(f"  ✗ Error: {e}")
        return False

def set_kvm_mode(device, mode):
    """
    Set KVM mode using exact format from USB capture.

    Args:
        mode: 0=Auto, 1=Upstream, 2=Type-C
    """
    value = f"{mode:04d}"
    command = f"5b008>{value}\r"
    return send_command(device, command)

def get_feature(device, feature_code):
    """Send GET command for a feature (58 prefix)"""
    command = f"58{feature_code:04X}0\r"
    return send_command(device, command)

def main():
    print("MSI MPG 491CQP - KVM Control Test (Fixed Report ID)")
    print("=" * 60)

    # Open device
    try:
        device = hid.device()
        device.open(VID, PID)
        print(f"✓ Opened device {VID:04x}:{PID:04x}")
        print(f"  Manufacturer: {device.get_manufacturer_string()}")
        print(f"  Product: {device.get_product_string()}")
        print()
    except Exception as e:
        print(f"✗ Failed to open device: {e}")
        return 1

    try:
        if len(sys.argv) > 1:
            mode_name = sys.argv[1].lower()
            mode_map = {
                'auto': 0,
                'upstream': 1,
                'typec': 2,
                'type-c': 2,
            }

            if mode_name not in mode_map:
                print(f"Unknown mode: {mode_name}")
                print("Usage: test_kvm_fixed.py [auto|upstream|typec]")
                return 1

            mode = mode_map[mode_name]
            mode_names = ['Auto', 'Upstream', 'Type-C']

            print(f"Setting KVM to: {mode_names[mode]}")
            print("-" * 60)

            # Optionally send GET commands first (like Windows does)
            # Uncomment if needed:
            # print("\nSending preliminary GET commands...")
            # for code in [0x0019, 0x0028, 0x002A, 0x0050, 0x0060]:
            #     get_feature(device, code)
            #     time.sleep(0.01)
            # print()

            # Send KVM command
            success = set_kvm_mode(device, mode)

            if success:
                print()
                print(f"✓ Command sent successfully!")
                print(f"  Check if KVM mode changed to {mode_names[mode]}")
            else:
                print()
                print("✗ Command failed")
                return 1
        else:
            print("Testing all KVM modes...")
            print("-" * 60)

            modes = [
                (0, "Auto"),
                (1, "Upstream"),
                (2, "Type-C"),
            ]

            for mode, name in modes:
                print(f"\n{name} mode:")
                set_kvm_mode(device, mode)
                input("  Press Enter after verifying (or Ctrl+C to stop)...")

    finally:
        device.close()
        print("\nDevice closed.")

    return 0

if __name__ == '__main__':
    sys.exit(main())
