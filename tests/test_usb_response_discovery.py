#!/usr/bin/env python3
"""
Phase 1: USB HID Response Format Discovery
SAFETY: Read-only operations, no monitor changes
"""

import hid
import time
import json
from datetime import datetime

class ResponseDiscovery:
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

    def test_method(self, method_name, test_func):
        """Run a test method and record results"""
        print(f"\n{'='*70}")
        print(f"Test: {method_name}")
        print(f"{'='*70}")

        result = {
            'method': method_name,
            'timestamp': datetime.now().isoformat(),
            'success': False,
            'response': None,
            'notes': []
        }

        try:
            response = test_func()

            # Convert list to bytes if needed
            if isinstance(response, list):
                response = bytes(response) if response else None

            result['success'] = bool(response)
            result['response'] = response.hex(' ') if response else None

            if response:
                print(f"✓ Response received: {len(response)} bytes")
                print(f"  Hex: {response.hex(' ')}")

                # Try ASCII decode
                ascii_text = ''.join(chr(b) if 32 <= b < 127 else '.' for b in response)
                print(f"  ASCII: {ascii_text}")
                result['ascii'] = ascii_text

                # Check for patterns
                if response[0] == 0x01:
                    result['notes'].append("Response has Report ID 0x01")
                    print(f"  Note: Response has Report ID 0x01")

                # Check for known values
                if any(b in [0x0F, 0x10, 0x11, 0x12] for b in response):
                    result['notes'].append("Contains possible input source value")
                    print(f"  Note: Contains possible input source value")

            else:
                print(f"✗ No response received")

        except Exception as e:
            result['error'] = str(e)
            print(f"✗ Error: {e}")

        self.results.append(result)
        return response

    def test_1_input_report_1s(self):
        """Test 1.1: HID Input Report with 1s timeout"""
        def test():
            self.send_command("5800600")  # Get input source (known safe command)
            time.sleep(0.05)
            return self.dev.read(64, timeout_ms=1000)
        return self.test_method("Input Report (1s timeout)", test)

    def test_2_input_report_5s(self):
        """Test 1.2: HID Input Report with 5s timeout"""
        def test():
            self.send_command("5800600")
            time.sleep(0.05)
            return self.dev.read(64, timeout_ms=5000)
        return self.test_method("Input Report (5s timeout)", test)

    def test_3_input_report_immediate(self):
        """Test 1.3: HID Input Report immediate read (no delay)"""
        def test():
            self.send_command("5800600")
            # No delay - read immediately
            return self.dev.read(64, timeout_ms=1000)
        return self.test_method("Input Report (immediate read)", test)

    def test_4_feature_report_id_01(self):
        """Test 1.4: HID Feature Report (Report ID 0x01)"""
        def test():
            self.send_command("5800600")
            time.sleep(0.05)
            try:
                return self.dev.get_feature_report(0x01, 64)
            except Exception as e:
                print(f"  Feature report not supported: {e}")
                return None
        return self.test_method("Feature Report (ID 0x01)", test)

    def test_5_feature_report_scan(self):
        """Test 1.5: Scan feature report IDs 0x00-0x03"""
        def test():
            self.send_command("5800600")
            time.sleep(0.05)

            responses = []
            for report_id in [0x00, 0x01, 0x02, 0x03]:
                try:
                    resp = self.dev.get_feature_report(report_id, 64)
                    if resp:
                        print(f"  Report ID 0x{report_id:02X}: Got {len(resp)} bytes")
                        responses.append((report_id, resp))
                except Exception as e:
                    print(f"  Report ID 0x{report_id:02X}: {e}")

            return responses[0][1] if responses else None
        return self.test_method("Feature Report Scan (IDs 0x00-0x03)", test)

    def test_6_unsolicited_messages(self):
        """Test 1.6: Wait for unsolicited messages (10 seconds)"""
        def test():
            print("  Waiting for unsolicited messages (10 seconds)...")
            self.dev.set_nonblocking(1)

            messages = []
            for i in range(10):
                resp = self.dev.read(64)
                if resp:
                    # Convert list to bytes
                    resp_bytes = bytes(resp) if isinstance(resp, list) else resp
                    print(f"  [{i}s] Received: {resp_bytes.hex(' ')[:40]}...")
                    messages.append(resp_bytes)
                time.sleep(1)

            self.dev.set_nonblocking(0)  # Restore blocking mode
            return messages[0] if messages else None
        return self.test_method("Unsolicited Messages (10s wait)", test)

    def test_7_multiple_commands(self):
        """Test 1.7: Send multiple different GET commands"""
        def test():
            test_commands = [
                ("5800600\r", "Input Source"),
                ("5800110\r", "Quick Charger"),
                ("58002A0\r", "OptixScope"),
            ]

            all_responses = []
            for cmd, name in test_commands:
                print(f"\n  Testing: {name} ({cmd.strip()})")
                self.send_command(cmd.strip())
                time.sleep(0.05)
                resp = self.dev.read(64, timeout_ms=1000)

                if resp:
                    # Convert list to bytes
                    resp_bytes = bytes(resp) if isinstance(resp, list) else resp
                    print(f"    ✓ Response: {resp_bytes.hex(' ')[:40]}...")
                    all_responses.append(resp_bytes)
                else:
                    print(f"    ✗ No response")

            return all_responses[0] if all_responses else None
        return self.test_method("Multiple GET Commands", test)

    def analyze_responses(self):
        """Analyze all responses to find patterns"""
        print(f"\n{'='*70}")
        print("RESPONSE ANALYSIS")
        print(f"{'='*70}\n")

        responses_received = [r for r in self.results if r['response']]

        if not responses_received:
            print("⚠ No responses received from any method")
            print("\nPossible explanations:")
            print("1. Monitor doesn't send responses to GET commands")
            print("2. Different read method required (polling? events?)")
            print("3. Responses only sent for specific commands")
            return

        print(f"✓ Responses received: {len(responses_received)}/{len(self.results)} methods")

        # Find which method works best
        print("\nWorking methods:")
        for r in responses_received:
            print(f"  • {r['method']}")

        # Look for common patterns
        if responses_received:
            print("\nResponse patterns:")
            first_bytes = set(r['response'][:2] if r['response'] else None for r in responses_received)
            print(f"  First 2 bytes: {first_bytes}")

    def save_results(self):
        """Save results to JSON"""
        output = {
            'test_phase': 'Phase 1: USB HID Response Discovery',
            'timestamp': datetime.now().isoformat(),
            'device': {
                'vid': 0x1462,
                'pid': 0x3FA4,
                'manufacturer': 'MS',
                'product': 'MSI Gaming Controller'
            },
            'results': self.results
        }

        with open('test_results_phase1.json', 'w') as f:
            json.dump(output, f, indent=2)

        print(f"\n✓ Results saved to: test_results_phase1.json")

    def close(self):
        if self.dev:
            self.dev.close()

def main():
    print("="*70)
    print("Phase 1: USB HID Response Format Discovery")
    print("="*70)
    print("\nSAFETY: Read-only operations, no monitor changes")
    print("Duration: ~2 minutes")
    print()

    tester = ResponseDiscovery()

    try:
        # Run all test methods
        tester.test_1_input_report_1s()
        tester.test_2_input_report_5s()
        tester.test_3_input_report_immediate()
        tester.test_4_feature_report_id_01()
        tester.test_5_feature_report_scan()

        print("\n" + "="*70)
        print("TEST: Unsolicited Messages")
        print("="*70)
        print("\nMonitoring for unsolicited messages (10 seconds)...")
        tester.test_6_unsolicited_messages()

        print("\n" + "="*70)
        print("TEST: Multiple Commands")
        print("="*70)
        tester.test_7_multiple_commands()

        # Analyze results
        tester.analyze_responses()

        # Save results
        tester.save_results()

    finally:
        tester.close()

    print("\n" + "="*70)
    print("Phase 1 Complete")
    print("="*70)
    print("\nNext: Review test_results_phase1.json to determine response format")

if __name__ == '__main__':
    main()
