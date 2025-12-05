#!/usr/bin/env python3
"""Extract CommandType enum values from MonitorControlLibrary.dll"""

import dnfile
import os
import struct

def analyze_dll(dll_path):
    print(f"Analyzing {dll_path}...")

    # Load the .NET assembly
    pe = dnfile.dnPE(dll_path)

    print("\n=== Looking for CommandType Enum ===\n")

    # Find CommandType type
    command_type_def = None
    command_type_token = None

    for idx, row in enumerate(pe.net.mdtables.TypeDef):
        type_name = row.TypeName
        if isinstance(type_name, int):
            type_name = pe.net.strings.get(type_name, "")

        if type_name == "CommandType":
            command_type_def = row
            command_type_token = idx + 1  # Tokens are 1-indexed
            print(f"Found CommandType at token {hex(0x02000000 | command_type_token)}")
            break

    if not command_type_def:
        print("CommandType enum not found!")
        return

    # Get fields for this type (enum values)
    print("\nEnum Values:")
    print("=" * 60)

    for row in pe.net.mdtables.Field:
        # Check if this field belongs to CommandType
        field_name = row.Name
        if isinstance(field_name, int):
            field_name = pe.net.strings.get(field_name, "")

        # Enum fields have a 'value__' special field and then the actual enum values
        if field_name and field_name != "value__":
            # Try to get the constant value
            # Look in the Constant table for this field's value
            try:
                # Fields are referenced by their token
                for const_row in pe.net.mdtables.Constant:
                    # Check if this constant belongs to our field
                    if hasattr(const_row, 'Value') and const_row.Value:
                        # Try to parse the value
                        value_bytes = const_row.Value
                        if len(value_bytes) >= 4:
                            value = struct.unpack('<I', value_bytes[:4])[0]
                            print(f"{field_name:30} = {value:3} (0x{value:02X})")
            except:
                pass

    print("\n=== All Fields (looking for KVM-related) ===\n")

    # Also print all KVM-related fields with their containing type
    for typedef in pe.net.mdtables.TypeDef:
        type_name = typedef.TypeName
        if isinstance(type_name, int):
            type_name = pe.net.strings.get(type_name, "")

        # Look for any KVM or command-related types
        if any(kw in str(type_name).lower() for kw in ['kvm', 'command', 'monitor']):
            print(f"\nType: {type_name}")

            # Get fields for this type
            for row in pe.net.mdtables.Field:
                field_name = row.Name
                if isinstance(field_name, int):
                    field_name = pe.net.strings.get(field_name, "")

                if field_name and any(kw in str(field_name).lower() for kw in ['kvm', 'auto', 'upstream', 'typec']):
                    print(f"  Field: {field_name}")

if __name__ == "__main__":
    script_dir = os.path.dirname(os.path.abspath(__file__))
    dll_path = os.path.join(script_dir, "app", "MonitorControlLibrary.dll")
    analyze_dll(dll_path)
