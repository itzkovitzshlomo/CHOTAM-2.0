# צורה (Tzura) — Brand identity

## Product name

- Hebrew name: **צורה**
- Latin spelling: **Tzura**
- Product descriptor: **תוכנת עימוד ספרים**
- The product must never be presented to customers as DesignCraft or CHOTAM.
- CHOTAM and DesignCraft may remain in repository names, internal crate identifiers, and third-party provenance notes while the migration is in progress. Those are engineering identifiers, not the product brand.

## Brand position

צורה is a professional desktop publishing and typesetting application for Hebrew books and Judaica publishing. The identity should communicate precision, typographic craft, stability, and professional print production. It should feel like a serious Windows desktop publishing tool, not a generic design website or an AI toy.

## Visual direction

The visual system is proposed as a restrained, typography-led identity:

- Primary ink: deep blue-black `#172B3A`.
- Main surface: warm neutral white `#F6F4EF`.
- Accent: muted brass `#B58A4A`.
- Secondary text and structure: graphite `#30363B`.
- Avoid the upstream DesignCraft green and its rounded tile mark.
- Avoid decorative religious clip-art. The logo should be original and geometric.

## Logo concept

The mark should be built from a small number of clear shapes: an open book/page structure combined with a disciplined frame or baseline grid. It must remain legible at 16, 24, 32, and 256 pixels. The Hebrew wordmark **צורה** should be the primary lockup; the Latin spelling Tzura is secondary and used where a Latin name is required.

The mark and wordmark must be original artwork owned by the Tzura project. Do not reuse, trace, recolor, or adapt the DesignCraft/ArtCraft icon or wordmark.

## Application identity requirements

The following surfaces must all use the Tzura identity consistently:

1. Window title and About dialog.
2. Application mark in the title bar and Home/start surface.
3. Windows taskbar icon and executable icon.
4. PE version resources: ProductName, FileDescription, CompanyName, OriginalFilename, InternalName.
5. Packaged executable name, portable folder name, settings and recovery directory.
6. Installer name, publisher, shortcuts, registry identifiers, and file associations.
7. Update metadata, CLI version output, crash dialogs, logs shown to users, and support links.
8. Documentation and release artifacts.

## Current implementation status

Implemented in source:
- Stable application name and title identity: **צורה**.
- Stable OS application ID: `com.tzura.typesetter`.
- Windows ProductName, FileDescription and publisher metadata now identify Tzura.
- Packaged executable is named `Tzura.exe`; the underlying Cargo build target remains `designcraft.exe` for now.
- Stable `--version` output identifies צורה.
- Default settings paths and portable data folder have been moved to Tzura-owned locations.
- The in-app title-bar, native window/taskbar, and Windows executable icons use an original Tzura book/page symbol. The Windows resource icon is stored as `assets/app-icon/tzura.ico`; the native UI draws the same mark from source code.
- About dialog, start screen, project links and update-dialog titles use Tzura naming.
- Project and issue links target the Tzura repository, not the upstream DesignCraft repository.
- The application accent and selected-row colours use the ink-and-brass Tzura palette in the supported brightness modes.
- The update checker is configured against the Tzura repository and no longer checks upstream DesignCraft releases.
- The Windows MSI product/publisher, shortcut, executable payloads, application registration and default installation folder use Tzura naming.
- The portable Windows package is named `Tzura.exe` and `Tzura-cli.exe`; the internal Cargo build target names remain unchanged.
- The installer no longer registers IDML as an openable format while IDML import is disabled.
- The existing `.designcraft` document extension is retained for compatibility with current project files; it is not the product name.

Not yet complete or verified:
- The Windows MSI and portable package have not yet been built and exercised on a clean Windows machine; source-level changes are committed, but installer runtime and upgrade tests remain pending.
- Internal Cargo package/crate names and legacy environment-variable names remain for source/build compatibility. The customer-facing CLI output, packaged CLI filename, and rotating log filenames now use Tzura naming.
- The Tzura repository is currently private and has no published Tzura release feed; automatic update checks therefore cannot yet deliver updates. This is preferable to accidentally offering upstream DesignCraft releases.
- No full Windows rebuild or runtime verification has yet confirmed the new icon, title, PE metadata, app ID, profile paths, About screen, or updater isolation.
- No signed installer or public release has been produced.

## Acceptance checklist

- [x] Original Tzura icon mark created and integrated into title bar, taskbar, and executable.
- [ ] Final typographic wordmark artwork and brand lockup created for the About screen, installer, and marketing.
- [x] No upstream ArtCraft/DesignCraft visual mark is used by the Tzura application icon.
- [x] Windows PE metadata source and packaged executable filename identify Tzura; clean-build verification is pending.
- [ ] Settings, recovery, cache, and portable data use Tzura-owned paths.
- [x] Installer, shortcuts, primary registry entries and file associations use Tzura; legacy migration aliases and the `.designcraft` document extension are retained for compatibility.
- [ ] About, error dialogs, CLI output, and release documentation use Tzura.
- [ ] Required third-party notices and license texts remain intact, with factual source attribution only.
- [ ] Clean Windows build, launch, save/reopen, and upgrade/uninstall tests pass.
