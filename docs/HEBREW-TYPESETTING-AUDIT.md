# Hebrew typesetting audit — DesignCraft baseline

Audit target: `storytold/designcraft` commit
`6c5727d6499fdd4fd81f3db07cb0da038f302c87`.

This is a source/documentation audit, not a CHOTAM build or a visual proof on a production
holy-book document. Findings below distinguish implemented upstream behavior from
remaining verification work.

## Confirmed Hebrew-aware behavior

1. **Paragraph direction and bidi.** The main composer supports RTL, Arabic and bidi.
   The resolved `ParaProps` defaults in `crates/doc/src/attrs/para_attrs.rs` set
   `world_ready = true`, but paragraph `direction` defaults to `LeftToRight`; these are
   separate settings. In addition, the typography-parity document reports that an IDML
   paragraph with no Composer setting (including `[No paragraph style]`) imports with
   World-Ready off. Thus the model's fresh-paragraph default does not guarantee correct
   direction or correct behavior after IDML import. CHOTAM Hebrew templates must set
   `direction = RightToLeft`, explicitly preserve World-Ready composition, and test
   import/export round trips instead of relying on defaults.
   The composition and font layers retain logical text and resolve visual line ordering
   rather than destructively reversing Hebrew strings.
2. **Mixed Hebrew/Latin text.** The Arabic/RTL typography documentation explicitly
   lists separate Hebrew/Arabic script runs, resolved shaping direction, language
   tags, OpenType shaping, style-boundary context, and font fallback behavior for
   combining marks and join controls. It also describes paragraph-level bidi and
   per-line UAX #9 ordering. These are substantial foundations, but CHOTAM still
   needs Hebrew-specific regression tests and visual proofing with its chosen fonts.
3. **Hebrew interface localization.** The source contains a built-in Hebrew catalog at
   `crates/ui-egui/src/i18n/he.rs`; `crates/ui-egui/src/i18n.rs` registers `he` in
   `LANGUAGES` and treats Hebrew as an RTL interface language. The catalog is substantial
   and hand-authored, but its own module documentation says untranslated strings remain
   English. Therefore the earlier conclusion that no Hebrew catalog exists was incorrect.
   What remains unverified is translation coverage, terminology quality, RTL layout of
   every menu/panel/dialog, and whether all visible strings pass through the catalog.
   CHOTAM should audit missing keys and validate the Hebrew UI in a running Windows build
   before deciding which catalog work is still necessary.
4. **PDF text selection.** A PDF test specifically models logical order differing
   from visual order, with Hebrew text and digits, and checks that selection geometry
   does not incorrectly include intervening unselected text.
5. **Vowel-point-related behavior exists.** The upstream roadmap records a fix for
   Hebrew drop caps with vowel points, including the effect of a point extending
   below the drop cap. The RTL typography documentation also describes mark anchors
   and font fallback keeping combining marks with their base face. This is evidence
   of implemented diacritic handling, but not proof of every niqqud/ta'amim edge case
   in long-form Hebrew composition.

## Known limitations to carry into CHOTAM

- The typography parity table rates World-Ready composition as partially matching,
  not fully equivalent to InDesign. In particular, imported paragraphs without an
  explicit Composer setting default to non-World-Ready behavior. List numbering and
  other compatibility details also have documented gaps.
- **Story-level RTL column progression is implemented.** The composer reverses
  the physical column sequence for horizontal stories whose `Story.direction` is
  `RightToLeft` (`frame_columns_and_text` in `crates/compose/src/lib.rs`), and the
  regression test `arabic_story_direction_flows_right_column_first` verifies that the
  right column is filled first. The CHOTAM 17 × 24 cm Hebrew-book preset sets its
  primary story to RTL. This direction is deliberately independent of paragraph bidi:
  a new standalone story defaults to LTR until its Story Column Direction is changed.
  The Story panel now exposes that control when selected text contains Hebrew/Arabic,
  even if the current story direction is still LTR and the interface is English.
  The older upstream issue #100 therefore overstates the remaining multi-column gap;
  its RTL list-bullet defect remains a separate open problem. RTL table placement has
  its own logical-index/geometry regression test, but still needs visual/PDF proofing.
- A Hebrew UI catalog and RTL interface-language flag exist in source. This does not
  establish complete translation coverage or correct RTL geometry across every UI surface;
  untranslated strings are explicitly allowed to fall back to English.
