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
    Name = 'KhaiThac'
    Kind = 'Project'
    Directory = 'Reporting'
    Project = 'FaceRecognition\STM_ANNINH_BaoCao.csproj'
    Platform = 'x64'
    Net10 = $true
    PackageApp = 'KhaiThac'
    UpdateOutput = 'FaceRecognition\bin\x64\Release'
    Exe = 'CMS-AIS_Client.exe'
    ProtectedFolder = 'Protected'
    UpdateFolder = 'Reporting'
}
if ($Task -eq 'Installer') {
    Invoke-AppInstallerBuild $definition $repositoryRoot $MSBuild $Dist -NoProtect:$NoProtect
}
else {
    Invoke-AppUpdateBuild $definition $repositoryRoot $MSBuild $Dist
}
