#!/usr/bin/env python3
"""
Continuous VCP code monitor for reverse engineering KVM functionality.
Polls input source and vendor codes, highlighting changes in real-time.
"""

import subprocess
import time
import re
from datetime import datetime
from typing import Dict, Optional


class VCPMonitor:
    CODES = {
        0x60: "Input Source",
        0xE6: "Vendor E6",
        0xF1: "Vendor F1",
        0xF4: "Vendor F4",
        0xFE: "Vendor FE",
        0xFF: "Vendor FF",
    }

    # ANSI color codes
    YELLOW = '\033[1;33m'
    RED = '\033[0;31m'
    GREEN = '\033[0;32m'
    BLUE = '\033[0;34m'
    RESET = '\033[0m'

    def __init__(self, interval: float = 1.0, log_file: Optional[str] = None):
        self.interval = interval
        self.log_file = log_file
        self.previous: Dict[int, str] = {}
        self.iteration = 0

        if log_file:
            with open(log_file, 'w') as f:
                f.write(f"VCP Monitor Log - Started {datetime.now()}\n")
                f.write("=" * 80 + "\n\n")

    def read_vcp(self, code: int) -> Optional[str]:
        """Read VCP code and return formatted value string"""
        try:
            result = subprocess.run(
                ["ddcutil", "getvcp", f"0x{code:02x}"],
                capture_output=True,
                text=True,
                timeout=5
            )
            if result.returncode == 0:
                # Extract just the value portion after the colon
                match = re.search(r'VCP code 0x[0-9a-f]+ \([^)]+\):\s*(.+)$', result.stdout.strip())
                if match:
                    return match.group(1).strip()
            return None
        except Exception as e:
            return f"Error: {e}"

    def log_change(self, code: int, old_value: str, new_value: str):
        """Log a change to file if logging is enabled"""
        if not self.log_file:
            return

        with open(self.log_file, 'a') as f:
            timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
            name = self.CODES.get(code, f"Unknown 0x{code:02x}")
            f.write(f"[{timestamp}] {name} (0x{code:02x})\n")
            f.write(f"  Old: {old_value}\n")
            f.write(f"  New: {new_value}\n\n")

    def clear_screen(self):
        """Clear terminal screen"""
        print("\033[2J\033[H", end='')

    def run(self):
        """Main monitoring loop"""
        print(f"Monitoring VCP codes every {self.interval}s")
        print("Switch monitor modes manually to observe changes")
        if self.log_file:
            print(f"Logging changes to: {self.log_file}")
        print("Press Ctrl+C to stop\n")

        try:
            while True:
                self.clear_screen()

                # Header
                timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
                print("=" * 70)
                print(f"{timestamp}  |  Iteration: {self.iteration}")
                print("=" * 70)
                print()

                changes_detected = False

                # Poll all codes
                for code in sorted(self.CODES.keys()):
                    name = self.CODES[code]
                    value = self.read_vcp(code)

                    if value is None:
                        print(f"0x{code:02x} ({name:20s}): <read failed>")
                        continue

                    # Check for changes
                    prev = self.previous.get(code)
                    if prev and prev != value:
                        # Highlight changed value
                        print(f"{self.YELLOW}0x{code:02x}{self.RESET} ({name:20s}): {self.RED}{value}{self.RESET}")
                        print(f"       {' ' * 20}  {self.GREEN}was: {prev}{self.RESET}")
                        changes_detected = True
                        self.log_change(code, prev, value)
                    else:
                        print(f"0x{code:02x} ({name:20s}): {value}")

                    self.previous[code] = value

                if changes_detected:
                    print()
                    print(f"{self.YELLOW}{'*** CHANGES DETECTED ***':^70}{self.RESET}")

                self.iteration += 1
                time.sleep(self.interval)

        except KeyboardInterrupt:
            print("\n\nMonitoring stopped.")
            if self.log_file:
                print(f"Changes logged to: {self.log_file}")


def main():
    import argparse

    parser = argparse.ArgumentParser(description="Monitor VCP codes for KVM reverse engineering")
    parser.add_argument("-i", "--interval", type=float, default=1.0,
                        help="Polling interval in seconds (default: 1.0)")
    parser.add_argument("-l", "--log", type=str,
                        help="Log changes to file")

    args = parser.parse_args()

    monitor = VCPMonitor(interval=args.interval, log_file=args.log)
    monitor.run()


if __name__ == "__main__":
    main()
