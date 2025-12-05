#!/usr/bin/env python3
"""
Test commands extracted from Wireshark capture to verify they work
"""

import hid
import time

def send_and_read(dev, cmd_str):
    """Send command and read response"""
    report = bytearray(65)
    report[0] = 0x01
    cmd_bytes = (cmd_str + '\r').encode('ascii')
    report[1:1+len(cmd_bytes)] = cmd_bytes
    dev.write(bytes(report))

    time.sleep(0.05)
    resp = dev.read(64, timeout_ms=1000)
    if resp:
        resp_bytes = bytes(resp) if isinstance(resp, list) else resp
        ascii_resp = ''.join(chr(b) if 32 <= b < 127 else '.' for b in resp_bytes)
        return resp_bytes, ascii_resp
    return None, None

def main():
    dev = hid.device()
    dev.open(0x1462, 0x3FA4)

    try:
        # Commands from Wireshark capture that Windows actually uses
        test_commands = [
            ("5800600", "Input Source (0x60) - from Wireshark"),
            ("5800110", "Quick Charger (0x11) - from Wireshark"),
            ("58002A0", "OptixScope (0x2A) - from Wireshark"),
            ("5800500", "Unknown feature 0x50 - from Wireshark"),
            ("5800400", "Brightness (0x40) - from C# code"),
        ]

        print("Testing commands from Wireshark capture vs C# code")
        print("="*70)

        for cmd, desc in test_commands:
            print(f"\nCommand: {cmd:10s} - {desc}")
            resp, ascii_resp = send_and_read(dev, cmd)

            if resp:
                print(f"  Response: {ascii_resp[:40]}")
                # Check if it's an error response
                if ascii_resp.startswith('.5600-'):
                    print(f"  Status: ERROR (5600- = unsupported)")
                elif ascii_resp.startswith('.5b'):
                    print(f"  Status: SUCCESS (5b = valid response)")
                    # Extract value
                    response_str = ascii_resp[1:].rstrip('.\x00')
                    print(f"  Full response: {response_str}")
                else:
                    print(f"  Status: UNKNOWN format")
            else:
                print(f"  Response: None")

            time.sleep(0.1)

    finally:
        dev.close()

if __name__ == '__main__':
    main()
