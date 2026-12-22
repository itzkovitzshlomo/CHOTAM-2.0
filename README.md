# צורה — תוכנת עימוד ספרים

Independent Windows desktop publishing and typesetting software focused on professional
Hebrew book production.

## Product direction

צורה (Tzura) is a standalone Windows desktop application for professional page layout and
Hebrew/Judaica book production. The target workspace includes document tabs, contextual
controls, tools, panels, rulers, spreads, pasteboard, and a central page canvas. The
implementation is independent and does not use Adobe source code, proprietary assets,
or branding.

## Technology direction

- **Application and typesetting foundation:** Rust-native desktop publishing, based on a
  Tzura-maintained fork of the upstream DesignCraft Rust codebase. DesignCraft is a source
  dependency, not the customer-facing product name.
- **Desktop UI foundation:** native egui/eframe; no Electron, Tauri, or browser webview.
- **Primary target:** Windows desktop.
- **Offline-first:** core editing and publishing must work offline after installation;
  dependency vendoring and release packaging are still to be completed.
- **Legacy implementation:** the previous WPF/C++ prototype remains temporarily for
  reference and recovery only. It is not the selected architecture.

## Current migration status

The branch `integration/designcraft-rust-base` integrates the Tzura-maintained Rust desktop foundation from [`itzkovitzshlomo/designcraft`](https://github.com/itzkovitzshlomo/designcraft), branch `chotam/productization`, as the Git submodule under `third_party/designcraft`.
The submodule is pinned to a specific commit so builds remain reproducible. The current
integration includes Hebrew-aware RTL composition, mixed-script handling, and bidi-aware
PDF text selection, with Hebrew paragraph roles and book defaults for Tzura.
See [the migration record](docs/MIGRATION-DESIGNCRAFT.md) and
[the Hebrew typesetting audit](docs/HEBREW-TYPESETTING-AUDIT.md).

**This is an integration baseline, not yet a finished Tzura release.** The source is
currently pinned as a submodule; it has not yet been converted into a self-contained
Tzura source tree. Final typographic wordmark and installer identity, native project workflows, holy-book
templates, offline dependency packaging, and a verified Windows release remain outstanding.

## Build baseline

Initialize the pinned upstream source:

```sh
git clone --recurse-submodules https://github.com/itzkovitzshlomo/CHOTAM-2.0.git
cd CHOTAM-2.0
git submodule update --init --recursive
```

The pinned Rust foundation requires Rust 1.95 or newer. Its desktop application can be
built from the submodule with:

```sh
cargo run --release --manifest-path third_party/designcraft/Cargo.toml -p designcraft
```

This command builds the internal `designcraft` Cargo target. The Windows packaging step
renames the distributed executable to `Tzura.exe`. Do not treat a successful compile as
proof that the full Tzura rebranding or Windows release acceptance checks are complete.

## Brand identity

The product name is **צורה (Tzura)**. The engineering repository and some internal crate identifiers still use the historical CHOTAM/DesignCraft names; these are not the product name. See [Tzura brand identity](docs/TZURA-BRAND-IDENTITY.md) for the identity rules and remaining asset work.

## Documentation

- [Product requirements](docs/PRODUCT_SPEC.md)
- [Migration record](docs/MIGRATION-DESIGNCRAFT.md)
- [Hebrew typesetting audit](docs/HEBREW-TYPESETTING-AUDIT.md)
- [Dependency and offline-readiness audit](docs/DESIGNCRAFT-DEPENDENCY-AUDIT.md)
- [Tzura brand identity](docs/TZURA-BRAND-IDENTITY.md)
- [CHOTAM rebranding inventory](docs/CHOTAM-REBRANDING-INVENTORY.md)
- [Implementation roadmap](docs/ROADMAP.md)
- [Original WPF UI platform decision (superseded)](docs/architecture/ADR-0001-ui-platform.md)
- [Rust platform decision](docs/architecture/ADR-0002-rust-platform.md)
