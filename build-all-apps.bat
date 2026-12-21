@echo off
rem Double-click to choose which apps to build. Extra args are passed to build-all-apps.ps1.
chcp 65001 >nul
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-all-apps.ps1" %*
echo.
pause
