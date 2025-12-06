#!/usr/bin/env python3
"""
Phase 4: Linux SET Command Testing

Test validated SET commands one at a time with human verification.
Uses safe value ranges from VALIDATED-SET-COMMANDS.md (extracted from Windows capture).

Safety features:
- Gets current value before testing
- Tests with validated safe values only
- Reads back to verify changes
- Waits for human confirmation
- Restores original value after test
"""

import hid
import time
import sys
from typing import Optional, Dict, List, Tuple

class MonitorController:
    """USB HID controller for MSI MPG 491CQP monitor"""

    VID = 0x1462
    PID = 0x3FA4
    REPORT_ID = 0x01

    def __init__(self):
        self.dev = None

    def connect(self):
        """Connect to monitor USB HID device"""
        try:
            self.dev = hid.device()
            self.dev.open(self.VID, self.PID)
            print(f"✓ Connected to MSI Gaming Controller ({self.VID:04x}:{self.PID:04x})")
            return True
        except Exception as e:
            print(f"✗ Failed to connect: {e}")
            return False

    def disconnect(self):
        """Disconnect from device"""
        if self.dev:
            self.dev.close()
            print("✓ Disconnected")

    def send_command(self, cmd: str) -> bool:
        """Send USB HID command (GET or SET)"""
        try:
            # Create HID report with Report ID 0x01
            report = bytearray(65)
            report[0] = self.REPORT_ID

            # Add command with carriage return
            cmd_bytes = (cmd + '\r').encode('ascii')
            report[1:1+len(cmd_bytes)] = cmd_bytes

            # Send command
            self.dev.write(bytes(report))
            return True
        except Exception as e:
            print(f"✗ Send failed: {e}")
            return False

    def read_response(self, timeout_ms: int = 1000) -> Optional[str]:
        """Read response from monitor"""
        try:
            time.sleep(0.05)  # Brief delay for response
            response = self.dev.read(64, timeout_ms=timeout_ms)

            if not response:
                return None

            # Convert list to bytes if needed
            if isinstance(response, list):
                response = bytes(response)

            # Decode ASCII response
            ascii_data = response.decode('ascii', errors='ignore').rstrip('\x00')
            return ascii_data

        except Exception as e:
            print(f"✗ Read failed: {e}")
            return None

    def get_value(self, feature: str) -> Optional[str]:
        """Get current value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400" for brightness)
        """
        cmd = f"58{feature}"

        if not self.send_command(cmd):
            return None

        response = self.read_response()

        if not response:
            print(f"  No response")
            return None

        if response.startswith('5600-'):
            print(f"  Error: Unsupported command")
            return None

        # Response format: 5b00{feature}{value}\r
        if response.startswith('5b00') and feature in response:
            # Extract value (last 4 digits before \r)
            value = response.split('\r')[0][-4:]
            return value

        print(f"  Unexpected response: {response}")
        return None

    def set_value(self, feature: str, value: str) -> bool:
        """Set value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400" for brightness)
            value: Decimal value (0-999)

        Protocol:
            SET command format: [5b][feature_5chars][value_3digits]\\r
        """
        value = f"{int(value):03d}"  # 3-digit decimal
        cmd = f"5b{feature}{value}"

        if not self.send_command(cmd):
            return False

        time.sleep(0.1)  # Brief delay for setting to take effect
        return True


