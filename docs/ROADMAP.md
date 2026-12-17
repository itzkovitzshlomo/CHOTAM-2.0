# CHOTAM 2.0 — Implementation Roadmap

Current phase: Phase 0 — foundation.

## Phase 0 — Repository and build foundation

Deliverables: product and architecture documents; Windows desktop project skeleton; native C++ core project skeleton; reproducible local build instructions; Windows CI build; no dependency on the previous Keter repository.

Acceptance: a clean checkout builds on a Windows runner; the desktop application opens in its own window; documentation does not claim unfinished features work.

## Phase 1 — Adobe-style workspace shell

Deliverables: application frame, menu bar, contextual control bar, document tabs, left tools panel, central pasteboard/canvas host, right panel dock area, status bar, zoom/page controls, dark theme, RTL-ready labels, keyboard focus and panel visibility behavior.

Acceptance: workspace regions resize correctly; canvas receives remaining available space; panels can be shown and hidden; no clipping at common Windows display scaling settings.

## Phase 2 — Document Core

Deliverables: document/page/spread/frame/story model; page size, margins and columns; stable IDs for document objects; command-based edit operations.

Acceptance: unit tests cover object creation, geometry, and document invariants.

## Phase 3 — Canvas and interaction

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
