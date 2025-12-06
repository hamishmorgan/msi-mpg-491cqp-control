# Project Cleanup Plan

**Date**: 2025-12-06
**Purpose**: Consolidate, refactor, and improve project organization

---

## Current State Analysis

### Documentation (docs/research/)
**19 files, 7,431 lines** - Too many, significant redundancy

**Protocol Analysis** (4 overlapping files):
- `PROTOCOL-FINAL-ANALYSIS.md` (675 lines) ← **KEEP as definitive spec**
- `PROTOCOL-BYTE-ANALYSIS.md` (435 lines) - Debunks our errors
- `MSIGD-COMPARISON.md` (694 lines) - Protocol comparison
- `FEATURE-CODE-ANALYSIS.md` (442 lines) - Feature code structure

**Encoding Explanation** (2 files):
- `ENCODING-CONTEXT.md` (314 lines) - Standard technique research
- `SPECIAL-CHARS-EXPLAINED.md` (230 lines) - Character explanation

**Prior Art** (1 file):
- `PRIOR-ART-ANALYSIS.md` (547 lines) ← **KEEP**

**Phase Documentation** (4 files in phases/):
- `PHASE1-2-FINDINGS.md` (268 lines)
- `PHASE4-BREAKTHROUGH.md` (160 lines) - GET/SET "discovery"
- `PHASE4-TEST-RESULTS.md` (153 lines)
- `PHASE4-SESSION-SUMMARY.md` (102 lines)

**Planning/Status** (4 files):
- `TEST-PLAN.md` (1,287 lines!) - Huge
- `TODO-MISSING-INFO.md` (522 lines)
- `PROJECT-STATUS.md` (428 lines)
- `INVESTIGATION-STATUS.md` (206 lines)

**Historical Investigation** (4 files):
- `windows-usb-capture-howto.md` (394 lines)
- `windows-ddc-investigation.md` (312 lines)
- `usb-capture-analysis.md` (156 lines)
- `usb-hid-investigation.md` (106 lines)

---

## Problems Identified

### 1. Documentation Bloat
- 19 research documents is too many
- Significant overlap between protocol analysis docs
- Hard to find definitive answers

### 2. Outdated Claims
Multiple docs still claim:
- ❌ "GET/SET asymmetry" (false - was our parsing error)
- ❌ "Different protocol variants" (false - same bytes)
- ❌ "4-digit values required" (false - 3 digits)

Files to update:
- `PHASE4-BREAKTHROUGH.md` - Claims asymmetry discovery
- `PHASE4-SESSION-SUMMARY.md` - References asymmetry
- Possibly others

### 3. Code Not Refactored
Code still uses our incorrect model:
- 3/2-char feature codes instead of 5-char
- 4-digit value padding instead of 3-digit
- Feature code manipulation (strip last char)

Files needing refactor:
- `src/msi_mpg_control/msi_kvm.py`
- `tests/test_single_set.py`
- `tests/test_all_validated_commands.py`

### 4. No Single Source of Truth
Developers must read multiple docs to understand protocol:
- Protocol spec spread across 4 files
- No clear "start here" guide

### 5. Missing Documentation
- No API documentation for src/ code
- No clear usage examples
- No troubleshooting guide

---

## Proposed Cleanup

### Phase 1: Consolidate Research Docs

**KEEP (3 essential docs)**:
1. `PROTOCOL-FINAL-ANALYSIS.md` - Definitive protocol spec
2. `PRIOR-ART-ANALYSIS.md` - Community research
3. `ENCODING-CONTEXT.md` - Why the encoding exists

**MERGE into PROTOCOL-FINAL-ANALYSIS.md**:
- `PROTOCOL-BYTE-ANALYSIS.md` - Add "What We Got Wrong" section
- `MSIGD-COMPARISON.md` - Add comparison section
- `FEATURE-CODE-ANALYSIS.md` - Add feature code table
- `SPECIAL-CHARS-EXPLAINED.md` - Add encoding explanation

