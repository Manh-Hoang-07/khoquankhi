@echo off
chcp 65001 >nul
setlocal
rem ============================================================================
rem  Nang cap CSDL va chuyen du lieu cho bo STM An Ninh (PostgreSQL).
rem  Phan mem KHONG tu nang cap khi khoi dong; chay file nay khi can.
rem  Huong dan chi tiet (hoi gi, ket qua ra sao, loi thuong gap): xem HUONG_DAN_MIGRATE.md cung thu muc.
rem  Chay bang quyen Administrator, tai khoan PostgreSQL trong database_*.config phai co quyen tao bang.
rem
rem  Buoc 1: STM_CanhBao_Server  --migrate   (module canhbao: tbl_events, bo IO, tu ky thuat...)
rem  Buoc 2: STM_KhaiThac        --migrate   (module khaithac: tbl_recording_files)
rem  Buoc 3: (tuy chon) chuyen du lieu cu tu SQL Server sang PostgreSQL bang DbMigrator
rem
rem  Sua 3 duong dan duoi day cho dung noi dat phan mem tren may nay.
rem ============================================================================

set "CANHBAO_EXE=%~dp0STM_CanhBao_Server\STM_CanhBao\bin\x86\Release\CMS-AIS_TT_ThietBi.exe"
for /d %%D in ("%~dp0STM_KhaiThac_AnNinh_BTL*") do set "KHAITHAC_EXE=%%D\FaceRecognition\bin\x64\Release\CMS-AIS_Client.exe"
set "DBMIGRATOR_DIR=%~dp0STM_AnNinh_Chay_KM_Avigilon\Tools\DbMigrator"

echo.
echo === Buoc 1: STM_CanhBao_Server --migrate ===
if exist "%CANHBAO_EXE%" (
    "%CANHBAO_EXE%" --migrate
) else (
    echo Khong tim thay: %CANHBAO_EXE%
    echo Sua bien CANHBAO_EXE o dau file nay.
)

echo.
echo === Buoc 2: STM_KhaiThac --migrate ===
if exist "%KHAITHAC_EXE%" (
    "%KHAITHAC_EXE%" --migrate
) else (
    echo Khong tim thay: %KHAITHAC_EXE%
    echo Sua bien KHAITHAC_EXE o dau file nay.
)

echo.
set "LAM_BUOC3="
set /p LAM_BUOC3=Chuyen du lieu cu tu SQL Server sang PostgreSQL (DbMigrator)? [y/N]:
if /i not "%LAM_BUOC3%"=="y" goto xong

where dotnet >nul 2>nul
if errorlevel 1 (
    echo Chua cai .NET SDK nen khong chay duoc DbMigrator.
    goto xong
)

echo.
echo Nhap chuoi ket noi (khong duoc luu lai o dau ca).
echo Vi du SQL Server: Server=localhost;Database=DBSTMANNINH_KhoQuanKhi;Integrated Security=true;TrustServerCertificate=true
set "SQLCONN="
set /p SQLCONN=SQL Server:
echo Vi du PostgreSQL: Host=localhost;Port=5432;Database=dbstmanninh_test;Username=postgres;Password=...
set "PGCONN="
set /p PGCONN=PostgreSQL:
set "TRUNC="
set /p TRUNC=Xoa du lieu cu trong PostgreSQL truoc khi chep (--truncate)? [y/N]:
set "TRUNC_ARG="
if /i "%TRUNC%"=="y" set "TRUNC_ARG=--truncate"

pushd "%DBMIGRATOR_DIR%"
dotnet run -- --sql "%SQLCONN%" --pg "%PGCONN%" %TRUNC_ARG%
popd

:xong
echo.
echo Xong.
pause
endlocal
