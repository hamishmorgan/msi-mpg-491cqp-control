#!/usr/bin/env python3
"""
Comprehensive GET command testing:
1. Test all GET commands from C# code
2. Test all feature codes from Wireshark capture
3. Build validated command database
"""

import hid
import time
import csv
import json
from datetime import datetime
from pathlib import Path

class ComprehensiveGetTester:
    def __init__(self):
        self.dev = hid.device()
        self.dev.open(0x1462, 0x3FA4)
        self.results = []

    def send_and_read(self, cmd_str, description=""):
        """Send command and read response"""
        report = bytearray(65)
        report[0] = 0x01
        cmd_bytes = (cmd_str + '\r').encode('ascii')
        report[1:1+len(cmd_bytes)] = cmd_bytes
        self.dev.write(bytes(report))

        time.sleep(0.05)
        resp = self.dev.read(64, timeout_ms=1000)

        result = {
            'command': cmd_str,
            'description': description,
            'timestamp': datetime.now().isoformat(),
            'success': False,
            'response_hex': None,
            'response_ascii': None,
            'is_valid': False,
            'value': None
        }

        if resp:
            resp_bytes = bytes(resp) if isinstance(resp, list) else resp
            result['response_hex'] = resp_bytes.hex(' ')
            result['response_ascii'] = ''.join(
                chr(b) if 32 <= b < 127 else '.'
                for b in resp_bytes
            )
            result['success'] = True

            # Parse response
            ascii_resp = resp_bytes[1:].decode('ascii', errors='ignore').rstrip('\x00')

            # Valid response starts with '5b', error response is '5600-'
            if ascii_resp.startswith('5b'):
                result['is_valid'] = True
                # Extract value: response format is "5b00{feature}{value}\r"
                # Remove "5b00" prefix and "\r" suffix
                if ascii_resp.endswith('\r'):
                    ascii_resp = ascii_resp[:-1]
                # Value is everything after "5b00{feature}"
                # Feature code length varies, but we can extract the last 4 chars before \r as value
                if len(ascii_resp) >= 8:  # "5b00" + feature (min 2) + value (4)
                    result['value'] = ascii_resp[-4:]
            elif ascii_resp.startswith('5600-'):
                result['is_valid'] = False
                result['value'] = 'ERROR_UNSUPPORTED'

        return result

    def test_wireshark_commands(self):
        """Test commands observed in Wireshark capture"""
        # Commands from USB-CAPTURE-ANALYSIS.md
        wireshark_commands = [
            ("5800110", "QuickCharger (from Wireshark)"),
            ("58002A0", "OptixScope (from Wireshark)"),
            ("5800500", "Feature 0x50 (from Wireshark)"),
            ("5800600", "InputSource/Video Input (from Wireshark)"),
            ("5800800", "Feature 0x80 (from Wireshark)"),
            ("5800400", "Brightness (also in C# code)"),
        ]

        print("\n" + "="*70)
        print("TESTING: Commands from Wireshark Capture")
        print("="*70)

        for cmd, desc in wireshark_commands:
            result = self.send_and_read(cmd, desc)
            self.results.append(result)

            status = "✓ VALID" if result['is_valid'] else "✗ ERROR"
            value_str = f" Value: {result['value']}" if result['value'] else ""
            print(f"{status} {cmd:10s} - {desc}{value_str}")
            time.sleep(0.1)

    def test_csharp_commands(self):
        """Test all GET commands from C# code"""
        csv_file = Path('usb_commands_fixed.csv')

        print("\n" + "="*70)
        print("TESTING: All GET Commands from C# Code")
        print("="*70)

        get_commands = []
        with open(csv_file, 'r') as f:
            reader = csv.DictReader(f)
            for row in reader:
                if row['Type'] == 'GET':
                    # Remove \x0d and replace with actual \r
                    ascii_cmd = row['ASCII'].replace('\\x0d', '').strip()
                    get_commands.append((row['CommandName'], ascii_cmd))

        print(f"Testing {len(get_commands)} GET commands...\n")

        valid_count = 0
        error_count = 0

        for i, (name, cmd) in enumerate(get_commands, 1):
            result = self.send_and_read(cmd, f"{name} (from C# GetCmdDictionary)")
            self.results.append(result)

            if result['is_valid']:
                valid_count += 1
                print(f"[{i:3d}/{len(get_commands)}] ✓ {name:35s} Value: {result['value']}")
            else:
                error_count += 1
                if error_count <= 10:  # Only show first 10 errors
                    print(f"[{i:3d}/{len(get_commands)}] ✗ {name:35s} ERROR")

            time.sleep(0.05)

        print(f"\nResults: {valid_count} valid, {error_count} errors")

    def analyze_results(self):
        """Analyze all results and identify patterns"""
        print("\n" + "="*70)
        print("ANALYSIS")
        print("="*70)

        valid_results = [r for r in self.results if r['is_valid']]
        error_results = [r for r in self.results if r['success'] and not r['is_valid']]

        print(f"\nTotal tests: {len(self.results)}")
        print(f"Valid responses: {len(valid_results)}")
        print(f"Error responses: {len(error_results)}")
        print(f"No response: {len(self.results) - len(valid_results) - len(error_results)}")

        # Show unique values found
        if valid_results:
            print("\nUnique values found:")
            value_counts = {}
            for r in valid_results:
                val = r.get('value', 'unknown')
                if val not in value_counts:
                    value_counts[val] = []
                value_counts[val].append(r['description'])

            for val, descs in sorted(value_counts.items()):
                print(f"  Value '{val}': {len(descs)} commands")

        # Extract feature codes from valid commands
        if valid_results:
            print("\nValid feature codes discovered:")
            for r in valid_results[:20]:  # Show first 20
                cmd = r['command']
                # Extract feature code from command: "5800{feature}\r"
                # Feature code is between "5800" and end
                if cmd.startswith('5800'):
                    feature = cmd[4:]
                    print(f"  {feature:6s} - {r['description'][:50]}")

    def save_results(self):
        """Save comprehensive results"""
        output = {
            'test_phase': 'Comprehensive GET Command Testing',
            'timestamp': datetime.now().isoformat(),
            'device': {
                'vid': 0x1462,
                'pid': 0x3FA4
            },
            'results': self.results
        }

        with open('test_results_comprehensive.json', 'w') as f:
            json.dump(output, f, indent=2)

        # Save valid commands only to CSV
        valid_commands = [r for r in self.results if r['is_valid']]
        with open('valid_commands.csv', 'w', newline='') as f:
            fieldnames = ['command', 'description', 'value', 'response_ascii']
            writer = csv.DictWriter(f, fieldnames=fieldnames)
            writer.writeheader()

            for r in valid_commands:
                writer.writerow({
                    'command': r['command'],
                    'description': r['description'],
                    'value': r['value'],
                    'response_ascii': r['response_ascii']
                })

        print(f"\n✓ Full results saved to: test_results_comprehensive.json")
        print(f"✓ Valid commands saved to: valid_commands.csv")

    def close(self):
        if self.dev:
            self.dev.close()

def main():
    print("="*70)
    print("Comprehensive GET Command Testing")
    print("="*70)
    print("\nTesting all commands from:")
    print("  1. Wireshark USB capture")
    print("  2. C# GetCmdDictionary")
    print("\nSAFETY: Read-only operations only")

    tester = ComprehensiveGetTester()

    try:
        # Test Wireshark commands first (known to work)
        tester.test_wireshark_commands()

        # Test all C# GET commands
        tester.test_csharp_commands()

        # Analyze results
        tester.analyze_results()

        # Save results
        tester.save_results()

    finally:
        tester.close()

    print("\n" + "="*70)
    print("Testing Complete")
    print("="*70)

if __name__ == '__main__':
    main()
