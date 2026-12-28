# Publish một edition vào thư mục trống.
param(
    [Parameter(Mandatory)][ValidateSet('Full','Plate','FireSmoke')][string]$Edition,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [string]$DotNet = '',
    [string]$AboutFile = $env:STM_PROCESSING_ABOUT_FILE
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not $DotNet) {
    $local = Join-Path $env:LOCALAPPDATA 'Codex\dotnet10\dotnet.exe'
    $DotNet = if (Test-Path -LiteralPath $local) { $local } else { 'dotnet' }
}
$output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
if ((Test-Path -LiteralPath $output) -and (Get-ChildItem -LiteralPath $output -Force | Select-Object -First 1)) {
    throw "Thư mục publish phải trống: $output"
}
if ($AboutFile -and -not (Test-Path -LiteralPath $AboutFile -PathType Leaf)) { throw "Không thấy about.txt: $AboutFile" }
$project = Join-Path $root 'FaceRecognition\STM_AnNinh.csproj'
Push-Location $root
try {
    & $DotNet publish $project -c Release -r win-x64 --self-contained false -p:Platform=x64 "-p:Edition=$Edition" -o $output
    if ($LASTEXITCODE -ne 0) { throw "Publish $Edition thất bại." }
} finally { Pop-Location }
foreach ($name in @('CMS-AIS.exe','CMS-AIS.dll','CMS-AIS.deps.json','CMS-AIS.runtimeconfig.json','libcef.dll')) {
    if (-not (Test-Path -LiteralPath (Join-Path $output $name))) { throw "Thiếu $name trong $output" }
}
if ($AboutFile) {
    Copy-Item -LiteralPath $AboutFile -Destination (Join-Path $output 'about.txt')
} else {
    Write-Warning 'Chưa cung cấp about.txt. Kiểm tra thông tin hiển thị và bản quyền trước khi phát hành.'
}