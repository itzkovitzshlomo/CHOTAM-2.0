# CHOTAM 2.0

Independent Windows desktop publishing and typesetting software focused on professional Hebrew book production.

## Product direction

CHOTAM is a standalone Windows desktop application. Its workspace follows the professional interaction model of Adobe InDesign: document tabs, contextual control bar, vertical tools panel, dockable and floating panels, rulers, spreads, pasteboard, and a central page canvas.

The implementation is independent. It will not use Adobe source code, proprietary assets, or branding.

## Technology direction

- Desktop UI: C# / WPF on modern .NET as the initial Windows workspace shell.
- Typesetting core: separate C++20 native library.
- Typography candidates: HarfBuzz, ICU, and FreeType, subject to prototype and license review.
- Build: .NET SDK for the desktop application; CMake for native components.
- Explicit exclusions: Qt 6 and Electron.

Docking, canvas rendering, PDF generation, interop, and document storage remain subject to technical prototypes and recorded decisions.

## Repository map

- src/Chotam.Desktop/ — Windows desktop application.
- src/Chotam.Core/ — native C++ document and typesetting core.
- docs/ — product specification, architecture decisions, and roadmap.
- tests/ — automated tests.

## Current status

Phase 0: product baseline and application foundation.

See [Product Requirements](docs/PRODUCT_SPEC.md), [Roadmap](docs/ROADMAP.md), and [UI Platform ADR](docs/architecture/ADR-0001-ui-platform.md).
