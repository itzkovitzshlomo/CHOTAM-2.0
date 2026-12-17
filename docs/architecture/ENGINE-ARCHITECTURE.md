> **Historical document — superseded 2026-12-17.** This describes the former C++20/ICU/HarfBuzz engine prototype. It is retained as implementation history only and must not be treated as the current CHOTAM architecture. The current decision is [ADR-0002: Rust-native application foundation](ADR-0002-rust-platform.md), based on the pinned DesignCraft Rust workspace. New engine work must target Rust; do not extend the C++ design below.

# CHOTAM Engine Architecture

## Purpose

The typesetting engine is an independent C++20 library. It must not depend on WPF, Windows UI controls, or screen pixels. Its primary measurement unit is the typographic point (1/72 inch); conversion to WPF device-independent pixels belongs at the UI boundary.

## Pipeline

1. **Document model** — pages, stories, paragraphs, character styles, paragraph styles, and threaded text frames.
2. **Unicode analysis** — ICU converts UTF-32 source text to UTF-16 for standards-based BiDi analysis and line-break opportunities. Returned offsets are mapped back to logical Unicode code-point offsets.
3. **Shaping** — HarfBuzz maps Unicode runs to glyph IDs, advances, offsets, and source clusters. A caller supplies the font face; the engine does not silently substitute a font.
4. **Line composition** — choose legal break opportunities, measure shaped glyph advances, resolve visual run placement, apply alignment and justification.
5. **Frame composition** — place lines into columns and threaded frames; track consumed source ranges and overflow.
6. **Pagination** — create and balance pages, apply keep/orphan/widow constraints, and repeat until layout converges.
7. **Output** — immutable layout snapshots consumed by the WPF canvas and later by PDF export.

## Non-negotiable invariants

- Source text is Unicode; never reverse Hebrew strings to fake RTL.
- Logical text order is preserved. Visual glyph order is produced by Unicode BiDi processing and shaping.
- ICU owns Unicode BiDi and line-break behavior; CHOTAM must not replace it with ad-hoc Hebrew heuristics.
- HarfBuzz owns glyph shaping. Do not estimate text width from character count.
- Layout geometry is stored in physical units, not WPF DIPs or device pixels.
- A story is independent of its frames. Frames are containers through which a story flows.
- The same engine inputs, font files, library versions, and layout settings must produce deterministic layout results.
- UI code renders layout snapshots; it does not calculate line breaks or pagination.
- Every layout result must retain source offsets/clusters so selection, search, copy and editing can map back to source text.

## Current implementation

- Native page geometry, RTL column ordering, facing-page margin mapping, document stories and style references.
- ICU-backed paragraph BiDi visual-run analysis.
- ICU line-break opportunity extraction with UTF-16-to-UTF-32 code-point offset mapping.
- HarfBuzz shaping adapter returning glyph IDs, clusters, advances and offsets in points.
- Input validation rejects invalid Unicode scalar values.
- CMake/vcpkg manifest pins the dependency registry baseline; Windows CI builds the native engine and runs CTest before building WPF.

## Current limitations

- Shaping currently operates on a caller-supplied font and a single directional run. Font fallback and script-run segmentation are not implemented.
- Paragraph analysis is implemented, but line composition is not. ICU line-break opportunities are not yet selected based on measured glyph widths.
- No automatic frame flow, overflow calculation, pagination, justification, or immutable layout snapshot exists yet.
- The HarfBuzz smoke test uses the Windows Arial font when available; this is a CI integration check, not a full font-coverage test.
- The desktop application is not yet connected to the native engine.

## Next engineering gates

1. Make Windows CI pass with the pinned ICU and HarfBuzz packages.
2. Add a font catalog and deterministic font resolution/fallback policy.
3. Segment mixed-script paragraphs into shaping runs while preserving ICU visual run order and source clusters.
4. Implement line composition using shaped advances and ICU break opportunities.
5. Add regression fixtures for Hebrew with niqqud, cantillation marks, punctuation, numerals, Latin insertions, and long paragraphs.
6. Implement frame flow and pagination, then expose immutable layout snapshots through a versioned C ABI to WPF.
