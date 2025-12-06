#!/usr/bin/env python3
"""
MSI MPG 491CQP KVM Control Library

Provides programmatic control of the monitor's KVM functionality via DDC/CI.
"""

import subprocess
import re
from enum import IntEnum
from typing import Optional
import hid


class Input(IntEnum):
    """Video input sources"""
    DP1 = 0x0F
    DP2 = 0x10
    HDMI1 = 0x11
    HDMI2 = 0x12


class KVMMode(IntEnum):
    """KVM switching modes"""
    AUTO = 0       # Auto-switch based on active video input
    UPSTREAM = 1   # Fixed to upstream port
    TYPEC = 2      # Fixed to Type-C port


class MSI_MPG_491CQP:
    """Controller for MSI MPG 491CQP monitor"""

    # USB HID device IDs for KVM control
    USB_VID = 0x1462
    USB_PID = 0x3FA4

    def __init__(self, i2c_bus: str = "/dev/i2c-0"):
        self.i2c_bus = i2c_bus

    def _ddcutil(self, *args) -> str:
        """Execute ddcutil command and return output"""
        cmd = ["ddcutil", "--bus", self.i2c_bus.replace("/dev/i2c-", "")] + list(args)
        result = subprocess.run(cmd, capture_output=True, text=True)
        if result.returncode != 0:
            raise RuntimeError(f"ddcutil failed: {result.stderr}")
        return result.stdout

    def get_vcp(self, code: int) -> dict:
        """
        Read VCP feature code

        Returns dict with keys: code, mh, ml, sh, sl
        """
        output = self._ddcutil("getvcp", f"0x{code:02x}")

        # Parse output: "VCP code 0x60 (...): value (sl=0x11)"
        match = re.search(r'mh=0x([0-9a-f]+), ml=0x([0-9a-f]+), sh=0x([0-9a-f]+), sl=0x([0-9a-f]+)', output)
        if match:
            return {
                'code': code,
                'mh': int(match.group(1), 16),
                'ml': int(match.group(2), 16),
                'sh': int(match.group(3), 16),
                'sl': int(match.group(4), 16),
            }

        # Try simpler format: "value (sl=0x11)"
        match = re.search(r'\(sl=0x([0-9a-f]+)\)', output)
        if match:
            return {
                'code': code,
                'mh': 0,
                'ml': 0,
                'sh': 0,
                'sl': int(match.group(1), 16),
            }

        raise ValueError(f"Could not parse VCP output: {output}")

    def set_vcp(self, code: int, value: int):
        """Write VCP feature code"""
        self._ddcutil("setvcp", f"0x{code:02x}", f"0x{value:02x}")

    def get_input(self) -> Input:
        """Get current video input"""
        result = self.get_vcp(0x60)
        return Input(result['sl'])

    def set_input(self, input: Input):
        """Switch video input"""
        self.set_vcp(0x60, input.value)

    # Manufacturer-specific codes (purpose unknown)
    def get_vendor_code_e6(self) -> int:
        """Read vendor code 0xE6 (purpose unknown)"""
        result = self.get_vcp(0xE6)
        return (result['mh'] << 24) | (result['ml'] << 16) | (result['sh'] << 8) | result['sl']

    def get_vendor_code_f1(self) -> int:
        """Read vendor code 0xF1 (purpose unknown)"""
        result = self.get_vcp(0xF1)
        return (result['mh'] << 24) | (result['ml'] << 16) | (result['sh'] << 8) | result['sl']

    def get_vendor_code_f4(self) -> int:
        """Read vendor code 0xF4 (purpose unknown)"""
        result = self.get_vcp(0xF4)
        return (result['mh'] << 24) | (result['ml'] << 16) | (result['sh'] << 8) | result['sl']

    def get_vendor_code_fe(self) -> int:
        """Read vendor code 0xFE (purpose unknown)"""
        result = self.get_vcp(0xFE)
        return (result['mh'] << 24) | (result['ml'] << 16) | (result['sh'] << 8) | result['sl']

    def get_vendor_code_ff(self) -> int:
        """Read vendor code 0xFF (purpose unknown)"""
        result = self.get_vcp(0xFF)
        return (result['mh'] << 24) | (result['ml'] << 16) | (result['sh'] << 8) | result['sl']

    def _send_hid_command(self, command: str) -> bool:
        """
        Send command to monitor via USB HID interface.

        The monitor uses a custom ASCII protocol over USB HID:
        - Report ID: 0x01
        - Command format: ASCII string terminated with \\r
        - Packet size: 65 bytes (1 byte report ID + 64 byte payload)

        Args:
            command: ASCII command string (without \\r, will be added)

        Returns:
            True if command sent successfully

        Raises:
            RuntimeError: If HID device cannot be opened or write fails
        """
        try:
            device = hid.device()
            device.open(self.USB_VID, self.USB_PID)

            # Build HID report
            # Byte 0: Report ID = 0x01 (critical - 0x00 doesn't work!)
            # Bytes 1+: ASCII command with \\r terminator
            # Remaining bytes: Zero padding to 64 bytes payload
            cmd_bytes = (command + '\r').encode('ascii')
            report = bytearray(65)  # Report ID + 64 bytes payload
            report[0] = 0x01  # Report ID must be 0x01
            report[1:1+len(cmd_bytes)] = cmd_bytes

            device.write(bytes(report))
            device.close()
            return True

        except Exception as e:
            raise RuntimeError(f"HID command failed: {e}")

    def set_kvm_mode(self, mode: KVMMode):
        """
        Set KVM switching mode.

        This controls how the monitor switches USB keyboard/mouse between computers:
        - AUTO: Automatically follows video input (default behavior)
        - UPSTREAM: Fixed to upstream USB port (doesn't switch with video)
        - TYPEC: Fixed to Type-C USB port (doesn't switch with video)

        Args:
            mode: KVM mode to set

        Note: This uses the MSI Gaming Controller USB HID device (1462:3fa4).
              If you switch to a mode that routes USB to a different computer,
              this function will lose access to the device.
        """
        # Protocol: MSI USB HID ASCII protocol
        # SET command format: [5b][feature_5chars][value_3digits]\\r
        # Feature code: "008>0" (0x08E0 in MSI's hex encoding where > = 0xE)
        # The > character represents hex digit E (ASCII 0x3E = hex_E + '0')
        FEATURE_KVM_MODE = "008>0"  # 5-character hex code
        value = f"{mode:03d}"  # 3-digit decimal value
        command = f"5b{FEATURE_KVM_MODE}{value}"
        self._send_hid_command(command)


