# ADR-0001: Windows UI Platform

- Status: Superseded by [ADR-0002](ADR-0002-rust-platform.md) on 2026-12-17. Retained as historical context.
- Date: 2026-12-16

## Context

The product is a standalone Windows desktop publishing application. Qt 6 and Electron are explicitly excluded. The intended workspace is modeled on the Adobe InDesign interaction pattern: dense professional panels, contextual controls, document tabs, central canvas, dockable/floating panels, and detailed dialogs. A browser-hosted application is not an acceptable substitute.

## Historical decision (no longer current)

The original prototype direction was C# with WPF on modern .NET and a separate C++20
native library. This decision has been superseded. Do not extend this stack for new
CHOTAM implementation work; see ADR-0002 for the accepted Rust-native direction.

Docking will be selected after a prototype evaluates a maintained third-party component versus a small in-house docking layer.

## Rationale

- WPF is a mature Windows desktop framework with extensive control templating and custom styling.
- It supports a deeply customized workspace without Qt or Electron.
- The C++ core can be tested independently of the UI and potentially reused by other front ends.
- UI and typesetting can evolve independently.

## Not yet decided

- Docking library and its license/maintenance status.
- Canvas rendering backend and high-DPI strategy.
- PDF generation and font/text embedding strategy.
- C++/C# interop mechanism and ownership rules.
- Native project serialization format.

## Required prototypes before locking the stack

1. WPF workspace prototype with resizable/dockable and floating panels.
2. Canvas prototype rendering a multi-page spread at useful zoom levels.
3. Hebrew typography prototype covering RTL, mixed-direction text, niqqud, and caret/selection behavior.
4. Native-core interop prototype with deterministic memory ownership and error reporting.
5. Packaging prototype on a clean Windows 10/11 environment.

## Consequences

- The desktop UI is Windows-specific.
- UI code must not contain pagination algorithms.
- The core must not depend on WPF types.
- All third-party dependencies require license, maintenance, and security review.
- If prototypes reveal a blocking limitation, supersede this ADR using measured evidence.
