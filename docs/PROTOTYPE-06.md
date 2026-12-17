# Prototype 06 — Facing-page margin parity

## Implemented

- Added a document-level facing-pages option in Document Setup.
- With the option enabled, odd-numbered pages are treated as right-hand pages and even-numbered pages as left-hand pages.
- Inner and outer margin guides swap sides on even pages; top and bottom margins remain unchanged.
- The setting is persisted in CHOTAM file format version 3.
- The loader remains compatible with format versions 1 and 2; older documents default to facing pages disabled.

## Limitations

- This milestone mirrors the margin guides only. The workspace still displays one page at a time; a two-page spread/pasteboard view is not implemented.
- Page 1 is treated as a right-hand page, which is the expected convention for Hebrew book layouts. There is no separate first-page/cover-page override yet.
- Text frames are not automatically moved when facing-page mode is toggled.
- The feature needs runtime checks with odd/even pages and save/reopen cycles on Windows.

## Validation

GitHub Actions is used for compilation. Runtime acceptance must verify the left/right margin switch between pages 1 and 2 and persistence of the setting in format v3.
