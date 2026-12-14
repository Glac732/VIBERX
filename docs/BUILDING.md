# Building AeroDesk

AeroDesk is a Windows WPF application. Build and test it on Windows with the .NET 8 SDK; Linux cannot compile or run WPF.

## Local build (Windows)

```powershell
dotnet restore src/AeroDesk/AeroDesk.csproj
dotnet build src/AeroDesk/AeroDesk.csproj -c Release
```

The app is currently framework-dependent and requires the **.NET 8 Desktop Runtime** on the target PC. The Windows Actions workflow publishes win-x64, packages it with Inno Setup, installs it on the runner, measures the installed program directory, fails above 150,000,000 bytes, and uploads the installer artifact.

## CI artifact

Open GitHub Actions → Windows build and installer → latest successful run → Artifacts → AeroDesk-Windows-x64-Installer.

The installer is not available until a Windows workflow run succeeds. This Linux-side authoring step does not claim a compiled or tested EXE.
