# AeroDesk

A lightweight Windows desktop widget workspace built with WPF on .NET 8.

## Stage 1
- Clock/date widget
- CPU and memory monitor
- Draggable, resizable widget windows
- Light/dark themes and opacity setting
- Persistent widget positions and preferences
- Custom `.ico` shortcut helper (creates a shortcut for a selected target)
- Windows CI: restore, build, test, Inno Setup installer, install-size gate, artifact upload

## Build
Requires Windows and the .NET 8 SDK (WPF is Windows-only).

```powershell
dotnet restore AeroDesk.sln
dotnet build AeroDesk.sln -c Release
dotnet test AeroDesk.sln -c Release
```

The GitHub Actions workflow builds and packages the installer on `windows-latest`. The installer is not considered delivered until that workflow succeeds and uploads its artifact.
