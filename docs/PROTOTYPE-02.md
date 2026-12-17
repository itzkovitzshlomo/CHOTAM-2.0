# Prototype 02 — Native document persistence

## Included

- Versioned CHOTAM document format (JSON payload, UTF-8).
- Save and Save As through the Windows file dialogs.
- Open existing CHOTAM documents.
- Persist document identity, name, page dimensions, page records, text-frame geometry, and text content.
- Rebuild the first page's text-frame controls when a document is opened.
- Basic input validation for file signature, format version, page dimensions, and empty documents.
- Save writes to a temporary file and then replaces the destination to reduce the chance of leaving a partially written document.

## Current limitations

- This is an early versioned file format, not yet a frozen compatibility contract.
- Only the first page is currently rendered in the workspace. Other page records are retained in the document model and file.
- Text frames are stored as plain text and rectangular geometry. Paragraph/character styles, linked text flow, master pages, assets, and typography settings are not yet serialized.
- The UI currently exposes only the initial page's text frames.
- No autosave, recovery journal, or migration framework exists yet.

## Validation

The Windows GitHub Actions workflow compiles the WPF application. Runtime testing of open/save behavior still needs to be performed on a Windows desktop, including round-trip tests with Hebrew text, line breaks, and multiple frames.
