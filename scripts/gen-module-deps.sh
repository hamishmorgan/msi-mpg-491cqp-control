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
# Only include modules, not types/traits/functions (which makes it huge)
cargo modules dependencies \
    --package msi-core \
    --no-types \
    --no-traits \
    --no-fns \
    > "$DOT_FILE"

echo "Step 2: Converting DOT to D2 with nested containers..."
python3 - "$DOT_FILE" "$D2_FILE" << 'PYTHON_SCRIPT'
import sys
import re
from collections import defaultdict

dot_file = sys.argv[1]
d2_file = sys.argv[2]

# Read DOT file
with open(dot_file) as f:
    dot_content = f.read()

# Parse nodes to get visibility info
node_visibility = {}
for match in re.finditer(r'"([^"]+)"\s*\[label="([^"]+)"', dot_content):
    path, label = match.groups()
    # label format: "pub mod|msi_core::foo" or "pub(self) mod|..."
    vis = "pub" if label.startswith("pub mod") or label.startswith("pub(crate)") else "private"
    node_visibility[path] = vis

# Parse edges
edges = []
for match in re.finditer(r'"([^"]+)"\s*->\s*"([^"]+)"\s*\[label="(owns|uses)"', dot_content):
    src, dst, edge_type = match.groups()
    edges.append((src, dst, edge_type))

# Build module tree
def build_tree(modules):
    """Build nested dict from module paths."""
    tree = {}
    for mod in modules:
        parts = mod.split("::")
        node = tree
        for part in parts:
            if part not in node:
                node[part] = {}
            node = node[part]
    return tree

# Check if one path is ancestor of another
def is_ancestor(ancestor, descendant):
    """Check if ancestor is a parent/grandparent of descendant."""
    return descendant.startswith(ancestor + "::")

# Get all internal modules (skip external like alloc::fmt)
internal_modules = [m for m in node_visibility.keys() if m.startswith("msi_core")]
tree = build_tree(internal_modules)

# Generate D2 output
output = []
output.append("direction: right")
output.append("")
output.append("# Auto-generated from cargo modules dependencies")
output.append("# Run: scripts/gen-module-deps.sh")
output.append("")
output.append("# Style classes")
output.append("classes: {")
output.append("  uses: { style.stroke: \"#888\"; style.stroke-dash: 3 }")
output.append("  private: { style.fill: \"#fee\" }")
output.append("}")
output.append("")

def emit_tree(node, path_prefix="", indent=0):
    """Recursively emit D2 container definitions."""
    ind = "  " * indent
    for name, children in sorted(node.items()):
        full_path = f"{path_prefix}::{name}" if path_prefix else name

        # Check visibility for styling
        is_private = full_path in node_visibility and node_visibility[full_path] == "private"
        class_str = "class: private" if is_private and not children else ""

        if children:
            output.append(f"{ind}{name} {{")
            emit_tree(children, full_path, indent + 1)
            output.append(f"{ind}}}")
        else:
            if class_str:
                output.append(f"{ind}{name} {{ {class_str} }}")
            else:
                output.append(f"{ind}{name}")

emit_tree(tree)

output.append("")
output.append("# Dependencies (cross-module uses only)")

# Filter edges:
# - Only "uses" edges (owns is implicit in nesting)
# - Only internal modules
# - Skip ancestor->descendant edges (dagre doesn't support)
# - Skip descendant->ancestor edges (also problematic)
valid_edges = 0
for src, dst, edge_type in edges:
    if edge_type != "uses":
        continue
    if not src.startswith("msi_core") or not dst.startswith("msi_core"):
        continue
    # Skip if one is ancestor of the other
    if is_ancestor(src, dst) or is_ancestor(dst, src):
        continue

    # D2 uses dot notation for nested paths
    src_d2 = src.replace("::", ".")
    dst_d2 = dst.replace("::", ".")
    output.append(f"{src_d2} -> {dst_d2}: {{ class: uses }}")
    valid_edges += 1

with open(d2_file, 'w') as f:
    f.write('\n'.join(output) + '\n')

print(f"  Modules: {len(internal_modules)}")
print(f"  Edges: {valid_edges} (filtered from {len([e for e in edges if e[2] == 'uses'])} uses edges)")
PYTHON_SCRIPT

echo "Step 3: Generating SVG with d2..."
d2 "$D2_FILE" "$SVG_FILE"

echo ""
echo "Generated:"
echo "  - $DOT_FILE"
echo "  - $D2_FILE"
echo "  - $SVG_FILE"
