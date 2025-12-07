# GUI Framework Comparison

This document compares five Rust GUI frameworks evaluated for the MSI Monitor Control application. Each framework was used to build a fully functional GUI with identical features: monitor connection, feature listing with categories, search/filtering, and real-time value editing with debouncing.

## Executive Summary

| Framework | Version | Startup Time | Binary Size | Lines of Code | Architecture | Best For |
|-----------|---------|-------------|-------------|---------------|--------------|----------|
| **Dioxus** | 0.7 | 2,578ms | 13 MB | 659 | React-like (RSX) | Web developers, React familiarity |
| **Slint** | 1.14 | 2,617ms | 24 MB | 575 | Declarative DSL | Designer/developer separation |
| **Iced** | 0.13 | 2,663ms | 19 MB | 425 | Elm (MVU) | Functional programming fans |
| **egui** | 0.33 | 2,749ms | 13 MB | 487 | Immediate mode | Rapid prototyping, tools |
| **Tauri** | 2.9 | 3,675ms | 12 MB | 785 | Web frontend | Web reuse, maximum flexibility |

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
CLI (features)  56         2578.5     2587.3     2584.3
Dioxus          56         2572.0     2583.9     2578.2
Slint           56         2612.0     2623.7     2616.8
Iced            56         2661.6     2666.6     2663.3
egui            56         2731.6     2778.2     2748.7
Tauri           56         3645.1     3717.0     3674.8
------------------------------------------------------------
```

### Overhead Analysis

| Framework | Avg Time | Overhead vs CLI | Relative |
|-----------|----------|-----------------|----------|
| CLI | 2,584ms | baseline | 100% |
| Dioxus | 2,578ms | -6ms | -0.2% |
| Slint | 2,617ms | +33ms | +1.3% |
| Iced | 2,663ms | +79ms | +3.1% |
| egui | 2,749ms | +165ms | +6.4% |
| Tauri | 3,675ms | +1,091ms | +42.2% |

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

## Resource Usage

Memory and CPU measurements taken while idle (after initial feature load).

### Memory (RSS)

| Framework | RSS (MB) | Relative |
|-----------|----------|----------|
| CLI | 4.2 | baseline |
| egui | 69.2 | smallest GUI |
| Slint | 73.6 | +6% |
| Tauri | 157.3 | +127% |
| Dioxus | 165.2 | +139% |
| Iced | 198.6 | +187% |

**Key Finding:** Native renderers (egui, Slint) use significantly less memory than WebView-based (Tauri, Dioxus) or wgpu-based (Iced) frameworks.

### Idle CPU Usage

| Framework | CPU % | Notes |
|-----------|-------|-------|
| Slint | 4.4% | Most efficient |
| Tauri | 9.7% | WebView idle |
| Dioxus | 10.0% | WebView idle |
| Iced | 12.1% | wgpu renderer |
| egui | 13.6% | Immediate mode |

**Key Finding:** Slint is most CPU-efficient at idle. egui 0.33 improved significantly from earlier versions.

---

## Compile Times

Clean release build times (from scratch, single package):

| Framework | Time | Relative |
|-----------|------|----------|
| egui | 31s | fastest |
| Iced | 55s | +77% |
| Dioxus | 61s | +97% |
| Tauri | 73s | +135% |
| Slint | 78s | +152% |

**Note:** Slint's longer compile time is due to the .slint DSL compilation step.

---

## Ecosystem Maturity

GitHub statistics (as of December 2024):

| Framework | Stars | Forks | Created | Age |
|-----------|-------|-------|---------|-----|
| Tauri | 99.7k | 3.2k | Jul 2019 | 5.5 years |
| Dioxus | 32.5k | 1.4k | Jan 2021 | 4 years |
| Iced | 28.4k | 1.4k | Jul 2019 | 5.5 years |
| egui | 27.3k | 1.9k | Jan 2019 | 6 years |
| Slint | 21.2k | 788 | May 2020 | 4.5 years |

**Key Finding:** Tauri has the largest community by far. egui is the oldest and most mature Rust-native framework. Dioxus has grown rapidly despite being the newest.

---

## Cross-Platform Support

| Framework | Windows | macOS | Linux | Web | iOS | Android |
|-----------|---------|-------|-------|-----|-----|---------|
| egui | ✓ | ✓ | ✓ | ✓ (WASM) | ✗ | ✓ (exp) |
| Slint | ✓ | ✓ | ✓ | ✓ (demo) | ✓ (preview) | ✓ (exp) |
| Iced | ✓ | ✓ | ✓ | ✓ (DOM) | ✗ | ✗ |
| Dioxus | ✓ | ✓ | ✓ | ✓ (WASM) | ✓ | ✓ |
| Tauri | ✓ | ✓ | ✓ | N/A | ✓ (2.0) | ✓ (2.0) |

**Key Finding:** Dioxus and Tauri 2.0 offer the broadest platform support including mobile. Slint is targeting embedded systems and microcontrollers in addition to desktop.

---

## Accessibility Support

| Framework | Screen Reader | AccessKit | Status |
|-----------|---------------|-----------|--------|
| egui | ✓ | ✓ (default) | Production-ready on Windows/macOS |
| Slint | ✓ | Via Qt a11y | Basic support via platform APIs |
| Iced | ✗ | Planned | Open issue since 2020 |
| Dioxus | ✓ (0.7) | Planned | Coming in native renderer |
| Tauri | ✓ | Via WebView | Inherits WebView accessibility |

**Key Finding:** egui has the best accessibility story with built-in AccessKit integration. Iced lacks accessibility support. Tauri/Dioxus inherit web accessibility patterns (ARIA, semantic HTML).

---

## Theming & Styling

| Framework | Method | Dark Mode | Custom Themes | Hot Theming |
|-----------|--------|-----------|---------------|-------------|
| egui | Programmatic Visuals | ✓ built-in | ✓ via Aesthetix | ✓ |
| Slint | DSL properties | ✓ palette | ✓ via palette | ✓ |
| Iced | Theme trait | ✓ 20+ built-in | ✓ custom palette | ✓ |
| Dioxus | CSS | ✓ CSS vars | ✓ full CSS | ✓ |
| Tauri | CSS | ✓ CSS vars | ✓ full CSS | ✓ |

**Built-in Themes:**
- egui: Dark, Light (+ catppuccin, aesthetix libraries)
- Iced: 20+ themes (Dracula, Nord, Solarized, Gruvbox, Catppuccin, TokyoNight, etc.)
- Slint: Light, Dark, Native (platform-adaptive)
- Dioxus/Tauri: Any CSS framework (Tailwind, etc.)

---

## Hot Reload Support

| Framework | RSX/UI | CSS | Rust Logic | Method |
|-----------|--------|-----|------------|--------|
| egui | ✗ | N/A | ✗ | Recompile required |
| Slint | ✓ | N/A | ✗ | IDE plugin + runtime |
| Iced | ✗ | N/A | ✗ | Recompile required |
| Dioxus | ✓ | ✓ | ✓ (0.7 exp) | dx serve |
| Tauri | ✓ | ✓ | ✗ | Web dev tools |

**Key Finding:** Dioxus offers the best hot reload experience with RSX, CSS, and experimental Rust code hot-patching. Slint has excellent IDE integration with live preview. egui and Iced require full recompilation.

---

## Testing Support

| Framework | Unit Testing | Widget Testing | Snapshot | Library |
|-----------|--------------|----------------|----------|---------|
| egui | ✓ | ✓ | ✓ | egui_kittest |
| Slint | ✓ | ✓ | ✗ | Slint testing API |
| Iced | ✓ | Manual | ✗ | Standard Rust |
| Dioxus | ✓ | ✓ | ✗ | dioxus-testing |
| Tauri | ✓ | ✓ | ✓ | Web testing tools |

**Key Finding:** egui has the most mature testing story with kittest (AccessKit-based automation). Tauri benefits from the entire web testing ecosystem (Playwright, Cypress, etc.).

---

## Packaging & Distribution

| Framework | Windows | macOS | Linux | Tool |
|-----------|---------|-------|-------|------|
| egui | cargo-bundle | cargo-bundle | AppImage, Flatpak | Manual |
| Slint | cargo-bundle | cargo-bundle | AppImage, Flatpak | Manual |
| Iced | cargo-bundle | cargo-bundle | AppImage, Flatpak | Manual |
| Dioxus | dx bundle | dx bundle | dx bundle | Built-in CLI |
| Tauri | ✓ MSI/NSIS | ✓ DMG | ✓ Deb/RPM/AppImage | Built-in CLI |

**Tauri Bundler Features:**
- Windows: MSI, NSIS installer with custom UI
- macOS: .app bundle, DMG with custom background
- Linux: Deb, RPM, AppImage, Flatpak
- Code signing: Built-in support for all platforms
- Auto-updates: Built-in update mechanism

**Key Finding:** Tauri has by far the best packaging story with built-in bundlers for all platforms. Other frameworks require third-party tools or manual packaging.

---

## Custom Widget Creation

| Framework | Approach | Complexity | Documentation |
|-----------|----------|------------|---------------|
| egui | Widget trait | Low | Excellent |
| Slint | .slint DSL only | Medium | Good |
| Iced | Widget trait | High | Limited |
| Dioxus | Props + RSX | Low | Excellent |
| Tauri | Any web method | Low | N/A (web) |

### egui
**Easiest for custom widgets.** Implement the `Widget` trait with a simple closure or struct. Access to `Ui` for layout and `Painter` for custom drawing. Immediate mode makes state management straightforward.

```rust
pub fn toggle(value: &mut bool) -> impl egui::Widget + '_ {
    move |ui: &mut egui::Ui| {
        let response = ui.allocate_response(vec2(40.0, 20.0), Sense::click());
        if response.clicked() { *value = !*value; }
        // Custom painting...
        response
    }
}
```

### Slint
**DSL-only widget creation.** Custom widgets are built by composing existing elements in `.slint` files. No Rust-level custom rendering API (planned for future). The `Coop` library provides additional community widgets.

```slint
component MySlider inherits Rectangle {
    in-out property <float> value;
    // Compose from rectangles, touch areas, etc.
}
```

### Iced
**Most complex.** Implement `Widget` trait with `layout()`, `draw()`, `on_event()` methods. Component trait deprecated in 0.13. Good for complex widgets but steep learning curve. `awesome-iced` repo lists community widgets.

### Dioxus
**React-style components.** Use `#[component]` macro with Props struct. Children via `Element` prop. Familiar to web developers. Can use any HTML/CSS for styling.

