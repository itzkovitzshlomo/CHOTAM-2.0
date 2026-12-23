# CHOTAM 2.0 — Rust migration and implementation roadmap

Current branch: `integration/designcraft-rust-base`.

Current status: the DesignCraft Rust baseline is pinned as a Git submodule, the
Hebrew/RTL source audit is documented, and project documentation now reflects the
Rust-native direction. The application has not yet been converted into a standalone
CHOTAM source tree or built as a CHOTAM-branded Windows release.

## Stage 1 — Pin and audit the Rust foundation

- [x] Pin `storytold/designcraft` at commit
  `6c5727d6499fdd4fd81f3db07cb0da038f302c87`.
- [x] Record the migration decision and upstream provenance.
- [x] Audit Hebrew RTL, mixed-script shaping, and bidi-aware PDF selection.
- [x] Record known RTL multi-column and holy-book-specific verification gaps.
- [x] Record an initial manifest, lockfile, asset-attribution, and offline-readiness audit.
- [ ] Complete the resolved transitive dependency/license inventory and verify a reproducible build.

Acceptance: the source revision is immutable and the known capabilities and gaps are
documented without overstating readiness.

## Stage 2 — Establish the CHOTAM Rust source tree

- [ ] Convert the pinned upstream source into a self-contained CHOTAM source tree.
- [ ] Retain upstream commit provenance, license texts, NOTICE, and asset attributions.
- [ ] Keep third-party code and assets with their required notices.
- [ ] Remove upstream ArtCraft/DesignCraft marks from the distributed CHOTAM product.
- [ ] Isolate the legacy WPF/C++ implementation; do not extend it.

Acceptance: a clean clone of the CHOTAM repository contains all source needed for the
Rust application, without requiring a separately initialized source submodule.

## Stage 3 — CHOTAM identity and Windows desktop build

- [ ] Rename the application identity, executable, window title, app ID, config paths,
  file associations, icons, installer metadata, and user-facing product strings.
- [ ] Retain internal crate names temporarily where renaming would add risk without
  user-visible benefit; perform broad crate renaming only after the app builds.
- [ ] Produce a native Windows desktop build.
- [ ] Verify launch, window behavior, file open/save dialogs, clipboard, fonts, and
  high-DPI behavior on Windows.
- [ ] Ensure no upstream brand marks appear in the app or installer.

Acceptance: a clean Windows build launches as CHOTAM and stores its settings and
documents under CHOTAM-owned paths.

## Stage 4 — Offline-first dependency and asset packaging

- [ ] Inventory Cargo registry dependencies, Git dependencies, build scripts, font
  assets, codecs, and platform-specific dependencies.
- [ ] Pin versions and revisions and review all dependency licenses.
- [ ] Vendor or package the full dependency closure needed for Windows.
- [ ] Document reproducible bootstrap and release-build commands.
- [ ] Build and run with network access disabled.

Acceptance: after installation, core editing, save/reopen, layout, and PDF export
operate without network access. Optional AI features remain explicitly opt-in.

## Stage 5 — Hebrew holy-book typography verification

- [ ] Build a version-controlled corpus for unvocalized Hebrew, niqqud, ta'amim,
  punctuation, numerals, abbreviations, and mixed Hebrew/Latin.
- [ ] Test logical text preservation, bidi visual ordering, shaping clusters, and
  font fallback.
- [ ] Test caret movement, selection, search, copy/paste, and PDF text extraction.
- [ ] Test combining marks at line breaks, style boundaries, drop caps, and justification.
- [ ] Test Hebrew paragraph direction, RTL stories, tables, and multi-column flow.
- [ ] Verify print-accurate output at physical page sizes and margins.

Acceptance: no silent source-text changes, reproducible line layout, and passing
regression tests for the complete Hebrew corpus.

## Stage 6 — CHOTAM-specific book composition

- [ ] Native templates for Hebrew books and common page sizes.
- [ ] Source text with side and bottom commentary streams.
- [ ] Configurable commentators and text hierarchy.
- [ ] Long commentary continuation and multi-column/knee layouts.
- [ ] Page numbering, Hebrew gematria, running headers, and from/to text.
- [ ] Footnotes, indexes, tables of contents, and book projects.
- [ ] Print preflight, bleed/margins, font checks, and searchable/selectable PDF export.

Acceptance: representative real-world book projects can be laid out, edited, saved,
reopened, and exported without manual repair of the output.

## Stage 7 — Release hardening

- [ ] Performance and memory profiling on long books.
- [ ] Crash recovery, autosave, backup, and undo/redo verification.
- [ ] Installer and clean-machine testing on supported Windows versions.
- [ ] Accessibility and keyboard workflow checks.
- [ ] Complete license, security, and supply-chain review.
- [ ] Publish a release only after the acceptance gates above pass.

Acceptance: a reproducible CHOTAM Windows release with documented supported features
and no claims for unimplemented behavior.

## Superseded implementation history

The earlier roadmap phases for WPF and C++20 describe the legacy prototype only.
They are superseded by [ADR-0002: Rust-native application foundation](architecture/ADR-0002-rust-platform.md).
The old source is retained temporarily for reference and recovery; it is not the
implementation target.

## Work reporting rule

For every implementation change, record the files changed, behavior added, build/test
commands actually run, exact results, and known limitations. A stage is complete only
when its acceptance criteria pass. Do not report a build or test as passed unless it
was executed.
