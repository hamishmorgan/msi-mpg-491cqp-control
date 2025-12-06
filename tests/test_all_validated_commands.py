#!/usr/bin/env python3
"""
Comprehensive batch testing of all validated SET commands from Windows capture

Tests all 99 validated commands with known-safe values extracted from
Windows USB capture analysis.
"""

import hid
import time
import json
from typing import Dict, List, Optional, Tuple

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
            return True
        except Exception as e:
            print(f"✗ Failed to connect: {e}")
            return False

    def disconnect(self):
        """Disconnect from device"""
        if self.dev:
            self.dev.close()

    def send_command(self, cmd: str) -> bool:
        """Send USB HID command"""
        try:
            report = bytearray(65)
            report[0] = self.REPORT_ID
            cmd_bytes = (cmd + '\r').encode('ascii')
            report[1:1+len(cmd_bytes)] = cmd_bytes
            self.dev.write(bytes(report))
            return True
        except Exception as e:
            return False

    def read_response(self, timeout_ms: int = 1000) -> Optional[str]:
        """Read response from monitor"""
        try:
            time.sleep(0.05)
            response = self.dev.read(64, timeout_ms=timeout_ms)

            if not response:
                return None

            if isinstance(response, list):
                response = bytes(response)

            # Skip Report ID byte
            if response and response[0] == 0x01:
                response = response[1:]

            return response.decode('ascii', errors='ignore').rstrip('\x00')

        except Exception as e:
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
            return None

        if response.startswith('5600-'):
            return None

        if response.startswith('5b00'):
            data = response[4:].split('\r')[0]
            if len(data) >= 4:
                return data[-4:]

        return None

    def set_value(self, feature: str, value: str) -> Tuple[bool, Optional[str]]:
        """
        Set value for a feature.

        Args:
            feature: 5-character feature code (e.g., "00400" for brightness)
            value: Decimal value (0-999)

        Returns: (success, response)

        Protocol:
            SET command format: [5b][feature_5chars][value_3digits]\\r
            Feature codes are 5-character hex in MSI encoding (0-9:;<=>?)
        """
        value_str = f"{int(value):03d}"  # 3-digit decimal
        cmd = f"5b{feature}{value_str}"

        if not self.send_command(cmd):
            return False, None

        # Read SET response
        set_response = self.read_response()

        # Wait for setting to apply
        time.sleep(0.5)

        return True, set_response


def load_validated_commands() -> Dict[str, List[str]]:
    """Load validated commands from Windows capture analysis"""
    import os
    # Get path relative to project root
    script_dir = os.path.dirname(os.path.abspath(__file__))
    project_root = os.path.dirname(script_dir)
    json_path = os.path.join(project_root, 'data', 'captures', 'wireshark_comprehensive_analysis.json')

    with open(json_path, 'r') as f:
        data = json.load(f)

    return data['set_commands']


