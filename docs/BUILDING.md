# Build and package AeroDesk

## Requirements

- Windows 10 (2004+) or Windows 11, x64.
- .NET 8 SDK for building and .NET 8 Desktop Runtime for running the framework-dependent release.
- Inno Setup 6 for local installer creation (the GitHub Actions workflow installs it with Chocolatey).

Visual Studio is optional. All commands below work from PowerShell.

## Local build and tests

From the repository root:

    dotnet restore tests/AeroDesk.Tests/AeroDesk.Tests.csproj
    dotnet build src/AeroDesk/AeroDesk.csproj -c Release
    dotnet test tests/AeroDesk.Tests/AeroDesk.Tests.csproj -c Release
    dotnet publish src/AeroDesk/AeroDesk.csproj -c Release -r win-x64 --self-contained false -o publish

To build an installer locally after installing Inno Setup:

    New-Item -ItemType Directory -Force artifacts | Out-Null
    & "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" installer/AeroDesk.iss

## GitHub Actions installer

The workflow .github/workflows/windows-build.yml runs on pushes to main or aerodesk-stage1, and on manual dispatch. It:

1. Restores packages and builds Release.
2. Runs the settings, theme archive and safe widget package tests.
3. Publishes framework-dependent win-x64.
4. Builds the Inno Setup installer.
5. Installs it silently on a clean runner directory.
6. Measures the installed application folder and fails the workflow if that directory is over 150,000,000 bytes.
7. Uploads the installer as AeroDesk-Windows-x64-Installer.

Download the installer from GitHub → repository → Actions → Windows build and installer → latest successful run → Artifacts. The artifact is a compressed download; it is not the installed application folder measurement.

## Uninstall behavior

The Inno Setup uninstaller first launches AeroDesk with --uninstall-cleanup. That code attempts to restore folder icons changed through AeroDesk and removes the per-user startup entry. The uninstaller then removes %LOCALAPPDATA%\AeroDesk. A text report is written to %LOCALAPPDATA%\AeroDesk-uninstall-restore-errors.txt if a folder could not be restored. Do not delete that report until the problem is resolved.

## Deployment trade-off

The published app is framework-dependent rather than self-contained. This keeps AeroDesk's own installed files small, but the .NET 8 Desktop Runtime must already be present. The installer does not silently download or install a runtime.

## Manual QA checklist

- Windows 10 and 11 clean install/uninstall.
- WorkerW attachment, Explorer restart and fallback window behavior.
- One and multiple displays, including moving/resizing widgets across monitors.
- 100%, 150% and 200% DPI scaling; portrait orientation and negative monitor coordinates.
- Click-through toggling, lock, duplicate, hide/show, pause/resume and restart persistence.
- Still/GIF/video wallpaper, user pause/mute, fullscreen pause and battery pause.
- Folder icon backup/reset, including a folder that already had a desktop.ini.
- High-contrast mode, reduced motion and keyboard navigation.
- Task Manager CPU/GPU/RAM measurement with several widgets and a 4K video wallpaper.
- Full uninstall and validation that the user's folder icons and startup entry are restored.
