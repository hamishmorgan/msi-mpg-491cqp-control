#!/usr/bin/env python3
"""
MSI MPG 491CQP HID Interface Probe

Direct communication with the monitor's USB HID device to control KVM.
Requires: pip install hidapi
"""

import sys
import time

try:
    import hid
except ImportError:
    print("Error: hidapi not installed")
    print("Install with: pip install hidapi")
    sys.exit(1)


VENDOR_ID = 0x1462
PRODUCT_ID = 0x3FA4


class MSI_HID_Monitor:
    def __init__(self):
        self.device = None

    def connect(self):
        """Open connection to MSI monitor HID device"""
        try:
            self.device = hid.device()
            self.device.open(VENDOR_ID, PRODUCT_ID)

            print(f"Connected to: {self.device.get_manufacturer_string()}")
            print(f"Product: {self.device.get_product_string()}")
            print(f"Serial: {self.device.get_serial_number_string()}")

            return True
        except Exception as e:
            print(f"Failed to open HID device: {e}")
            print("\nTry running with sudo or add udev rule:")
            print(f'SUBSYSTEM=="hidraw", ATTRS{{idVendor}}=="{VENDOR_ID:04x}", ATTRS{{idProduct}}=="{PRODUCT_ID:04x}", MODE="0666"')
            return False

    def close(self):
        """Close HID device"""
        if self.device:
            self.device.close()

    def read(self, timeout_ms=100):
        """Read data from device"""
        if not self.device:
            return None
        try:
            data = self.device.read(64, timeout_ms)
            return bytes(data) if data else None
        except Exception as e:
            print(f"Read error: {e}")
            return None

    def write(self, data):
        """Write data to device"""
        if not self.device:
            return False
        try:
            # Ensure data is 64 bytes
            if len(data) < 64:
                data = data + b'\x00' * (64 - len(data))
            elif len(data) > 64:
                data = data[:64]

            written = self.device.write(data)
            return written > 0
        except Exception as e:
            print(f"Write error: {e}")
            return False

    def get_feature_report(self, report_id):
        """Read a feature report"""
        if not self.device:
            return None
        try:
            data = self.device.get_feature_report(report_id, 64)
            return bytes(data) if data else None
        except Exception as e:
            print(f"Get feature report error: {e}")
            return None

    def send_feature_report(self, data):
        """Send a feature report"""
        if not self.device:
            return False
        try:
            sent = self.device.send_feature_report(data)
            return sent > 0
        except Exception as e:
            print(f"Send feature report error: {e}")
            return False


def dump_hex(data, prefix=""):
    """Pretty print hex data"""
    if not data:
        print(f"{prefix}<empty>")
        return

    hex_str = ' '.join(f'{b:02x}' for b in data)
    ascii_str = ''.join(chr(b) if 32 <= b < 127 else '.' for b in data)
    print(f"{prefix}{hex_str}")
    print(f"{prefix}ASCII: {ascii_str}")


def probe_feature_reports(monitor):
    """Try reading all possible feature report IDs"""
    print("\nProbing feature reports (0x00-0xFF)...")
    print("=" * 60)

    found = []
    for report_id in range(256):
        data = monitor.get_feature_report(report_id)
        if data and any(b != 0 for b in data):
            print(f"\nReport ID 0x{report_id:02x}:")
            dump_hex(data, "  ")
            found.append(report_id)

    if found:
        print(f"\nFound {len(found)} non-empty feature reports: {[f'0x{r:02x}' for r in found]}")
    else:
        print("\nNo feature reports found with data")


def listen_for_events(monitor, duration=10):
    """Listen for incoming HID events"""
    print(f"\nListening for HID events for {duration} seconds...")
    print("Try manually switching KVM modes on the monitor...")
    print("=" * 60)

    start = time.time()
    event_count = 0

    while time.time() - start < duration:
        data = monitor.read(timeout_ms=100)
        if data:
            event_count += 1
            print(f"\n[Event {event_count}] {time.time() - start:.2f}s:")
            dump_hex(data, "  ")

    print(f"\nReceived {event_count} events")


def main():
    import argparse

    parser = argparse.ArgumentParser(description="MSI Monitor HID Probe Tool")
    parser.add_argument("command", choices=["info", "probe", "listen", "send"],
                        help="Command to execute")
    parser.add_argument("--data", type=str,
                        help="Hex data to send (e.g., '01 02 03 04')")
    parser.add_argument("--duration", type=int, default=10,
                        help="Duration for listen command (seconds)")

    args = parser.parse_args()

    monitor = MSI_HID_Monitor()

    if not monitor.connect():
        return 1

    try:
        if args.command == "info":
            print("\nDevice info displayed above")

        elif args.command == "probe":
            probe_feature_reports(monitor)

        elif args.command == "listen":
            listen_for_events(monitor, args.duration)

        elif args.command == "send":
            if not args.data:
                print("Error: --data required for send command")
                return 1

            # Parse hex string
            hex_bytes = bytes.fromhex(args.data.replace(' ', ''))
            print(f"Sending {len(hex_bytes)} bytes:")
            dump_hex(hex_bytes, "  ")

            if monitor.write(hex_bytes):
                print("Write successful")

                # Try to read response
                time.sleep(0.1)
                response = monitor.read(timeout_ms=500)
                if response:
                    print("\nResponse:")
                    dump_hex(response, "  ")
            else:
                print("Write failed")

    finally:
        monitor.close()

    return 0


if __name__ == "__main__":
    sys.exit(main())
