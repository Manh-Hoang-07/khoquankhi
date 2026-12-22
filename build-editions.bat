@echo off
rem Build the PlateRecognition and FireSmokeDetection editions before protecting them with
rem PlateRecognition.nrproj / FireSmokeDetection.nrproj. (Processing.nrproj uses the normal Release build.)
rem Output: STMAnNinh\STM_AnNinh_Chay_KM_Avigilon\FaceRecognition\bin\x64\Release_Plate and Release_FireSmoke
chcp 65001 >nul
set "MSBUILD=C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe"
set "PROJECT=%~dp0STMAnNinh\STM_AnNinh_Chay_KM_Avigilon\FaceRecognition\STM_AnNinh.csproj"
for %%E in (Plate FireSmoke) do (
    echo === Build %%E ===
    "%MSBUILD%" "%PROJECT%" -restore:false -nologo -v:q -clp:ErrorsOnly -p:Configuration=Release -p:Platform=x64 -p:Edition=%%E -p:OutputPath=bin\x64\Release_%%E\
    if errorlevel 1 goto failed
)
echo Xong. Mo file .nrproj tuong ung trong .NET Reactor roi bam Protect.
pause
exit /b 0

:failed
echo Build loi.
pause
exit /b 1
