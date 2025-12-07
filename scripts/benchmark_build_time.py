#!/usr/bin/env python3
"""Benchmark build times for all MSI Monitor Control GUIs."""

import subprocess
import time
import os
import sys
from pathlib import Path

# Packages to benchmark (name, package)
PACKAGES = [
    ("egui", "msi-gui"),
    ("Slint", "msi-gui-slint"),
    ("Iced", "msi-gui-iced"),
    ("Dioxus", "msi-gui-dioxus"),
    ("Tauri", "msi-gui-tauri"),
]


def run_command(cmd: list[str], capture: bool = True) -> subprocess.CompletedProcess:
    """Run a command and return the result."""
    return subprocess.run(
        cmd,
        capture_output=capture,
        text=True,
    )


def build_all_deps():
    """Build all packages to cache dependencies."""
    print("Building all packages to cache dependencies...")
    result = run_command(["cargo", "build", "--release"])
    if result.returncode != 0:
        print("Failed to build dependencies!")
        print(result.stderr)
        return False
    print("Dependencies cached.\n")
    return True


def measure_clean_build_time(name: str, package: str) -> float | None:
    """Full clean build from scratch (no cached dependencies)."""
    # Full cargo clean
    run_command(["cargo", "clean"])

    # Build and measure time
    start = time.time()
    result = run_command(["cargo", "build", "--release", "-p", package])
    elapsed = time.time() - start

    if result.returncode != 0:
        print(f"  Failed to build {package}")
        return None

    return elapsed


def measure_build_time(name: str, package: str) -> float | None:
    """Clean and rebuild a single package, measuring time."""
    # Clean the package
    result = run_command(["cargo", "clean", "-p", package])
    if result.returncode != 0:
        print(f"  Failed to clean {package}")
        return None

    # Touch main.rs to force recompile (handles case where binary is cached)
    main_paths = [
        f"crates/{package}/src/main.rs",
        f"crates/{package}/src-tauri/src/main.rs",  # Tauri structure
    ]
    for main_path in main_paths:
        if Path(main_path).exists():
            Path(main_path).touch()
            break

    # Build and measure time
    start = time.time()
    result = run_command(["cargo", "build", "--release", "-p", package])
    elapsed = time.time() - start

    if result.returncode != 0:
        print(f"  Failed to build {package}")
        return None

    return elapsed


def main():
    os.chdir(Path(__file__).parent)

    clean_build = "--clean" in sys.argv

    print("=" * 60)
    print("BUILD TIME BENCHMARK")
    print("=" * 60)

    if clean_build:
        print("Measuring CLEAN build time (from scratch, no cache)")
        print("WARNING: This will take a long time!\n")

        results = []
        for name, package in PACKAGES:
            print(f"Measuring {name} ({package})...")
            elapsed = measure_clean_build_time(name, package)
            if elapsed is not None:
                results.append((name, elapsed))
                print(f"  Build time: {elapsed:.1f}s")
            else:
                print(f"  FAILED")
            print()
    else:
        print("Measuring incremental rebuild time (dependencies cached)")
        print("Use --clean for full clean build times\n")

        # First, build everything to cache dependencies
        if not build_all_deps():
            return

        results = []
        for name, package in PACKAGES:
            print(f"Measuring {name} ({package})...")
            elapsed = measure_build_time(name, package)
            if elapsed is not None:
                results.append((name, elapsed))
                print(f"  Build time: {elapsed:.1f}s")
            else:
                print(f"  FAILED")
            print()

    # Summary
    print("=" * 60)
    print("SUMMARY")
    print("=" * 60)
    print(f"{'Framework':<15} {'Build Time':<15}")
    print("-" * 30)

    for name, elapsed in sorted(results, key=lambda x: x[1]):
        print(f"{name:<15} {elapsed:.1f}s")

    print("-" * 30)
    print("\nRanking (fastest to slowest):")
    for i, (name, elapsed) in enumerate(sorted(results, key=lambda x: x[1]), 1):
        print(f"  {i}. {name}: {elapsed:.1f}s")


if __name__ == "__main__":
    main()
