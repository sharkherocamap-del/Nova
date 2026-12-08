@echo off
setlocal
cd /d "%~dp0"
where msbuild >nul 2>&1
if errorlevel 1 (
  echo Open Developer Command Prompt for VS 2022, then run BuildPortable.cmd.
  exit /b 1
)
for /f "delims=" %%V in ('powershell -NoProfile -Command "([xml](Get-Content -Raw NOVA.csproj)).Project.PropertyGroup.Version"') do set "VERSION=%%V"
if not defined VERSION exit /b 1
set "OUT=dist\NOVA-%VERSION%"
set "STAGE=dist\NOVA-%VERSION%.pending"
set "OLD=dist\NOVA-%VERSION%.previous"
if not exist dist mkdir dist
if errorlevel 1 exit /b 1
rem A previous build is not evidence that this run passed.
if exist "%OUT%\BUILD-VERIFIED.txt" del /q "%OUT%\BUILD-VERIFIED.txt"
if exist "%OUT%\BUILD-VERIFIED.txt" exit /b 1
msbuild NOVA.csproj /restore /t:Rebuild /p:Configuration=Release /p:AutomaticallyUseReferenceAssemblyPackages=false /v:minimal > dist\build.log 2>&1
if errorlevel 1 (type dist\build.log & goto :failed)
type dist\build.log
call Tests\RunTests.cmd > "%~dp0dist\tests.log" 2>&1
if errorlevel 1 (cd /d "%~dp0" & type dist\tests.log & goto :failed)
cd /d "%~dp0"
type dist\tests.log
if exist "%STAGE%" rmdir /s /q "%STAGE%"
if exist "%STAGE%" goto :failed
mkdir "%STAGE%\Version"
if errorlevel 1 goto :failed
copy /y "bin\Release\net48\NOVA.exe" "%STAGE%\NOVA.exe" >nul
if errorlevel 1 goto :failed
if exist "bin\Release\net48\NOVA.exe.config" (
  copy /y "bin\Release\net48\NOVA.exe.config" "%STAGE%\NOVA.exe.config" >nul
  if errorlevel 1 goto :failed
)
copy /y README.md "%STAGE%\README.md" >nul
if errorlevel 1 goto :failed
for %%F in (CHANGELOG.md VERIFICATION.md WINDOWS_CHECKLIST.md) do (
  copy /y "Version\%%F" "%STAGE%\Version\%%F" >nul
  if errorlevel 1 goto :failed
)
copy /y dist\build.log "%STAGE%\Version\build.log" >nul
if errorlevel 1 goto :failed
copy /y dist\tests.log "%STAGE%\Version\tests.log" >nul
if errorlevel 1 goto :failed
mkdir "%STAGE%\Tools"
if errorlevel 1 goto :failed
copy /y Tools\Measure-Nova.ps1 "%STAGE%\Tools\Measure-Nova.ps1" >nul
if errorlevel 1 goto :failed
if exist "%OLD%" rmdir /s /q "%OLD%"
if exist "%OLD%" goto :failed
if exist "%OUT%" (
  move "%OUT%" "%OLD%" >nul
  if errorlevel 1 goto :failed
)
move "%STAGE%" "%OUT%" >nul
if errorlevel 1 (
  if exist "%OLD%" move "%OLD%" "%OUT%" >nul
  goto :failed
)
> "%OUT%\BUILD-VERIFIED.txt" echo Build and console logic tests passed locally on %DATE% %TIME%. UI and performance tests not certified.
if errorlevel 1 goto :failed
if not exist "%OUT%\BUILD-VERIFIED.txt" goto :failed
 echo Build and logic tests passed. Launch "%OUT%\NOVA.exe".
 echo Run the manual Windows checklist before treating this as a stable release.
exit /b 0
:failed
 echo Build, tests or packaging failed. Do not treat an older executable as the new release.
 echo See dist\build.log and dist\tests.log, if present.
exit /b 1
