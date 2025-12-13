# Crates Development

## After Making Rust Changes

1. Run `cargo fmt` automatically (no approval needed)
2. Run `cargo clippy -p <crate>` and fix warnings
3. Run `cargo test -p <crate>` for the crate you changed
4. If you changed `msi-core`, also run `cargo test --lib`

## Code Style

- Follow `cargo clippy` recommendations without asking
- Use `thiserror` for error types
- Use `tracing` for logging (not `println!`)
- Collapse nested if statements per clippy::collapsible_if
- Inline format args per clippy::uninlined_format_args

## Adding New Features

1. Add constant to `msi-core/src/features/code.rs`:

   ```rust
   pub const NEW_FEATURE: Self = Self(0xNNN);
   ```

2. Add definition to `msi-core/src/features/definitions.rs`

3. Run `cargo test -p msi-core`

4. Test on hardware: `cargo run --bin msi-cli -- dangerously-read-raw-feature 0xNNN`

## Key Types

**FeatureCode** - Use constants, not raw values:

```rust
FeatureCode::BRIGHTNESS  // ✓ Good
FeatureCode::new(0x400)  // ✗ Avoid in application code
```

**Monitor** - High-level API:

```rust
let monitor = Monitor::open(DeviceIndex::new(0))?;
monitor.set_feature_by_name("brightness", 75)?;
```

## Thread Safety

`Monitor` is NOT thread-safe. For multi-threaded apps, use channels.
See `msi-gui/src/io_thread.rs` for the pattern.

## Test Commands

```bash
cargo test -p msi-core           # Core library tests
cargo test -p msi-cli            # CLI tests
cargo test --lib                 # All library tests
cargo run --bin msi-hwtest       # Hardware tests (needs monitor)
```
