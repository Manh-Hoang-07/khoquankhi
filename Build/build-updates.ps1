# Build file chạy đã bảo vệ để chép đè lên máy đã cài, vào D:\BienBac\Softwares\Khoqk\update\<phần mềm>\.
# Chạy: powershell -ExecutionPolicy Bypass -File Build\build-updates.ps1 [-App AvigilonPlate,AvigilonFireSmoke,KhaiThac,Server,Client,Monitor,Web] [-Sequential]
# Mặc định build song song khi chọn nhiều app; -Sequential để build lần lượt.
# Logic update và cấu hình riêng của từng app nằm trong Apps\Build-*.ps1.
# Chỉ chép exe khi sửa code. Đổi thư viện hoặc thêm file đi kèm thì dùng bộ cài đầy đủ.
param(
    [string[]]$App,
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk\update',
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [switch]$Parallel,
    [switch]$Sequential,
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

if (-not $App -and -not $ResultFile) {
    Write-Host "`nChọn phần mềm cần build bản cập nhật:" -ForegroundColor Cyan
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

New-Item -ItemType Directory -Force $Dist | Out-Null
$Dist = (Resolve-Path -LiteralPath $Dist).Path
$results = @()
$appsToRun = $App
$runParallel = ($App.Count -gt 1) -and -not $Sequential -and -not $ResultFile
if ($runParallel) {
    $appsToRun = @()
    # Hai bản Avigilon dùng chung project/thư mục trung gian nên phải build nối tiếp.
    $groups = $App | Group-Object { if ($_ -like 'Avigilon*') { 'Avigilon' } else { $_ } }
    $logs = Join-Path (Join-Path $Dist 'logs') 'updates'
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
        $process = Start-Process powershell.exe -PassThru -NoNewWindow -ArgumentList $arguments `
            -RedirectStandardOutput $log -RedirectStandardError (Join-Path $logs "$($group.Name).err.log")
        Write-Host "Đang build update $($group.Group -join ', ') -> $log"
        [pscustomobject]@{ Process = $process; Apps = $group.Group; Result = $result; Log = $log }
    }

    foreach ($run in $running) {
        $run.Process.WaitForExit()
        if (Test-Path -LiteralPath $run.Result) {
            $results += Import-Csv -LiteralPath $run.Result -Encoding UTF8
        }
        else {
            foreach ($key in $run.Apps) {
                $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; Size = ''; File = "Xem $($run.Log)" }
            }
        }
        Write-Host "Xong update $($run.Apps -join ', ')"
    }
}

foreach ($key in $appsToRun) {
    Write-Host "`n########## $key ##########" -ForegroundColor Yellow
    try {
        $builder = Join-Path (Join-Path $PSScriptRoot 'Apps') $apps[$key]
        $output = @(& $builder -Task Update -MSBuild $MSBuild -Dist $Dist)
        $file = $output | Where-Object { $_ -is [string] -and (Test-Path -LiteralPath $_ -PathType Leaf) } | Select-Object -Last 1
        if (-not $file) { throw "Script build app không trả về file cập nhật cho $key." }
        $size = '{0:N1} MB' -f ((Get-Item -LiteralPath $file).Length / 1MB)
        $results += [pscustomobject]@{ App = $key; Result = 'OK'; Size = $size; File = $file.Substring($Dist.Length + 1) }
    }
    catch {
        Write-Host $_.Exception.Message -ForegroundColor Red
        $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; Size = ''; File = $_.Exception.Message }
    }
}

Write-Host "`nThư mục bản cập nhật: $Dist" -ForegroundColor Green
$results | Format-Table -AutoSize -Wrap | Out-String | Write-Host
if ($ResultFile) { $results | Export-Csv -LiteralPath $ResultFile -NoTypeInformation -Encoding UTF8 }
if (@($results | Where-Object { $_.Result -eq 'LỖI' }).Count -gt 0) { exit 1 }
exit 0
