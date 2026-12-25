@echo off
chcp 65001 >nul
rem Dung hoac nang cap CSDL PostgreSQL he thong STM An Ninh.
rem Double-click file nay. Can nhap mat khau PostgreSQL khi hoi.
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0tao_db.ps1"
echo.
pause