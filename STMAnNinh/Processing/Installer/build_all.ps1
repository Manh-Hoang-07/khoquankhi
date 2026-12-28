# Publish và đóng gói CMS-AIS .NET 10.
param(
    [ValidateSet('Full','Plate','FireSmoke')][string[]]$Edition = @('Plate','FireSmoke'),
    [string]$MSBuild = '', # Tham số tương thích với trình gọi cũ.
    [string]$DotNet = '',
    [string]$AboutFile = $env:STM_PROCESSING_ABOUT_FILE,
    [string]$Iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    [switch]$NoProtect
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not (Test-Path -LiteralPath $Iscc)) { throw "Không thấy Inno Setup: $Iscc" }
$run = [Guid]::NewGuid().ToString('N')
foreach ($ed in $Edition) {
    $output = Join-Path $root "FaceRecognition\bin\package-net10\$run\$ed"
    & (Join-Path $PSScriptRoot 'Publish-Net10.ps1') -Edition $ed -OutputDirectory $output -DotNet $DotNet -AboutFile $AboutFile
    if (-not $NoProtect) {
        $suffix = if ($ed -eq 'Full') { '' } else { "_$ed" }
        & (Join-Path $PSScriptRoot 'Protect-Exe.ps1') -Source (Join-Path $output 'CMS-AIS.dll') -Target (Join-Path $PSScriptRoot "Protected$suffix\CMS-AIS.dll")
    }
    $isccArgs = @("/DGoc=$output")
    if ($ed -ne 'Full') { $isccArgs += "/DEdition=$ed" }
    if ($NoProtect) { $isccArgs += '/DNoProtect' }
    $isccArgs += (Join-Path $PSScriptRoot 'CMS-AIS.iss')
    & $Iscc @isccArgs
    if ($LASTEXITCODE -ne 0) { throw "Đóng gói $ed thất bại." }
}
Write-Host 'Bộ cài nằm trong Installer\Output.'