# Protocol Layer Refactor

**Status:** Draft  
**Author:** Design discussion with Claude  
**Date:** 2025-12-14

## Problem

The current codebase conflates protocol-level wire encoding with feature-level semantics:

1. `WireCodec` trait lives in `features/values/` but handles wire encoding (protocol concern)
2. `ValueSpec` enum mixes encoding strategy, validation constraints, and UI hints
3. `build_set_command` duplicates encoding logic that exists in `BoundedValue::to_wire()`
4. `FeatureCode` is in features but is really a wire format primitive

## Goals

1. **Clear layer separation**: Protocol handles wire format, features handle semantics
2. **Single source of truth**: Encoding logic in one place
3. **Protocol encapsulates device I/O**: Higher layers don't deal with Reports
4. **Incremental migration**: Don't break everything at once

## Non-Goals

- Complete feature layer refactor (deferred)
- Public API changes to MonitorSession (internal restructuring only)

## Design Principles

### Allocation Strategy by Layer

| Layer | Preferred Types | Acceptable |
|-------|----------------|------------|
| `device/` | `[u8; N]`, `&[u8]` | - |
| `protocol/` | `[u8; N]`, `&[u8]`, fixed structs | - |
| `features/` | Fixed arrays where practical | `String`, `Vec` for names/variants |
| `monitor/` | Whatever's ergonomic | `String`, `Vec`, collections |

Protocol layer avoids heap allocation. HID payloads are bounded (64 bytes), so fixed arrays suffice.

## Design

### Layer Architecture

```text
┌─────────────────────────────────────────────────────────────────┐
│  monitor/session.rs - MonitorSession                            │
│  - Feature lookup, validation, interpretation                   │
│  - Uses MsiProtocol + Feature catalog                           │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│  protocol/ - MsiProtocol                                        │
│  - Owns HidDevice, encapsulates I/O                             │
│  - get(code, encoding) → ProtocolValue                          │
│  - set(code, value, encoding) → Result<()>                      │
│  - FeatureCode, WireEncoding, ProtocolValue types               │
└─────────────────────────────────────────────────────────────────┘
                              ↓
┌─────────────────────────────────────────────────────────────────┐
│  device/ - HidDevice, Report (unchanged)                        │
│  - Low-level HID abstraction                                     │
└─────────────────────────────────────────────────────────────────┘
```

### Protocol Layer Types

```rust
// protocol/feature_code.rs
/// 20-bit feature code, wire-encoded as 5 bytes of MSI "BCD-ASCII".
///
/// Important: This is NOT ASCII hex.
/// - 0x0-0x9 → '0'..'9' (0x30-0x39)
/// - 0xA-0xF → ':', ';', '<', '=', '>', '?' (0x3A-0x3F)
///
/// Example: 0x8E0 encodes to `b"008>0"` (because 0xE → '>').
///
/// This type is a wire primitive only (encode/decode + validation).
/// Known feature-code constants live in `features/codes.rs`.
#[derive(Copy, Clone, PartialEq, Eq, Hash)]
pub struct FeatureCode(u32);

impl FeatureCode {
    pub const fn new(value: u32) -> Self;
    pub fn value(self) -> u32;
    pub fn encode(self) -> [u8; 5];  // e.g. b"00400", b"008>0"
    pub fn decode(bytes: &[u8; 5]) -> Result<Self, DecodeError>;
}

// features/codes.rs
pub use crate::protocol::FeatureCode;

/// Namespace for known feature code constants.
///
/// This keeps the `protocol::FeatureCode` type small/pure while allowing
/// a convenient `features::codes::Code::BRIGHTNESS` API for known codes.
pub struct Code;

impl Code {
    pub const BRIGHTNESS: FeatureCode = FeatureCode::new(0x400);
    pub const CONTRAST: FeatureCode = FeatureCode::new(0x410);
    pub const KVM_MODE: FeatureCode = FeatureCode::new(0x8E0);
    // ... etc
}
```

