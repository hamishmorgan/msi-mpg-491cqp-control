#!/usr/bin/env python3
"""
Extract USB HID commands from decompiled MonitorControlLibrary.dll
Properly separates GET and SET command dictionaries
"""

import re
from pathlib import Path
import csv

def extract_dictionary_commands(content, dict_name):
    """Extract commands from a specific dictionary (GetCmdDictionary or SetCmdDictionary)"""
    # Find the dictionary definition
    # Pattern: public Dictionary<CommandType, byte[]> {dict_name} = new Dictionary<CommandType, byte[]>
    # Then extract all CommandType.Name, new byte[] entries until the next };

    # Find start of dictionary
    dict_pattern = rf'{dict_name}\s*=\s*new Dictionary<CommandType,\s*byte\[\]>'
    match = re.search(dict_pattern, content)

    if not match:
        print(f"Dictionary {dict_name} not found!")
        return {}

    # Find the section from this match to the closing };
    start_pos = match.end()

    # Find matching closing brace - need to count braces
    brace_count = 0
    in_dict = False
    dict_content_end = start_pos

    for i in range(start_pos, len(content)):
        if content[i] == '{':
            brace_count += 1
            in_dict = True
        elif content[i] == '}':
            brace_count -= 1
            if in_dict and brace_count == 0:
                dict_content_end = i
                break

    dict_content = content[start_pos:dict_content_end]

    # Now extract all CommandType.Name, new byte[] entries from this content
    pattern = r'CommandType\.(\w+),\s*new byte\[\d+\]\s*\{([^}]+)\}'

    commands = {}
    for cmd_match in re.finditer(pattern, dict_content):
        name = cmd_match.group(1)
        bytes_str = cmd_match.group(2)

        # Parse byte values
        byte_values = [int(b.strip()) for b in bytes_str.split(',') if b.strip()]

        # Convert to ASCII
        ascii_cmd = ''.join(chr(b) if 32 <= b < 127 else f'\\x{b:02x}' for b in byte_values)

        # Convert to hex string
        hex_cmd = ' '.join(f'{b:02x}' for b in byte_values)

        commands[name] = {
            'ascii': ascii_cmd,
            'hex': hex_cmd,
            'bytes': byte_values
        }

    return commands

def main():
    nuvoton_file = Path("gaming-intelligence-extracted/decompiled/MonitorControlLibrary/Nuvoton.cs")
    content = nuvoton_file.read_text()

    print("Extracting commands from Nuvoton.cs...")

    # Extract both dictionaries
    get_commands = extract_dictionary_commands(content, 'GetCmdDictionary')
    set_commands = extract_dictionary_commands(content, 'SetCmdDictionary')

    print(f"Found {len(get_commands)} GET commands")
    print(f"Found {len(set_commands)} SET commands")

    # Combine into a single list with type
    all_commands = []

    for name, cmd in get_commands.items():
        all_commands.append({
            'CommandName': name,
            'Type': 'GET',
            'ASCII': cmd['ascii'],
            'Hex': cmd['hex'].upper()
        })

    for name, cmd in set_commands.items():
        all_commands.append({
            'CommandName': name,
            'Type': 'SET',
            'ASCII': cmd['ascii'],
            'Hex': cmd['hex'].upper()
        })

    # Sort by command name
    all_commands.sort(key=lambda x: (x['Type'], x['CommandName']))

    # Write to CSV
    output_file = 'usb_commands_fixed.csv'
    with open(output_file, 'w', newline='') as f:
        fieldnames = ['CommandName', 'Type', 'ASCII', 'Hex']
        writer = csv.DictWriter(f, fieldnames=fieldnames)
        writer.writeheader()
        writer.writerows(all_commands)

    print(f"\n✓ Commands saved to: {output_file}")

    # Show some examples
    print("\nExample GET commands:")
    for cmd in all_commands[:5]:
        if cmd['Type'] == 'GET':
            print(f"  {cmd['CommandName']:30s} {cmd['ASCII']}")

    print("\nExample SET commands:")
    for cmd in all_commands:
        if cmd['Type'] == 'SET':
            print(f"  {cmd['CommandName']:30s} {cmd['ASCII']}")
            break

if __name__ == '__main__':
    main()
