#!/usr/bin/env python3
"""
Analyze which commands are actually USED vs just DEFINED
Compare with test results to identify:
1. Used commands that work
2. Used commands that error (likely model-specific unavailable)
3. Unused commands (dead code)
"""

import json
import csv

# Commands exposed in MsgSender.cs (the PUBLIC API)
USED_COMMANDS = {
    'AdaptiveSync',
    'BlackEqualizer',
    'Brightness',
    'ColorB',
    'ColorG',
    'ColorR',
    'ColorTemperature',
    'Contrast',
    'ContrastEnhance',
    'Crosshair',
    'EyeCare',
    'FPSCounter',
    'FPSCounterLoc',
    'GameLatencyFree',
    'GameTimer',
    'GameTimerCounter1',
    'GameTimerCounterLoc',
    'GameTimerSettingSelection',
    'GamingMode',
    'HDCR',
    'Hotkey',
    'ImageAntiBlur',
    'InputSource',
    'Language',
    'MotionBlurFree',
    'OSDTimeOut',
    'PBPSource',
    'PIPLoc',
    'PIPPBPOff',
    'PIPSize',
    'PIPSource',
    'Perfessional',  # Note: typo in code
    'Reset',
    'ResponseTime',
    'ScreenSize',
    'Sharpness',
    'Transparency'
}

# Load test results
with open('test_results_comprehensive.json', 'r') as f:
    test_data = json.load(f)

# Organize results
used_working = []
used_errors = []
unused_working = []
unused_errors = []

for result in test_data['results']:
    desc = result.get('description', '')
    cmd_name = desc.split('(')[0].strip()

    # Skip Wireshark-only commands
    if 'from Wireshark' in desc and 'C# GetCmdDictionary' not in desc:
        continue

    is_valid = result.get('is_valid', False)
    is_used = cmd_name in USED_COMMANDS

    entry = {
        'command': cmd_name,
        'feature_code': result['command'],
        'value': result.get('value', 'N/A'),
        'description': desc
    }

    if is_used and is_valid:
        used_working.append(entry)
    elif is_used and not is_valid:
        used_errors.append(entry)
    elif not is_used and is_valid:
        unused_working.append(entry)
    elif not is_used and not is_valid:
        unused_errors.append(entry)

print("="*70)
print("COMMAND USAGE ANALYSIS")
print("="*70)

print(f"\nPUBLIC API COMMANDS (exposed in MsgSender.cs): {len(USED_COMMANDS)}")
print(f"Total GET commands in dictionaries: 125")
print(f"Unused/dead code commands: {125 - len(USED_COMMANDS)} ({100*(125-len(USED_COMMANDS))//125}%)")

print(f"\n{'='*70}")
print("CATEGORY 1: USED COMMANDS THAT WORK ✓")
print(f"{'='*70}")
print(f"Count: {len(used_working)}/{len(USED_COMMANDS)} exposed commands work")
print("\nThese are actively used by the UI and work on MPG 491CQP:\n")
for cmd in sorted(used_working, key=lambda x: x['command']):
    print(f"  ✓ {cmd['command']:30s} = {cmd['value']:6s}  ({cmd['feature_code']})")

print(f"\n{'='*70}")
print("CATEGORY 2: USED COMMANDS THAT ERROR ✗")
print(f"{'='*70}")
print(f"Count: {len(used_errors)}/{len(USED_COMMANDS)} exposed commands")
print("\nThese are in the UI but NOT supported by MPG 491CQP:")
print("(Model-specific features not available on this monitor)\n")
for cmd in sorted(used_errors, key=lambda x: x['command']):
    print(f"  ✗ {cmd['command']:30s} ERROR   ({cmd['feature_code']})")

print(f"\n{'='*70}")
print("CATEGORY 3: UNUSED COMMANDS THAT WORK")
print(f"{'='*70}")
print(f"Count: {len(unused_working)}")
print("\nThese work but are NOT exposed in the UI:")
print("(Hidden/diagnostic features or legacy code)\n")
for cmd in sorted(unused_working, key=lambda x: x['command'])[:20]:
    print(f"  ? {cmd['command']:30s} = {cmd['value']:6s}  ({cmd['feature_code']})")
if len(unused_working) > 20:
    print(f"  ... and {len(unused_working) - 20} more")

print(f"\n{'='*70}")
print("CATEGORY 4: UNUSED COMMANDS THAT ERROR")
print(f"{'='*70}")
print(f"Count: {len(unused_errors)}")
print("\nThese are dead code - neither used nor supported:\n")
for cmd in sorted(unused_errors, key=lambda x: x['command'])[:20]:
    print(f"  - {cmd['command']:30s} ERROR   ({cmd['feature_code']})")
if len(unused_errors) > 20:
    print(f"  ... and {len(unused_errors) - 20} more")

print(f"\n{'='*70}")
print("SUMMARY")
print(f"{'='*70}")
print(f"\nPublic API Coverage (commands exposed to UI):")
print(f"  Working:     {len(used_working):3d} / {len(USED_COMMANDS)} ({100*len(used_working)//len(USED_COMMANDS)}%)")
print(f"  Unavailable: {len(used_errors):3d} / {len(USED_COMMANDS)} ({100*len(used_errors)//len(USED_COMMANDS)}%)")

print(f"\nInternal/Hidden Commands (not in public API):")
print(f"  Working:     {len(unused_working):3d} / {125-len(USED_COMMANDS)}")
print(f"  Unavailable: {len(unused_errors):3d} / {125-len(USED_COMMANDS)}")

print(f"\nConclusion:")
print(f"  - {len(used_errors)} UI features not available on MPG 491CQP (model-specific)")
print(f"  - {len(unused_working)} hidden/diagnostic features discovered")
print(f"  - {len(unused_errors)} dead code commands (unused + unsupported)")

# Save detailed breakdown
with open('command_usage_analysis.csv', 'w', newline='') as f:
    fieldnames = ['category', 'command', 'feature_code', 'value', 'status']
    writer = csv.DictWriter(f, fieldnames=fieldnames)
    writer.writeheader()

    for cmd in used_working:
        writer.writerow({
            'category': 'USED_WORKING',
            'command': cmd['command'],
            'feature_code': cmd['feature_code'],
            'value': cmd['value'],
            'status': 'Available on MPG 491CQP'
        })

    for cmd in used_errors:
        writer.writerow({
            'category': 'USED_ERROR',
            'command': cmd['command'],
            'feature_code': cmd['feature_code'],
            'value': 'ERROR',
            'status': 'Not available on MPG 491CQP'
        })

    for cmd in unused_working:
        writer.writerow({
            'category': 'UNUSED_WORKING',
            'command': cmd['command'],
            'feature_code': cmd['feature_code'],
            'value': cmd['value'],
            'status': 'Hidden feature (not in UI)'
        })

    for cmd in unused_errors:
        writer.writerow({
            'category': 'UNUSED_ERROR',
            'command': cmd['command'],
            'feature_code': cmd['feature_code'],
            'value': 'ERROR',
            'status': 'Dead code'
        })

print(f"\n✓ Detailed analysis saved to: command_usage_analysis.csv")