```rust
#[component]
fn Card(title: String, children: Element) -> Element {
    rsx! { div { class: "card", h2 { "{title}" }, {children} } }
}
```

### Tauri
**Full web flexibility.** Use any web component library (Lit, Stencil) or framework components (React, Vue, Svelte). No Rust involvement in UI components. Unlimited flexibility but no type safety with Rust backend.

---

## Licensing

| Framework | License | Commercial Use | Embedded | Cost |
|-----------|---------|----------------|----------|------|
| egui | MIT OR Apache-2.0 | ✓ Free | ✓ Free | Free |
| Slint | GPL OR Royalty-free OR Commercial | ✓ Free (desktop/web) | Paid | $1+/device |
| Iced | MIT | ✓ Free | ✓ Free | Free |
| Dioxus | MIT OR Apache-2.0 | ✓ Free | ✓ Free | Free |
| Tauri | MIT OR Apache-2.0 | ✓ Free | ✓ Free | Free |

### License Details

**egui, Iced, Dioxus, Tauri** - Fully permissive open-source licenses. Use freely in any project, commercial or otherwise. No royalties, no attribution required (though appreciated).

**Slint** - Three license options:
1. **GPLv3** - Free for GPL-compatible open source projects
2. **Royalty-free License** - Free for desktop, mobile, web apps (excludes embedded)
3. **Commercial License** - Required for embedded systems, starting at $1/device

