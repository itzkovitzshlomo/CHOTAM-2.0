# Prototype 03 — Multi-page workspace

## Included

- A page list generated from the document model instead of hard-coded page thumbnails.
- Selecting a page switches the workspace to that page's text frames.
- Adding a page creates a real PageModel and selects it.
- Text frames are added to and removed from the currently active page, not always page one.
- Opening a document refreshes the page list and displays its first page; each page's text-frame records remain in the document model.
- The static sample heading and sample paragraph were removed from the editable page surface so the canvas is not covered by demonstration text.

## Current limitations

- The page list is a functional list, not yet a thumbnail renderer.
- The workspace displays one page at a time; facing-page spreads and multi-page continuous view are not implemented.
- Page size is currently fixed by the workspace shell. Document-specific dimensions, margins, columns, bleed, and rulers still need to be connected to the model.
- Text frames are independent editable boxes. There is no threaded text flow or automatic pagination yet.
- Unsaved-change prompts, autosave, undo/redo, and document tabs are not yet implemented as full document workflows.

## Validation

The WPF application has previously passed the Windows build workflow. The page-selection changes are being checked by the current Windows CI runs; successful compilation does not replace interactive runtime testing on a Windows desktop.
