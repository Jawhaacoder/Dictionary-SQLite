@echo off
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-setup.ps1"
if errorlevel 1 (
  echo FAILED. Read the error above.
  pause
  exit /b 1
)
pause
