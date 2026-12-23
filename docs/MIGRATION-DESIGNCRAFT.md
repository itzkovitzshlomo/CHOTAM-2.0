# CHOTAM migration: DesignCraft Rust baseline

Status: Stage 1 complete; Stage 1.1 source audit documented; standalone application migration not yet complete.

## Decision

CHOTAM is moving to a Rust-native desktop publishing foundation based on
[your maintained fork of DesignCraft](https://github.com/itzkovitzshlomo/designcraft). The upstream
project is included as a Git submodule at `third_party/designcraft`, pinned to:

- Fork: https://github.com/itzkovitzshlomo/designcraft
- Fork working branch: `chotam/productization` (created from the pinned baseline; CHOTAM-specific changes belong here, not on the fork's `main`).
- Original upstream: https://github.com/storytold/designcraft
- Commit: `6c5727d6499fdd4fd81f3db07cb0da038f302c87`
- Upstream licenses: MIT OR Apache-2.0 (retain the upstream license and notice files).

The submodule now resolves through the user-owned fork, while retaining the exact upstream commit and history. The fork's `main` remains untouched; CHOTAM productization work is isolated on `chotam/productization`. The CHOTAM repository still consumes the submodule at the pinned commit until that productization branch has actual changes.

## Product direction

The target is a Windows desktop application named CHOTAM, written in Rust. DesignCraft
is the starting codebase, not the product identity. The final application must use
CHOTAM branding and its own application metadata, icons, UI labels, defaults, and
document templates. ArtCraft/DesignCraft trademarks and brand assets must not be
used as CHOTAM branding. The upstream brand license expressly prohibits using its
marks in a fork or modified product; plain-text attribution to DesignCraft is allowed.

The operator confirms that the selected DesignCraft baseline supports Hebrew
typesetting for holy books. The source audit now confirms real Hebrew-aware behavior
in the text engine, including paragraph direction, bidi handling, mixed Hebrew/Latin
text, and PDF text-selection geometry. Preserve that capability as a core product
requirement. The audit also identifies areas that must not be overstated: the upstream
parity documents list RTL multi-column behavior and list bullets as open work, and
the direct evidence for Hebrew niqqud/trope in full book layouts needs dedicated
CHOTAM regression fixtures. See [Hebrew typesetting audit](HEBREW-TYPESETTING-AUDIT.md).

The initial dependency and offline-readiness findings are recorded in
[DESIGNCRAFT-DEPENDENCY-AUDIT.md](DESIGNCRAFT-DEPENDENCY-AUDIT.md). The verified
application identity surfaces are listed in
[CHOTAM-REBRANDING-INVENTORY.md](CHOTAM-REBRANDING-INVENTORY.md).

## Verified upstream baseline

- The workspace is Rust 2024, resolver 3, and declares Rust 1.95.
- The desktop app is a native egui/eframe application; it is not an Electron,
  Tauri, or webview wrapper.
- The upstream workspace has separate document, font, composition, rendering,
  PDF, IDML, import/export, engine, UI, and automation crates.
- The upstream documentation describes a Knuth–Plass paragraph composer,
  justification, columns, threading, text wrap, PDF/X-4, PDF/A-2b, and IDML.
- Windows-specific packaging and runtime code are present, but CHOTAM still needs
  its own clean Windows build and real-machine validation.
- The source uses pinned Git dependencies from storytold/craft-libs. Offline-first
  distribution therefore requires a dependency/vendor audit and cannot be assumed
  merely because the application is Rust-native.

## Migration sequence

1. Pin the upstream Rust project (complete).
2. Audit the baseline's Hebrew/RTL capabilities, constraints, dependencies, and
   licensing (source audit documented; dependency/vendor audit remains open).
3. Establish a standalone CHOTAM source tree from the pinned baseline while retaining
   upstream notices, licenses, and provenance.
4. Replace product identity, application metadata, icons, and user-facing text with
   CHOTAM identity; remove upstream brand assets from the distributed application.
5. Reconcile the upstream workspace and dependencies with CHOTAM's offline-first
   Windows requirements. Keep dependency revisions pinned and review licenses.
6. Retire the previous WPF/C++ implementation only after the Rust app builds and its
   essential workflows are verified.
7. Add CHOTAM-specific workflows: Hebrew holy-book templates, source/commentary
   composition, page numbering, running headers, book-specific layouts, and print
   preflight.
8. Build and test a Windows release, then validate it on a real Windows machine.

## Current limitations

- This branch contains a pinned upstream submodule; it is not yet a self-contained
  copy of all upstream source files.
- The legacy WPF/C++ code remains in the repository temporarily for recovery and
  comparison. It is not the chosen architecture.
- No claim is made yet that the CHOTAM-branded application builds or that its
  end-to-end holy-book workflows have been validated.
- The fork has been verified to contain the exact pinned commit as its `main` HEAD. A separate `chotam/productization` branch has been created from that commit for controlled CHOTAM changes. No source files have yet been copied out of the submodule, and no GitHub Actions workflow was started by this fork connection.

A normal clone must initialize submodules:
  `git clone --recurse-submodules <CHOTAM-repository-url>`
  or run `git submodule update --init --recursive` after cloning.

## Source and license handling

Keep the upstream `LICENSE-MIT`, `LICENSE-APACHE`, `NOTICE`, and per-asset
attribution information with the imported source. Every asset retained in the
distributed CHOTAM application must be checked against its own license and
attribution requirements. Do not reuse ArtCraft logos or other trademarked brand
assets as CHOTAM assets.