Result: **1 comprehensive protocol doc** instead of 5

**ARCHIVE (move to docs/research/archive/)**:
- Phase docs - Historical record
- Investigation docs - How we got here
- Old status docs - Outdated

**DELETE**:
- `INVESTIGATION-STATUS.md` - Redundant with PROJECT-STATUS.md

### Phase 2: Update Phase Documentation

**Create `docs/research/phases/PHASE4-CORRECTIONS.md`**:
- Explain what we got wrong
- Show byte-level reality
- Credit user for catching errors
- Link to PROTOCOL-FINAL-ANALYSIS.md

**Update existing phase docs**:
- Add disclaimers about incorrect findings
- Link to corrections document

### Phase 3: Refactor Code

**Update feature code constants**:
```python
# Change from:
FEATURE_BRIGHTNESS = "400"  # Wrong

# To:
FEATURE_BRIGHTNESS = "00400"  # Correct (5 chars)
```

**Simplify set_value()**:
```python
# Remove this complexity:
set_feature = feature[:-1]  # Strip last char!?
value_str = f"{value:04d}"  # 4 digits

# Use simple approach:
value_str = f"{value:03d}"  # 3 digits, like msigd
```

**Files to update**:
- `src/msi_mpg_control/msi_kvm.py`
- `tests/test_single_set.py`
- `tests/test_all_validated_commands.py`
- Any other files with feature codes

### Phase 4: Create Clear Documentation Structure

**docs/README.md** (new file):
```markdown
# Documentation Guide

## Quick Start
- **Protocol Reference**: `protocol/USB-HID-PROTOCOL-SPEC.md`
- **API Documentation**: `../src/msi_mpg_control/README.md`
- **User Guide**: `guides/USAGE.md`

## Research & Background
- **Protocol Analysis**: `research/PROTOCOL-FINAL-ANALYSIS.md`
- **Prior Art**: `research/PRIOR-ART-ANALYSIS.md`
- **Historical**: `research/archive/`
```

**src/msi_mpg_control/README.md** (new file):
- API documentation
- Usage examples
- Troubleshooting

### Phase 5: Update Root Documentation

**README.md** updates:
- Remove incorrect protocol claims
- Add link to definitive protocol spec
- Simplify installation/usage
- Add credit to msigd

**AGENTS.md** updates:
- Reference consolidated docs
- Update boundaries based on learnings
- Add "Common Pitfalls" from our mistakes

---

## Detailed Consolidation Plan

### New PROTOCOL-FINAL-ANALYSIS.md Structure

```markdown
# MSI Monitor USB HID Protocol - Definitive Specification

## Table of Contents
1. Executive Summary
2. Protocol Structure
3. Feature Code Encoding
4. Command Format
5. Response Format
6. Feature Code Reference Table
7. Comparison with msigd
8. What We Got Wrong (Learning from Mistakes)
9. Timing Requirements
10. Implementation Examples
11. References

## 1. Executive Summary
[Current content from PROTOCOL-FINAL-ANALYSIS.md]

## 2. Protocol Structure
[Merge from PROTOCOL-BYTE-ANALYSIS.md]

## 3. Feature Code Encoding
[Merge from SPECIAL-CHARS-EXPLAINED.md + ENCODING-CONTEXT.md]

## 4-6. Command/Response/Features
[Current PROTOCOL-FINAL-ANALYSIS.md content]

## 7. Comparison with msigd
[Merge from MSIGD-COMPARISON.md - key points only]

## 8. What We Got Wrong
[New section - honest about our mistakes]
- GET/SET asymmetry
- Byte segmentation errors
- How user caught it
- What we learned

## 9-11. [Current content]
```

**Result**: One comprehensive ~1000-line spec instead of 5 scattered docs

### File Structure After Cleanup

