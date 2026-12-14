# AeroDesk user guide

## First launch

Open the Start Menu or desktop shortcut named AeroDesk. The first-run welcome card explains the basics. Add widgets from the left side of the manager. Closing the manager window hides it to the Windows notification area and leaves the widgets running. Double-click the AeroDesk tray icon to reopen the manager, or right-click it to pause/resume AeroDesk, show/hide the dock, or exit.

## Widgets

Available widgets: clock/date, calendar, notes, countdown, CPU/RAM, disk usage, battery, network, weather, GPU, photo frame and media controls.

Drag a widget by its header. Resize it from its lower-right grip. It snaps to a 24-pixel grid when the drag is released. Right-click the widget header for:
- Lock/unlock position and resizing.
- Click-through / enable interaction.
- Duplicate.
- Configure title, content/location, width, height and accent.
- Hide widget or close widget.

Use Show hidden widgets in the manager to restore hidden items. Widget positions, sizes, types and monitor identity are saved in %LOCALAPPDATA%\AeroDesk\settings.json.

Keyboard shortcuts (when the manager has focus): Ctrl+Alt+W adds a clock; Ctrl+Alt+C toggles click-through for all widgets. The system-tray icon is the reliable way to reopen the hidden manager.

## Weather

Choose Weather settings, enter a WeatherAPI.com API key and a location, then add a Weather widget. The widget refreshes at intervals; no weather data is requested until the widget is added.

## Wallpapers

Choose Set wallpaper, select an image, GIF or supported video file, and select the target display. Repeat for other displays to give each monitor its own wallpaper. Use Pause/resume wallpapers and Mute/unmute wallpapers in the manager. GIF/video animation is paused during detected fullscreen activity, on battery power and when reduced motion is enabled.

## Icons

- Create shortcut: choose a target app/file, choose an .ico, and save the .lnk.
- Change folder icon: choose an ordinary folder you own and an .ico. AeroDesk copies the icon into the folder and backs up the existing desktop.ini and folder attributes.
- Reset folder icon: restore the saved original icon configuration.
- Import icon pack: import a ZIP of .ico files. Apply its individual icons using the shortcut/folder controls.

Avoid protected Windows/system folders. Windows may deny changes to special folders.

## Dock

Enable or hide the dock from the manager. Right-click the dock to pin an .exe or .lnk. Click a dock item to launch it.

## Themes, backup and restore

Use Light/dark to switch widget appearance. Right-click a widget and choose Configure to set its accent color and size. Export Theme creates a .aerotheme archive containing settings and local wallpaper files; Import Theme restores it. Backup Settings creates a JSON settings backup; Restore Backup loads it.

## Safe widget packages

A custom widget can be configured in the editor and exported from its right-click menu. A package contains one widget.json file with a name, description, text and accent. Importing accepts only that manifest—no custom scripts, assemblies or executables are run.

## Start, pause and exit

Use Start with Windows: toggle to add/remove AeroDesk from the current user's startup registry key. Pause/resume AeroDesk hides widgets and the dock and stops animated wallpapers without deleting the layout. Exit AeroDesk shuts down the app.

## Diagnostics

Choose Open diagnostic log to view the local log in Notepad. Logs are stored under %LOCALAPPDATA%\AeroDesk\Logs. They are not uploaded.

## Uninstall

Use Windows Settings → Apps → Installed apps → AeroDesk → Uninstall, or the Start Menu uninstaller. The uninstaller asks AeroDesk to restore folder icons changed by the app and remove its startup entry, then removes its local settings folder. If Windows denies access to a folder, see AeroDesk-uninstall-restore-errors.txt in %LOCALAPPDATA% and manually restore that folder's icon.
