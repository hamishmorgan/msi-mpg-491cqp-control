#!/usr/bin/env python3
"""
Extract all USB HID commands from decompiled MonitorControlLibrary.dll
Cross-reference with captured Wireshark traffic
"""

import re
from pathlib import Path

def extract_command_enum():
    """Extract CommandType enum values"""
    enum_file = Path("gaming-intelligence-extracted/decompiled/MonitorControlLibrary/CommandType.cs")
    content = enum_file.read_text()

    # Parse enum entries: "Name = Value,"
    pattern = r'(\w+)\s*=\s*(\d+)'
    commands = {}

    for match in re.finditer(pattern, content):
        name = match.group(1)
        value = int(match.group(2))
        commands[value] = name

    return commands

def extract_command_bytes():
    """Extract command byte arrays from Nuvoton.cs"""
    nuvoton_file = Path("gaming-intelligence-extracted/decompiled/MonitorControlLibrary/Nuvoton.cs")
    content = nuvoton_file.read_text()

    # Find the dictionary initialization section
    # Pattern: CommandType.Name, new byte[N] { bytes }
    pattern = r'CommandType\.(\w+),\s*new byte\[\d+\]\s*\{([^}]+)\}'

    command_bytes = {}

    for match in re.finditer(pattern, content):
        name = match.group(1)
        bytes_str = match.group(2)

        # Parse byte values
        byte_values = [int(b.strip()) for b in bytes_str.split(',') if b.strip()]

        # Convert to ASCII where possible
        ascii_cmd = ''.join(chr(b) if 32 <= b < 127 else f'\\x{b:02x}' for b in byte_values)

        command_bytes[name] = {
            'bytes': byte_values,
            'hex': ' '.join(f'{b:02x}' for b in byte_values),
            'ascii': ascii_cmd
        }

    return command_bytes

def extract_captured_commands():
    """Extract unique commands from USB capture analysis"""
    # From our previous analysis of USBPcap3.pcapng
    captured = {
        '6800;30': 'Periodic status/keepalive (every ~1s)',
        '5800110': 'Periodic GET feature 0x11',
        '5800190': 'GET feature 0x19',
        '5800280': 'GET feature 0x28',
        '58002:0': 'GET feature 0x2A (display issue?)',
        '58002A0': 'GET feature 0x2A',
        '5800500': 'GET feature 0x50',
        '5800600': 'GET feature 0x60 (input source)',
        '5b008>0000': 'SET KVM Auto mode (TESTED)',
        '5b008>0001': 'SET KVM Upstream mode (TESTED)',
        '5b008>0002': 'SET KVM Type-C mode (TESTED)',
    }
    return captured

def analyze_command_format(cmd_bytes):
    """Analyze command format to determine type"""
    if not cmd_bytes:
        return "Unknown format"

    ascii = ''.join(chr(b) if 32 <= b < 127 else '' for b in cmd_bytes)

    # GET command: starts with '58' (ASCII "X"?)
    if ascii.startswith('58'):
        return "GET"
    # SET command: starts with '5b' (ASCII "[")
    elif ascii.startswith('5b'):
        return "SET"
    # Status/other
    elif ascii.startswith('68'):
        return "STATUS/OTHER"
    else:
        return "UNKNOWN"

def main():
    print("Extracting USB HID Commands from MSI Gaming Intelligence")
    print("=" * 70)

    # Extract enum
    print("\n[1/3] Extracting CommandType enum...")
    enum_commands = extract_command_enum()
    print(f"  Found {len(enum_commands)} command types")

    # Extract byte arrays
    print("\n[2/3] Extracting command byte arrays...")
    command_bytes = extract_command_bytes()
    print(f"  Found {len(command_bytes)} command implementations")

    # Cross-reference with captures
    print("\n[3/3] Cross-referencing with captured traffic...")
    captured = extract_captured_commands()
    print(f"  Found {len(captured)} unique captured commands")

    # Generate comprehensive output
    print("\n" + "=" * 70)
    print("COMMAND ANALYSIS RESULTS")
    print("=" * 70)

    # Group commands by type
    get_commands = {}
    set_commands = {}
    other_commands = {}

    for name, data in command_bytes.items():
        cmd_type = analyze_command_format(data['bytes'])
        if cmd_type == "GET":
            get_commands[name] = data
        elif cmd_type == "SET":
            set_commands[name] = data
        else:
            other_commands[name] = data

    print(f"\nCommand Type Distribution:")
    print(f"  GET commands: {len(get_commands)}")
    print(f"  SET commands: {len(set_commands)}")
    print(f"  Other commands: {len(other_commands)}")

    # Check coverage
    print(f"\nCaptured vs Decompiled:")
    print(f"  Captured commands: {len(captured)}")
    print(f"  Decompiled commands: {len(command_bytes)}")

    # Find captured commands not in decompiled (shouldn't happen)
    captured_ascii = set(captured.keys())
    decompiled_ascii = {data['ascii'].replace('\\x0d', '\r').replace('\r', '').strip()
                        for data in command_bytes.values()}

    missing_in_decompiled = captured_ascii - decompiled_ascii
    if missing_in_decompiled:
        print(f"\n  WARNING: {len(missing_in_decompiled)} captured commands not found in decompiled code:")
        for cmd in missing_in_decompiled:
            print(f"    - {cmd}")

    # Output detailed CSV for further analysis
    output_file = Path("usb_commands_complete.csv")
    with output_file.open('w') as f:
        f.write("CommandName,Type,ASCII,Hex,InCapture,Tested,Notes\n")

        for name, data in sorted(command_bytes.items()):
            cmd_type = analyze_command_format(data['bytes'])
            ascii_clean = data['ascii'].replace('\\x0d', '\\r')
            ascii_search = data['ascii'].replace('\\x0d', '\r').replace('\r', '').strip()

            in_capture = "Yes" if any(ascii_search in cap for cap in captured.keys()) else "No"
            tested = "Yes" if name in ["KVM"] or "KVM" in name else "No"

            f.write(f'"{name}","{cmd_type}","{ascii_clean}","{data["hex"]}",{in_capture},{tested},""\n')

    print(f"\n✓ Full command list written to: {output_file}")

    # Summary statistics
    tested_count = sum(1 for name in command_bytes if "KVM" in name)
    print(f"\nTesting Status:")
    print(f"  Tested commands: {tested_count}")
    print(f"  Untested commands: {len(command_bytes) - tested_count}")
    print(f"  Test coverage: {tested_count / len(command_bytes) * 100:.1f}%")

if __name__ == '__main__':
    main()
