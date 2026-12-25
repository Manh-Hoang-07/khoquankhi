# Build 6 phần mềm và web, gom bộ cài vào thư mục D:\BienBac\Softwares\Khoqk.
# Chạy: powershell -ExecutionPolicy Bypass -File Build\build-all-apps.ps1 [-App AvigilonPlate,AvigilonFireSmoke,KhaiThac,Server,Client,Monitor,Web] [-Sequential]
# -NoProtect: đóng gói bản chưa qua .NET Reactor, chỉ để thử.
# Mặc định build song song khi chọn nhiều app; -Sequential để build lần lượt.
# Logic build/đóng gói riêng của từng app nằm trong Apps\Build-*.ps1.
param(
    [string[]]$App = @('AvigilonPlate', 'AvigilonFireSmoke', 'KhaiThac', 'Server', 'Client', 'Monitor', 'Web'),
    [switch]$NoProtect,
    [switch]$Parallel,
    [switch]$Sequential,
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk',
    [string]$ResultFile
)
$ErrorActionPreference = 'Stop'
if ($ResultFile) { [Console]::OutputEncoding = [Text.Encoding]::UTF8 }
if ($Parallel -and $Sequential) { throw 'Chỉ chọn một trong -Parallel hoặc -Sequential.' }

$apps = @{
    AvigilonPlate     = 'Build-AvigilonPlate.ps1'
    AvigilonFireSmoke = 'Build-AvigilonFireSmoke.ps1'
    KhaiThac          = 'Build-KhaiThac.ps1'
    Server            = 'Build-CanhBaoServer.ps1'
    Client            = 'Build-CanhBaoClient.ps1'
    Monitor           = 'Build-Monitor.ps1'
    Web               = 'Build-Web.ps1'
}
$order = @('AvigilonPlate', 'AvigilonFireSmoke', 'KhaiThac', 'Server', 'Client', 'Monitor', 'Web')

New-Item -ItemType Directory -Force $Dist | Out-Null
$Dist = (Resolve-Path -LiteralPath $Dist).Path

# Không truyền -App: hiện menu chọn app.
if (-not $PSBoundParameters.ContainsKey('App') -and -not $ResultFile) {
    Write-Host "`nChọn app cần build:" -ForegroundColor Cyan
    for ($i = 0; $i -lt $order.Count; $i++) { Write-Host ("  {0}. {1}" -f ($i + 1), $order[$i]) }
    Write-Host "  A. Tất cả"
    Write-Host "  Q. Thoát"
    $answer = (Read-Host "Nhập số (nhiều app cách nhau bằng dấu phẩy, ví dụ 1,3,6), A hoặc Q").Trim()
    if ($answer -eq '' -or $answer -match '^[Qq]$') { return }
    if ($answer -match '^[Aa]$') { $App = $order }
    else {
        $picked = @()
        foreach ($token in ($answer -split '[,\s]+' | Where-Object { $_ })) {
            $number = 0
            if (-not [int]::TryParse($token, [ref]$number) -or $number -lt 1 -or $number -gt $order.Count) {
                throw "Lựa chọn không hợp lệ: $token"
            }
            $picked += $order[$number - 1]
        }
        $App = @($picked | Select-Object -Unique)
    }
    if ($App.Count -gt 1 -and -not $Parallel -and -not $Sequential) {
        $sequentialAnswer = (Read-Host "Build lần lượt? (y/N)").Trim()
        if ($sequentialAnswer -match '^[Yy]') { $Sequential = $true }
    }
    Write-Host "Sẽ build: $($App -join ', ')" -ForegroundColor Yellow
}

$App = @($App -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$unknown = @($App | Where-Object { -not $apps.ContainsKey($_) })
if ($unknown) { throw "Không có app: $($unknown -join ', '). Chọn trong: $($order -join ', ')" }

$runParallel = ($App.Count -gt 1) -and -not $Sequential -and -not $ResultFile
$results = @()
$appsToRun = $App
if ($runParallel) {
    $appsToRun = @()
    # Hai bản Avigilon dùng chung project/thư mục trung gian nên phải build nối tiếp.
    $groups = $App | Group-Object { if ($_ -like 'Avigilon*') { 'Avigilon' } else { $_ } }
    $logs = Join-Path $Dist 'logs'
    New-Item -ItemType Directory -Force $logs | Out-Null

    $running = foreach ($group in $groups) {
        $log = Join-Path $logs "$($group.Name).log"
        $result = Join-Path $logs "$($group.Name).result.csv"
        if (Test-Path -LiteralPath $result) { Remove-Item -LiteralPath $result -Force }
        $arguments = @(
            '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"",
            '-App', ($group.Group -join ','), '-MSBuild', "`"$MSBuild`"", '-Dist', "`"$Dist`"",
            '-ResultFile', "`"$result`""
        )
        if ($NoProtect) { $arguments += '-NoProtect' }
        $process = Start-Process powershell.exe -PassThru -NoNewWindow -ArgumentList $arguments `
            -RedirectStandardOutput $log -RedirectStandardError (Join-Path $logs "$($group.Name).err.log")
        Write-Host "Đang build $($group.Group -join ', ') -> $log"
        [pscustomobject]@{ Process = $process; Apps = $group.Group; Result = $result; Log = $log }
    }

    foreach ($run in $running) {
        $run.Process.WaitForExit()
        if (Test-Path -LiteralPath $run.Result) {
            $results += Import-Csv -LiteralPath $run.Result -Encoding UTF8
        }
        else {
            foreach ($key in $run.Apps) {
                $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; File = "Xem $($run.Log)" }
            }
        }
        Write-Host "Xong $($run.Apps -join ', ')"
    }
}

foreach ($key in $appsToRun) {
    Write-Host "`n########## $key ##########" -ForegroundColor Yellow
    try {
        $builder = Join-Path (Join-Path $PSScriptRoot 'Apps') $apps[$key]
        $output = @(& $builder -Task Installer -MSBuild $MSBuild -Dist $Dist -NoProtect:$NoProtect)
        $file = $output | Where-Object { $_ -is [string] -and (Test-Path -LiteralPath $_ -PathType Leaf) } | Select-Object -Last 1
        if (-not $file) { throw "Script build app không trả về bộ cài cho $key." }
        $results += [pscustomobject]@{ App = $key; Result = 'OK'; File = Split-Path $file -Leaf }
    }
    catch {
        Write-Host $_.Exception.Message -ForegroundColor Red
        $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; File = $_.Exception.Message }
    }
}

Write-Host "`nThư mục bộ cài: $Dist" -ForegroundColor Green
$results | Format-Table -AutoSize -Wrap | Out-String | Write-Host
if ($ResultFile) { $results | Export-Csv -LiteralPath $ResultFile -NoTypeInformation -Encoding UTF8 }
if (@($results | Where-Object { $_.Result -eq 'LỖI' }).Count -gt 0) { exit 1 }
exit 0
