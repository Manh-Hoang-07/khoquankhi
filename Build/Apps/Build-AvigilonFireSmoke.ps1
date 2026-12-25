param(
    [Parameter(Mandatory = $true)][ValidateSet('Installer', 'Update')][string]$Task,
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk',
    [switch]$NoProtect
)
$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
. (Join-Path (Split-Path -Parent $PSScriptRoot) 'Helpers\Build-Common.ps1')
$definition = @{
    Name = 'AvigilonFireSmoke'
    Kind = 'Avigilon'
    Directory = 'STM_AnNinh_Chay_KM_Avigilon'
    Project = 'FaceRecognition\STM_AnNinh.csproj'
    Platform = 'x64'
    Edition = 'FireSmoke'
    UpdateOutput = 'FaceRecognition\bin\x64\Update_FireSmoke'
    Exe = 'CMS-AIS.exe'
    ProtectedFolder = 'Protected_FireSmoke'
    UpdateFolder = 'FireSmokeDetection'
    About = @(
        'system_name=CMS-AIS',
        'system_description=Core phần mềm phát hiện, cảnh báo cháy, khói',
        'copyright=Copyright © Silver Sea Software 2010 - 2026',
        'license_key=ABLS4-2YMZQ-IEH8E-8JQ3V',
        'made_in=Made in VietNam',
        '#build_date=',
        '#support=',
        '#license_info=',
        '#license_period=',
        '#company=',
        '#main_form_title=',
        '#version=',
        '#rights='
    )
}
if ($Task -eq 'Installer') {
    Invoke-AppInstallerBuild $definition $repositoryRoot $MSBuild $Dist -NoProtect:$NoProtect
}
else {
    Invoke-AppUpdateBuild $definition $repositoryRoot $MSBuild $Dist
}
