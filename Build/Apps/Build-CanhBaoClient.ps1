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
    Name = 'CanhBaoClient'
    Kind = 'Project'
    Directory = 'STM_CanhBao_Client'
    Project = 'STM_CanhBao\STM_CanhBao.csproj'
    Platform = 'x86'
    PackageApp = 'CanhBaoClient'
    UpdateOutput = 'STM_CanhBao\bin\x86\Release'
    Exe = 'CMS-AIS_TT_ThietBi_Client.exe'
    ProtectedFolder = 'Protected'
    UpdateFolder = 'AlertClient'
}
if ($Task -eq 'Installer') {
    Invoke-AppInstallerBuild $definition $repositoryRoot $MSBuild $Dist -NoProtect:$NoProtect
}
else {
    Invoke-AppUpdateBuild $definition $repositoryRoot $MSBuild $Dist
}
