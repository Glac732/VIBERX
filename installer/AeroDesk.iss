#define AppName "AeroDesk"
#define AppVersion "0.1.0"
[Setup]
AppId={{C5FBC1C8-8D0C-4E10-8B77-4F7DA1E5C911}
AppName={#AppName}
AppVersion={#AppVersion}
DefaultDirName={autopf}\AeroDesk
DefaultGroupName=AeroDesk
OutputDir=..\artifacts
OutputBaseFilename=AeroDesk-Setup-{#AppVersion}
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\AeroDesk"; Filename: "{app}\AeroDesk.exe"
Name: "{autodesktop}\AeroDesk"; Filename: "{app}\AeroDesk.exe"; Tasks: desktopicon
[Tasks]
Name: "desktopicon"; Description: "Create desktop shortcut"; GroupDescription: "Additional shortcuts:"

[UninstallRun]
Filename: "{app}\AeroDesk.exe"; Parameters: "--uninstall-cleanup"; Flags: runhidden waituntilterminated; RunOnceId: "AeroDeskFolderIconRestore"

[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\AeroDesk"
