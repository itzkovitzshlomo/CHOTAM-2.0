# CHOTAM rebranding inventory — DesignCraft baseline

Audit target: `storytold/designcraft` commit
`6c5727d6499fdd4fd81f3db07cb0da038f302c87`.

Purpose: record the known identity surfaces that must be adapted before distributing
a CHOTAM build. This is an inventory, not a claim that rebranding has been performed.

## Legal boundary

The upstream MIT OR Apache-2.0 license does not grant rights to ArtCraft trademarks.
The upstream `docs/brand/LICENSE-brand.txt` explicitly requires forks and modified
versions to remove ArtCraft marks (or replace them with their own), and forbids using
ArtCraft marks or name in the name, logo, icon, app-store listing, advertising, or
marketing of another product. Plain-text attribution that CHOTAM is based on DesignCraft
by the ArtCraft team is allowed.

Keep the source licenses, NOTICE, and applicable per-asset attributions. Do not copy
the upstream ArtCraft logo, wordmark, or brand mark into CHOTAM. CHOTAM's own name,
icon, logo, colors, and product copy must be original.

## Known identity surfaces

| Area | Upstream location / identifier | Required CHOTAM treatment |
|---|---|---|
| Cargo application package | `apps/designcraft/Cargo.toml`, package `designcraft`, default run `designcraft` | Rename app package/binary to `chotam` only after the first reproducible baseline build; update all packaging references together. |
| Windows executable resources | `apps/designcraft/build.rs` | Replace ProductName, FileDescription, CompanyName, OriginalFilename, InternalName, copyright metadata and icon with CHOTAM-owned values. |
| Windows installer | `packaging/windows/designcraft.wxs`, `packaging/windows/install-policy.wxi`, related packaging scripts | Replace MSI product identity, executable names, publisher, install directories, registry keys, file associations, shortcuts, upgrade codes and displayed strings. Keep CHOTAM install paths distinct from DesignCraft. |
| App icon | `assets/app-icon/tzura.ico` and source-generated title-bar/taskbar mark | Original Tzura icon is now integrated into the app bar, native window/taskbar and Windows executable resource. Keep the old upstream icon files only as third-party source assets; do not ship them as Tzura artwork. |
| In-app application mark | `crates/ui-egui/src/chrome/app_bar.rs` | Replace the app mark with original CHOTAM artwork; check accessible name and title-bar behavior. |
| Window identity and saved geometry | `apps/designcraft/src/window.rs` | Inspect title, persistence keys, and platform-specific window identity; move settings to CHOTAM-owned paths without losing isolation guarantees. |
| Config and recovery paths | `DESIGNCRAFT_CONFIG_DIR`, documented in `docs/control-protocol.md`; profile and launch code under `apps/designcraft/src/` | Introduce CHOTAM-specific environment/config identifiers and directories. Preserve explicit-root and path-sandbox protections; do not accidentally read or overwrite DesignCraft user data. |
| Control and automation protocol | `DESIGNCRAFT_CONTROL_PORT`, `DESIGNCRAFT_CONFIG_DIR`, CLI names and docs | Decide which protocol concepts remain compatible and give CHOTAM its own command name and environment namespace. Update tests and documentation atomically. |
| File formats and associations | `packaging/windows/designcraft.wxs`, `.designcraft` ProgID, IDML association | Define a CHOTAM native extension and ProgID; retain IDML import/export support without claiming ownership of the IDML format. |
| Website and support metadata | upstream AppStream metadata and packaging resources | Replace homepage, support, bug tracker, publisher, and community links with CHOTAM-owned destinations only when those destinations exist. |
| User-facing translations | `crates/ui-egui/src/i18n.rs` and translation catalogs | Add a real Hebrew translation catalog and validate RTL UI layout; the upstream RTL direction helper is not a Hebrew translation. |

## Rebranding sequence

1. Build and test the pinned upstream baseline before changing identity.
2. Create CHOTAM-owned icon artwork and app metadata.
3. Change app package/executable identity and native window title.
4. Change config, cache, recovery, and profile roots to CHOTAM-owned paths.
5. Change Windows installer, registry, shortcuts, file associations, and publisher data.
6. Add Hebrew UI translation and test RTL panel/menu/control behavior.
7. Search the complete distributed file set for ArtCraft/DesignCraft names, URLs,
   logos, icons, app IDs, install paths, and environment variables.
8. Keep a separate plain-text third-party acknowledgements section identifying the
   upstream source and license, without suggesting endorsement.

## Safety and acceptance checks

- A CHOTAM installation must not overwrite, uninstall, or share configuration with a
  separately installed DesignCraft application.
- No ArtCraft mark or product identity appears in the CHOTAM executable, installer,
  UI, icon, website, or marketing.
- Upstream attribution, license texts, NOTICE entries, and retained asset attributions
  remain present.
- The executable's Windows ProductName, FileDescription, CompanyName, and OriginalFilename
  identify CHOTAM correctly.
- File associations open CHOTAM only for CHOTAM-owned formats and explicitly supported
  interchange formats.
- Hebrew UI translation is real localized content, not merely right-to-left text direction.
- All identity and path changes have automated tests or packaging checks.

## Status — superseded by Tzura brand implementation

The product name is now **צורה (Tzura)**. Initial source changes have been committed:

- Stable app name and internal title bar now display צורה.
- Stable OS app ID is `com.tzura.typesetter`.
- Windows PE ProductName, FileDescription, CompanyName, OriginalFilename and InternalName identify Tzura.
- The packaged executable is named `Tzura.exe` (the Cargo build target remains `designcraft.exe`).
- Stable version output identifies צורה.
- Default settings paths and portable data folder use Tzura names.
- The Windows build workflow and release folder use Tzura naming.

The title-bar, native window/taskbar and executable icon have been replaced with an
original Tzura book/page mark. The WiX installer, some environment variables, internal
crate/CLI/log identifiers, and source comments also remain to be rebranded. No clean
Windows build or runtime test has yet verified these identity changes. See
[`TZURA-BRAND-IDENTITY.md`](TZURA-BRAND-IDENTITY.md) for the current acceptance checklist.
