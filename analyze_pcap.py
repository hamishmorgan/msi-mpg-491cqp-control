#!/usr/bin/env python3
"""
Analyze comprehensive USB capture to extract SET commands and value ranges
"""

import subprocess
import re
from collections import defaultdict
import json

def extract_hid_data():
    """Extract all USB HID data from pcap"""
    cmd = [
        'tshark', '-r', '/home/hamish/Downloads/USBPcap3_v3.pcapng',
        '-T', 'fields',
        '-e', 'frame.number',
        '-e', 'frame.time_relative',
        '-e', 'usbhid.data',
        '-e', 'usb.src',
        '-e', 'usb.dst'
    ]

    result = subprocess.run(cmd, capture_output=True, text=True)
    return result.stdout.strip().split('\n')

def parse_hid_packet(hex_data):
    """Parse HID packet and extract command"""
    if not hex_data or len(hex_data) < 4:
        return None

    # Convert hex string to bytes
    try:
        data_bytes = bytes.fromhex(hex_data)
    except:
        return None

    if len(data_bytes) < 2:
        return None

    # Check for Report ID 0x01
    if data_bytes[0] != 0x01:
        return None

    # Convert to ASCII
    try:
        ascii_data = data_bytes[1:].decode('ascii', errors='ignore').rstrip('\x00')
    except:
        return None

    # Check for our command patterns
    if not ascii_data.startswith(('58', '5b', '68', '6b')):
        return None

    # Extract command up to \r
    if '\r' in ascii_data:
        cmd = ascii_data[:ascii_data.index('\r')]
    else:
        cmd = ascii_data

    return cmd

def categorize_command(cmd):
    """Categorize command type"""
    if cmd.startswith('58'):
        return 'GET'
    elif cmd.startswith('5b'):
        return 'SET'
    elif cmd.startswith('68'):
        return 'STATUS'
    elif cmd.startswith('6b'):
        return 'UNKNOWN_6B'
    else:
        return 'UNKNOWN'

def extract_feature_and_value(cmd):
    """Extract feature code and value from command"""
    if cmd.startswith('58'):
        # GET: 5800{feature}
        feature = cmd[2:]
        return feature, None
    elif cmd.startswith('5b'):
        # SET: 5b00{feature}{value}
        # Need to separate feature from value
        # Feature codes are variable length, value is typically 4 digits
        content = cmd[4:]  # Remove "5b00"
        if len(content) >= 4:
            # Assume last 4 chars are value
            value = content[-4:]
            feature = content[:-4]
            return feature, value
        return content, None
    elif cmd.startswith('68'):
        # STATUS: 6800{feature}
        feature = cmd[4:]
        return feature, None

    return None, None

def main():
    print("Extracting USB HID data from comprehensive capture...")
    print("This may take a minute...\n")

    lines = extract_hid_data()

    # Parse all packets
    commands = []
    get_commands = defaultdict(int)
    set_commands = defaultdict(lambda: defaultdict(int))
    status_commands = defaultdict(int)
    unknown_commands = defaultdict(int)

    for line in lines:
        if not line.strip():
            continue

        parts = line.split('\t')
        if len(parts) < 3:
            continue

        frame_num = parts[0]
        timestamp = parts[1] if len(parts) > 1 else ''
        hex_data = parts[2] if len(parts) > 2 else ''

        cmd = parse_hid_packet(hex_data)
        if not cmd:
            continue

        cmd_type = categorize_command(cmd)
        feature, value = extract_feature_and_value(cmd)

        commands.append({
            'frame': frame_num,
            'timestamp': timestamp,
            'type': cmd_type,
            'command': cmd,
            'feature': feature,
            'value': value
        })

        # Categorize
        if cmd_type == 'GET':
            get_commands[cmd] += 1
        elif cmd_type == 'SET':
            set_commands[feature][value] += 1
        elif cmd_type == 'STATUS':
            status_commands[cmd] += 1
        else:
            unknown_commands[cmd] += 1

    print(f"Total HID commands found: {len(commands)}")
    print(f"  GET commands: {sum(get_commands.values())} ({len(get_commands)} unique)")
    print(f"  SET commands: {sum(sum(v.values()) for v in set_commands.values())} ({len(set_commands)} unique features)")
    print(f"  STATUS commands: {sum(status_commands.values())} ({len(status_commands)} unique)")
    print(f"  Unknown commands: {sum(unknown_commands.values())}")

    # Show GET commands
    print(f"\n{'='*70}")
    print("UNIQUE GET COMMANDS")
    print(f"{'='*70}")
    for cmd in sorted(get_commands.keys()):
        count = get_commands[cmd]
        feature, _ = extract_feature_and_value(cmd)
        print(f"{cmd:20s} (feature {feature:6s}) - seen {count:4d} times")

    # Show SET commands with value ranges
    print(f"\n{'='*70}")
    print("SET COMMANDS WITH VALUE RANGES")
    print(f"{'='*70}")
    for feature in sorted(set_commands.keys()):
        values = set_commands[feature]
        value_list = sorted(values.keys())
        print(f"\nFeature {feature:6s}:")
        print(f"  Command prefix: 5b00{feature}")
        print(f"  Unique values: {len(value_list)}")
        if len(value_list) <= 20:
            for val in value_list:
                print(f"    {val} (seen {values[val]} times)")
        else:
            print(f"    {value_list[0]} ... {value_list[-1]} (showing first/last only)")
            print(f"    Full range: {value_list}")

    # Show STATUS commands
    if status_commands:
        print(f"\n{'='*70}")
        print("STATUS COMMANDS (68...)")
        print(f"{'='*70}")
        for cmd in sorted(status_commands.keys()):
            count = status_commands[cmd]
            print(f"{cmd:20s} - seen {count:4d} times")

    # Show unknown commands
    if unknown_commands:
        print(f"\n{'='*70}")
        print("UNKNOWN COMMAND TYPES")
        print(f"{'='*70}")
        for cmd in sorted(unknown_commands.keys()):
            count = unknown_commands[cmd]
            print(f"{cmd:20s} - seen {count:4d} times")

    # Save detailed data
    output = {
        'summary': {
            'total_commands': len(commands),
            'unique_get': len(get_commands),
            'unique_set_features': len(set_commands),
            'unique_status': len(status_commands)
        },
        'get_commands': dict(get_commands),
        'set_commands': {k: dict(v) for k, v in set_commands.items()},
        'status_commands': dict(status_commands),
        'unknown_commands': dict(unknown_commands),
        'all_commands': commands
    }

    with open('wireshark_comprehensive_analysis.json', 'w') as f:
        json.dump(output, f, indent=2)

    print(f"\n{'='*70}")
    print("✓ Detailed analysis saved to: wireshark_comprehensive_analysis.json")
    print(f"{'='*70}")

if __name__ == '__main__':
    main()
