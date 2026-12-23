@echo off
rem Double-click to choose which updated exe files to build. Extra args are passed to build-updates.ps1.
chcp 65001 >nul
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-updates.ps1" %*
echo.
pause
