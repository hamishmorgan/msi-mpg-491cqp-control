#!/usr/bin/env python3
"""
Test sending the ASCII protocol via DDC/CI instead of HID

Theory: The monitor might accept the ASCII commands via DDC/CI
using a vendor-specific VCP code.
"""

import subprocess
import time

def send_ddcci_bytes(vcp_code, data_bytes):
    """Send arbitrary bytes via DDC/CI VCP code"""
    # ddcutil setvcp can take multiple bytes for some codes
    hex_values = ' '.join(f'{b:02x}' for b in data_bytes)
    cmd = f"ddcutil setvcp {vcp_code} {hex_values}"
    print(f"Sending: {cmd}")
    try:
        result = subprocess.run(cmd, shell=True, capture_output=True, text=True)
        if result.returncode == 0:
            print("✓ Success")
            return True
        else:
            print(f"✗ Error: {result.stderr}")
            return False
    except Exception as e:
        print(f"✗ Exception: {e}")
        return False

def test_vendor_codes_with_ascii():
    """Try sending ASCII commands via different vendor VCP codes"""

    # The ASCII command for KVM Upstream mode
    kvm_cmd = b'5b008>0001\r'  # Set Upstream
    cmd_bytes = list(kvm_cmd)

    # Try vendor codes we know exist
    vendor_codes = [
        0xE6,  # We know this exists
        0xF1,  # We know this exists
        0xF4,  # We know this exists
        0xFE,  # We know this exists
        0xFF,  # We know this exists
        0xE0,  # Try others in vendor range
        0xE1,
        0xE2,
        0xE3,
        0xE4,
        0xE5,
    ]

    print("Testing ASCII protocol via DDC/CI vendor codes")
    print("=" * 60)
    print(f"Command: {kvm_cmd}")
    print(f"Bytes: {' '.join(f'{b:02x}' for b in cmd_bytes)}")
    print("=" * 60)

    for vcp_code in vendor_codes:
        print(f"\nTrying VCP 0x{vcp_code:02X}...")

        # Try sending first few bytes (some VCP codes have byte limits)
        for length in [1, 2, 4, 8, len(cmd_bytes)]:
            if length > len(cmd_bytes):
                continue
            print(f"  Sending {length} bytes...")
            send_ddcci_bytes(f"0x{vcp_code:02x}", cmd_bytes[:length])
            time.sleep(0.2)

    print("\n" + "=" * 60)
    print("Test complete. Check if KVM mode changed!")

def test_known_working_code():
    """Test by trying to send command similar to input source switching"""
    print("\n" + "=" * 60)
    print("Testing if monitor accepts multi-byte VCP writes")
    print("=" * 60)

    # We know VCP 0x60 works for input switching
    # Let's see if we can send extra bytes with it
    print("\nTrying VCP 0x60 with extra bytes...")
    test_bytes = [0x11, 0x00, 0x00, 0x00]  # HDMI1 + padding
    send_ddcci_bytes("0x60", test_bytes)

def main():
    test_vendor_codes_with_ascii()
    test_known_working_code()

    print("\n" + "=" * 60)
    print("If nothing worked, the ASCII protocol might need to go")
    print("via a completely different mechanism (not standard DDC/CI)")
    print("=" * 60)

if __name__ == "__main__":
    main()
