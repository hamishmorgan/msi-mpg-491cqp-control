#!/usr/bin/env python3
"""Check if SET commands send a response"""

import hid
import time

VID = 0x1462
PID = 0x3FA4

dev = hid.device()
dev.open(VID, PID)

print("Testing if SET commands have a response...")
print()

# Send SET command
cmd = "5b004000100\r"
report = bytearray(65)
report[0] = 0x01
report[1:1+len(cmd)] = cmd.encode('ascii')

print(f"Sending SET: {cmd.strip()}")
dev.write(bytes(report))

# Try to read response
print("Waiting for response...")
time.sleep(0.1)

for i in range(5):
    response = dev.read(64, timeout_ms=500)
    if response:
        if isinstance(response, list):
            response = bytes(response)
        print(f"Response {i+1}: {repr(response.decode('ascii', errors='ignore').rstrip(chr(0)))}")
    else:
        print(f"Response {i+1}: (no data)")

dev.close()
print("\nDone")
