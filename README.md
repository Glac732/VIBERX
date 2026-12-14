# AeroDesk

A native Windows desktop customization app built with C# and WPF on .NET 8. It is not an Electron or browser dashboard.

## What is implemented

- **Desktop widgets:** clock/date, calendar, editable notes, countdown, CPU and system RAM, process memory, battery, network throughput, WeatherAPI.com weather, GPU Engine utilization (when the driver publishes counters), and media-key controls.
- **Desktop integration:** borderless widget windows attempt to attach to Explorer's WorkerW desktop surface so they sit behind desktop icons. If the desktop host cannot be found, AeroDesk keeps widgets as ordinary windows rather than refusing to launch.
- **Widget interaction:** drag, resize, 24-pixel grid snapping, per-widget lock, duplicate, hide/show, right-click editor, opacity/accent styling, click-through, layout save/restore, and per-monitor placement data.
- **Wallpapers:** still images, animated GIFs and video files (MP4/WMV/AVI/MOV), with a separate selection for each detected display. Video/GIF can be paused or resumed, muted or unmuted, and are automatically paused while a full-screen app is detected, on battery power, or in reduced-motion mode.
- **Icons:** create .lnk shortcuts with a selected .ico, import .ico packs, apply an icon to a selected ordinary folder, and reset it. Original desktop.ini files and folder attributes are tracked for restore.
- **Dock:** a lightweight bottom-screen launcher where users can pin .exe or .lnk applications.
- **Widget extensibility:** import/export ZIP packages containing only widget.json. The format is declarative text and accent data; HTML, scripts, assemblies and executables are rejected and never executed.
- **Themes and backup:** dark/light widget themes, per-widget accent color, import/export of theme archives including wallpaper assets, and JSON settings backups.
- **Settings and accessibility:** opt-in start-with-Windows, notification-area icon with reopen/pause/dock/exit actions, global pause/resume, reduced-motion mode, high-contrast widget/manager colors, first-run guide, per-monitor DPI manifest, and keyboard shortcuts.
- **Diagnostics and privacy:** local crash log under %LOCALAPPDATA%\AeroDesk\Logs; no telemetry, analytics or advertising. Weather network access occurs only when a weather widget is used and the user supplies an API key.

## Build

Requires Windows 10/11 x64 and the .NET 8 Desktop Runtime. Visual Studio is not required to install or use the released app.

    dotnet restore tests/AeroDesk.Tests/AeroDesk.Tests.csproj
    dotnet build src/AeroDesk/AeroDesk.csproj -c Release
    dotnet test tests/AeroDesk.Tests/AeroDesk.Tests.csproj -c Release

The GitHub Actions workflow publishes framework-dependent win-x64 output, creates an Inno Setup installer, silently installs it on the Windows runner, measures the installed app directory and fails if that directory exceeds 150,000,000 bytes.

## Known limitations to verify/extend

- WorkerW is an Explorer implementation detail, not a stable public desktop-widget API. AeroDesk includes a fallback and may need its widgets reopened after Explorer restarts.
- GPU telemetry depends on the display driver publishing Windows GPU Engine performance counters. The widget explicitly reports unavailable rather than inventing a number.
- Media control buttons send standard Windows media keys. Current-track title/artwork metadata via the Windows media-session API is not included yet.
- The dock currently provides pin-and-launch behavior; drag-drop pinning, icon magnification and groups are not included.
- Safe widget packages intentionally do not run custom code or HTML/JavaScript. The editor exposes title, content, dimensions and accent only.
- High-contrast behavior and DPI support are implemented in app UI/manifest; they still require manual validation on real systems with multiple displays, 100/150/200% scaling, keyboard-only navigation and Windows high-contrast mode.
- Performance profiling, long-duration stress testing and Windows 10/11 virtual-machine install/uninstall verification remain manual QA items. GitHub CI is not a substitute for testing the app on your own display and hardware.
- Framework-dependent install requires the .NET 8 Desktop Runtime on the target PC. This is what keeps the shipped app footprint small.

See docs/BUILDING.md and docs/USER_GUIDE.md.
