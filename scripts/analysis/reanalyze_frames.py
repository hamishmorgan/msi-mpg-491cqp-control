#!/usr/bin/env python3
"""
Re-run OCR analysis on already-extracted frames
"""

import subprocess
import json
from pathlib import Path

def extract_text_from_image(image_path):
    """Use tesseract OCR to extract text from image"""
    try:
        cmd = ['tesseract', image_path, 'stdout', '--psm', '11']
        result = subprocess.run(cmd, capture_output=True, text=True)
        return result.stdout.strip()
    except Exception as e:
        return f"[OCR Error: {e}]"

def main():
    frames_dir = Path('video_frames')
    frames = sorted(frames_dir.glob('frame_*.png'))

    print(f"Re-analyzing {len(frames)} frames with OCR...")

    timeline = []

    for i, frame in enumerate(frames):
        # Extract timestamp from filename: frame_TTTTT.png
        timestamp = int(frame.stem.split('_')[1])
        minutes = timestamp // 60
        seconds = timestamp % 60

        print(f"[{minutes:02d}:{seconds:02d}] Frame {i+1}/{len(frames)}...", end='\r')

        text = extract_text_from_image(str(frame))

        # Look for key UI elements
        keywords = {
            'Gaming Intelligence': 'app_name',
            'Picture Mode': 'picture_mode',
            'Brightness': 'brightness',
            'Contrast': 'contrast',
            'Sharpness': 'sharpness',
            'Color Temperature': 'color_temp',
            'Gaming Mode': 'gaming_mode',
            'Black Equalizer': 'black_equalizer',
            'Response Time': 'response_time',
            'Input Source': 'input_source',
            'HDMI': 'input',
            'DisplayPort': 'input',
            'Type-C': 'input',
            'PIP': 'pip_pbp',
            'PBP': 'pip_pbp',
            'KVM': 'kvm',
            'RGB': 'rgb',
            'Mystic Light': 'mystic_light',
            'HDR': 'hdr',
            'Professional': 'professional',
            'sRGB': 'color_space',
            'Adobe RGB': 'color_space',
            'DCI-P3': 'color_space',
            'FPS Counter': 'fps_counter',
            'Crosshair': 'crosshair',
            'OptixScope': 'optixscope',
            'OSD': 'osd',
        }

        detected = []
        for keyword, category in keywords.items():
            if keyword.lower() in text.lower():
                detected.append(category)

        timeline.append({
            'timestamp': timestamp,
            'time_str': f"{minutes:02d}:{seconds:02d}",
            'frame': str(frame),
            'detected_categories': list(set(detected)),
            'text': text
        })

    print(f"\n✓ Re-analyzed {len(frames)} frames")

    # Create summary
    print("\n" + "="*70)
    print("TIMELINE SUMMARY")
    print("="*70)

    activities = {}
    for entry in timeline:
        for category in entry['detected_categories']:
            if category not in activities:
                activities[category] = []
            activities[category].append(entry['time_str'])

    if activities:
        print("\nDetected Activities:")
        for category, timestamps in sorted(activities.items()):
            print(f"  {category:20s}: {len(timestamps):3d} occurrences")
            if len(timestamps) <= 5:
                print(f"    Times: {', '.join(timestamps)}")
            else:
                print(f"    First: {timestamps[0]}, Last: {timestamps[-1]}")

    # Show entries with text
    print("\nFrames with Text Content:")
    for entry in timeline[:30]:  # Show first 30
        if entry['text'] and not entry['text'].startswith('[OCR Error'):
            print(f"\n[{entry['time_str']}]")
            if entry['detected_categories']:
                print(f"  Categories: {', '.join(entry['detected_categories'])}")
            # Show first few lines
            lines = entry['text'].split('\n')[:3]
            for line in lines:
                if line.strip():
                    print(f"    {line.strip()}")

    # Save updated timeline
    with open('video_timeline_fixed.json', 'w') as f:
        json.dump(timeline, f, indent=2)

    print(f"\n✓ Timeline saved to: video_timeline_fixed.json")

if __name__ == '__main__':
    main()
