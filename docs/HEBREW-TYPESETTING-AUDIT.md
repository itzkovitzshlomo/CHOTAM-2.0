# Hebrew typesetting audit — DesignCraft baseline

Audit target: `storytold/designcraft` commit
`6c5727d6499fdd4fd81f3db07cb0da038f302c87`.

This is a source/documentation audit, not a CHOTAM build or a visual proof on a production
holy-book document. Findings below distinguish implemented upstream behavior from
remaining verification work.

## Confirmed Hebrew-aware behavior

1. **Paragraph direction and bidi.** The typography parity documentation explicitly
   describes RTL, Arabic and bidi support in the main composer. The composition and
   font layers retain logical text and resolve visual line ordering rather than
   destructively reversing Hebrew strings.
2. **Mixed Hebrew/Latin text.** The Arabic/RTL typography documentation explicitly
   lists separate Hebrew/Arabic script runs, resolved shaping direction, language
   tags, and OpenType shaping behavior. The engine includes Hebrew-aware RTL
   detection and tests that distinguish Hebrew letters from direction-control marks.
3. **Interface direction.** The UI includes Hebrew localization and RTL-aware
   controls. A test verifies that Hebrew interface labels are selectable and
   translated.
4. **PDF text selection.** A PDF test specifically models logical order differing
   from visual order, with Hebrew text and digits, and checks that selection geometry
   does not incorrectly include intervening unselected text.
5. **Vowel-point-related behavior exists.** The upstream roadmap records a fix for
   Hebrew drop caps with vowel points, including the effect of a point extending
   below the drop cap. This is evidence of attention to Hebrew combining marks, but
   is not by itself proof of every niqqud/trope edge case in long-form composition.

## Known limitations to carry into CHOTAM

- The upstream typography parity table marks Arabic/Hebrew support as present but
  notes remaining limitations, including list bullets and multi-column RTL.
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
- `crates/ui-egui/src/rtl.rs` — RTL interface text behavior and tests.
- `crates/pdf/src/links.rs` — bidi-aware Hebrew selection geometry test.
- `crates/engine/src/cmd/text/story.rs` — Hebrew-aware direction reporting test.
- `ROADMAP.md` — Hebrew drop-cap vowel-point fix.

## Audit conclusion

DesignCraft has genuine Hebrew-aware RTL typography support; it is not merely a UI
translation claim. It is a credible foundation for CHOTAM's Hebrew text engine.
However, generic RTL support is not equivalent to complete professional typesetting
for Hebrew holy books. CHOTAM must preserve upstream behavior and close the specific
multi-column, niqqud/ta'amim, and book-layout verification gaps before declaring
production readiness.
