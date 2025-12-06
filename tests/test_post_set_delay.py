#!/usr/bin/env python3
"""
Test to determine the actual required POST_SET_DELAY after SET commands.

This script tests different delays between consecutive SET commands to find
the minimum safe delay that prevents errors or command rejection.

Methodology:
1. Send SET command
2. Wait specified delay
3. Send another SET command immediately
4. Check for errors or unexpected behavior
5. Repeat with different delay values

Test feature: Brightness (00400) - safe to change repeatedly
"""

import hid
import time
import sys
from typing import Optional

# Device IDs
VID = 0x1462
PID = 0x3FA4

# Feature code for brightness (safe to test with)
FEATURE_BRIGHTNESS = "00400"

def send_command(device: hid.device, command: str) -> Optional[bytes]:
    """Send a command and optionally read response."""
    report = bytearray(65)
    report[0] = 0x01
    cmd_bytes = command.encode('ascii')
    report[1:1+len(cmd_bytes)] = cmd_bytes

    device.write(bytes(report))

    # Try to read response
    try:
        response = device.read(65, timeout_ms=1000)
        return bytes(response) if response else None
    except Exception as e:
        return None

def set_brightness(device: hid.device, value: int) -> tuple[bool, Optional[bytes]]:
    """Set brightness and return (success, response)."""
    command = f"5b{FEATURE_BRIGHTNESS}{value:03d}\r"
    response = send_command(device, command)

    if response:
        response_str = bytes(response).decode('ascii', errors='ignore').strip('\x00')
        # SET commands return "5600+\r" as acknowledgment (not an error!)
        # Error would be "5600-\r" (minus sign)
        # We consider it successful if we got a response that's not an error
        is_error = response_str.startswith("5600-")
        success = not is_error and len(response_str) > 0
        return success, response

    return False, None

def get_brightness(device: hid.device) -> Optional[int]:
    """Get current brightness value."""
    command = f"58{FEATURE_BRIGHTNESS}\r"
    response = send_command(device, command)

    if response:
        response_str = bytes(response).decode('ascii', errors='ignore').strip('\x00')
        # Response format: "5b00{feature}{value}\r"
        try:
            # Extract value (last 3 digits before \r)
            value_str = response_str[-4:-1]  # Get last 3 chars before \r
            return int(value_str)
        except (ValueError, IndexError):
            pass

    return None

def test_delay(device: hid.device, delay_ms: int, iterations: int = 5) -> dict:
    """
    Test a specific delay between SET commands.

    Returns dict with results:
    - successes: number of successful command pairs
    - failures: number of failed command pairs
    - errors: list of error descriptions
    """
    results = {
        'delay_ms': delay_ms,
        'successes': 0,
        'failures': 0,
        'errors': [],
        'response_times': [],
    }

    print(f"\n  Testing {delay_ms}ms delay ({iterations} iterations)...")

    for i in range(iterations):
        # Alternate between two brightness values
        value1 = 50
        value2 = 60

        # First SET
        start = time.perf_counter()
        success1, response1 = set_brightness(device, value1)

        if not success1:
            results['failures'] += 1
            results['errors'].append(f"Iteration {i+1}: First SET failed")
            continue

        # Wait specified delay
        time.sleep(delay_ms / 1000.0)

        # Second SET
        success2, response2 = set_brightness(device, value2)
        end = time.perf_counter()

        response_time = (end - start) * 1000  # Convert to ms
        results['response_times'].append(response_time)

        if not success2:
            results['failures'] += 1
            results['errors'].append(f"Iteration {i+1}: Second SET failed after {delay_ms}ms delay")
        else:
            results['successes'] += 1
            print(f"    Iteration {i+1}: OK (total time: {response_time:.1f}ms)")

        # Small delay between test pairs
        time.sleep(0.1)

    return results

def main():
    print("POST_SET_DELAY Test - Finding minimum safe delay")
    print("=" * 60)

    # Open device
    print(f"\nOpening device {VID:04x}:{PID:04x}...")
    device = hid.device()
    try:
        device.open(VID, PID)
    except Exception as e:
        print(f"Error: Could not open device: {e}")
        return 1

    print("Device opened successfully")

    # Get initial brightness
    initial = get_brightness(device)
    if initial is not None:
        print(f"Current brightness: {initial}")

    # Test different delays
    delays_to_test = [
        0,      # No delay
        10,     # 10ms
        50,     # 50ms
        100,    # 100ms
        200,    # 200ms
        300,    # 300ms
        500,    # 500ms (current assumption)
        1000,   # 1000ms (excessive)
    ]

    all_results = []

    print("\nStarting delay tests...")
    print("=" * 60)

    for delay in delays_to_test:
        results = test_delay(device, delay, iterations=5)
        all_results.append(results)

        # Print summary
        success_rate = (results['successes'] / (results['successes'] + results['failures']) * 100) if (results['successes'] + results['failures']) > 0 else 0
        print(f"  Result: {results['successes']}/{results['successes'] + results['failures']} successful ({success_rate:.0f}%)")

        if results['errors']:
            for error in results['errors'][:3]:  # Show first 3 errors
                print(f"    Error: {error}")

        if results['response_times']:
            avg_time = sum(results['response_times']) / len(results['response_times'])
            print(f"  Average response time: {avg_time:.1f}ms")

    # Restore initial brightness
    if initial is not None:
        print(f"\nRestoring initial brightness: {initial}")
        time.sleep(0.5)
        set_brightness(device, initial)

    device.close()

    # Analysis
    print("\n" + "=" * 60)
    print("ANALYSIS")
    print("=" * 60)

    for results in all_results:
        success_rate = (results['successes'] / (results['successes'] + results['failures']) * 100) if (results['successes'] + results['failures']) > 0 else 0
        status = "✓ SAFE" if success_rate == 100 else "✗ UNSAFE"
        print(f"{results['delay_ms']:4d}ms: {status} ({results['successes']}/{results['successes'] + results['failures']} successful, {success_rate:.0f}%)")

    # Find minimum safe delay
    safe_delays = [r['delay_ms'] for r in all_results if r['successes'] > 0 and r['failures'] == 0]

    if safe_delays:
        min_safe = min(safe_delays)
        print(f"\nMinimum safe delay: {min_safe}ms")
        print(f"Recommended delay: {min_safe}ms (with margin: {min_safe + 50}ms)")
    else:
        print("\nNo safe delay found! All tests had failures.")

    print("\n" + "=" * 60)

    return 0

if __name__ == "__main__":
    try:
        sys.exit(main())
    except KeyboardInterrupt:
        print("\n\nTest interrupted by user")
        sys.exit(1)
    except Exception as e:
        print(f"\n\nUnexpected error: {e}")
        import traceback
        traceback.print_exc()
        sys.exit(1)
