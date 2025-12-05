#!/usr/bin/env python3
"""
Phase 2: USB HID GET Commands - Test All 125 Commands
SAFETY: Read-only operations, no monitor changes
"""

import hid
import time
import csv
import json
from datetime import datetime
from pathlib import Path

class GetCommandTester:
    def __init__(self):
        self.dev = hid.device()
        self.dev.open(0x1462, 0x3FA4)
        self.results = []

    def send_command(self, cmd_str):
        """Send USB HID command"""
        report = bytearray(65)
        report[0] = 0x01  # Report ID
        cmd_bytes = (cmd_str + '\r').encode('ascii')
        report[1:1+len(cmd_bytes)] = cmd_bytes
        self.dev.write(bytes(report))

    def read_response(self, timeout_ms=1000):
        """Read response from device"""
        resp = self.dev.read(64, timeout_ms=timeout_ms)
        if resp:
            return bytes(resp) if isinstance(resp, list) else resp
        return None

    def parse_response(self, response):
        """Parse response to extract value"""
        if not response or len(response) < 2:
            return None

        # Skip Report ID (byte 0)
        ascii_response = response[1:].decode('ascii', errors='ignore').rstrip('\x00')

        # Response format: "5b" + feature_code + value + "\r"
        # Example: "5b00600000\r"
        if not ascii_response.startswith('5b'):
            return {'format': 'unexpected', 'raw': ascii_response}

        # Remove "5b00" prefix and "\r" suffix
        if ascii_response.endswith('\r'):
            ascii_response = ascii_response[:-1]

        # Extract feature code and value
        # Pattern: 5b + 00 + FEATURE_CODE + VALUE
        if len(ascii_response) >= 4:
            # Feature code length varies (1-3 chars typically)
            # We need to match against the original command to know where feature code ends
            return {
                'format': 'standard',
                'raw': ascii_response,
                'prefix': ascii_response[:4],  # "5b00"
                'data': ascii_response[4:]     # Feature code + value
            }

        return {'format': 'unknown', 'raw': ascii_response}

    def test_get_command(self, command_name, ascii_cmd, hex_cmd):
        """Test a single GET command"""
        result = {
            'command_name': command_name,
            'ascii_sent': ascii_cmd,
            'hex_sent': hex_cmd,
            'timestamp': datetime.now().isoformat(),
            'success': False,
            'response_hex': None,
            'response_ascii': None,
            'parsed_value': None,
            'error': None
        }

        try:
            # Send command (without \r, we add it in send_command)
            cmd_str = ascii_cmd.rstrip('\r')
            self.send_command(cmd_str)

            # Wait briefly for response
            time.sleep(0.05)

            # Read response
            response = self.read_response(timeout_ms=1000)

            if response:
                result['success'] = True
                result['response_hex'] = response.hex(' ')
                result['response_ascii'] = ''.join(
                    chr(b) if 32 <= b < 127 else '.'
                    for b in response
                )

                # Parse response
                parsed = self.parse_response(response)
                result['parsed_value'] = parsed

            else:
                result['error'] = 'No response received'

        except Exception as e:
            result['error'] = str(e)

        return result

    def load_get_commands(self):
        """Load all GET commands from CSV"""
        csv_file = Path('../usb_commands_complete.csv')
        if not csv_file.exists():
            csv_file = Path('usb_commands_complete.csv')

        get_commands = []
        with open(csv_file, 'r') as f:
            reader = csv.DictReader(f)
            for row in reader:
                if row['Type'] == 'GET':
                    get_commands.append(row)

        return get_commands

    def run_all_tests(self, max_commands=None):
        """Run tests for all GET commands"""
        commands = self.load_get_commands()

        print(f"{'='*70}")
        print(f"Phase 2: USB HID GET Commands Testing")
        print(f"{'='*70}")
        print(f"\nTotal GET commands to test: {len(commands)}")
        if max_commands:
            print(f"Limited to first {max_commands} for this run")
            commands = commands[:max_commands]
        print(f"\nSAFETY: Read-only operations only\n")

        for i, cmd in enumerate(commands, 1):
            print(f"[{i}/{len(commands)}] Testing: {cmd['CommandName']:30s} ", end='', flush=True)

            result = self.test_get_command(
                cmd['CommandName'],
                cmd['ASCII'],
                cmd['Hex']
            )

            self.results.append(result)

            if result['success']:
                # Show parsed value
                parsed = result['parsed_value']
                if parsed and parsed.get('format') == 'standard':
                    print(f"✓ Value: {parsed['data']}")
                else:
                    print(f"✓ (unexpected format)")
            else:
                print(f"✗ {result['error']}")

            # Small delay between commands
            time.sleep(0.1)

    def analyze_results(self):
        """Analyze test results"""
        print(f"\n{'='*70}")
        print("RESULTS ANALYSIS")
        print(f"{'='*70}\n")

        total = len(self.results)
        successful = sum(1 for r in self.results if r['success'])
        failed = total - successful

        print(f"Total commands tested: {total}")
        print(f"Successful responses:  {successful} ({successful*100//total}%)")
        print(f"Failed/No response:    {failed} ({failed*100//total}%)")

        # Check for unique values
        if successful > 0:
            print(f"\nUnique response values found:")
            values = {}
            for r in self.results:
                if r['success'] and r['parsed_value']:
                    val = r['parsed_value'].get('data', 'unknown')
                    if val not in values:
                        values[val] = []
                    values[val].append(r['command_name'])

            for val, commands in sorted(values.items()):
                print(f"  Value '{val}': {len(commands)} commands")
                if len(commands) <= 5:
                    for cmd in commands:
                        print(f"    - {cmd}")

    def save_results(self):
        """Save results to JSON and CSV"""
        # JSON format (detailed)
        json_output = {
            'test_phase': 'Phase 2: USB HID GET Commands',
            'timestamp': datetime.now().isoformat(),
            'device': {
                'vid': 0x1462,
                'pid': 0x3FA4,
                'manufacturer': 'MS',
                'product': 'MSI Gaming Controller'
            },
            'summary': {
                'total_commands': len(self.results),
                'successful': sum(1 for r in self.results if r['success']),
                'failed': sum(1 for r in self.results if not r['success'])
            },
            'results': self.results
        }

        with open('test_results_phase2.json', 'w') as f:
            json.dump(json_output, f, indent=2)
        print(f"\n✓ Detailed results saved to: test_results_phase2.json")

        # CSV format (summary)
        with open('test_results_phase2.csv', 'w', newline='') as f:
            fieldnames = ['command_name', 'ascii_sent', 'success', 'parsed_value', 'response_ascii', 'error']
            writer = csv.DictWriter(f, fieldnames=fieldnames)
            writer.writeheader()

            for r in self.results:
                writer.writerow({
                    'command_name': r['command_name'],
                    'ascii_sent': r['ascii_sent'],
                    'success': r['success'],
                    'parsed_value': r['parsed_value'].get('data', '') if r['parsed_value'] else '',
                    'response_ascii': r['response_ascii'] or '',
                    'error': r['error'] or ''
                })

        print(f"✓ Summary saved to: test_results_phase2.csv")

    def close(self):
        if self.dev:
            self.dev.close()

def main():
    tester = GetCommandTester()

    try:
        # Run all tests (or limit for initial run)
        # Set max_commands=10 for quick test, None for full run
        tester.run_all_tests(max_commands=None)

        # Analyze results
        tester.analyze_results()

        # Save results
        tester.save_results()

    finally:
        tester.close()

    print(f"\n{'='*70}")
    print("Phase 2 Complete")
    print(f"{'='*70}")
    print("\nNext: Review test_results_phase2.json and update specifications")

if __name__ == '__main__':
    main()
