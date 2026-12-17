# Prototype 10 — Spread-aware horizontal ruler and blank facing page

## Implemented

- The horizontal millimeter ruler now draws across both visible page surfaces in the active spread.
- Each page has its own millimeter tick sequence, so measurements restart at that page's left edge.
- The ruler skips the center gutter instead of drawing measurement ticks through the gap.
- When the final spread has an odd-numbered right-hand page without a following even page, a blank paper surface is shown on the left. This is a visual placeholder only; it does not create or save a phantom document page.
- The ruler redraws through the existing zoom, scroll, resize and page-selection refresh path.

## Validation status

- Source changes are committed.
- Windows CI must pass for the latest commit.
- Actual ruler alignment, blank-page spacing and behavior under Windows display scaling still require interactive validation on Windows.

## Remaining limitations

- The horizontal ruler restarts its labels on each page; a configurable spread-wide origin is not implemented.
- The vertical ruler still follows the active page.
- Dragging ruler guides onto the page, custom ruler origins, unit switching and spread-level guides are not implemented.
