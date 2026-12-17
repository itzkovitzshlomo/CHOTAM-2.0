# CHOTAM 2.0 — Implementation Roadmap

Current status: foundation and an early WPF workspace prototype are in place. Document/page persistence and basic page setup are implemented; zoom and fit-page controls are implemented in the current prototype; facing-page margin parity is implemented, but the C++20 core and production text layout are not yet implemented. A first facing-page spread workspace and horizontal/vertical millimeter rulers are now in the WPF prototype; visual alignment and interaction still require Windows validation.

## Phase 0 — Repository and build foundation

Deliverables: product and architecture documents; Windows desktop project skeleton; native C++ core project skeleton; reproducible local build instructions; Windows CI build; no dependency on the previous Keter repository.

Acceptance: a clean checkout builds on a Windows runner; the desktop application opens in its own window; documentation does not claim unfinished features work.

## Phase 1 — Adobe-style workspace shell

Deliverables: application frame, menu bar, contextual control bar, document tabs, left tools panel, central pasteboard/canvas host, right panel dock area, status bar, zoom/page controls, dark theme, RTL-ready labels, keyboard focus and panel visibility behavior.

Acceptance: workspace regions resize correctly; canvas receives remaining available space; panels can be shown and hidden; no clipping at common Windows display scaling settings.

## Phase 2 — Document Core

Prototype status: initial C# document/page/frame models and versioned CHOTAM persistence exist. Physical page dimensions, margins and columns are stored. This is a UI prototype model, not yet the planned independent C++20 Document Core; unit-test coverage is still missing.

Deliverables: document/page/spread/frame/story model; page size, margins and columns; stable IDs for document objects; command-based edit operations.

Acceptance: unit tests cover object creation, geometry, and document invariants.

## Phase 3 — Canvas and interaction

Prototype status: a single-page WPF canvas, margin/column guides, frame selection/movement, zoom slider and fit-page command have been started. Facing-page margin parity, a first two-page spread workspace with independent page canvases, and a horizontal millimeter ruler spanning both visible page surfaces (with per-page zero origins), and a blank paper placeholder for an uncreated facing page have been implemented in the WPF prototype. The vertical ruler remains active-page based. Pan validation, tested coordinate transforms, robust resize behavior and configurable spread-level ruler origins remain outstanding.

Deliverables: page and spread rendering; zoom, pan, rulers, guides, margins and selection overlays; select, move and resize frames.

Acceptance: rendering is deterministic and coordinate transforms are tested.

## Phase 4 — Text editing and typography

Deliverables: editable text frames; Hebrew RTL and mixed-direction paragraphs; font loading and shaping prototype; caret, selection and clipboard behavior.

Acceptance: test corpus includes Hebrew, English, punctuation, niqqud, and cantillation marks.

## Phase 5 — Layout and pagination

Deliverables: line breaking and paragraph layout; threaded frames and overflow detection; columns, keep options and page flow.

Acceptance: regression tests cover line breaks, pagination, and save/reopen stability.

## Phase 6 — Publishing features

Deliver in independently testable increments: styles and master pages; footnotes; multi-text streams, links and knees; tables and graphics; book projects and cross-references; preflight and PDF export.

## Phase 7 — Hardening and release

Deliverables: performance profiling; crash recovery and backup validation; installer and clean-machine testing; dependency licensing/security audit; user documentation.

## Agent task rule

Every implementation task must report files changed, behavior added, build/test commands run, actual test results, known limitations, and a focused commit. A phase is complete only when its acceptance criteria pass.
