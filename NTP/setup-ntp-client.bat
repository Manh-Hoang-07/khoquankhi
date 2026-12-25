@echo off
setlocal
title Cau hinh NTP Client

set "NTP_SERVER=10.10.1.101"

fltmc >nul 2>&1 || (
    echo [LOI] Hay bam chuot phai vao file, chon "Run as administrator".
    pause
    exit /b 1
)

echo.
echo Cau hinh may nay dong bo gio tu NTP server: %NTP_SERVER%
echo Chi dung tren may khong tham gia Active Directory domain.
echo May tinh trong domain nen dong bo gio theo domain controller.
pause

echo.
echo [1/4] Dat dich vu Windows Time tu dong khoi dong...
sc config w32time start= auto >nul || goto :fail

echo [2/4] Cau hinh NTP server thu cong...
w32tm /config /manualpeerlist:"%NTP_SERVER%,0x8" /syncfromflags:manual /reliable:no /update
if errorlevel 1 goto :fail

echo [3/4] Khoi dong lai dich vu Windows Time...
net stop w32time >nul 2>&1
net start w32time >nul || goto :fail

echo [4/4] Dong bo gio...
w32tm /resync /rediscover
if errorlevel 1 goto :sync_fail

echo.
echo ===== NGUON GIO =====
w32tm /query /source || goto :fail
echo.
echo ===== TRANG THAI =====
w32tm /query /status || goto :fail
echo.
echo XONG. Client dang su dung NTP server %NTP_SERVER%.
pause
exit /b 0

:sync_fail
echo.
echo [LOI] Da luu cau hinh NTP client nhung chua dong bo duoc.
echo Kiem tra server %NTP_SERVER%, dich vu NTP server va firewall UDP 123,
echo sau do chay lai: w32tm /resync /rediscover
pause
exit /b 2

:fail
echo.
echo [LOI] Cau hinh NTP client that bai o buoc vua hien.
pause
exit /b 1
