#!/usr/bin/env python3
"""
Extract frames from video and use OCR to create a timeline of testing activities
"""

import subprocess
import json
from pathlib import Path
import time

def extract_frames(video_path, output_dir, interval_seconds=10):
    """Extract frames at regular intervals"""
    output_dir = Path(output_dir)
    output_dir.mkdir(exist_ok=True)

    # Get video duration
    cmd = [
        'ffprobe', '-v', 'quiet', '-print_format', 'json',
        '-show_format', video_path
    ]
    result = subprocess.run(cmd, capture_output=True, text=True)
    duration = float(json.loads(result.stdout)['format']['duration'])

    print(f"Video duration: {duration:.1f} seconds ({duration/60:.1f} minutes)")
    print(f"Extracting frames every {interval_seconds} seconds...")

    frames = []
    timestamps = []

    # Extract frames at intervals
    for t in range(0, int(duration), interval_seconds):
        output_file = output_dir / f"frame_{t:05d}.png"

        cmd = [
            'ffmpeg', '-ss', str(t), '-i', video_path,
            '-vframes', '1', '-q:v', '2',
            str(output_file),
            '-y'
        ]

        result = subprocess.run(cmd, capture_output=True)

        if output_file.exists():
            frames.append(str(output_file))
            timestamps.append(t)
            if len(frames) % 10 == 0:
                print(f"  Extracted {len(frames)} frames...")

    print(f"✓ Extracted {len(frames)} frames total")
    return frames, timestamps

def extract_text_from_image(image_path):
    """Use tesseract OCR to extract text from image"""
    try:
        cmd = ['tesseract', image_path, 'stdout', '--psm', '11']
        result = subprocess.run(cmd, capture_output=True, text=True)
        return result.stdout.strip()
    except Exception as e:
        return f"[OCR Error: {e}]"

def analyze_frames(frames, timestamps):
    """Analyze frames with OCR to identify UI elements"""
    print("\nAnalyzing frames with OCR...")

    timeline = []

    for i, (frame, timestamp) in enumerate(zip(frames, timestamps)):
        minutes = timestamp // 60
        seconds = timestamp % 60

        print(f"[{minutes:02d}:{seconds:02d}] Analyzing frame {i+1}/{len(frames)}...", end='\r')

        text = extract_text_from_image(frame)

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

        if detected or (i % 6 == 0):  # Save every 6th frame or if keywords found
            timeline.append({
                'timestamp': timestamp,
                'time_str': f"{minutes:02d}:{seconds:02d}",
                'frame': frame,
                'detected_categories': list(set(detected)),
                'text_sample': text[:200] if text else ''
            })

    print(f"\n✓ Analyzed {len(frames)} frames")
    return timeline

def create_summary(timeline):
    """Create summary of testing activities"""
    print("\n" + "="*70)
    print("VIDEO TIMELINE SUMMARY")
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

    print("\nTimeline Entries with Activity:")
    for entry in timeline:
        if entry['detected_categories']:
            print(f"\n[{entry['time_str']}]")
            print(f"  Categories: {', '.join(entry['detected_categories'])}")
            if entry['text_sample']:
                # Show first few lines of OCR text
                lines = entry['text_sample'].split('\n')[:3]
                for line in lines:
                    if line.strip():
                        print(f"    > {line.strip()}")

def main():
    video_path = "/home/hamish/Downloads/ckv-cpsd-dkq (2025-12-05 18_18 GMT).mp4"
    output_dir = "video_frames"

    # Check if tesseract is available
    try:
        subprocess.run(['tesseract', '--version'], capture_output=True, check=True)
    except:
        print("ERROR: tesseract OCR not installed")
        print("Install with: sudo apt install tesseract-ocr")
        return

    print("="*70)
    print("VIDEO TIMELINE EXTRACTION")
    print("="*70)

    # Extract frames every 10 seconds
    frames, timestamps = extract_frames(video_path, output_dir, interval_seconds=10)

    # Analyze with OCR
    timeline = analyze_frames(frames, timestamps)

    # Create summary
    create_summary(timeline)

    # Save detailed timeline
    output_file = 'video_timeline.json'
    with open(output_file, 'w') as f:
        json.dump(timeline, f, indent=2)

    print(f"\n✓ Detailed timeline saved to: {output_file}")
    print(f"✓ Frames saved to: {output_dir}/")

    print("\n" + "="*70)
    print("Next steps:")
    print("  1. Review video_timeline.json for detailed OCR results")
    print("  2. Manually inspect key frames in video_frames/")
    print("  3. Correlate timeline with USB capture timestamps")
    print("="*70)

if __name__ == '__main__':
    main()
