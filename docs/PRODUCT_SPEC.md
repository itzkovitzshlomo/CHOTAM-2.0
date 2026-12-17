# CHOTAM 2.0 — Product Requirements Baseline

Status: Initial baseline  
Date: 2026-12-16

## 1. Product definition

CHOTAM is a new, independent Windows desktop application for professional book layout and typesetting, initially focused on Hebrew and Judaica publishing. It is a separate product and repository, not an extension of the previous Keter Typesetter project.

## 2. Workspace design target

The workspace follows the professional interaction model of Adobe InDesign while using original implementation and original visual assets.

Required regions:
1. Windows title bar and application menu.
2. Context-sensitive control bar.
3. Document tabs.
4. Vertical tools panel on the left.
5. Central document canvas and pasteboard.
6. Rulers, guides, margins, columns, and bleed indicators.
7. Dockable panels on the right, with floating-panel support.
8. Status bar with page navigation, zoom, and preflight state.
9. Detailed modal and modeless settings dialogs.

The UI must support Hebrew RTL labels and workflows without compromising standard Windows behavior.

## 3. First usable milestone

- Create, open, and save a native project.
- Set page size, margins, facing pages, and columns.
- Add, select, move, resize, and delete text frames.
- Edit text in frames.
- Support Hebrew RTL paragraphs and mixed Hebrew/English text.
- Navigate pages, zoom, and use the pasteboard.
- Undo and redo user-visible document changes.
- Export PDF with selectable/searchable text where technically feasible.

## 4. Professional typesetting roadmap

The architecture must allow later implementation of paragraph and character styles, inheritance and overrides; master pages, page numbering and running headers; text threading, overset detection, columns, line breaking and pagination; Hebrew niqqud and cantillation; footnotes; multi-text composition with commentaries, levels, groups, links and knees; tables; graphics; book projects; preflight; and print-oriented PDF export.

These are requirements, not claims that these features already exist.

## 5. Reliability

- Never silently discard or rewrite user text.
- Save an editable native project, not only a PDF.
- Provide recoverable autosave and backups.
- Make undo/redo predictable and testable.
- Do not expose decorative controls that do not work.
- Preserve geometry and typography through save/reopen and export.
- Add regression tests for pagination, Hebrew shaping, and PDF output.

## 6. Constraints

- Standalone Windows desktop application.
- No Qt 6. No Electron.
- Offline-first core editing.
- AI features, if added, are optional and cannot silently change content.
- Adobe-inspired workflow, not copied proprietary code, artwork, icons, or branding.

## 7. Evidence labels

Every future feature specification must distinguish: Observed (directly shown in supplied HOTAM tutorial material); Published (described by the official product website but not demonstrated); Inferred (reasonable interpretation requiring validation); Proposed (a CHOTAM design decision, not a claim about HOTAM).