def main():
    import sys

    monitor = MSI_MPG_491CQP()

    if len(sys.argv) < 2:
        print("Usage:")
        print("  msi-kvm status              - Show current video input")
        print("  msi-kvm switch <input>      - Switch input (dp1, dp2, hdmi1, hdmi2)")
        print("  msi-kvm kvm <mode>          - Set KVM mode (auto, upstream, typec)")
        print("  msi-kvm vendor              - Read vendor codes")
        sys.exit(1)

    cmd = sys.argv[1]

    if cmd == "status":
        current = monitor.get_input()
        print(f"Current input: {current.name}")

    elif cmd == "switch":
        if len(sys.argv) < 3:
            print("Error: specify input (dp1, dp2, hdmi1, hdmi2)")
            sys.exit(1)

        input_map = {
            'dp1': Input.DP1,
            'dp2': Input.DP2,
            'hdmi1': Input.HDMI1,
            'hdmi2': Input.HDMI2,
        }

        target = input_map.get(sys.argv[2].lower())
        if not target:
            print(f"Error: invalid input '{sys.argv[2]}'")
            sys.exit(1)

        print(f"Switching to {target.name}...")
        monitor.set_input(target)
        print("Done")

    elif cmd == "kvm":
        if len(sys.argv) < 3:
            print("Error: specify KVM mode (auto, upstream, typec)")
            sys.exit(1)

        mode_map = {
            'auto': KVMMode.AUTO,
            'upstream': KVMMode.UPSTREAM,
            'typec': KVMMode.TYPEC,
            'type-c': KVMMode.TYPEC,
        }

        target = mode_map.get(sys.argv[2].lower())
        if target is None:
            print(f"Error: invalid KVM mode '{sys.argv[2]}'")
            sys.exit(1)

        print(f"Setting KVM mode to {target.name}...")
        try:
            monitor.set_kvm_mode(target)
            print("Done")
            if target != KVMMode.AUTO:
                print(f"Note: USB switched to {target.name} port (may lose access to this computer)")
        except RuntimeError as e:
            print(f"Error: {e}")
            sys.exit(1)

    elif cmd == "vendor":
        print("Vendor-specific codes:")
        print(f"  0xE6: 0x{monitor.get_vendor_code_e6():08x}")
        print(f"  0xF1: 0x{monitor.get_vendor_code_f1():08x}")
        print(f"  0xF4: 0x{monitor.get_vendor_code_f4():08x}")
        print(f"  0xFE: 0x{monitor.get_vendor_code_fe():08x}")
        print(f"  0xFF: 0x{monitor.get_vendor_code_ff():08x}")

    else:
        print(f"Unknown command: {cmd}")
        sys.exit(1)


if __name__ == "__main__":
    main()
