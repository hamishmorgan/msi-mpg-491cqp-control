#!/usr/bin/env python3
import hid
import time

VID = 0x1462
PID = 0x3FA4

dev = hid.device()
dev.open(VID, PID)

def send_cmd(cmd):
    report = bytearray(65)
    report[0] = 0x01
    cmd_bytes = (cmd + '\r').encode('ascii')
    report[1:1+len(cmd_bytes)] = cmd_bytes
    dev.write(bytes(report))

def read_response():
    time.sleep(0.05)
    resp = dev.read(64, timeout_ms=1000)
    if resp and isinstance(resp, list):
        resp = bytes(resp)
    if resp and resp[0] == 1:
        resp = resp[1:]
    return resp.decode('ascii', errors='ignore').rstrip('\x00') if resp else None

# Test with different delays
print("Testing readback timing after SET command...")
print()

# Get initial brightness
send_cmd("5800400")
initial = read_response()
print(f"Initial brightness: {initial}")

# Set to 70%
print(f"\nSetting to 70%...")
send_cmd("5b00400070")
set_response = read_response()
print(f"SET response: {repr(set_response)}")

# Try readback with increasing delays
for delay in [0.5, 1.0, 2.0, 3.0]:
    print(f"\nWaiting {delay}s then reading back...")
    time.sleep(delay)
    send_cmd("5800400")
    resp = read_response()
    print(f"GET response: {repr(resp)}")

dev.close()
print("\nDone")
