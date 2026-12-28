param(
    [Parameter(Mandatory = $true)][ValidateSet('Installer', 'Update', 'PrepareEditions')][string]$Task,
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk',
    [switch]$NoProtect
)
$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
. (Join-Path (Split-Path -Parent $PSScriptRoot) 'Helpers\Build-Common.ps1')
$definition = @{
    Name = 'AvigilonPlate'
    Kind = 'Avigilon'
    Directory = 'Processing'
    Project = 'FaceRecognition\STM_AnNinh.csproj'
    Platform = 'x64'
    Edition = 'Plate'
    UpdateOutput = 'FaceRecognition\bin\x64\Update_Plate'
    Exe = 'CMS-AIS.exe'
    ProtectedFolder = 'Protected_Plate'
    UpdateFolder = 'PlateRecognition'
    AboutSource = 'FaceRecognition\bin\x64\Release\about.txt'
}
$appDir = Resolve-AppDirectory $repositoryRoot $definition.Directory
if ($Task -eq 'PrepareEditions') {
    $run = [Guid]::NewGuid().ToString('N')
    foreach ($edition in @('Plate', 'FireSmoke')) {
        $output = Join-Path $appDir "FaceRecognition\bin\package-net10\$run\$edition"
        & (Join-Path $appDir 'Installer\Publish-Net10.ps1') -Edition $edition -OutputDirectory $output
        Write-Host "Đã publish $edition tại $output"
    }
}
elseif ($Task -eq 'Installer') {
    Invoke-AppInstallerBuild $definition $repositoryRoot $MSBuild $Dist -NoProtect:$NoProtect
}
else {
    Invoke-AppUpdateBuild $definition $repositoryRoot $MSBuild $Dist
}
