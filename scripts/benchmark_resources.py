#!/usr/bin/env python3
"""Benchmark memory and CPU usage for all MSI Monitor Control GUIs."""

import subprocess
import time
import os
import re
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

SETTLE_TIME = 3  # seconds to wait for app to settle
MEASURE_DURATION = 5  # seconds to measure CPU over


@dataclass
class ResourceUsage:
    name: str
    rss_mb: float  # Resident Set Size in MB
    vsz_mb: float  # Virtual memory size in MB
    cpu_percent: float  # CPU usage percentage


def get_process_stats(pid: int) -> tuple[float, float, float] | None:
    """Get RSS (MB), VSZ (MB), and CPU% for a process."""
    try:
        # Use ps to get memory stats
        result = subprocess.run(
            ["ps", "-o", "rss=,vsz=,%cpu=", "-p", str(pid)],
            capture_output=True,
            text=True,
        )
        if result.returncode != 0:
            return None

        parts = result.stdout.strip().split()
        if len(parts) >= 3:
            rss_kb = float(parts[0])
            vsz_kb = float(parts[1])
            cpu = float(parts[2])
            return (rss_kb / 1024, vsz_kb / 1024, cpu)
    except Exception:
        pass
    return None


def measure_cpu_over_time(pid: int, duration: float, interval: float = 0.5) -> float:
    """Measure average CPU usage over a duration."""
    samples = []
    elapsed = 0
    while elapsed < duration:
        stats = get_process_stats(pid)
        if stats:
            samples.append(stats[2])
        time.sleep(interval)
        elapsed += interval

    return sum(samples) / len(samples) if samples else 0


def benchmark_app(name: str, cmd: str, args: list[str]) -> ResourceUsage | None:
    """Run an app and measure its resource usage."""
    env = os.environ.copy()
    env["RUST_LOG"] = "warn"  # Reduce log noise

    is_cli = "msi-monitor" in cmd

    try:
        if is_cli:
            # CLI runs and exits - just measure peak memory
            result = subprocess.run(
                ["/usr/bin/time", "-v", cmd] + args,
                env=env,
                capture_output=True,
                text=True,
                timeout=30,
            )
            # Parse "Maximum resident set size" from time output
            for line in result.stderr.split('\n'):
                if "Maximum resident set size" in line:
                    match = re.search(r'(\d+)', line)
                    if match:
                        rss_kb = int(match.group(1))
                        return ResourceUsage(
                            name=name,
                            rss_mb=rss_kb / 1024,
                            vsz_mb=0,  # Not available from time
                            cpu_percent=0,  # Not meaningful for CLI
                        )
            return None
        else:
            # GUI app - run in background and measure
            proc = subprocess.Popen(
                [cmd] + args,
                env=env,
                stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL,
            )

            # Wait for app to start and settle
            time.sleep(SETTLE_TIME)

            if proc.poll() is not None:
                print(f"  {name}: Process exited early")
                return None

            # Get memory stats
            stats = get_process_stats(proc.pid)
            if not stats:
                proc.terminate()
                proc.wait()
                return None

            rss_mb, vsz_mb, _ = stats

            # Measure CPU over time
            cpu_percent = measure_cpu_over_time(proc.pid, MEASURE_DURATION)

            # Clean up
            proc.terminate()
            try:
                proc.wait(timeout=5)
            except subprocess.TimeoutExpired:
                proc.kill()
                proc.wait()

            return ResourceUsage(
                name=name,
                rss_mb=rss_mb,
                vsz_mb=vsz_mb,
                cpu_percent=cpu_percent,
            )

    except subprocess.TimeoutExpired:
        print(f"  {name}: Timeout")
        return None
    except FileNotFoundError:
        print(f"  {name}: Binary not found")
        return None
    except Exception as e:
        print(f"  {name}: Error - {e}")
        return None


def main():
    os.chdir(Path(__file__).parent)

    print("=" * 60)
    print("RESOURCE USAGE BENCHMARK")
    print("=" * 60)
    print(f"Settle time: {SETTLE_TIME}s, CPU measure duration: {MEASURE_DURATION}s")
    print()

    results = []

    for name, cmd, args in APPS:
        print(f"Measuring {name}...")
        result = benchmark_app(name, cmd, args)
        if result:
            results.append(result)
            if "CLI" in name:
                print(f"  RSS: {result.rss_mb:.1f} MB (peak)")
            else:
                print(f"  RSS: {result.rss_mb:.1f} MB, VSZ: {result.vsz_mb:.1f} MB, CPU: {result.cpu_percent:.1f}%")
        print()

    # Summary table
    print("=" * 60)
    print("SUMMARY")
    print("=" * 60)
    print(f"{'App':<20} {'RSS (MB)':<12} {'VSZ (MB)':<12} {'CPU %':<10}")
    print("-" * 60)

    for r in results:
        if "CLI" in r.name:
            print(f"{r.name:<20} {r.rss_mb:<12.1f} {'N/A':<12} {'N/A':<10}")
        else:
            print(f"{r.name:<20} {r.rss_mb:<12.1f} {r.vsz_mb:<12.1f} {r.cpu_percent:<10.1f}")

    print("-" * 60)

    # Ranking
    gui_results = [r for r in results if "CLI" not in r.name]
    if gui_results:
        print("\nMemory Ranking (lowest RSS first):")
        for i, r in enumerate(sorted(gui_results, key=lambda x: x.rss_mb), 1):
            print(f"  {i}. {r.name}: {r.rss_mb:.1f} MB")

        print("\nCPU Ranking (lowest idle CPU first):")
        for i, r in enumerate(sorted(gui_results, key=lambda x: x.cpu_percent), 1):
            print(f"  {i}. {r.name}: {r.cpu_percent:.1f}%")


if __name__ == "__main__":
    main()