```rust
// protocol/wire_encoding.rs
/// Wire encoding strategies
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum WireEncoding {
    /// Decimal: 3 digits for 0-999, 4 digits for 1000+ (protocol spec)
    Decimal,
    /// Special encoding for version numbers
    Base208,
    /// Printable UTF-8 string
    String,
    /// UTF-8/ASCII bytes + trailing checksum byte (sum of bytes mod 256)
    ChecksummedString,
    /// Comma-separated decimals: "50,60,70"
    Triple,
    /// Passthrough, no interpretation (opaque bytes)
    Raw,
}

impl WireEncoding {
    /// Encode value into buffer, return bytes written. Avoids allocation.
    pub fn encode(&self, value: &ProtocolValue, buf: &mut [u8]) -> Result<usize, EncodeError>;
    
    /// Decode from bytes.
    ///
    /// **Strict by default**: invalid bytes return `DecodeError`.
    /// Higher layers may choose to catch `DecodeError` and treat the bytes as `Raw`.
    pub fn decode(&self, bytes: &[u8]) -> Result<ProtocolValue, DecodeError>;
}
```

```rust
// protocol/value.rs

/// Maximum HID payload size (excluding report ID).
///
/// Note: The value portion of a GET/SET frame is smaller (payload minus prefix,
/// feature code, and terminator), but sizing to the full payload keeps this
/// buffer reusable and avoids cross-layer knowledge.
pub const MAX_PAYLOAD_LEN: usize = 64;

/// Fixed-size byte buffer with length
#[derive(Debug, Clone, Copy, PartialEq)]
pub struct ByteBuffer {
    data: [u8; MAX_PAYLOAD_LEN],
    len: usize,
}

impl ByteBuffer {
    /// Create from slice (fallible).
    pub fn try_new(data: &[u8]) -> Result<Self, DecodeError>;
    pub fn as_bytes(&self) -> &[u8];
    pub fn as_str(&self) -> Result<&str, Utf8Error>;  // View as UTF-8 if valid
    pub fn to_string(&self) -> Result<String, Utf8Error>;  // For higher layers
}

/// Decoded protocol value - structural, no semantic interpretation
/// Uses fixed-size types to avoid heap allocation. No external dependencies.
#[derive(Debug, Clone, Copy, PartialEq)]
pub enum ProtocolValue {
    Integer(u16),
    String(ByteBuffer),
    ChecksummedString(ChecksummedString),
    Triple([u16; 3]),  // Always 3 elements (RGB, etc.)
    Raw(ByteBuffer),
}

/// String with trailing checksum byte (decode-only representation)
/// 
/// When encoding: pass ProtocolValue::String, WireEncoding::ChecksummedString computes checksum
/// When decoding: WireEncoding::ChecksummedString returns ProtocolValue::ChecksummedString
#[derive(Debug, Clone, Copy, PartialEq)]
pub struct ChecksummedString {
    content: ByteBuffer,
    checksum: u8,  // The byte that was on the wire
}

impl ChecksummedString {
    pub fn content(&self) -> &ByteBuffer;
    pub fn as_str(&self) -> Result<&str, Utf8Error>;
    pub fn checksum(&self) -> u8;
    pub fn expected_checksum(&self) -> u8;  // sum(content bytes) mod 256
    pub fn is_valid(&self) -> bool { self.checksum() == self.expected_checksum() }
}
```

```rust
// protocol/error.rs

/// Protocol layer errors
#[derive(Debug, thiserror::Error)]
pub enum Error {
    #[error("device error: {0}")]
    Device(#[from] device::Error),
    
    #[error("encode error: {0}")]
    Encode(#[from] EncodeError),
    
    #[error("decode error: {0}")]
    Decode(#[from] DecodeError),
    
    #[error("unsupported feature")]
    NotSupported,
    
    #[error("monitor returned error")]
    MonitorError,
}

#[derive(Debug, thiserror::Error)]
pub enum EncodeError {
    #[error("value type mismatch: expected {expected}, got {got}")]
    TypeMismatch { expected: &'static str, got: &'static str },
    
    #[error("buffer too small: need {need}, have {have}")]
    BufferTooSmall { need: usize, have: usize },
}

#[derive(Debug, thiserror::Error)]
pub enum DecodeError {
    #[error("invalid decimal")]
    InvalidDecimal,
    
    #[error("invalid base208")]
    InvalidBase208,
    
    #[error("invalid triple format")]
    InvalidTriple,
    
    #[error("utf8 error: {0}")]
    Utf8(#[from] std::str::Utf8Error),
}
```

