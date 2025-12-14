# msi-core

**Rust library for controlling MSI monitors via USB HID protocol.**

This is the core library that powers the `msi-cli` CLI and `msi-gui` applications. It provides a type-safe, high-level API for monitor control.

## Features

- 🔧 **Type-safe API** - Strongly typed feature codes and values
- 📋 **Feature Registry** - 66+ documented monitor features
- 🔌 **USB HID Protocol** - Low-level protocol implementation
- 🚀 **Zero-copy parsing** - Efficient command/response handling
- ✅ **Validated** - Extensively tested on MPG 491CQP hardware
- 📦 **No async runtime** - Uses standard synchronous I/O

## Architecture

The library is organized into four layers with clear separation of concerns:

```text
┌─────────────────────────────────────────────────────────────┐
│  monitor/        High-level API (MonitorSession)            │
│                  • Device discovery & identification        │
│                  • Feature read/write with semantic values  │
├─────────────────────────────────────────────────────────────┤
│  features/       Semantic layer                             │
│                  • Feature definitions (name, category)     │
│                  • Value types (Bounded, Enum, Triple)      │
│                  • Validation constraints                   │
├─────────────────────────────────────────────────────────────┤
│  protocol/       Wire format layer                          │
│                  • MsiProtocol: get/set with encoding       │
│                  • WireEncoding: Decimal, Base208, String   │
│                  • ProtocolValue: fixed-size decoded values │
│                  • Command/Response building & parsing      │
├─────────────────────────────────────────────────────────────┤
│  device/         USB HID transport                          │
│                  • HidDevice wrapper                        │
│                  • Platform abstraction (hidapi)            │
└─────────────────────────────────────────────────────────────┘
```

**Key design principles:**

- **No heap allocation in protocol layer** - Uses fixed-size types (`[u8; N]`, `ByteBuffer`)
- **Encoding lives in protocol** - `WireEncoding` handles all byte↔value conversions
- **Features define semantics** - Constraints, display hints, categories
- **Monitor orchestrates** - Bridges protocol and features layers

## Quick Example

```rust
use msi_core::monitor::MonitorSession;
use msi_core::device::DeviceIndex;
use msi_core::catalog::Catalog;

// Create catalog (once, then reuse)
let catalog = Catalog::new();

// Open the first MSI monitor
let session = MonitorSession::open(&catalog, DeviceIndex::new(0))?;

// Get monitor information
let info = session.info();
println!("Model: {}", session.name());
println!("Firmware: {}", info.firmware_version);

// Get feature definition and current value
let brightness_feature = session.definition().get_feature_by_name("brightness").unwrap();
let brightness = session.get_feature(brightness_feature.code)?;
println!("Current brightness: {}", brightness);

// Set brightness to 75
session.set_feature(brightness_feature.code, 75)?;

// String parsing helpers (percentages + booleans)
session.set_from_string("brightness", "75%")?;   // Accepts percentage
session.set_from_string("fps_counter", "on")?;   // Boolean string
session.set_from_string("gaming_mode", "1")?;    // Enum-like features currently require numeric values
```

## API Overview

### Monitor Control

```rust
use msi_core::monitor::MonitorSession;
use msi_core::device::DeviceIndex;
use msi_core::catalog::Catalog;

// Create catalog (once, then reuse throughout your app)
let catalog = Catalog::new();

// Open monitor by index (0 = first monitor)
let session = MonitorSession::open(&catalog, DeviceIndex::new(0))?;

// Get feature value (returns u16)
let value = session.get_feature(feature_code)?;

// Set feature value
session.set_feature(feature_code, value)?;

// String parsing helpers (handles %, on/off)
session.set_from_string("brightness", "75%")?;
```

### Feature Discovery

