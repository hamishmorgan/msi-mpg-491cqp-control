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
TEMP_DOT=$(mktemp)

# Ensure output directory exists
mkdir -p "$OUTPUT_DIR"

echo "Generating module dependencies..."

# Step 1: Generate DOT file using cargo-modules
cargo modules dependencies --package msi-core > "$TEMP_DOT"

# Step 2: Convert DOT to D2
# DOT format: digraph { "a" -> "b"; }
# D2 format: a -> b
convert_dot_to_d2() {
    local dot_file="$1"
    
    echo "direction: right"
    echo ""
    echo "# Auto-generated from cargo modules dependencies"
    echo "# Run: scripts/gen-module-deps.sh"
    echo ""
    echo "# Styles"
    echo 'classes: {'
    echo '  dep: { style.stroke: "#666"; style.stroke-dash: 3 }'
    echo '}'
    echo ""
    
    # Extract and transform edges from DOT format
    # DOT: "msi_core" -> "msi_core::catalog"
    # D2:  msi_core -> msi_core_catalog: { class: dep }
    grep -E '^\s*"[^"]+" -> "[^"]+"' "$dot_file" | while read -r line; do
        # Extract source and target from: "source" -> "target"
        if [[ $line =~ \"([^\"]+)\"[[:space:]]*-\>[[:space:]]*\"([^\"]+)\" ]]; then
            src="${BASH_REMATCH[1]}"
            dst="${BASH_REMATCH[2]}"
            
            # Convert :: to _ for valid D2 identifiers
            src_id=$(echo "$src" | tr ':' '_' | tr -d ' ')
            dst_id=$(echo "$dst" | tr ':' '_' | tr -d ' ')
            
            # Use the module path as the label
            echo "$src_id: \"$src\""
            echo "$dst_id: \"$dst\""
            echo "$src_id -> $dst_id: { class: dep }"
        fi
    done | sort -u
}

D2_FILE="$OUTPUT_DIR/module-dependencies.d2"
SVG_FILE="$OUTPUT_DIR/module-dependencies.svg"

echo "Converting DOT to D2..."
convert_dot_to_d2 "$TEMP_DOT" > "$D2_FILE"

echo "Generating SVG with d2..."
d2 --layout=elk "$D2_FILE" "$SVG_FILE"

# Cleanup
rm -f "$TEMP_DOT"

echo ""
echo "Generated:"
echo "  - $D2_FILE"
echo "  - $SVG_FILE"

