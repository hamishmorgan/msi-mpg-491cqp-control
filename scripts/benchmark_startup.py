#!/usr/bin/env python3
"""Benchmark startup time for all MSI Monitor Control GUIs."""

import subprocess
import time
import re
import os
import sys
from datetime import datetime
from pathlib import Path
from dataclasses import dataclass

# Apps to benchmark
APPS = [
    ("CLI (features)", "./target/release/msi-monitor", ["-v", "features"]),
    ("egui", "./target/release/msi-gui", []),
    ("Slint", "./target/release/msi-gui-slint", []),
    ("Iced", "./target/release/msi-gui-iced", []),
    ("Dioxus", "./target/release/msi-gui-dioxus", []),
    ("Tauri", "./target/release/msi-gui-tauri", []),
]

TIMEOUT = 5  # seconds
RUNS = 3
WARMUP_RUNS = 1

@dataclass
class BenchmarkResult:
    name: str
    features_loaded: int
    duration_ms: float
    first_timestamp: str
    last_timestamp: str


def parse_timestamp(ts_str: str) -> datetime:
    """Parse ISO timestamp from log output."""
    # Format: 2025-12-07T15:13:14.362868Z
    return datetime.fromisoformat(ts_str.replace('Z', '+00:00'))


def run_app(name: str, cmd: str, args: list[str]) -> BenchmarkResult | None:
    """Run an app and measure startup time."""
    env = os.environ.copy()
    env["RUST_LOG"] = "info"

    try:
        result = subprocess.run(
            [cmd] + args,
            env=env,
            capture_output=True,
            text=True,
            timeout=TIMEOUT,
        )
        output = result.stderr + result.stdout
    except subprocess.TimeoutExpired as e:
        # Expected for GUI apps - capture partial output
        output = ""
        if e.stderr:
            output += e.stderr.decode() if isinstance(e.stderr, bytes) else e.stderr
        if e.stdout:
            output += e.stdout.decode() if isinstance(e.stdout, bytes) else e.stdout
    except FileNotFoundError:
        print(f"  ERROR: {cmd} not found")
        return None

    # Find all timestamps
    timestamp_pattern = r'(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z)'
    timestamps = re.findall(timestamp_pattern, output)

    # Count feature reads
    feature_reads = output.count("Feature read")

    if not timestamps:
        print(f"  WARNING: No timestamps found in output")
        return None

    first_ts = timestamps[0]
    last_ts = timestamps[-1]

    # Find last feature read timestamp specifically
    feature_read_lines = [line for line in output.split('\n') if "Feature read" in line]
    if feature_read_lines:
        last_feature_match = re.search(timestamp_pattern, feature_read_lines[-1])
        if last_feature_match:
            last_ts = last_feature_match.group(1)

    try:
        first_dt = parse_timestamp(first_ts)
        last_dt = parse_timestamp(last_ts)
        duration_ms = (last_dt - first_dt).total_seconds() * 1000
    except Exception as e:
        print(f"  WARNING: Failed to parse timestamps: {e}")
        return None

    return BenchmarkResult(
        name=name,
        features_loaded=feature_reads,
        duration_ms=duration_ms,
        first_timestamp=first_ts,
        last_timestamp=last_ts,
    )


def build_release():
    """Build all packages in release mode."""
    print("Building all packages in release mode...")
    packages = [
        "msi-core", "msi-monitor", "msi-gui",
        "msi-gui-slint", "msi-gui-iced", "msi-gui-dioxus", "msi-gui-tauri"
    ]
    cmd = ["cargo", "build", "--release"] + [f"--package={p}" for p in packages]

    result = subprocess.run(cmd, capture_output=True, text=True)
    if result.returncode != 0:
        print("Build failed!")
        print(result.stderr)
        sys.exit(1)
    print("Build complete.\n")


def main():
    os.chdir(Path(__file__).parent)

    # Build first
    build_release()

    results: dict[str, list[BenchmarkResult]] = {name: [] for name, _, _ in APPS}

    # Warmup runs
    print(f"Running {WARMUP_RUNS} warmup run(s)...")
    for name, cmd, args in APPS:
        for _ in range(WARMUP_RUNS):
            run_app(name, cmd, args)
    print("Warmup complete.\n")

    # Benchmark runs
    print(f"Running {RUNS} benchmark run(s) per app...\n")

    for run_num in range(RUNS):
        print(f"=== Run {run_num + 1}/{RUNS} ===")
        for name, cmd, args in APPS:
            result = run_app(name, cmd, args)
            if result:
                results[name].append(result)
                print(f"  {name}: {result.features_loaded} features in {result.duration_ms:.1f}ms")
            else:
                print(f"  {name}: FAILED")
        print()
        # Small delay between runs
        time.sleep(0.5)

    # Summary
    print("=" * 60)
    print("SUMMARY")
    print("=" * 60)
    print(f"{'App':<15} {'Features':<10} {'Min (ms)':<10} {'Max (ms)':<10} {'Avg (ms)':<10}")
    print("-" * 60)

    summary = []
    for name, _, _ in APPS:
        runs = results[name]
        if runs:
            features = runs[0].features_loaded
            times = [r.duration_ms for r in runs]
            min_t = min(times)
            max_t = max(times)
            avg_t = sum(times) / len(times)
            summary.append((name, features, avg_t))
            print(f"{name:<15} {features:<10} {min_t:<10.1f} {max_t:<10.1f} {avg_t:<10.1f}")
        else:
            print(f"{name:<15} {'N/A':<10} {'N/A':<10} {'N/A':<10} {'N/A':<10}")

    print("-" * 60)

    # Rank by average time
    print("\nRanking (fastest to slowest):")
    summary.sort(key=lambda x: x[2])
    for i, (name, features, avg_t) in enumerate(summary, 1):
        print(f"  {i}. {name}: {avg_t:.1f}ms ({features} features)")


if __name__ == "__main__":
    main()
