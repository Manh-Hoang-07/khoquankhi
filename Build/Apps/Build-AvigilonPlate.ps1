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
    Directory = 'STM_AnNinh_Chay_KM_Avigilon'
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
    if (-not (Test-Path -LiteralPath $MSBuild)) { throw "Không tìm thấy MSBuild: $MSBuild" }
    $project = Join-Path $appDir $definition.Project
    foreach ($edition in @('Plate', 'FireSmoke')) {
        Write-Host "=== Build $edition ==="
        & $MSBuild $project -restore:false -nologo -v:q -clp:ErrorsOnly `
            -p:Configuration=Release -p:Platform=x64 "-p:Edition=$edition" `
            "-p:OutputPath=bin\x64\Release_$edition\"
        if ($LASTEXITCODE -ne 0) { throw "Build $edition lỗi." }
    }
    Write-Host "Xong. Output trong FaceRecognition\bin\x64\Release_Plate và Release_FireSmoke."
}
elseif ($Task -eq 'Installer') {
    Invoke-AppInstallerBuild $definition $repositoryRoot $MSBuild $Dist -NoProtect:$NoProtect
}
else {
    Invoke-AppUpdateBuild $definition $repositoryRoot $MSBuild $Dist
}
