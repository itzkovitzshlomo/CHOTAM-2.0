# Prototype 01 — Desktop Workspace Shell

**Status:** Source files committed; build/runtime verification pending.

## Included

- WPF Windows desktop project targeting .NET 10.
- Visual Studio solution.
- Dark application frame inspired by professional desktop publishing software.
- Hebrew RTL menu labels.
- Contextual control strip and document tab.
- Left tool strip.
- Central pasteboard with a sample page.
- Right-side Pages, Layers, and Styles tabs.
- Status bar and basic panel/tool interactions.
- Windows GitHub Actions build workflow.

## Explicit limitations

This is a UI shell, not a functioning typesetter. The sample page is static. Tool buttons currently update the status message; they do not yet create or edit document objects. File open/save, PDF export, undo/redo, real page management, real docking, and the document model are not implemented.

## Build on Windows

Install the .NET 10 SDK, then run from the repository root:

```powershell
dotnet build .\\CHOTAM.sln
dotnet run --project .\\src\\Chotam.Desktop\\Chotam.Desktop.csproj
```

The source has not yet been compiled in this environment. The first local build and the Windows CI run are required validation steps. Resolve any compiler/XAML errors before adding the document engine.
