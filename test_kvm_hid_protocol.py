#!/usr/bin/env python3
"""
Test the discovered MSI HID protocol for KVM control

Commands discovered from decompiled Gaming Intelligence:
- KVM mode:
  GET: "58008>0\r" (58 00 8> 0 \r)
  SET: "5b008>VVVV\r" (5b 00 8> VVVV \r) where VVVV is value

KVM mode values (from manual):
- Auto: 0
- Upstream: 1
- Type-C: 2
"""

import hid
import time

# MSI Monitor HID device
VENDOR_ID = 0x1462
PRODUCT_ID = 0x3fa4

def send_hid_command(device, command_str):
    """Send ASCII command string via HID"""
    # Convert ASCII string to bytes
    cmd_bytes = command_str.encode('ascii')

    print(f"Sending: {repr(command_str)} = {cmd_bytes.hex(' ')}")

    # HID reports are typically 64 bytes, pad with zeros
    report = bytearray(65)  # Report ID + 64 bytes
    report[0] = 0  # Report ID
    report[1:1+len(cmd_bytes)] = cmd_bytes

    try:
        device.write(bytes(report))
        print("✓ Command sent")
        return True
    except Exception as e:
        print(f"✗ Failed to send: {e}")
        return False

def read_hid_response(device, timeout_ms=1000):
    """Read HID response"""
    try:
        data = device.read(64, timeout_ms)
        if data:
            # Try to decode as ASCII
            try:
                ascii_data = bytes(data).rstrip(b'\x00').decode('ascii')
                print(f"Response (ASCII): {ascii_data}")
            except:
                print(f"Response (hex): {bytes(data).hex(' ')}")
            return data
        else:
            print("No response received")
            return None
    except Exception as e:
        print(f"Error reading: {e}")
        return None

def get_kvm_mode(device):
    """Get current KVM mode"""
    print("\n=== Getting KVM Mode ===")
    send_hid_command(device, "58008>0\r")
    time.sleep(0.1)
    return read_hid_response(device)

def set_kvm_mode(device, mode):
    """
    Set KVM mode
    mode: 0=Auto, 1=Upstream, 2=Type-C
    """
    mode_names = {0: "Auto", 1: "Upstream", 2: "Type-C"}
    print(f"\n=== Setting KVM Mode to {mode_names.get(mode, 'Unknown')} ===")

    # Format value as 4-digit string
    value_str = f"{mode:04d}"
    command = f"5b008>{value_str}\r"

    send_hid_command(device, command)
    time.sleep(0.2)
    read_hid_response(device)

def main():
    print("MSI Monitor HID KVM Control Test")
    print("=" * 60)

    # Open HID device
    print(f"\nOpening HID device {VENDOR_ID:04x}:{PRODUCT_ID:04x}...")
    device = hid.device()

    try:
        device.open(VENDOR_ID, PRODUCT_ID)
        print(f"✓ Device opened")
        print(f"  Manufacturer: {device.get_manufacturer_string()}")
        print(f"  Product: {device.get_product_string()}")

        # Get current mode
        get_kvm_mode(device)

        # Test: Set to Auto mode (0)
        print("\n" + "="*60)
        input("Press Enter to set KVM to Auto mode (watch your monitor!)...")
        set_kvm_mode(device, 0)

        # Verify
        time.sleep(1)
        get_kvm_mode(device)

        # Test: Set to Upstream mode (1)
        print("\n" + "="*60)
        input("Press Enter to set KVM to Upstream mode...")
        set_kvm_mode(device, 1)

        # Verify
        time.sleep(1)
        get_kvm_mode(device)

        # Test: Set to Type-C mode (2)
        print("\n" + "="*60)
        input("Press Enter to set KVM to Type-C mode...")
        set_kvm_mode(device, 2)

        # Verify
        time.sleep(1)
        get_kvm_mode(device)

        print("\n" + "="*60)
        print("Test complete!")

    except IOError as e:
        print(f"✗ Could not open device: {e}")
        print("Make sure:")
        print("1. Monitor USB cable is connected")
        print("2. udev rules are installed (99-msi-monitor.rules)")
        print("3. You've logged out and back in after installing rules")
        return 1
    finally:
        device.close()

    return 0

if __name__ == "__main__":
    exit(main())
