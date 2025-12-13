# Open Investigations

Features and protocol details that need further research.

---

## OptixScope (Magnifying Zoom Overlay)

- **Status**: Feature exists, feature code unknown
- **Confirmed**: USB HID controllable (Windows MSI Gaming Intelligence can control it)
- **Tested and ruled out** (MPG 491CQP, 2024-12-09):
  - NOT 0x2A0: ASPECT_RATIO is at this code, doesn't change when OptixScope toggles
  - NOT 0x2A1: Returns error 56006 (not supported)
  - NOT 0x2A2: Returns error 56006 (not supported)
  - NOT 0x290: Valid code (value=0) but doesn't correlate with OptixScope state
  - NOT 0x2C0: Returns error 56006 (not supported)
  - NOT 0x2D0: Returns error 56006 (not supported)
- **Documentation confusion**: Docs claimed 0x2A0 with values 0-1 (on/off), 1000-1002 (size), 2000-2002 (aspect ratio), but testing disproved this
- **Next step**: Systematic scanning or Windows USB capture analysis
- **Note**: ASPECT_RATIO (0x2A0) is a separate, working feature (values 0-6 for display scaling)

---

## Unknown Feature Codes

### 0x290 (Gaming Feature?)

- **Status**: Responds to queries
- **Observed value**: 0 (consistent across multiple tests)
- **Tested**: Does not correlate with OptixScope state
- **Purpose**: Unknown

### 0x66

- **Status**: Unknown purpose
- **Hypothesis**: Possibly PBP-related

### 0x6E

- **Status**: Unknown purpose

### 0x93

- **Status**: Unknown purpose
- **Hypothesis**: Possibly HDR or dimming related

---

## Protocol Issues

### High-byte String Values

- **Issue**: p140 identifier contains high byte (0x9B) that gets filtered
- **Details**: Monitor returns `0x30 0x30 0x9B` for uart_version, but non-ASCII byte is stripped
- **Impact**: Device identification incomplete (shows "00" instead of full 3-byte sequence)
