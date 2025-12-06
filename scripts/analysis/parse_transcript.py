#!/usr/bin/env python3
"""
Parse transcript and create structured timeline of testing activities
"""

import re
import json

def parse_transcript(filepath):
    """Parse transcript file into structured timeline"""

    with open(filepath, 'r') as f:
        lines = f.readlines()

    timeline = []
    current_time = None
    current_text = []

    for line in lines:
        # Check for timestamp line (e.g., "0:25/30:38" or "0:12")
        time_match = re.match(r'^(\d+):(\d+)', line.strip())
        if time_match:
            # Save previous entry if exists
            if current_time and current_text:
                timeline.append({
                    'timestamp': current_time,
                    'text': ' '.join(current_text)
                })
                current_text = []

            mins = int(time_match.group(1))
            secs = int(time_match.group(2))
            current_time = mins * 60 + secs
            continue

        # Check for speaker text line
        speaker_match = re.match(r'\(Hamish Morgan\)\s*(.+)', line.strip())
        if speaker_match:
            text = speaker_match.group(1).strip()
            current_text.append(text)

    # Add final entry
    if current_time and current_text:
        timeline.append({
            'timestamp': current_time,
            'text': ' '.join(current_text)
        })

    return timeline

def identify_actions(timeline):
    """Identify key actions and settings from transcript"""

    actions = []

    # Keywords to identify different types of actions
    action_patterns = {
        'mode_change': [
            (r'changing it to (.+?)(?:\.|$|going|It)', 'Gaming Mode'),
            (r'set it to (.+?)(?:\.|$|which|I)', 'Setting'),
            (r'setting it to (.+?)(?:\.|$|which|I)', 'Setting'),
        ],
        'feature_test': [
            (r'crosshair', 'Crosshair'),
            (r'AI vision', 'AI Vision'),
            (r'optic scope', 'OptixScope'),
            (r'KVM', 'KVM'),
            (r'night vision', 'Night Vision'),
            (r'adaptive sync', 'Adaptive Sync'),
            (r'low blue light', 'Low Blue Light'),
            (r'Type-C PVP charge', 'Type-C PD Charge'),
            (r'HDMI 2\.1', 'HDMI 2.1'),
            (r'Display HDR', 'Display HDR'),
            (r'brightness', 'Brightness'),
            (r'contrast', 'Contrast'),
            (r'sharpness', 'Sharpness'),
            (r'screen size', 'Screen Size'),
            (r'image enhancement', 'Image Enhancement'),
            (r'color temperature', 'Color Temperature'),
            (r'pip|picture in picture', 'PIP'),
            (r'PBP|picture beside picture', 'PBP'),
            (r'pixel shift', 'Pixel Shift'),
            (r'static screen detection', 'Static Screen Detection'),
            (r'multi.*logo detection', 'Multi Logo Detection'),
            (r'taskbar detection', 'Taskbar Detection'),
            (r'boundary detection', 'Boundary Detection'),
            (r'refresh rate|frame counter', 'FPS Counter'),
            (r'alarm clock', 'Alarm Clock'),
            (r'input source', 'Input Source'),
            (r'auto scan', 'Auto Scan'),
            (r'transparency', 'Transparency'),
            (r'OSD timeout', 'OSD Timeout'),
            (r'HDMI CC', 'HDMI-CEC'),
            (r'nav key', 'Navigation Keys'),
        ],
        'value_test': [
            (r'(\d+)\s*to\s*(\d+)', 'Value Range'),
            (r'zero', '0'),
            (r'100', '100'),
        ]
    }

    for entry in timeline:
        mins = entry['timestamp'] // 60
        secs = entry['timestamp'] % 60
        time_str = f"{mins:02d}:{secs:02d}"
        text_lower = entry['text'].lower()

        detected_features = []

        # Check for feature mentions
        for pattern, feature in action_patterns['feature_test']:
            if re.search(pattern, text_lower):
                detected_features.append(feature)

        if detected_features:
            actions.append({
                'time': time_str,
                'timestamp': entry['timestamp'],
                'features': list(set(detected_features)),
                'text': entry['text'][:200]
            })

    return actions

def create_summary(timeline, actions):
    """Create summary of testing session"""

    print("="*70)
    print("TRANSCRIPT ANALYSIS - Testing Session Summary")
    print("="*70)

    print(f"\nTotal duration: {timeline[-1]['timestamp']//60} minutes {timeline[-1]['timestamp']%60} seconds")
    print(f"Total transcript entries: {len(timeline)}")
    print(f"Actions identified: {len(actions)}")

    # Count feature mentions
    feature_counts = {}
    for action in actions:
        for feature in action['features']:
            feature_counts[feature] = feature_counts.get(feature, 0) + 1

    print("\nFeatures Tested (by mention count):")
    for feature, count in sorted(feature_counts.items(), key=lambda x: -x[1]):
        print(f"  {feature:30s}: {count:3d} times")

    # Show timeline of major actions
    print(f"\n{'='*70}")
    print("TESTING TIMELINE")
    print(f"{'='*70}\n")

    for action in actions:
        print(f"[{action['time']}] {', '.join(action['features'])}")
        # print(f"    {action['text']}")

    return feature_counts

def main():
    print("Parsing transcript...")
    timeline = parse_transcript('transcript.txt')

    print(f"✓ Parsed {len(timeline)} timeline entries")

    print("\nIdentifying actions...")
    actions = identify_actions(timeline)

    print(f"✓ Identified {len(actions)} actions")

    # Create summary
    feature_counts = create_summary(timeline, actions)

    # Save structured data
    output = {
        'timeline': timeline,
        'actions': actions,
        'feature_summary': feature_counts
    }

    with open('transcript_analysis.json', 'w') as f:
        json.dump(output, f, indent=2)

    print(f"\n{'='*70}")
    print("✓ Analysis saved to: transcript_analysis.json")
    print(f"{'='*70}")

if __name__ == '__main__':
    main()
