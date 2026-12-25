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
    Name = 'Monitor'
    Kind = 'Project'
    Directory = 'STM_Monitor_MayTinh'
    Project = 'STM_Monitor\STM_Monitor.csproj'
    Platform = 'x86'
    PackageApp = 'Monitor'
    UpdateOutput = 'STM_Monitor\bin\x86\Release'
    Exe = 'CMS-AIS_Monitor.exe'
    ProtectedFolder = 'Protected'
    UpdateFolder = 'Monitor'
}
if ($Task -eq 'Installer') {
    Invoke-AppInstallerBuild $definition $repositoryRoot $MSBuild $Dist -NoProtect:$NoProtect
}
else {
    Invoke-AppUpdateBuild $definition $repositoryRoot $MSBuild $Dist
}
