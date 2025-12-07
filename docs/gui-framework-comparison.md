# GUI Framework Comparison

This document compares five Rust GUI frameworks evaluated for the MSI Monitor Control application. Each framework was used to build a fully functional GUI with identical features: monitor connection, feature listing with categories, search/filtering, and real-time value editing with debouncing.

## Executive Summary

| Framework | Startup Time | Binary Size | Lines of Code | Architecture | Best For |
|-----------|-------------|-------------|---------------|--------------|----------|
| **Dioxus** | 2,582ms | 12 MB | 659 | React-like (RSX) | Web developers, React familiarity |
| **Slint** | 2,619ms | 24 MB | 575 | Declarative DSL | Designer/developer separation |
| **Iced** | 2,667ms | 19 MB | 425 | Elm (MVU) | Functional programming fans |
| **egui** | 2,744ms | 13 MB | 487 | Immediate mode | Rapid prototyping, tools |
| **Tauri** | 3,647ms | 12 MB | 785 | Web frontend | Web reuse, maximum flexibility |

*CLI binary for reference: 3.8 MB*

**Winner: Dioxus** - Fastest startup, familiar React patterns, good balance of features.

**Runner-up: Slint** - Cleanest architecture, best separation of concerns, native performance.

## Benchmark Results

All benchmarks performed on the same hardware, reading 56 monitor features via USB HID.
Each app was run 3 times after a warmup run. Times measured from first log timestamp to last feature read.

```
============================================================
SUMMARY (Release builds, 56 features)
============================================================
App             Features   Min (ms)   Max (ms)   Avg (ms)
------------------------------------------------------------
CLI (features)  56         2571.5     2582.4     2577.1
Dioxus          56         2576.1     2586.1     2581.8
Slint           56         2609.1     2636.9     2619.0
Iced            56         2647.2     2694.7     2667.4
egui            56         2728.6     2762.7     2744.0
Tauri           56         3617.3     3663.3     3647.3
------------------------------------------------------------
```

### Overhead Analysis

| Framework | Avg Time | Overhead vs CLI | Relative |
|-----------|----------|-----------------|----------|
| CLI | 2,577ms | baseline | 100% |
| Dioxus | 2,582ms | +5ms | +0.2% |
| Slint | 2,619ms | +42ms | +1.6% |
| Iced | 2,667ms | +90ms | +3.5% |
| egui | 2,744ms | +167ms | +6.5% |
| Tauri | 3,647ms | +1,070ms | +41.5% |

**Key Finding:** HID I/O dominates all implementations (~46ms per feature × 56 features ≈ 2.6s). GUI framework overhead is negligible for Dioxus/Slint/Iced, modest for egui, but substantial for Tauri due to WebView initialization.

### Binary Sizes

Release builds (Linux x86_64, not stripped):

| Binary | Size | Notes |
|--------|------|-------|
| CLI (msi-monitor) | 3.8 MB | Baseline - no GUI |
| Dioxus | 12 MB | WebView-based, smallest GUI |
| Tauri | 12 MB | WebView-based, uses system WebView |
| egui | 13 MB | OpenGL renderer (glow) |
| Iced | 19 MB | wgpu renderer (Vulkan/Metal/DX12) |
| Slint | 24 MB | Native renderer, largest binary |

**Notes:**
- Tauri's 12 MB is deceptive - it relies on system WebView (WebKitGTK on Linux), which is not included in the binary
- Dioxus bundles its own WebView engine
- Slint's larger size comes from its native rendering engine and font handling
- All binaries could be reduced ~50-70% with `strip` and LTO optimization

## Framework Details

### 1. egui

**Paradigm:** Immediate-mode GUI

**Rendering:** GPU via glow (OpenGL)

**UI Definition:** Pure Rust code

```rust
egui::Grid::new("features").show(ui, |ui| {
    ui.label(&feature.name);
    ui.add(egui::Slider::new(&mut value, 0..=100));
    ui.end_row();
});
```

**Pros:**
- Simplest mental model - UI rebuilt every frame
- Fast iteration during development
- No DSL to learn
- Excellent for tools and debug UIs
- Small binary size

**Cons:**
- Manual state management required
- Less structured than MVU patterns
- Styling is programmatic only
- Can be verbose for complex layouts

**Lines of Code:** 487 (main.rs only)

**Dependencies:** eframe, egui

---

### 2. Iced

**Paradigm:** Elm-inspired Model-View-Update (MVU)

**Rendering:** GPU via wgpu

**UI Definition:** Rust with widget combinators

```rust
fn view(&self) -> Element<Message> {
    column![
        text(&self.title),
        button("Refresh").on_press(Message::Refresh),
        scrollable(self.features.iter().map(|f| self.view_feature(f)))
    ]
    .spacing(16)
    .into()
}
```

**Pros:**
- Strong type safety - all state changes via Message enum
- Predictable data flow
- Functional composition feels elegant
- Good for complex state machines

**Cons:**
- More boilerplate (Message enum, update match)
- Learning curve for MVU pattern
- Subscription system can be complex

**Lines of Code:** 425 (main.rs only)

**Dependencies:** iced, tokio

---

### 3. Slint

**Paradigm:** Declarative DSL with Rust backend

**Rendering:** Native (platform-specific)

**UI Definition:** Separate .slint file

```slint
export component MainWindow {
    in property <string> monitor-info;
    callback refresh-all();

    VerticalBox {
        Text { text: monitor-info; }
        Button {
            text: "Refresh";
            clicked => { refresh-all(); }
        }
    }
}
```

