#!/usr/bin/env bash
#
# Generate module dependency diagram for msi-core
#
# Prerequisites:
#   - cargo-modules: cargo install cargo-modules
#   - d2: brew install d2 (or see https://d2lang.com)
#
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
OUTPUT_DIR="$PROJECT_ROOT/docs/images"

# Ensure output directory exists
mkdir -p "$OUTPUT_DIR"

DOT_FILE="$OUTPUT_DIR/module-dependencies.dot"
D2_FILE="$OUTPUT_DIR/module-dependencies.d2"
SVG_FILE="$OUTPUT_DIR/module-dependencies.svg"

echo "Step 1: Generating DOT file..."
cargo modules dependencies --package msi-core > "$DOT_FILE"

echo "Step 2: Converting DOT to D2..."
{
    echo "direction: right"
    echo ""
    echo "# Auto-generated from cargo modules dependencies"
    echo "# Run: scripts/gen-module-deps.sh"
    echo ""

    # Extract edges from DOT and convert to D2
    # DOT: "msi_core::foo" -> "msi_core::bar"
    # D2:  msi_core__foo -> msi_core__bar
    grep -E '^\s*"[^"]+" -> "[^"]+"' "$DOT_FILE" \
        | sed -E 's/.*"([^"]+)"[[:space:]]*->[[:space:]]*"([^"]+)".*/\1 -> \2/' \
        | sed 's/::/_/g' \
        | sort -u
} > "$D2_FILE"

echo "Step 3: Generating SVG with d2..."
d2 "$D2_FILE" "$SVG_FILE"

echo ""
echo "Generated:"
echo "  - $DOT_FILE"
echo "  - $D2_FILE"
echo "  - $SVG_FILE"