```rust
use msi_core::monitor::MonitorSession;
use msi_core::device::DeviceIndex;
use msi_core::features::Category;
use msi_core::catalog::Catalog;

let catalog = Catalog::new();
let session = MonitorSession::open(&catalog, DeviceIndex::new(0))?;
let definition = session.definition();

// Look up feature by name
let feature = definition.get_feature_by_name("brightness").unwrap();
println!("Code: {}", feature.code);
println!("Description: {}", feature.description);
println!("Read-only: {}", feature.read_only);

// Get all features for this monitor
for feature in definition.features() {
    println!("{}: {}", feature.name, feature.description);
}

// Filter by category
for feature in definition.features_by_category(Category::Gaming) {
    println!("{}", feature.name);
}
```

### Feature Specifications

```rust
use msi_core::features::ValueSpec;

match &feature.spec {
    ValueSpec::Percentage => {
        println!("Percentage: 0 to 100");
    }
    ValueSpec::Bounded { min, max } => {
        println!("Range: {} to {}", min, max);
    }
    ValueSpec::Enum { values, names } | ValueSpec::EnumWithDisabled { values, names, .. } => {
        for (val, name) in values.iter().zip(names.iter()) {
            println!("{} = {}", name, val);
        }
    }
    ValueSpec::Boolean => {
        println!("Boolean: 0=off, 1=on");
    }
    _ => {
        println!("Other type: {:?}", feature.spec);
    }
}
```

### Device Enumeration

```rust
use msi_core::catalog::Catalog;

// List all detected supported monitors
let devices = Catalog::new().enumerate_monitors()?;

for (i, device_info) in devices.iter().enumerate() {
    println!("Monitor {}: {} {}",
        i,
        device_info.manufacturer_string().unwrap_or("Unknown"),
        device_info.product_string().unwrap_or("Unknown")
    );
}
```

## Feature Categories

The feature registry organizes features into 8 categories:

- **Display** (8 features) - Brightness, contrast, color settings
- **Gaming** (15 features) - Gaming modes, crosshair, FPS counter
- **KVM** (7 features) - Input switching, PIP/PBP
- **Audio** (4 features) - Volume, mute, source selection
- **RGB** (2 features) - Mystic Light modes
- **OLED** (6 features) - Pixel shift, screen saver, OLED care
- **Power** (5 features) - Power LED, eye saver
- **System** (19 features) - Model ID, firmware, status info

See the [main README](../../README.md#available-features) for the complete feature list.

## Error Handling

```rust
use msi_core::Error;

match session.set_feature(code, value) {
    Ok(()) => println!("Success"),
    Err(Error::DeviceNotFound) => {
        eprintln!("No MSI monitor detected");
    }
    Err(Error::UnsupportedFeature(code)) => {
        eprintln!("Feature {:?} not supported", code);
    }
    Err(Error::CommandRejected { feature, value, reason }) => {
        eprintln!("Monitor rejected {}: {} - {}", feature, value, reason);
    }
    Err(e) => eprintln!("Error: {}", e),
}
```

## Protocol Details

The library implements the MSI USB HID protocol:

- **GET Command:** `58[feature]\r` (returns current value)
- **SET Command:** `5b[feature][value]\r` (sets new value)
- **Feature Encoding:** 16-bit codes encoded as 5 ASCII chars
- **Value Encoding:** u16 values encoded as 5 ASCII chars
- **Transport:** USB HID Report ID 0x01, 65-byte reports

See [docs/protocol/usb-hid-reference.md](../../docs/protocol/usb-hid-reference.md) for complete protocol documentation.

## Thread Safety

The `Monitor` type is **not** thread-safe:

- USB HID device requires exclusive access
- Commands must be executed sequentially
- Use channels for multi-threaded access (see `msi-gui` for example)

## Testing

```bash
# Run unit tests
cargo test -p msi-core

# Run with USB device (integration tests)
cargo test -p msi-core --features integration-tests

# Run doc tests
cargo test -p msi-core --doc
```

## Dependencies

- **hidapi** - Cross-platform USB HID library
- **thiserror** - Error handling
- **tracing** - Structured logging

## License

MIT License - See [LICENSE](../../LICENSE) for details.
