# Prototype 09 — Facing-page spread workspace

## Implemented

- The workspace now renders a two-page spread for the active page.
- Hebrew book binding order is respected: odd-numbered pages are placed on the right; the following even-numbered page is placed on the left.
- Each page has its own independent Canvas and visual surface.
- Existing text frames are loaded from the corresponding PageModel onto that page's Canvas.
- New text frames are added to the page whose Canvas is active.
- Text-frame movement and deletion resolve the owning page, rather than assuming that the active page owns every frame.
- Selecting a page in the page list opens its containing spread.
- Clicking a page canvas activates that page for editing and updates the active-page indicator.
- Zoom is applied to both page surfaces; Fit Page now fits the full spread.

## Validation status

- This is a first implementation of the spread workspace and per-page canvas ownership.
- GitHub Actions is the compile check; inspect the run associated with the latest commit before treating the implementation as build-verified.
- Visual and interaction validation in a running Windows session remains necessary, especially selecting, creating, moving, editing and deleting frames on both pages.

## Known limitations

- A final unpaired page is displayed on its correct side with the opposite side left blank.
- The spread currently uses a fixed center gap and fixed page margins; no drag-adjustable gutter or pasteboard controls.
- The horizontal and vertical rulers currently align to the active page, not both page origins simultaneously.
- Page thumbnails remain text list entries.
- Page view virtualization and large-document performance have not yet been implemented.
