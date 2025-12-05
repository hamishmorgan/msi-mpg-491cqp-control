#!/usr/bin/env python3
"""
Test sending initialization commands before KVM commands

Theory: The _Initial() function might send a handshake/unlock command
"""

import hid
import time

VENDOR_ID = 0x1462
PRODUCT_ID = 0x3fa4

def send_hid_cmd(device, cmd_str, description=""):
    """Send command via HID"""
    if description:
        print(f"  {description}")
    cmd_bytes = cmd_str.encode('ascii') if isinstance(cmd_str, str) else cmd_str
    report = bytearray(64)
    report[0:len(cmd_bytes)] = cmd_bytes
    device.write(bytes(report))
    time.sleep(0.1)

def test_init_sequences(device):
    """Try different initialization sequences"""

    sequences = [
        ("Init: Get device info", [
            "58000000\r",  # Potential "get info" command
            "5b008>0001\r",  # Then set KVM Upstream
        ]),
        ("Init: Get version", [
            "580000F0\r",  # Potential version query
            "5b008>0001\r",
        ]),
        ("Init: Enable command mode", [
            "5b00AAAA\r",  # Potential unlock/enable
            "5b008>0001\r",
        ]),
        ("Init: Send special prefix", [
            "5b000001\r",  # Potential "begin" command
            "5b008>0001\r",  # Then KVM command
            "5b000000\r",  # Potential "end" command
        ]),
        ("Init: Double command", [
            "5b008>0001\r",  # Send twice
            "5b008>0001\r",
        ]),
        ("Try GetCMD first", [
            "58008>0\r",  # GET current KVM mode
            "5b008>0001\r",  # Then SET
        ]),
        ("Try longer command", [
            "5b008>00010000\r",  # Extra padding
        ]),
    ]

    for name, cmds in sequences:
        print(f"\n{'='*60}")
        print(f"Testing: {name}")
        print('='*60)
        for cmd in cmds:
            send_hid_cmd(device, cmd, f"Sending: {repr(cmd)}")

        time.sleep(1)
        response = input("Did KVM mode change? (y/n/q to quit): ")
        if response.lower() == 'y':
            print("\n" + "!"*60)
            print(f"SUCCESS! Sequence that worked: {name}")
            print(f"Commands: {cmds}")
            print("!"*60)
            return True
        elif response.lower() == 'q':
            return False

    return False

def main():
    print("MSI Monitor - Testing with Initialization Sequences")
    print("=" * 60)

    device = hid.device()
    try:
        device.open(VENDOR_ID, PRODUCT_ID)
        print(f"✓ Device opened: {device.get_product_string()}\n")

        if not test_init_sequences(device):
            print("\nNo working sequence found.")
            print("\nThis suggests the protocol might need:")
            print("1. A specific driver/kernel module")
            print("2. Windows-specific HID API calls")
            print("3. Or it really does use DDC/CI with a method we haven't found")

    except IOError as e:
        print(f"✗ Could not open device: {e}")
        return 1
    finally:
        device.close()

    return 0

if __name__ == "__main__":
    exit(main())
