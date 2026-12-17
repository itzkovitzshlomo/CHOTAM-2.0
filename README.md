# CHOTAM 2.0

Independent Windows desktop publishing and typesetting software focused on professional Hebrew book production.

## Product direction

CHOTAM is a standalone Windows desktop application. Its workspace follows the professional interaction model of Adobe InDesign: document tabs, contextual control bar, vertical tools panel, dockable and floating panels, rulers, spreads, pasteboard, and a central page canvas. The implementation is independent and does not use Adobe source code, proprietary assets, or branding.

## Technology direction

- Desktop UI: C# / WPF on modern .NET.
- Planned typesetting core: separate C++20 native library.
- Typography candidates: HarfBuzz, ICU, and FreeType, subject to prototype and license review.
- Explicit exclusions: Qt 6 and Electron.

## Current status

The first desktop workspace shell is committed. The canvas now supports drawing editable Hebrew text frames by dragging with the Text Frame tool. An initial in-memory document/page/frame model records page and frame data.

This remains an early prototype. Additional pages are not yet rendered, and frame movement, text threading, styles, document persistence, undo/redo, real docking, pagination, and PDF export are not implemented. Compilation status is tracked by the Windows GitHub Actions workflow.

See [Prototype 01](docs/PROTOTYPE-01.md), [Prototype 02](docs/PROTOTYPE-02.md), [Product Requirements](docs/PRODUCT_SPEC.md), [Roadmap](docs/ROADMAP.md), and [UI Platform ADR](docs/architecture/ADR-0001-ui-platform.md).
