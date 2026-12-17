# CHOTAM migration: DesignCraft Rust baseline

Status: Stage 1 — upstream pinned; application migration not yet complete.

## Decision

CHOTAM is moving to a Rust-native desktop publishing foundation based on
[storytold/designcraft](https://github.com/storytold/designcraft). The upstream
project is included as a Git submodule at `third_party/designcraft`, pinned to:

- Repository: https://github.com/storytold/designcraft
- Commit: `6c5727d6499fdd4fd81f3db07cb0da038f302c87`
- Upstream licenses: MIT OR Apache-2.0 (retain the upstream license and notice files).

The submodule pin makes the source reproducible and keeps the upstream history and
attribution intact. It does not copy or modify upstream files.

## Product direction

The target is a Windows desktop application named CHOTAM, written in Rust. DesignCraft
is the starting codebase, not the product identity. The final application must use
CHOTAM branding and its own application metadata, icons, UI labels, defaults, and
document templates. ArtCraft/DesignCraft trademarks and brand assets must not be
used as CHOTAM branding.

The operator confirms that the selected DesignCraft baseline supports Hebrew
typesetting for holy books. Preserve that capability and treat it as a core product
requirement. During integration, add repeatable regression fixtures for Hebrew RTL,
vocalized text, mixed Hebrew/Latin, multi-column layouts, and the relevant holy-book
page structures. Do not regress the upstream behavior while adapting the product.

## Migration sequence

1. Pin the upstream Rust project (this stage).
2. Establish a standalone CHOTAM source tree from the pinned baseline while retaining
   upstream notices, licenses, and provenance.
3. Replace product identity, application metadata, icons, and user-facing text with
   CHOTAM identity; remove upstream brand assets from the distributed application.
4. Reconcile the upstream workspace and dependencies with CHOTAM's offline-first
   Windows requirements. Keep dependency revisions pinned and review licenses.
5. Retire the previous WPF/C++ implementation only after the Rust app builds and its
   essential workflows are verified.
6. Add CHOTAM-specific workflows: Hebrew holy-book templates, source/commentary
   composition, page numbering, running headers, book-specific layouts, and print
   preflight.
7. Build and test a Windows release, then validate it on a real Windows machine.

## Current limitations

- This branch contains a pinned upstream submodule; it is not yet a self-contained
  copy of all upstream source files.
- The legacy WPF/C++ code remains in the repository temporarily for recovery and
  comparison. It is not the chosen architecture.
- No claim is made yet that the CHOTAM-branded application builds or that its
  end-to-end holy-book workflows have been validated.
- A normal clone must initialize submodules:
  `git clone --recurse-submodules <CHOTAM-repository-url>`
  or run `git submodule update --init --recursive` after cloning.

## Source and license handling

Keep the upstream `LICENSE-MIT`, `LICENSE-APACHE`, `NOTICE`, and per-asset
attribution information with the imported source. Every asset retained in the
distributed CHOTAM application must be checked against its own license and
attribution requirements. Do not reuse ArtCraft logos or other trademarked brand
assets as CHOTAM assets.
