#!/usr/bin/env python3
"""Analyze MonitorControlLibrary.dll to find KVM control VCP codes"""

import dnfile
import sys

def analyze_dll(dll_path):
    print(f"Analyzing {dll_path}...")

    # Load the .NET assembly
    pe = dnfile.dnPE(dll_path)

    print("\n=== Type Definitions ===")
    # Get all type definitions
    if hasattr(pe.net.mdtables, 'TypeDef'):
        for row in pe.net.mdtables.TypeDef:
            type_name = row.TypeName
            namespace = row.TypeNamespace if hasattr(row, 'TypeNamespace') else ""

            # Get actual string values from heaps
            if isinstance(type_name, int):
                type_name = pe.net.strings.get(type_name, "")
            if isinstance(namespace, int):
                namespace = pe.net.strings.get(namespace, "")

            full_name = f"{namespace}.{type_name}" if namespace else type_name

            # Filter for interesting types
            if any(keyword in str(full_name).lower() for keyword in ['kvm', 'command', 'monitor', 'control', 'cmdtype']):
                print(f"\nType: {full_name}")
                print(f"  Flags: {hex(row.Flags) if hasattr(row, 'Flags') else 'N/A'}")

    print("\n=== Field Definitions (Looking for Constants) ===")
    # Look for fields that might be VCP code constants
    if hasattr(pe.net.mdtables, 'Field'):
        for row in pe.net.mdtables.Field:
            field_name = row.Name if hasattr(row, 'Name') else 0
            if isinstance(field_name, int):
                field_name = pe.net.strings.get(field_name, "")

            # Look for KVM-related fields
            if any(keyword in str(field_name).lower() for keyword in ['kvm', 'autoscan', 'upstream', 'typec', 'cmd']):
                print(f"\nField: {field_name}")
                print(f"  Flags: {hex(row.Flags) if hasattr(row, 'Flags') else 'N/A'}")

    print("\n=== Method Definitions ===")
    # Get interesting methods
    if hasattr(pe.net.mdtables, 'MethodDef'):
        for row in pe.net.mdtables.MethodDef:
            method_name = row.Name if hasattr(row, 'Name') else 0
            if isinstance(method_name, int):
                method_name = pe.net.strings.get(method_name, "")

            # Filter for KVM or command-related methods
            if any(keyword in str(method_name).lower() for keyword in ['kvm', 'autoscan', 'setcmd', 'getcmd', 'sendmonitor', 'vcp']):
                print(f"\nMethod: {method_name}")
                print(f"  RVA: {hex(row.Rva) if hasattr(row, 'Rva') else 'N/A'}")

    print("\n=== User Strings ===")
    # Look for interesting strings in the #US heap
    if hasattr(pe.net, 'user_strings'):
        for offset, string_val in pe.net.user_strings.items():
            if string_val and any(keyword in str(string_val).lower() for keyword in ['kvm', 'autoscan', 'upstream', 'type-c', 'typec', 'vcp']):
                print(f"String @{hex(offset)}: {string_val}")

if __name__ == "__main__":
    import os
    script_dir = os.path.dirname(os.path.abspath(__file__))
    dll_path = os.path.join(script_dir, "app", "MonitorControlLibrary.dll")
    analyze_dll(dll_path)
