@echo off
cd /d "%~dp0"
where msbuild >nul 2>&1
if errorlevel 1 (
  echo Open Developer Command Prompt for VS 2022 and run Build.cmd again.
  pause
  exit /b 1
)
msbuild NOVA.csproj /restore /p:Configuration=Release /p:AutomaticallyUseReferenceAssemblyPackages=false /v:minimal
if errorlevel 1 (echo Build failed. Install .NET desktop development and .NET Framework 4.8 targeting pack in Visual Studio Installer. & pause & exit /b 1)
echo Output: bin\Release\net48\NOVA.exe
pause
