# CHOTAM Engine Architecture

## Purpose

The typesetting engine is an independent C++20 library. It must not depend on WPF, Windows UI controls, or screen pixels. Its primary measurement unit is the typographic point (1/72 inch); conversion to WPF device-independent pixels belongs at the UI boundary.

## Pipeline

1. **Document model** — pages, stories, paragraphs, character styles, paragraph styles, and threaded text frames.
2. **Text analysis** — Unicode segmentation, paragraph direction, script runs, language and shaping attributes.
3. **Shaping** — font selection and glyph shaping, including glyph IDs, advances, offsets, and cluster mapping.
4. **Line breaking** — legal break opportunities, bidi visual ordering, line metrics, justification and paragraph constraints.
5. **Frame composition** — place lines into columns and threaded frames; track consumed source ranges and overflow.
6. **Pagination** — create and balance pages, apply keep/orphan/widow constraints, and repeat until layout converges.
7. **Output** — immutable layout snapshots consumed by the WPF canvas and later by PDF export.

## Non-negotiable invariants

- Source text is Unicode; never reverse Hebrew strings to fake RTL.
- Logical text order is preserved. Visual glyph order is produced by Unicode bidi processing and shaping.
- Layout geometry is stored in physical units, not WPF DIPs or device pixels.
- A story is independent of its frames. Frames are containers through which a story flows.
- The same engine inputs and font set must produce deterministic layout results.
- UI code renders layout snapshots; it does not calculate line breaks or pagination.
- Every layout result must retain source offsets/clusters so selection, search, copy and editing can map back to source text.

## Current implementation slice

The first native slice establishes page geometry, RTL column ordering, facing-page inside/outside margin mapping, and a structured document model with stories, styles and threaded-frame references. It does **not** yet shape glyphs, break lines, compose frames, or paginate text.

## Next engineering gates

1. Add reproducible native unit tests and run them in Windows CI.
2. Select and integrate Unicode bidi and shaping libraries after license, maintenance, API and Windows packaging review.
3. Implement shaped-run data structures and Hebrew/mixed-direction regression fixtures.
4. Implement line breaking before frame flow and pagination.
5. Add immutable layout snapshots and a versioned C ABI for WPF interop.