class SetCommandTester:
    """Test SET commands with validation and verification"""

    def __init__(self, controller: MonitorController):
        self.controller = controller
        self.test_results = []

    def test_feature(self, name: str, feature: str, test_values: List[int],
                     description: str = "") -> bool:
        """
        Test a feature with validated values

        Args:
            name: Human-readable feature name
            feature: 5-character feature code (e.g., "00400" for brightness)
            test_values: List of safe values to test
            description: Optional description
        """
        print("\n" + "="*70)
        print(f"Testing: {name}")
        if description:
            print(f"Description: {description}")
        print("="*70)

        # Step 1: Get current value
        print("\n[1/5] Getting current value...")
        original_value = self.controller.get_value(feature)

        if original_value is None:
            print("✗ Failed to read current value - SKIPPING TEST")
            self.test_results.append({
                'name': name,
                'feature': feature,
                'status': 'FAILED',
                'reason': 'Cannot read current value'
            })
            return False

        print(f"✓ Current value: {original_value}")

        # Step 2: Test each value
        all_tests_passed = True

        for i, test_value in enumerate(test_values, 1):
            print(f"\n[2/5] Test {i}/{len(test_values)}: Setting to {test_value:04d}...")

            if not self.controller.set_value(feature, str(test_value)):
                print(f"✗ Failed to send SET command")
                all_tests_passed = False
                continue

            # Step 3: Read back to verify
            print(f"[3/5] Reading back value...")
            time.sleep(0.2)  # Wait for value to settle

            readback = self.controller.get_value(feature)

            if readback is None:
                print(f"✗ Failed to read back value")
                all_tests_passed = False
                continue

            expected = f"{test_value:04d}"
            if readback == expected:
                print(f"✓ Verified: {readback} (matches expected {expected})")
            else:
                print(f"⚠ Warning: Read {readback}, expected {expected}")

            # Step 4: Human verification
            print(f"\n[4/5] HUMAN VERIFICATION REQUIRED:")
            print(f"  → Did the {name} change to {test_value}?")
            print(f"  → Please check the monitor OSD or visual appearance")

            response = input("  Press Enter to confirm (or 'n' to mark as failed): ").strip().lower()

            if response == 'n':
                print("✗ User reported setting did not work")
                all_tests_passed = False
            else:
                print("✓ User confirmed setting works")

        # Step 5: Restore original value
        print(f"\n[5/5] Restoring original value ({original_value})...")

        if self.controller.set_value(feature, original_value):
            time.sleep(0.2)
            verify = self.controller.get_value(feature)
            if verify == original_value:
                print(f"✓ Restored to original value: {original_value}")
            else:
                print(f"⚠ Warning: Restored but reads as {verify}")
        else:
            print(f"✗ Failed to restore original value")

        # Record result
        status = 'PASSED' if all_tests_passed else 'FAILED'
        self.test_results.append({
            'name': name,
            'feature': feature,
            'status': status,
            'original': original_value,
            'tested_values': test_values
        })

        print(f"\n{'='*70}")
        print(f"Test Result: {status}")
        print(f"{'='*70}")

        return all_tests_passed

    def print_summary(self):
        """Print summary of all test results"""
        print("\n\n" + "="*70)
        print("TEST SESSION SUMMARY")
        print("="*70)

        passed = sum(1 for r in self.test_results if r['status'] == 'PASSED')
        failed = sum(1 for r in self.test_results if r['status'] == 'FAILED')

        print(f"\nTotal tests: {len(self.test_results)}")
        print(f"Passed: {passed}")
        print(f"Failed: {failed}")

        if self.test_results:
            print("\nDetailed Results:")
            for result in self.test_results:
                status_icon = "✓" if result['status'] == 'PASSED' else "✗"
                print(f"  {status_icon} {result['name']:30s} - {result['status']}")

        print(f"\n{'='*70}\n")


def main():
    print("="*70)
    print("MSI MPG 491CQP - Phase 4: Linux SET Command Testing")
    print("="*70)
    print("\nThis will test validated SET commands with safe value ranges")
    print("extracted from Windows USB capture analysis.")
    print("\n⚠ IMPORTANT:")
    print("  - Each test will wait for your confirmation")
    print("  - Original values will be restored after testing")
    print("  - Press Ctrl+C to abort at any time")
    print("\n" + "="*70)

    response = input("\nReady to begin testing? (yes/no): ").strip().lower()
    if response != 'yes':
        print("Aborted by user")
        return

    # Connect to monitor
    controller = MonitorController()
    if not controller.connect():
        print("\n✗ Cannot connect to monitor - exiting")
        return

    tester = SetCommandTester(controller)

    try:
        # Test Group 1: Basic Display Settings (Safest)
        print("\n\n" + "="*70)
        print("GROUP 1: BASIC DISPLAY SETTINGS")
        print("="*70)

        tester.test_feature(
            name="Brightness",
            feature="00400",
            test_values=[50, 75, 100],
            description="Display brightness (0-100%)"
        )

        tester.test_feature(
            name="Contrast",
            feature="00410",
            test_values=[50, 75, 100],
            description="Display contrast (0-100%)"
        )

        tester.test_feature(
            name="Sharpness",
            feature="00420",
            test_values=[0, 3, 5],
            description="Display sharpness (0-5 levels)"
        )

        # Test Group 2: Gaming Features
        print("\n\n" + "="*70)
        print("GROUP 2: GAMING FEATURES")
        print("="*70)

        tester.test_feature(
            name="Gaming Mode",
            feature="00120",
            test_values=[0, 1, 2],
            description="Gaming mode preset (0-5)"
        )

        tester.test_feature(
            name="Black Equalizer",
            feature="00430",
            test_values=[0, 10, 20],
            description="Black level enhancement (0-20)"
        )

        # Print final summary
        tester.print_summary()

    except KeyboardInterrupt:
        print("\n\n⚠ Testing interrupted by user")
        tester.print_summary()

    finally:
        controller.disconnect()


if __name__ == '__main__':
    main()