**Key Considerations:**
- For open-source projects: All frameworks are free
- For commercial desktop apps: All frameworks are free
- For embedded/IoT products: Slint requires commercial license; others are free
- For SaaS/web apps: All frameworks are free

### Slint Commercial License Details
- Volume discounts available for larger deployments
- Buyout option available for high-volume products
- Small company discounts (<10 employees, <€2M turnover)
- Contact sales@slint.dev for pricing

---

## Summary Matrix

| Dimension | egui | Iced | Slint | Dioxus | Tauri |
|-----------|------|------|-------|--------|-------|
| Startup Time | 3 | 4 | 4 | 5 | 1 |
| Memory Usage | 5 | 1 | 5 | 2 | 2 |
| CPU (idle) | 3 | 3 | 5 | 3 | 3 |
| Binary Size | 4 | 2 | 1 | 4 | 4* |
| Compile Time | 5 | 3 | 1 | 2 | 2 |
| Cross-Platform | 3 | 2 | 4 | 5 | 5 |
| Accessibility | 5 | 1 | 3 | 3 | 4 |
| Hot Reload | 1 | 1 | 4 | 5 | 4 |
| Testing | 5 | 2 | 3 | 3 | 5 |
| Packaging | 2 | 2 | 2 | 3 | 5 |
| Ecosystem | 4 | 4 | 3 | 4 | 5 |
| Custom Widgets | 5 | 2 | 3 | 5 | 5 |
| Licensing | 5 | 5 | 3 | 5 | 5 |
| **Total** | **50** | **32** | **41** | **49** | **50** |

