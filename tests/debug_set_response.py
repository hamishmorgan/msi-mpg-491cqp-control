#!/usr/bin/env python3
"""Debug SET command responses to understand the actual behavior."""

import hid
import time

VID = 0x1462
PID = 0x3FA4
FEATURE_BRIGHTNESS = "00400"

def send_and_show(device, command, description):
    """Send command and show raw response."""
    print(f"\n{description}")
    print(f"  Command: {repr(command)}")

    report = bytearray(65)
    report[0] = 0x01
    cmd_bytes = command.encode('ascii')
    report[1:1+len(cmd_bytes)] = cmd_bytes

    print(f"  Report (hex): {report[:20].hex()}")

    device.write(bytes(report))

    # Try to read response
    try:
        response = device.read(65, timeout_ms=1000)
        if response:
            response_bytes = bytes(response)
            response_str = response_bytes.decode('ascii', errors='ignore').strip('\x00')
            print(f"  Response (raw): {response_bytes[:20]}")
            print(f"  Response (hex): {response_bytes[:20].hex()}")
            print(f"  Response (str): {repr(response_str)}")
            return response_bytes, response_str
        else:
            print(f"  Response: <timeout>")
            return None, None
    except Exception as e:
        print(f"  Response: <error: {e}>")
        return None, None

def main():
    print("SET Command Response Debug")
    print("=" * 60)

    device = hid.device()
    try:
        device.open(VID, PID)
        print(f"Device opened: {VID:04x}:{PID:04x}")
    except Exception as e:
        print(f"Error opening device: {e}")
        return 1

    # Test GET (should work)
    send_and_show(device, f"58{FEATURE_BRIGHTNESS}\r", "GET brightness")

    time.sleep(0.5)

    # Test SET
    send_and_show(device, f"5b{FEATURE_BRIGHTNESS}050\r", "SET brightness to 50")

    time.sleep(0.5)

    # Test GET again
    send_and_show(device, f"58{FEATURE_BRIGHTNESS}\r", "GET brightness after SET")

    time.sleep(0.5)

    # Test another SET
    send_and_show(device, f"5b{FEATURE_BRIGHTNESS}060\r", "SET brightness to 60")

    time.sleep(0.5)

    # Final GET
    send_and_show(device, f"58{FEATURE_BRIGHTNESS}\r", "GET brightness after second SET")

    device.close()
    print("\n" + "=" * 60)

if __name__ == "__main__":
    main()
