# Crates Development Guide

## Workspace Structure

```
crates/
├── msi-core/      # Core library (protocol, features, monitor API)
├── msi-cli/       # Command-line interface
├── msi-gui/       # Desktop GUI (Dioxus)
└── msi-hwtest/    # Hardware integration tests
```

## Code Style

- Follow standard Rust idioms and `cargo clippy` recommendations
- Use `thiserror` for error types
- Use `tracing` for structured logging
- Type-safe wrappers where beneficial (but don't over-engineer)

## Key Abstractions (msi-core)

**FeatureCode** - Type-safe feature code with compile-time constants:
```rust
let code = FeatureCode::BRIGHTNESS;  // 0x0400
let bytes = code.as_bytes();  // b"00400"
```

**Monitor** - High-level API with validation:
```rust
let monitor = Monitor::open(DeviceIndex::new(0))?;
monitor.set_feature_by_name("brightness", 75)?;
```

**Constraint** - Value validation:
```rust
Constraint::Range { min: 0, max: 100 }
Constraint::Enum { values: &[0, 1, 2], names: &["Auto", "Upstream", "Type-C"] }
```

## Adding New Features

1. Add constant to `msi-core/src/features/code.rs`
2. Add feature definition to `msi-core/src/features/definitions.rs`
3. Run `cargo test -p msi-core` to verify
4. Test on hardware with `msi-cli dangerously-read-raw-feature`

## Thread Safety

`Monitor` is **not** thread-safe (USB HID requires exclusive access).
For multi-threaded apps, use channels - see `msi-gui/src/io_thread.rs`.

## Testing

```bash
cargo test -p msi-core          # Unit tests
cargo test -p msi-core --doc    # Doc tests
cargo run --bin msi-hwtest      # Hardware tests (requires monitor)
```

