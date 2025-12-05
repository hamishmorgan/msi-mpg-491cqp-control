#!/usr/bin/env python3
"""
KVM switcher with Wake-on-LAN support.

Wakes target computer before switching to avoid the sleep problem.
"""

import subprocess
import time
import sys
from enum import IntEnum


class Input(IntEnum):
    """Video input sources"""
    DP1 = 0x0F
    DP2 = 0x10
    HDMI1 = 0x11
    HDMI2 = 0x12


# Configuration: MAC addresses for each input
# Edit these to match your computers
WOL_MACS = {
    Input.HDMI1: "AA:BB:CC:DD:EE:F1",  # Replace with actual MAC
    Input.HDMI2: "AA:BB:CC:DD:EE:F2",  # Replace with actual MAC
    Input.DP1: "AA:BB:CC:DD:EE:F3",    # Replace with actual MAC
    Input.DP2: None,                    # No WoL for this input
}

# Wait time after WoL before switching (seconds)
WAKE_DELAY = 3


def send_wol(mac_address):
    """Send Wake-on-LAN magic packet"""
    if not mac_address:
        return False

    try:
        # Try wakeonlan command first
        result = subprocess.run(
            ['wakeonlan', mac_address],
            capture_output=True,
            timeout=5
        )
        if result.returncode == 0:
            print(f"  ✓ Sent WoL packet to {mac_address}")
            return True
    except FileNotFoundError:
        print("  ⚠ wakeonlan not installed (sudo apt install wakeonlan)")
    except Exception as e:
        print(f"  ✗ WoL failed: {e}")

    return False


def switch_input(target: Input, use_wol=True):
    """Switch to target input, optionally waking computer first"""

    print(f"\nSwitching to {target.name}...")

    # Wake computer if configured
    if use_wol and target in WOL_MACS and WOL_MACS[target]:
        print(f"  Waking computer...")
        if send_wol(WOL_MACS[target]):
            print(f"  Waiting {WAKE_DELAY}s for computer to wake...")
            time.sleep(WAKE_DELAY)
    elif use_wol and target in WOL_MACS:
        print(f"  (No WoL configured for {target.name})")

    # Switch video input via DDC/CI
    print(f"  Switching video input...")
    try:
        result = subprocess.run(
            ['ddcutil', 'setvcp', '60', f'0x{target.value:02x}'],
            capture_output=True,
            timeout=5
        )
        if result.returncode == 0:
            print(f"  ✓ Switched to {target.name}")
            print(f"\n  USB will follow in ~5 seconds (Auto mode)")
            return True
        else:
            print(f"  ✗ Switch failed: {result.stderr.decode()}")
            return False
    except Exception as e:
        print(f"  ✗ Error: {e}")
        return False


def get_current_input():
    """Get current video input"""
    try:
        result = subprocess.run(
            ['ddcutil', 'getvcp', '60'],
            capture_output=True,
            text=True,
            timeout=5
        )
        if result.returncode == 0:
            # Parse output to find current input
            output = result.stdout
            if 'sl=0x11' in output:
                return Input.HDMI1
            elif 'sl=0x12' in output:
                return Input.HDMI2
            elif 'sl=0x0f' in output:
                return Input.DP1
            elif 'sl=0x10' in output:
                return Input.DP2
    except Exception:
        pass
    return None


def main():
    import argparse

    parser = argparse.ArgumentParser(
        description="MSI Monitor KVM switcher with Wake-on-LAN support"
    )
    parser.add_argument(
        'input',
        choices=['hdmi1', 'hdmi2', 'dp1', 'dp2', 'status'],
        help='Target input or "status" to show current input'
    )
    parser.add_argument(
        '--no-wol',
        action='store_true',
        help='Skip Wake-on-LAN (just switch input)'
    )

    args = parser.parse_args()

    if args.input == 'status':
        current = get_current_input()
        if current:
            print(f"Current input: {current.name}")
        else:
            print("Could not detect current input")
        return 0

    # Map input name to enum
    input_map = {
        'hdmi1': Input.HDMI1,
        'hdmi2': Input.HDMI2,
        'dp1': Input.DP1,
        'dp2': Input.DP2,
    }

    target = input_map[args.input]

    # Check if WoL is configured
    if not args.no_wol and target in WOL_MACS and not WOL_MACS[target]:
        print(f"\n⚠ Warning: No Wake-on-LAN configured for {target.name}")
        print(f"Edit WOL_MACS in this script to add MAC address")
        print()

    if switch_input(target, use_wol=not args.no_wol):
        return 0
    else:
        return 1


if __name__ == "__main__":
    sys.exit(main())
