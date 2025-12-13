# Documentation Maintenance Guide

## Structure

```
docs/
├── README.md           # Documentation index
├── protocol/           # USB HID protocol specifications
├── guides/             # User guides (usage, troubleshooting)
└── research/           # Research notes and analysis
    └── data/           # Research data (CSVs)
```

## Canonical Sources

| Topic | Canonical File |
|-------|----------------|
| Protocol framing | `protocol/usb-hid-reference.md` |
| Feature codes | `protocol/MPG491CQP-feature-codes.md` |
| Rust API | `../crates/msi-core/README.md` |

## Contributing New Features

1. Probe with `msi-cli dangerously-read-raw-feature`
2. Validate on hardware
3. Update `crates/msi-core/src/features/definitions.rs`
4. Document user-visible changes in `guides/troubleshooting.md`
5. Add open investigations to `research/open-investigations.md`

## Style

- Use markdownlint (config in `.markdownlint.json`)
- Keep protocol docs factual and concise
- User guides should be task-oriented

