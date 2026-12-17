# Prototype 02 — Interactive Text Frames

**Status:** Implemented in source; latest Windows CI validation pending.

## Added behavior

- The page canvas overlays the sample page.
- The Text and Text Frame tools activate a crosshair cursor.
- Dragging on the page creates a text frame.
- A created frame is an editable WPF text box with right-to-left direction and right alignment.
- The Selection tool makes existing frames read-only so they can be selected and dragged.
- The Delete key removes the selected frame.
- Keyboard shortcuts: V selects the Selection tool; T activates the Text Frame tool.
- Frame geometry and text are recorded in the initial in-memory document model.
- Add Page creates a page object and updates the page counter.

## Current limitations

- The page view still displays one physical page; additional pages exist only in the in-memory model.
- Frames do not yet thread text, support paragraph/character styles, or persist to disk.
- The sample text remains a visual placeholder.
- Undo/redo, file open/save, and PDF export are not implemented.
- The right-side panels are tabbed placeholders, not draggable docking panels.

## Validation

A Windows GitHub Actions build is running for the current implementation. Treat this prototype as build-verified only after the latest workflow run succeeds.