- The RTL/Arabic typography documentation describes advanced shaping and direction
  behavior, but some vendor-specific justification/diacritic presets and edge cases
  remain outside full parity.
- The source audit did not establish that every Hebrew niqqud and ta'amim combination
  is correct across font fallback, line breaking, justification, drop caps, PDF export,
  and IDML round trips.
- It did not establish that CHOTAM's required book layouts (for example, central
  source text with side commentaries, paired bottom commentaries, or long commentary
  flowing across columns) already exist. Those are CHOTAM product features to build
  and test, not capabilities to infer from generic RTL support.

## Document preflight — source-confirmed, not yet production-verified

The pinned DesignCraft engine already contains a document preflight command in
`crates/engine/src/cmd/preflight.rs` (`preflight.run`). It is not necessary to
reimplement a second generic preflight engine for CHOTAM. The source checks, among
other things:

- Overset text and stories without a text frame.
- Missing fonts, missing glyphs, and unsupported typography settings.
- Missing or modified linked graphics and low effective image resolution.
- Empty text frames, RGB swatches in print documents, and white/[Paper] overprint.
- Hyphenation requested for a language without patterns, and ruby/kenten that some
  export formats do not preserve.
- Optional total-ink-limit checking.

The command returns structured issues with severity, kind, message, item, and page.
This confirms an engine capability in source; it does **not** prove that the Preflight
panel is complete, that every diagnostic is exposed clearly in the CHOTAM UI, or that
the checks are correct for Hebrew book production.

A focused `designcraft-engine` preflight test command has now been added to the CHOTAM
Windows CI workflow. The next acceptance work is to run those tests, add Hebrew-specific
fixtures for missing Hebrew glyphs/niqqud and overset stories, and manually verify that
each issue can be located and corrected in the Windows interface.

## Required CHOTAM regression suite

Create source-controlled fixtures and behavioral tests for:

- Hebrew unvocalized prose, Hebrew with niqqud, and Hebrew with ta'amim.
- Mixed Hebrew/Latin words, numerals, punctuation, parentheses, quotation marks,
  abbreviations, and direction-control characters.
- Combining marks at line boundaries, after font fallback, with character styles,
  and in justified paragraphs.
- Paragraph direction, story/column direction, tables, and multi-column RTL flow.
- Search, copy/paste, caret movement, selection, and PDF text extraction/selection
  without changing the logical Unicode text.
- Page breaks, running headers, folios, footnotes/endnotes, and long multi-page books.
- The CHOTAM-specific source/commentary and commentary-wrap page structures.

Every fixture should record expected logical text separately from expected visual
placement. Use permissively licensed fonts with documented provenance; do not bundle
fonts merely because they happen to be installed on a developer machine.

## Source references

- `docs/typography-parity.md` — World-Ready composer and Arabic/Hebrew parity row.
- `docs/arabic-typography.md` — mixed Hebrew/Arabic runs, bidi, shaping, and known
  advanced-typography limitations.
- `crates/fonts/src/lib.rs` — RTL character detection and shaping.
- `crates/compose/src/shape.rs` — shaped glyph and bidi range data.
- `crates/ui-egui/src/i18n.rs` and `crates/ui-egui/src/i18n/he.rs` — registered Hebrew
  interface language and its hand-authored translation catalog.
- `crates/ui-egui/src/rtl.rs` — RTL interface text behavior and tests.
- `crates/pdf/src/links.rs` — bidi-aware Hebrew selection geometry test.
- `crates/engine/src/cmd/text/story.rs` — Hebrew-aware direction reporting test.
- `ROADMAP.md` — Hebrew drop-cap vowel-point fix.

## Audit conclusion

DesignCraft has genuine Hebrew-aware RTL typography support; it is not merely a UI
translation claim. It includes script-run shaping, bidi ordering, combining-mark
handling, RTL story flow, and PDF selection behavior. It is a credible foundation for
CHOTAM's Hebrew text engine.

Four qualifications are especially important: the correct World-Ready composer and
paragraph direction must be applied to Hebrew text (they are not guaranteed by a
default imported paragraph); story-level RTL column progression requires the Story
Column Direction to be RTL and is independent of paragraph bidi, while the RTL list
bullet defect remains open; a substantial Hebrew UI catalog exists but its coverage
and visual completeness have not yet been measured; and generic RTL support is not
equivalent to complete professional typesetting for Hebrew holy books. CHOTAM must
verify niqqud/ta'amim with its fonts and implement its specific book compositions
before declaring production readiness.