```
docs/
├── README.md (NEW - documentation guide)
├── protocol/
│   ├── USB-HID-PROTOCOL-SPEC.md (existing spec)
│   ├── usb-hid-command-reference.md (command list)
│   ├── KVM-PROTOCOL-DISCOVERED.md
│   └── VALIDATED-SET-COMMANDS.md
├── hardware/
│   ├── HARDWARE-KVM-SWITCHER.md
│   └── SLEEP-WORKAROUNDS.md
├── guides/
│   ├── USAGE.md (NEW - user guide)
│   ├── TROUBLESHOOTING.md (NEW)
│   ├── usb-capture-guide.md
│   └── wireshark-filters.txt
├── research/
│   ├── PROTOCOL-FINAL-ANALYSIS.md (CONSOLIDATED)
│   ├── PRIOR-ART-ANALYSIS.md
│   ├── ENCODING-CONTEXT.md
│   ├── PROJECT-STATUS.md (updated)
│   ├── TODO-MISSING-INFO.md (updated)
│   ├── phases/
│   │   ├── PHASE4-CORRECTIONS.md (NEW)
│   │   └── [existing phase docs with disclaimers]
│   └── archive/ (NEW - moved from root)
│       ├── MSIGD-COMPARISON.md
│       ├── PROTOCOL-BYTE-ANALYSIS.md
│       ├── FEATURE-CODE-ANALYSIS.md
│       ├── SPECIAL-CHARS-EXPLAINED.md
│       ├── windows-usb-capture-howto.md
│       ├── windows-ddc-investigation.md
│       ├── usb-capture-analysis.md
│       └── usb-hid-investigation.md

src/msi_mpg_control/
├── README.md (NEW - API docs)
└── [existing code files]
```

**Before**: 19 research docs (7,431 lines)
**After**: 5 active docs + 9 archived (~3,500 lines active)

---

## Implementation Priority

### Priority 1: Code Refactoring (HIGH IMPACT)
- Update feature code constants (5-char)
- Simplify set_value() logic
- Remove false asymmetry handling
- **Impact**: Code matches reality, easier to maintain

### Priority 2: Consolidate Protocol Docs (MEDIUM IMPACT)
- Merge 5 protocol docs into 1
- Clear single source of truth
- **Impact**: Easier for users/contributors

### Priority 3: Add User Documentation (MEDIUM IMPACT)
- Create USAGE.md guide
- Create TROUBLESHOOTING.md
- Add API docs to src/
- **Impact**: Better user experience

### Priority 4: Archive Old Research (LOW IMPACT)
- Move historical docs to archive/
- Add disclaimers to phase docs
- **Impact**: Cleaner structure

### Priority 5: Update README/AGENTS (LOW IMPACT)
- Remove false claims
- Link to consolidated docs
- **Impact**: Accurate representation

---

## Questions Before Proceeding

1. **Code refactoring**: Should we maintain backward compatibility with old 3/2-char feature codes, or break compatibility?

2. **Documentation consolidation**: Keep research history in archive/, or delete entirely (it's in git)?

3. **Feature code format**: Use literal strings ("00400") or create helper classes/enums?

4. **Testing**: After refactoring, how thoroughly should we test? (All 34 features, or spot-check?)

5. **msigd collaboration**: Should we reach out to msigd maintainers to share findings?

---

## Estimated Effort

**Code Refactoring**: 2-3 hours
- Update constants
- Refactor methods
- Test changes

**Documentation Consolidation**: 3-4 hours
- Merge protocol docs
- Create new user guides
- Update existing docs

**Total**: ~6 hours for complete cleanup

---

## Success Metrics

**After cleanup, we should have**:
- ✅ Single definitive protocol spec (<1000 lines)
- ✅ Code matches reality (5-char feature codes)
- ✅ Clear user documentation (USAGE.md, API docs)
- ✅ Reduced research docs (5 active instead of 19)
- ✅ Honest about mistakes (corrections documented)
- ✅ Credit to msigd and user contributions

---

**Next Steps**: Get user approval on priorities and approach, then execute cleanup.