```rust
// protocol/msi.rs
/// MSI monitor protocol session - encapsulates device I/O
pub struct MsiProtocol {
    device: Arc<Mutex<HidDevice>>,
}

// Timeouts are protocol-level policy. Provide defaults, but allow per-operation
// overrides because some features respond slower/faster than others.
//
// The timeout applies to waiting for a response (read timeout).
const DEFAULT_READ_TIMEOUT: Duration = Duration::from_millis(1000);

impl MsiProtocol {
    pub fn open(device_index: DeviceIndex) -> Result<Self, Error>;
    
    pub fn get(&self, code: FeatureCode, encoding: WireEncoding) -> Result<ProtocolValue, Error>;
    pub fn get_with_timeout(
        &self,
        code: FeatureCode,
        encoding: WireEncoding,
        timeout: Duration,
    ) -> Result<ProtocolValue, Error>;

    pub fn set(&self, code: FeatureCode, value: ProtocolValue, encoding: WireEncoding) -> Result<(), Error>;
    pub fn set_with_timeout(
        &self,
        code: FeatureCode,
        value: ProtocolValue,
        encoding: WireEncoding,
        timeout: Duration,
    ) -> Result<(), Error>;
    
    // Raw access for unknown features
    pub fn get_raw(&self, code: FeatureCode, buf: &mut [u8]) -> Result<usize, Error>;
    pub fn get_raw_with_timeout(
        &self,
        code: FeatureCode,
        buf: &mut [u8],
        timeout: Duration,
    ) -> Result<usize, Error>;

    pub fn set_raw(&self, code: FeatureCode, value: &[u8]) -> Result<(), Error>;
    pub fn set_raw_with_timeout(
        &self,
        code: FeatureCode,
        value: &[u8],
        timeout: Duration,
    ) -> Result<(), Error>;
}
```

### Features Layer (minimal changes for now)

```rust
// features/codes.rs - Re-exports struct, defines known constants under a namespace type
pub use crate::protocol::FeatureCode;

pub struct Code;

impl Code {
    pub const BRIGHTNESS: FeatureCode = FeatureCode::new(0x400);
    pub const CONTRAST: FeatureCode = FeatureCode::new(0x410);
    pub const KVM_MODE: FeatureCode = FeatureCode::new(0x8E0);
    // ...
}

// Usage changes from FeatureCode::BRIGHTNESS to codes::Code::BRIGHTNESS
```

```rust
// features/value.rs (renamed from any.rs)
/// Semantic feature value - renamed from AnyValue for clarity
pub enum FeatureValue {
    Percentage(BoundedValue),
    Bounded(BoundedValue),
    Enum(EnumValue),
    Boolean(bool),
    Triple(Triple),
    String(String),  // Heap allocation OK at feature layer
    // etc.
}

// features/feature.rs - Add encoding reference
pub struct Feature {
    pub code: FeatureCode,
    pub encoding: WireEncoding,  // NEW: reference to protocol encoding
    pub constraint: Constraint,  // Existing validation
    // ... existing fields
}

impl Feature {
    /// Convert a feature-level value to protocol-level representation
    pub fn to_protocol_value(&self, value: &FeatureValue) -> Result<ProtocolValue, features::Error> {
        match value {
            FeatureValue::Percentage(p) => Ok(ProtocolValue::Integer(p.value())),
            FeatureValue::Bounded(b) => Ok(ProtocolValue::Integer(b.value())),
            FeatureValue::Enum(e) => Ok(ProtocolValue::Integer(e.value())),
            FeatureValue::Boolean(b) => Ok(ProtocolValue::Integer(if *b { 1 } else { 0 })),
            FeatureValue::Triple(t) => Ok(ProtocolValue::Triple(t.values())),
            // etc.
        }
    }
    
    /// Interpret protocol value as semantic feature value
    pub fn interpret(&self, pv: ProtocolValue) -> Result<FeatureValue, features::Error> {
        // Uses self.constraint to validate and interpret
        // e.g., Integer(75) + Percentage constraint → FeatureValue::Percentage(75)
        todo!()
    }
}

// features/error.rs
#[derive(Debug, thiserror::Error)]
pub enum Error {
    #[error("protocol error: {0}")]
    Protocol(#[from] protocol::Error),
    
    #[error("validation error: {0}")]
    Validation(String),
    
    #[error("type mismatch")]
    TypeMismatch,
}
```

