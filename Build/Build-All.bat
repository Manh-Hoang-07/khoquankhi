@echo off
chcp 65001 >nul
title Build all apps - Khoqk
echo.
echo  Dang chay build-all-apps.ps1 ...
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-all-apps.ps1" %*
echo.
pause