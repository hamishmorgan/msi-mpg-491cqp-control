# Documentation Guidelines

## After Editing Docs

1. Run `just check-markdown` to verify lint passes
2. Update `docs/README.md` if you added/removed files

## Canonical Sources

| Topic | File | Authority |
|-------|------|-----------|
| Protocol framing | `protocol/usb-hid-reference.md` | Source of truth |
| Feature codes | `protocol/MPG491CQP-feature-codes.md` | Source of truth |
| Rust API | `../crates/msi-core/README.md` | Source of truth |

When docs conflict, the canonical source wins. Fix the other docs.

## Adding New Features

1. Update `protocol/MPG491CQP-feature-codes.md` with the code
2. Add user-visible notes to `guides/troubleshooting.md`
3. Add open questions to `research/open-investigations.md`

## Style

- Use tables for structured data
- Use code blocks for commands and examples
- Keep protocol docs factual (no opinions)
- Keep user guides task-oriented