**Pros:**
- Cleanest separation of UI and logic
- Designer-friendly DSL
- Reactive property bindings
- Native look and feel
- Hot reload during development
- Smallest Rust codebase

**Cons:**
- New DSL to learn
- Build step required for .slint compilation
- Less flexibility than pure code

**Lines of Code:** 575 (291 Rust + 284 Slint DSL)

**Dependencies:** slint, slint-build

---

### 4. Dioxus

**Paradigm:** React-like with RSX (JSX equivalent)

**Rendering:** WebView (desktop) or native (with different renderer)

**UI Definition:** RSX macros + CSS

```rust
rsx! {
    div { class: "feature-row",
        span { class: "name", "{feature.name}" }
        input {
            r#type: "range",
            value: "{value}",
            onchange: move |e| set_value(e.value())
        }
    }
}
```

**Pros:**
- Familiar to React/web developers
- Signal-based reactivity is intuitive
- Coroutines for async operations
- CSS for styling (web standard)
- Can target web, desktop, mobile

**Cons:**
- WebView overhead on desktop
- RSX syntax takes adjustment
- Newer framework, smaller ecosystem

**Lines of Code:** 659 (403 Rust + 256 CSS)

**Dependencies:** dioxus, tokio

---

### 5. Tauri

**Paradigm:** Rust backend + Web frontend (complete separation)

**Rendering:** System WebView

**UI Definition:** HTML/CSS/JavaScript

```javascript
// Frontend (JavaScript)
const value = await invoke('get_feature', { name: 'brightness' });
document.getElementById('brightness').value = value;

// Backend (Rust)
#[tauri::command]
fn get_feature(name: String) -> Result<u16, String> {
    monitor.get_feature_by_name(&name).map_err(|e| e.to_string())
}
```

**Pros:**
- Maximum flexibility - any web framework for UI
- Reuse existing web skills/code
- Strong backend/frontend separation
- Large ecosystem (npm)
- Can ship as web app too

**Cons:**
- Slowest startup (WebView + JS initialization)
- No type safety across IPC boundary
- Largest binary size
- Most complex architecture
- State synchronization overhead

**Lines of Code:** 785 (174 Rust + 52 HTML + 267 JS + 292 CSS)

**Dependencies:** tauri, serde, serde_json

---

## Architecture Comparison

### State Management

| Framework | Pattern | Type Safety | Complexity |
|-----------|---------|-------------|------------|
| egui | HashMap + RefCell | High | Low |
| Iced | Message enum + update() | Very High | Medium |
| Slint | Reactive properties | High | Low |
| Dioxus | Signals (use_signal) | High | Low |
| Tauri | JS objects + Rust Mutex | Low (IPC) | High |

### I/O Pattern

All implementations use a similar pattern for non-blocking HID communication:

```
┌─────────────┐     mpsc      ┌─────────────┐
│   UI Thread │ ◄──────────── │  I/O Thread │
│             │ ──────────────►│             │
└─────────────┘   commands    └─────────────┘
                  responses
```

- **egui/Iced/Slint:** Timer-based polling of response channel
- **Dioxus:** Coroutine with async sleep
- **Tauri:** Synchronous commands (blocks JS), no background thread

### Styling Approach

| Framework | Method | External Files | Theming |
|-----------|--------|----------------|---------|
| egui | Programmatic | None | Built-in Visuals |
| Iced | Programmatic | None | Theme trait |
| Slint | DSL properties | None | Palette system |
| Dioxus | CSS classes | style.css | CSS variables |
| Tauri | CSS classes | style.css | CSS variables |

---

## Issues Discovered

### Critical Bugs Fixed

1. **Iced:** Unsafe array indexing in enum value lookup (potential panic)
2. **Slint:** Zero-width sliders, laggy updates, enum value mapping
3. **Tauri:** Missing enum_values in API, incorrect index↔value conversion
4. **Dioxus:** Blocking UI thread with synchronous polling

### Common Pitfalls

- **Enum handling:** All frameworks needed careful index↔actual value mapping for comboboxes
- **Debouncing:** Sliders need debouncing to avoid flooding HID with commands
- **Read-only display:** Inconsistent formatting (raw values vs human-readable names)

---

## Recommendations

### Choose egui if:
- Building developer tools or debug UIs
- Want fastest iteration speed
- Prefer imperative style
- Don't need complex styling

### Choose Iced if:
- Like functional programming / Elm
- Need predictable state management
- Building complex stateful applications
- Want type-safe message passing

### Choose Slint if:
- Have separate UI designer and developer
- Want cleanest code separation
- Need native look and feel
- Prefer declarative UI definition

### Choose Dioxus if:
- Coming from React/web development
- Want familiar patterns (hooks, components)
- May target web platform later
- Like CSS-based styling

### Choose Tauri if:
- Have existing web UI to reuse
- Need maximum frontend flexibility
- Want to use npm ecosystem
- Don't mind startup time overhead

---

## Conclusion

For this application (MSI Monitor Control), **Slint** or **Dioxus** would be the best choices:

- **Slint** offers the cleanest architecture with minimal overhead and native performance
- **Dioxus** provides the fastest startup and familiar React patterns

**Tauri** is not recommended unless web reuse is critical, due to significant startup overhead.

**egui** and **Iced** are solid middle-ground options, with egui being simpler and Iced being more structured.

The performance differences between CLI/Dioxus/Slint/Iced/egui are negligible (<7% overhead). The choice should be based on team familiarity, architectural preferences, and long-term maintainability rather than raw performance.
