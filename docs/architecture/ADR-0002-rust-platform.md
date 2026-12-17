# ADR-0002: Rust-native application foundation

- Status: Accepted as the project direction by the operator; implementation and build
  validation are still in progress.
- Date: 2026-12-17
- Supersedes: ADR-0001 for the application technology stack. The product requirements
  and workspace goals remain in force.

## Context

CHOTAM is a standalone Windows desktop publishing application for professional Hebrew
book production. The earlier WPF/C++20 prototype was not the desired long-term
architecture. The operator selected the open-source Rust-native DesignCraft project
as the starting foundation and explicitly confirmed its Hebrew typesetting capability.

## Decision

Use the pinned DesignCraft Rust workspace as the technical foundation for CHOTAM.

- Rust is the implementation language for the application and typesetting engine.
- Use the existing native egui/eframe desktop UI as the initial UI foundation.
- Do not use Electron, Tauri, a browser webview, Qt 6, C, or C++ for the new
  application implementation.
- Keep Windows as the primary release target.
- Preserve the upstream MIT/Apache-2.0 license terms, NOTICE, and applicable
  third-party asset attributions.
- Remove upstream ArtCraft/DesignCraft brand marks from the distributed CHOTAM
  application. Plain-text provenance attribution is permitted by the upstream brand
  license.
- Keep the previous WPF/C++ source temporarily, isolated as legacy reference, until
  the Rust application builds and the required workflows are verified. Do not extend
  the legacy implementation.

Pinned baseline:

- Repository: https://github.com/storytold/designcraft
- Commit: `6c5727d6499fdd4fd81f3db07cb0da038f302c87`
- Current integration reference: `third_party/designcraft` Git submodule.

## Hebrew and holy-book requirements

Preserve the baseline's Hebrew-aware RTL, bidi, mixed-script shaping, and PDF
selection behavior. Do not assume that generic RTL support alone satisfies CHOTAM's
production requirements. Add explicit tests for niqqud, ta'amim, mixed Hebrew/Latin,
logical text preservation, font fallback, selection, search, copy/paste, and PDF
output.

CHOTAM-specific composition must be implemented and verified separately, including
multi-column RTL flow, source/commentary structures, side commentaries, bottom
commentaries, long commentary continuation, page numbering, running headers, and
print preflight.

## Offline-first requirements

Core document editing and export must not require a network connection after
installation. Before declaring offline support:

1. Inventory all Cargo registry and Git dependencies, including transitive ones.
2. Pin all dependency revisions and review their licenses.
3. Vendor or otherwise package all required source dependencies and assets.
4. Build from a clean Windows environment with network access disabled.
5. Verify that startup, editing, saving, reopening, and PDF export work offline.

Optional AI functionality may use a network connection only when the user explicitly
invokes it; it must not block core editing.

## Migration gates

1. Keep the upstream baseline pinned and auditable.
2. Establish a self-contained CHOTAM Rust source tree while retaining upstream
   provenance and license notices.
3. Replace application identity, metadata, icons, configuration paths, and user-facing
   branding with CHOTAM identity.
4. Build the desktop application on Windows and run upstream tests relevant to the
   imported crates.
5. Add CHOTAM Hebrew regression fixtures and book-layout workflows.
6. Complete offline dependency packaging and a network-disabled build/runtime test.
7. Validate print-accurate PDF output and native project save/reopen.
8. Retire legacy WPF/C++ source only after the Rust implementation passes the agreed
   acceptance tests.

## Consequences and current limits

The existing DesignCraft UI is the starting point, not a claim that every desired
InDesign-style panel or CHOTAM workflow is already implemented. The current branch
contains a pinned submodule and migration documentation; it does not yet contain a
self-contained Rust port, CHOTAM branding, or a verified CHOTAM executable.

No build or test result may be reported as successful unless it has actually run.
