#!/usr/bin/env python3
"""
Test vendor VCP codes to find KVM control mechanism.

Tests writing different values to vendor codes 0xE6, 0xF1, 0xF4, 0xFE, 0xFF
to see if any of them control the KVM upstream port selection.
"""

import subprocess
import time
import sys


VENDOR_CODES = {
    0xE6: "Vendor E6",
    0xF1: "Vendor F1",
    0xF4: "Vendor F4",
    0xFE: "Vendor FE",
    0xFF: "Vendor FF",
}

# Possible values that might map to KVM modes
# Common patterns: 0x00=Off/Auto, 0x01=Port1, 0x02=Port2, 0x03=Port3
TEST_VALUES = [0x00, 0x01, 0x02, 0x03, 0x04]


def read_vcp(code):
    """Read VCP code value"""
    try:
        result = subprocess.run(
            ['ddcutil', 'getvcp', f'0x{code:02x}'],
            capture_output=True,
            text=True,
            timeout=5
        )
        return result.stdout.strip()
    except Exception as e:
        return f"Error: {e}"


def write_vcp(code, value):
    """Write VCP code value"""
    try:
        result = subprocess.run(
            ['ddcutil', 'setvcp', f'0x{code:02x}', f'0x{value:02x}'],
            capture_output=True,
            text=True,
            timeout=5
        )
        return result.returncode == 0
    except Exception as e:
        print(f"Error writing: {e}")
        return False


def test_code(code, name):
    """Test a vendor code with different values"""
    print(f"\n{'='*70}")
    print(f"Testing {name} (0x{code:02X})")
    print(f"{'='*70}")

    # Read initial value
    print(f"\nInitial value:")
    initial = read_vcp(code)
    print(f"  {initial}")

    # Save initial state
    print(f"\n⚠️  WATCH YOUR MONITOR OSD!")
    print(f"⚠️  Look for KVM mode changes (Auto → Upstream/Type-C)")
    print(f"\nPress Enter to start testing, or Ctrl+C to skip...")
    try:
        input()
    except KeyboardInterrupt:
        print("\nSkipped.")
        return None

    results = {}

    # Test each value
    for value in TEST_VALUES:
        print(f"\nWriting 0x{value:02X}...")

        if write_vcp(code, value):
            time.sleep(2)  # Give monitor time to react

            new_val = read_vcp(code)
            print(f"  Read back: {new_val}")

            # Ask user if KVM mode changed
            response = input(f"  Did KVM mode change in OSD? (y/n/s=skip): ").lower()

            if response == 's':
                print("Skipping remaining values for this code.")
                break
            elif response == 'y':
                results[value] = "KVM_CHANGED"
                print(f"  ✓ KVM mode changed with value 0x{value:02X}!")
            else:
                results[value] = "NO_CHANGE"
        else:
            print(f"  ✗ Write failed")
            results[value] = "WRITE_FAILED"

    # Restore initial value if possible
    if results and any(r == "KVM_CHANGED" for r in results.values()):
        print(f"\n{'!'*70}")
        print(f"!!! FOUND: Code 0x{code:02X} affects KVM mode !!!")
        print(f"{'!'*70}")
        return code

    return None


def main():
    print("="*70)
    print("MSI MPG 491CQP - KVM Control VCP Code Test")
    print("="*70)
    print()
    print("This script will test vendor VCP codes to find KVM control.")
    print()
    print("BEFORE STARTING:")
    print("1. Make sure KVM is in Auto mode")
    print("2. Position OSD so you can see KVM mode setting")
    print("3. Watch for changes when values are written")
    print()
    print("We'll test codes: " + ", ".join(f"0x{c:02X}" for c in VENDOR_CODES.keys()))
    print()

    input("Press Enter to begin testing...")

    found_codes = []

    for code, name in VENDOR_CODES.items():
        result = test_code(code, name)
        if result:
            found_codes.append((code, name))

    # Summary
    print(f"\n\n{'='*70}")
    print("TEST SUMMARY")
    print(f"{'='*70}")

    if found_codes:
        print("\n✓ Found codes that control KVM:")
        for code, name in found_codes:
            print(f"  - 0x{code:02X} ({name})")
        print("\nNext steps:")
        print("1. Document the value mappings (which value = which KVM mode)")
        print("2. Update msi_kvm.py to use this code")
        print("3. Test switching KVM while video input is off")
    else:
        print("\n✗ No codes found that control KVM mode")
        print("\nThis means:")
        print("- KVM mode can only be changed via OSD")
        print("- Must use Wake-on-LAN or other workarounds for sleep issue")
        print("- 'Auto' mode is the only DDC/CI-compatible option")

    print()


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\nTest interrupted by user.")
        sys.exit(1)
