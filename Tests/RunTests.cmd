@echo off
cd /d "%~dp0"
where msbuild >nul 2>&1
if errorlevel 1 (echo Run from Developer Command Prompt for VS 2022. & exit /b 1)
msbuild LogicTests.csproj /restore /t:Rebuild /p:Configuration=Release /p:AutomaticallyUseReferenceAssemblyPackages=false /v:minimal
if errorlevel 1 exit /b 1
bin\Release\net48\LogicTests.exe
exit /b %errorlevel%
