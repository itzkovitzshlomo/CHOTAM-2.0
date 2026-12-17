# Prototype 04 — Physical document setup

## Implemented

- Added a document setup dialog with page width and height in centimetres.
- Added top, bottom, inside and outside margin fields.
- Added one to eight columns and a column gutter field.
- The workspace page surface and canvas resize to the document dimensions.
- Margin guides and column separators are drawn from the document settings.
- Layout values are stored in WPF device-independent units (96 units per inch) and serialized in CHOTAM format version 2.
- The loader continues to accept format version 1 files and supplies default margin and column settings for them.
- Layout validation rejects non-finite values, invalid dimensions, and margins/gutters that leave no usable text area.

## Important limitations

- The inside/outside margins are currently drawn on the same sides for every page. Facing-page parity and mirrored margins are not implemented yet.
- Column guides are visual guides only. Text frames are not automatically flowed into columns.
- Existing text frames are not automatically repositioned or resized when page dimensions change.
- There is no bleed, slug, baseline grid, master-page system, or print preflight yet.
- The application still needs runtime validation on a Windows desktop. GitHub Actions confirms compilation, not interactive behavior or print accuracy.

## Validation

The GitHub Actions Windows build is the compilation gate for this prototype. Runtime checks still need to cover opening old v1 files, saving/reopening v2 files, resizing the page, and verifying the guides at several page sizes.
