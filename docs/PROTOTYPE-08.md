# Prototype 08 — Calibrated horizontal and vertical rulers

## Implemented

- Replaced the static horizontal ruler placeholder with a WPF Canvas.
- Added a vertical ruler lane beside the workspace viewport.
- Both rulers calculate millimeter positions from the active document's physical page dimensions (WPF DIPs converted at 96 DIPs per inch).
- Major marks and numeric labels appear at 10 mm intervals; intermediate marks appear at 5 mm and 1 mm intervals.
- Ruler positions are derived from the page's current visual position relative to the ScrollViewer, so zoom and scrolling are reflected.
- Redraws are requested after zoom changes, viewport resizing, page selection, and ScrollViewer scrolling.

## Validation status

- GitHub Actions build is the compile check for the committed implementation.
- The rulers have not yet been visually validated in a running Windows desktop session.
- Alignment should be checked at 25%, 100%, and 200% zoom, with horizontal and vertical scrolling, different page sizes, and Windows display scaling.

## Limitations

- Rulers currently show millimeters only.
- No origin-zero customization, unit switching, ruler guides, or drag-out guides.
- The current canvas remains a single-page view; facing-page spread rendering is not implemented.
- Ruler calibration depends on the current WPF visual transform and must be verified at runtime before being treated as print-production accurate.
