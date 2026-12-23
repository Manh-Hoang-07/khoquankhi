@echo off
setlocal
title Cau hinh NTP Server

set "SERVER_IP=10.10.1.101"
set "KEY=HKLM\SYSTEM\CurrentControlSet\Services\W32Time"
set "RULE=NTP Server UDP 123"

fltmc >nul 2>&1 || (
    echo [LOI] Hay bam chuot phai vao file, chon "Run as administrator".
    pause
    exit /b 1
)

ipconfig | find "%SERVER_IP%" >nul || echo [CANH BAO] May nay khong co IP %SERVER_IP%. Kiem tra lai truoc khi chay.

echo.
echo NTP server se lay gio cua chinh may nay.
echo Ngay gio hien tai: %date% %time%
echo Neu gio SAI: dong cua so nay, chinh lai ngay gio roi chay lai.
echo Neu gio DUNG:
pause

echo.
echo [1/5] Dat mui gio Viet Nam, bat dich vu Windows Time...
tzutil /s "SE Asia Standard Time" || goto :fail
sc config w32time start= auto >nul || goto :fail
sc triggerinfo w32time delete >nul 2>&1
sc query w32time | find "RUNNING" >nul || net start w32time >nul || goto :fail

echo [2/5] Bat NTP Server...
reg add "%KEY%\TimeProviders\NtpServer" /v Enabled /t REG_DWORD /d 1 /f >nul || goto :fail
reg add "%KEY%\Config" /v AnnounceFlags /t REG_DWORD /d 5 /f >nul || goto :fail
reg add "%KEY%\Config" /v LocalClockDispersion /t REG_DWORD /d 0 /f >nul || goto :fail

echo [3/5] Dat nguon gio la dong ho cua may chu...
w32tm /config /syncfromflags:no /reliable:yes /update || goto :fail

echo [4/5] Mo firewall cong UDP 123...
netsh advfirewall firewall delete rule name="%RULE%" >nul 2>&1
netsh advfirewall firewall add rule name="%RULE%" dir=in action=allow protocol=UDP localport=123 >nul || goto :fail

echo [5/5] Khoi dong lai dich vu...
net stop w32time >nul 2>&1
net start w32time >nul || goto :fail
timeout /t 5 /nobreak >nul

echo.
echo ===== TRANG THAI =====
w32tm /query /status
echo.
echo ===== THU HOI GIO TU CHINH SERVER =====
w32tm /stripchart /computer:127.0.0.1 /samples:3 /dataonly
echo.
echo XONG. May tram, camera, dau ghi tro NTP ve: %SERVER_IP%
pause
exit /b 0

:fail
echo.
echo [LOI] Cau hinh that bai o buoc vua hien. Chup man hinh de kiem tra.
pause
exit /b 1