### MonitorSession Changes

```rust
// Before: orchestrates protocol + device
let command = build_set_command(code, value);
let response = self.device.send_command(&command)?;
let parsed = Response::parse(response.payload())?;

// After: uses MsiProtocol
let pv = feature.to_protocol_value(value)?;
self.protocol.set(feature.code, pv, feature.encoding)?;
```

## Implementation Phases

### Phase 1: Protocol Encoding Types

**Goal**: Create protocol-layer types for wire encoding, without changing existing code yet.

**New files**:

- `protocol/feature_code.rs` - FeatureCode struct (moved from features/)
- `protocol/value.rs` - ProtocolValue enum, ByteBuffer, ChecksummedString
- `protocol/wire_encoding.rs` - WireEncoding enum with encode/decode
- `protocol/error.rs` - EncodeError, DecodeError (extend existing error.rs)

**Encoding logic to move**:

- Decimal encode: from `BoundedValue::to_wire()` - the `if value > 999 { 4-digit } else { 3-digit }` logic
- Decimal decode: from `BoundedValue::from_wire_ranged()`
- Base208 encode/decode: uses `protocol::encoding::base208`
- ChecksummedString: from `ChecksummedString` in `features/values/checksummed.rs`
- Triple: from `Triple` in `features/values/triple.rs`
- String: strict printable UTF-8
- Raw: trivial passthrough

**FeatureCode moves to protocol**. Features re-exports and adds named constants.

