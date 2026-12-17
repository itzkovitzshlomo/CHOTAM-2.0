# Prototype 07 — Hand tool and workspace panning

## Implemented

- The Hand tool now captures a drag gesture on the workspace scroll viewer.
- Dragging with the Hand tool changes the horizontal and vertical scroll offsets, allowing the page/pasteboard to be repositioned without changing document geometry.
- Panning is available at the current zoom level and uses the scroll viewer's actual offsets.

## Limitations

- This is scroll-based panning, not an infinite pasteboard or GPU-accelerated canvas.
- Pointer-centered zoom, fit-spread, calibrated rulers and facing-page spread rendering remain outstanding.
- Runtime testing is required for mouse capture behavior and for switching tools while a drag is in progress.

## Validation

The Windows CI build compiles the WPF project. Runtime acceptance should test drag panning at 25%, 100% and 200% zoom, at all scroll boundaries, and after switching between Hand and Text Frame tools.
