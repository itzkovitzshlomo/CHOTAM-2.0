# CHOTAM 2.0

Independent Windows desktop publishing and typesetting software focused on professional Hebrew book production.

## Product direction

CHOTAM is a standalone Windows desktop application. Its workspace follows the professional interaction model of Adobe InDesign: document tabs, contextual control bar, vertical tools panel, dockable and floating panels, rulers, spreads, pasteboard, and a central page canvas.

The implementation is independent. It will not use Adobe source code, proprietary assets, or branding.

## Technology direction

- Desktop UI: C# / WPF on modern .NET as the initial Windows workspace shell.
- Typesetting core: separate C++20 native library (not yet implemented).
- Typography candidates: HarfBuzz, ICU, and FreeType, subject to prototype and license review.
- Build: .NET SDK for the desktop application; CMake for native components.
- Explicit exclusions: Qt 6 and Electron.

Docking, canvas rendering, PDF generation, interop, and document storage remain subject to technical prototypes and recorded decisions.

## Repository map

- `src/Chotam.Desktop/` — Windows desktop application shell.
- `src/Chotam.Core/` — planned native C++ document and typesetting core.
- `docs/` — product specification, architecture decisions, and roadmap.
- `tests/` — planned automated tests.

## Current status

The first WPF workspace shell is committed. It includes the dark application frame, Hebrew menu bar, contextual control strip, left tool strip, central sample page, right-side Pages/Layers/Styles tabs, and status bar. It is still a UI prototype: document editing, real docking, saving, pagination, and PDF export are not implemented.

See [Prototype 01](docs/PROTOTYPE-01.md), [Product Requirements](docs/PRODUCT_SPEC.md), [Roadmap](docs/ROADMAP.md), and [UI Platform ADR](docs/architecture/ADR-0001-ui-platform.md).
