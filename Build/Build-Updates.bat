@echo off
chcp 65001 >nul
title Build updates - Khoqk
echo.
echo  Dang chay build-updates.ps1 ...
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-updates.ps1" %*
echo.
pause