**encoding/ module moves to protocol/encoding/**. Contains bcd_ascii, base208.

**Tests**: Create new tests for WireEncoding. Old tests remain until Phase 3+.

### Phase 2: MsiProtocol Session

1. Create `protocol/msi.rs` with get/set methods
2. Encapsulate command building and response parsing
3. Handle device I/O internally
4. `command.rs` and `response.rs` become internal to MsiProtocol (not public API)

### Phase 3: Update MonitorSession

1. Use MsiProtocol instead of direct HidDevice
2. Simplify orchestration logic
3. Keep feature interpretation in MonitorSession

### Phase 4: Feature Layer Cleanup

1. Split ValueSpec into WireEncoding ref + Constraint + ValueKind
2. Update Feature definitions
3. Clean up features/values/
4. Remove `WireCodec` trait (replaced by WireEncoding + ProtocolValue)

## Open Questions

### Resolved

1. **Thread safety**: MsiProtocol owns `Arc<Mutex<HidDevice>>`, same pattern as current code.

2. **Timeout handling**: Protocol defines defaults, but exposes per-operation timeout overrides (e.g. `get_with_timeout` / `set_with_timeout`, plus raw variants). Timeouts are still protocol-level policy; callers shouldn't rebuild framing logic just to change timeouts.

3. **Encoding mismatches**: `WireEncoding::encode()` returns `Result<usize, EncodeError>` (bytes written). Attempting to encode wrong value type returns error.

4. **FeatureCode constants location**: Protocol exports the `FeatureCode` type (wire primitive). Features defines known codes under `features::codes::Code::*`. This keeps dependency direction `features → protocol`.

5. **Triple**: Always 3 comma-separated values. Fixed `[u16; 3]` array.

6. **Base208 decode output**: Decodes to `ProtocolValue::Integer(u16)` on success. Base208 is just a wire encoding for integers - the fact that it represents a "version" is feature-layer semantics. Same as Decimal: different wire format, same decoded type. Invalid base208 bytes return `DecodeError` (strict); higher layers can decide to fall back to `Raw`.

7. **String decoding policy**: `WireEncoding::String` is **strict printable UTF-8**. If bytes are not valid UTF-8 or contain non-printable characters, return `DecodeError`. Use `WireEncoding::Raw` (or `get_raw`) for non-textual/binary payloads.

8. **Fallback behaviour**: The protocol layer stays strict-by-default and does not implement a “best-effort decode then fall back to Raw” helper. If a UI wants a best-effort view, it can call raw methods and render appropriately.

9. **ByteBuffer ergonomics**: `ByteBuffer::try_new` returns an error on oversize input (no truncation, no panic).

10. **Existing tests**: Tests move with their code:

    - Encoding/decoding tests → protocol layer (test WireEncoding)
    - ValueSpec tests → split between protocol (encoding) and features (validation)
    - AnyValue tests → stay in features layer

11. **Current AnyValue vs ProtocolValue**: They're different abstraction levels:

    - `ProtocolValue`: structural (Integer, String, Triple, Raw)
    - `AnyValue`: semantic (Percentage, Enum with name, Boolean, Version)

    Keep both. Rename AnyValue → FeatureValue for clarity. Flow: `Wire bytes → WireEncoding.decode() → ProtocolValue → Feature.interpret() → FeatureValue`

12. **Existing encoding/ module**: Move `encoding/` into `protocol/encoding/`. These are MSI protocol-specific encodings (bcd_ascii, base208), not generic utilities. `WireEncoding` uses them for implementation.

13. **FeatureCode location**: Move struct to protocol for clean layering:
    - `protocol/feature_code.rs` - struct with encode/decode
    - `features/codes.rs` - re-exports struct, defines known constants under `codes::Code::*`
    - API changes from `FeatureCode::BRIGHTNESS` to `codes::Code::BRIGHTNESS`
    - Clean dependency flow: features → protocol (no reverse import)

### Additional Notes

1. **ProtocolValue size**: Enum sized to largest variant (~72 bytes for Raw). Acceptable for stack allocation in this use case.

2. **Error types**: Each module defines its own error enum. `protocol::Error` wraps `device::Error`, `EncodeError`, `DecodeError`. Higher layers (`features::Error`, `monitor::Error`) aggregate lower-layer errors.

3. **Response parsing**: `Response` enum (`Value`, `Ack`, `Error`, `NotSupported`) stays in protocol layer. `MsiProtocol::get` internally handles Response parsing: returns decoded value on `Value`, maps `Error`/`NotSupported` to `protocol::Error`, ignores `Ack`.

4. **No external dependencies**: Uses custom `ByteBuffer` type for fixed-size string storage.

5. **Decimal encoding width**: Value-based per protocol spec. Values 0-999 → 3 digits, 1000+ → 4 digits. This is protocol behavior, not feature-specific.

6. **ChecksummedString asymmetry**: Encoding takes `ProtocolValue::String`, encoder computes checksum. Decoding returns `ProtocolValue::ChecksummedString` with wire checksum for validation.

7. **String vs Raw**: `String` = printable UTF-8 text. `Raw` = opaque bytes (unknown encoding or binary). Keep separate for semantic clarity.

### Unresolved

None currently identified (expect to discover more during implementation).

## Module Dependencies (After Refactor)

```text
device/                         ← HID abstraction
    ↓
protocol/                       ← Encoding + wire format + I/O
    ├── encoding/               ← bcd_ascii, base208 (moved from top-level)
    ├── feature_code.rs
    ├── wire_encoding.rs        ← WireEncoding enum
    ├── value.rs                ← ProtocolValue, ByteBuffer, ChecksummedString
    ├── error.rs                ← Error, EncodeError, DecodeError
    ├── command.rs              ← (existing, internal to MsiProtocol)
    ├── response.rs             ← (existing, internal to MsiProtocol)
    └── msi.rs                  ← MsiProtocol struct
    ↓
features/                       ← Feature definitions, codes, constraints
    ↓
catalog/                        ← Device-specific feature catalogs (uses features)
    ↓
monitor/                        ← High-level API (MonitorSession, uses catalog)
```

Clean layering - encoding is part of protocol, not a separate foundation layer.

## Risks

1. **Large refactor surface**: Touches protocol, features, monitor layers
2. **Test coverage**: Need to maintain test coverage during migration
3. **Hidden dependencies**: May discover unexpected coupling

## Alternatives Considered

1. **Keep encoding in features, just remove duplication**: Simpler but doesn't fix layer confusion
2. **Full feature layer refactor in one go**: Higher risk, harder to review
3. **New protocol module alongside existing**: Allows gradual migration but temporary duplication
