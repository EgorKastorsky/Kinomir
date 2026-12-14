@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || goto sdk
 dotnet --list-sdks | findstr /b /c:"8.0." >nul || goto sdk
 dotnet restore Kinomir.sln || goto fail
 dotnet build Kinomir.sln --no-restore || goto fail
start "Kinomir API" /D "%~dp0Kinomir.API" cmd /k dotnet run --no-build --no-launch-profile
powershell -NoProfile -Command "$ok=$false; for($i=0;$i -lt 60;$i++){try{$null=Invoke-RestMethod 'http://localhost:5080/api/movies' -TimeoutSec 2; $ok=$true; break}catch{Start-Sleep -Seconds 1}}; if(-not $ok){exit 1}"
if errorlevel 1 goto fail
start "Kinomir Front" /D "%~dp0Kinomir.Front" cmd /k dotnet run --no-build --no-launch-profile
powershell -NoProfile -Command "$ok=$false; for($i=0;$i -lt 60;$i++){try{$null=Invoke-WebRequest 'http://localhost:5081' -UseBasicParsing -TimeoutSec 2; $ok=$true; break}catch{Start-Sleep -Seconds 1}}; if(-not $ok){exit 1}"
if errorlevel 1 goto fail
start "" "http://localhost:5081"
exit /b 0
:sdk
echo Install .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
pause
exit /b 1
:fail
echo Startup failed. Check terminal errors and ports 5080/5081.
pause
exit /b 1