*Scores: 5=excellent, 4=good, 3=average, 2=below average, 1=poor*

*\*Tauri binary size excludes system WebView dependency*

**Scoring Notes:**
- **CPU (idle)**: egui improved from 22.6% to 13.6% in v0.33, now competitive
- **Licensing**: Iced now scores 5 (MIT); Slint scores 3 due to embedded restrictions
- **Custom Widgets**: egui/Dioxus/Tauri score 5 for ease; Iced scores 2 for complexity; Slint scores 3 (DSL-only)

---

## Conclusion

For this application (MSI Monitor Control), **egui**, **Dioxus**, or **Tauri** tie for best overall score (50 points each), but with very different tradeoffs:

- **egui** excels in memory efficiency (69 MB), compile speed (31s), accessibility, and custom widgets. Best for developer tools.
- **Dioxus** offers fastest startup (-6ms vs CLI!), hot reload, broad platform support, and familiar React patterns. Best for web developers.
- **Tauri** leads in ecosystem, packaging, and platform support, but has significant startup overhead (+42%). Best for web-first applications.

**Slint** (41 points) offers the cleanest architecture with lowest CPU usage (4.4%), excellent memory efficiency, but licensing restrictions for embedded use.

**Iced** (32 points) has the weakest showing, lacking accessibility, hot reload, and having the highest memory usage (199 MB). However, its strong type safety and Elm-like architecture remain appealing for certain applications.

The performance differences between CLI/Dioxus/Slint/Iced/egui are negligible (<7% startup overhead). The choice should be based on:
1. **Developer experience** - hot reload, testing, familiar patterns
2. **Target platforms** - mobile support, web deployment
3. **Resource constraints** - memory and CPU budget
4. **Accessibility requirements** - screen reader support
5. **Distribution needs** - installer creation, auto-updates