def main():
    import os

    # Get project root directory
    script_dir = os.path.dirname(os.path.abspath(__file__))
    project_root = os.path.dirname(script_dir)

    print("="*80)
    print("MSI MPG 491CQP - Comprehensive SET Command Testing")
    print("="*80)
    print("\nTesting all validated commands from Windows capture analysis")
    print("This will test commands with known-safe values only.\n")

    # Load validated commands
    print("Loading validated commands...")
    validated = load_validated_commands()

    # Calculate total
    total_features = len(validated)
    total_tests = sum(len(values) for values in validated.values())

    print(f"Found {total_features} features with {total_tests} validated values\n")

    # Connect to monitor
    controller = MonitorController()
    if not controller.connect():
        print("\n✗ Cannot connect to monitor - exiting")
        return

    print("✓ Connected to monitor\n")
    print("="*80)
    print("TESTING IN PROGRESS")
    print("="*80)

    results = []
    tested_count = 0
    success_count = 0
    error_count = 0
    skipped_count = 0

    # Already tested features (skip these)
    already_tested = {'40', '41', '42', '20', '21', '27', '2A', '2B'}

    try:
        for feature_hex, values in sorted(validated.items()):
            # Skip invalid feature codes (garbage data)
            if not feature_hex or len(feature_hex) > 10 or not all(c in '0123456789ABCDEFabcdef<>:;=?@' for c in feature_hex):
                print(f"\n[{tested_count+1}/{total_features}] Feature 0x{feature_hex} - SKIPPED (invalid feature code)")
                skipped_count += 1
                tested_count += 1
                continue

            if feature_hex in already_tested:
                print(f"\n[{tested_count+1}/{total_features}] Feature 0x{feature_hex} - SKIPPED (already tested)")
                skipped_count += 1
                tested_count += 1
                continue

            # Convert 2-char hex to 5-char feature code
            # Format: "00" + feature_hex + "0" (e.g., "40" → "00400")
            # MSI uses 5-character codes with high byte always 0x00
            if len(feature_hex) == 2:
                get_feature = "00" + feature_hex + "0"
            else:
                get_feature = feature_hex

            print(f"\n[{tested_count+1}/{total_features}] Testing Feature 0x{feature_hex} (Code: {get_feature})")

            # Get current value
            original = controller.get_value(get_feature)

            if original is None:
                print(f"  ⚠ Cannot read current value (might be write-only)")
            else:
                print(f"  Current value: {original}")

            # Test with first validated value - skip invalid values
            valid_values = [v for v in values.keys() if v.isdigit() and len(v) == 4]
            if not valid_values:
                print(f"  ⚠ No valid test values available")
                skipped_count += 1
                tested_count += 1
                continue

            test_value = sorted(valid_values)[0]
            print(f"  Testing with value: {test_value}...")

            success, response = controller.set_value(get_feature, test_value)

            if not success:
                print(f"  ✗ Failed to send command")
                error_count += 1
                results.append({
                    'feature': feature_hex,
                    'get_feature': get_feature,
                    'status': 'SEND_FAILED',
                    'original': original,
                    'test_value': test_value
                })
                tested_count += 1
                continue

            # Check response
            if response and response.startswith('5600+'):
                print(f"  ✓ Success response: {response.strip()}")

                # Try to read back
                if original is not None:
                    readback = controller.get_value(get_feature)
                    if readback == test_value:
                        print(f"  ✓ Readback verified: {readback}")
                        success_count += 1
                        results.append({
                            'feature': feature_hex,
                            'get_feature': get_feature,
                            'status': 'SUCCESS',
                            'original': original,
                            'test_value': test_value,
                            'readback': readback
                        })
                    else:
                        print(f"  ⚠ Readback mismatch: {readback} (expected {test_value})")
                        results.append({
                            'feature': feature_hex,
                            'get_feature': get_feature,
                            'status': 'READBACK_MISMATCH',
                            'original': original,
                            'test_value': test_value,
                            'readback': readback
                        })
                else:
                    # Write-only feature, can't verify
                    print(f"  ✓ Write-only feature (can't verify)")
                    success_count += 1
                    results.append({
                        'feature': feature_hex,
                        'get_feature': get_feature,
                        'status': 'SUCCESS_WRITE_ONLY',
                        'test_value': test_value
                    })

                # Restore original if we can
                if original is not None:
                    controller.set_value(get_feature, original)
                    print(f"  ✓ Restored to original: {original}")

            elif response and response.startswith('5600-'):
                print(f"  ✗ Error response: {response.strip()}")
                error_count += 1
                results.append({
                    'feature': feature_hex,
                    'get_feature': get_feature,
                    'status': 'ERROR_RESPONSE',
                    'original': original,
                    'test_value': test_value,
                    'response': response
                })
            else:
                print(f"  ⚠ Unexpected response: {response}")
                results.append({
                    'feature': feature_hex,
                    'get_feature': get_feature,
                    'status': 'UNEXPECTED_RESPONSE',
                    'original': original,
                    'test_value': test_value,
                    'response': response
                })

            tested_count += 1

    except KeyboardInterrupt:
        print("\n\n⚠ Testing interrupted by user")

    finally:
        controller.disconnect()

    # Print summary
    print("\n" + "="*80)
    print("TESTING COMPLETE")
    print("="*80)
    print(f"\nTotal features: {total_features}")
    print(f"Tested: {tested_count}")
    print(f"Skipped (already tested): {skipped_count}")
    print(f"Successful: {success_count}")
    print(f"Errors: {error_count}")
    print(f"Success rate: {success_count}/{tested_count-skipped_count} ({100*success_count/(tested_count-skipped_count) if tested_count > skipped_count else 0:.1f}%)")

    # Save results
    output = {
        'summary': {
            'total_features': total_features,
            'tested': tested_count,
            'skipped': skipped_count,
            'successful': success_count,
            'errors': error_count,
            'success_rate': f"{100*success_count/(tested_count-skipped_count):.1f}%" if tested_count > skipped_count else "0%"
        },
        'results': results
    }

    # Save results to data/test-results/phase4/
    output_dir = os.path.join(project_root, 'data', 'test-results', 'phase4')
    os.makedirs(output_dir, exist_ok=True)
    output_path = os.path.join(output_dir, 'comprehensive_test_results.json')

    with open(output_path, 'w') as f:
        json.dump(output, f, indent=2)

    print(f"\n✓ Results saved to: {output_path}")
    print("="*80 + "\n")


if __name__ == '__main__':
    main()
