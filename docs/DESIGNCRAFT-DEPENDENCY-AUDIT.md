# DesignCraft dependency and offline-readiness audit

Audit target: `storytold/designcraft` commit
`6c5727d6499fdd4fd81f3db07cb0da038f302c87`.

Audit scope: source manifests and repository instructions. This is not a complete
resolved dependency graph, SPDX/SBOM, vulnerability scan, or offline build test.

## Workspace facts confirmed from Cargo manifests

- Rust workspace resolver 3, edition 2024, minimum Rust version 1.95.
- Workspace members include the crates under `crates/*`, applications under
  `apps/*`, and `xtask`.
- The desktop application package is currently named `designcraft`.
- The workspace has distinct crates for document model, fonts, composition,
  rendering, PDF, IDML, EPUB, PPTX, text import, formatting, tools, engine,
  egui UI, and MCP.
- The desktop app uses egui/eframe and native platform integrations including
  file dialogs, clipboard access, and Windows-specific support crates.
- A committed `Cargo.lock` pins the resolved dependency graph and includes checksums
  for crates.io packages; this is necessary for reproducibility but does not vendor
  their source archives.
- Upstream `ASSETS.md` lists non-code assets and says `cargo xtask assets` validates
  that every asset file is attributed. The upstream `NOTICE`, `LICENSE-MIT`,
  `LICENSE-APACHE`, and asset-specific license files must accompany retained content.

## Git dependencies that need special handling

The workspace uses many packages from `storytold/craft-libs`, including proofing,
MIME, PDF, font catalog, IDML/EPUB/Office formats, image codecs, prepress,
printing, keyboard maps, menu, update, and process-control functionality.

The root manifest currently references at least two distinct pinned revisions:

- `586aec6c0f366e59cda7bd91d6e6c5d09c9a0a0c` for `craft-proof`.
- `a754ce614e68eaa6f767c8ede383085666f89264` for many other `craft-libs`
  dependencies.

This is a concrete item to reconcile: the upstream `AGENTS.md` says all
`storytold/craft-libs` dependencies should use one revision merged on that
repository's main branch. CHOTAM should not silently update these pins; first
verify the compatible merged revision, update all related crates together, and
run the complete affected test suite.

## Offline-first implications

Pinning a Git revision makes a dependency reproducible, but does not make it
available offline on a clean machine. Cargo must obtain the Git source at least
once unless it is vendored or already cached. Crates.io dependencies also need
to be cached or vendored, and build scripts may require platform SDKs or system
libraries.

Before claiming offline readiness, CHOTAM must:

1. Generate and review the resolved dependency graph and SBOM from the exact
   lockfile used for release.
2. Inventory every registry and Git source, build script, native library,
   font, icon, and runtime asset.
3. Review each dependency and asset license, including transitive dependencies.
4. Vendor the full Windows dependency closure, preserving source licenses and
   notices, and pin the vendor configuration.
5. Build from a clean Windows runner with network access disabled.
6. Launch the installed app with networking disabled and verify open, edit,
   save, reopen, composition, and PDF export.

The app may offer optional AI services, but the core editor and typesetting
pipeline must not require a network connection after installation.

## Immediate next engineering gates

- Wait for the pinned Windows baseline CI run and resolve any actual build or
  test failure before changing package identity.
- Reconcile the two `craft-libs` revisions with upstream policy and compatibility.
- Inspect `Cargo.lock`, feature flags, native dependencies, and Windows resource
  embedding.
- Produce a machine-readable SBOM and license report before vendoring.
- Only then create the standalone CHOTAM source tree and perform branding changes.

## Evidence and limitations

The findings above come from the pinned workspace `Cargo.toml`, individual crate
manifests, and upstream `AGENTS.md`. No full dependency resolution, cargo-deny
run, SBOM generation, vendor operation, network-disabled build, or installed
Windows runtime test has been performed by this audit.
