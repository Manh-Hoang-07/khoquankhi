# Build 6 phần mềm và gom bộ cài vào thư mục D:\BienBac\Softwares\Khoqk.
# Chạy:  powershell -ExecutionPolicy Bypass -File build-all-apps.ps1 [-App AvigilonPlate,AvigilonFireSmoke,KhaiThac,Server,Client,Monitor] [-Parallel]
# -NoProtect: đóng gói bản chưa qua .NET Reactor, chỉ để thử.
# Cần: Visual Studio (MSBuild), Inno Setup 6, .NET Reactor có license. NuGet đã restore sẵn.
# Dùng lại các script có sẵn: Avigilon\Installer\build_all.ps1 và <app>\Installer\Build-Package.ps1.
param(
    [string[]]$App = @('AvigilonPlate', 'AvigilonFireSmoke', 'KhaiThac', 'Server', 'Client', 'Monitor'),
    [switch]$NoProtect,
    [switch]$Parallel,   # build cùng lúc, log riêng từng nhóm ở <thư mục đích>\logs\
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [string]$ResultFile  # dùng nội bộ: tiến trình con ghi kết quả ra đây
)
$ErrorActionPreference = 'Stop'
# tiến trình con ghi log UTF-8 để không vỡ tiếng Việt
if ($ResultFile) { [Console]::OutputEncoding = [Text.Encoding]::UTF8 }
$src = Join-Path $PSScriptRoot 'STMAnNinh'
$dist = 'D:\BienBac\Softwares\Khoqk'
$avigilon = Join-Path $src 'STM_AnNinh_Chay_KM_Avigilon'
New-Item -ItemType Directory -Force $dist | Out-Null

# Edition: bản tách của Avigilon. Name: tên dùng cho Build-Package.ps1.
$apps = @{
    AvigilonPlate     = @{ Dir = 'STM_AnNinh_Chay_KM_Avigilon'; Edition = 'Plate' }
    AvigilonFireSmoke = @{ Dir = 'STM_AnNinh_Chay_KM_Avigilon'; Edition = 'FireSmoke' }
    KhaiThac          = @{ Dir = 'STM_KhaiThac_AnNinh_BTL*'; Name = 'KhaiThac'; Project = 'FaceRecognition\STM_ANNINH_BaoCao.csproj'; Platform = 'x64' }
    Server            = @{ Dir = 'STM_CanhBao_Server'; Name = 'CanhBaoServer'; Project = 'STM_CanhBao\STM_CanhBao.csproj'; Platform = 'x86' }
    Client            = @{ Dir = 'STM_CanhBao_Client'; Name = 'CanhBaoClient'; Project = 'STM_CanhBao\STM_CanhBao.csproj'; Platform = 'x86' }
    Monitor           = @{ Dir = 'STM_Monitor_MayTinh'; Name = 'Monitor'; Project = 'STM_Monitor\STM_Monitor.csproj'; Platform = 'x86' }
}

# Không truyền -App (ví dụ bấm đúp build-all-apps.bat): hiện menu để chọn app cần build.
if (-not $PSBoundParameters.ContainsKey('App') -and -not $ResultFile) {
    $order = @('AvigilonPlate', 'AvigilonFireSmoke', 'KhaiThac', 'Server', 'Client', 'Monitor')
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
            $n = 0
            if (-not [int]::TryParse($token, [ref]$n) -or $n -lt 1 -or $n -gt $order.Count) { throw "Lựa chọn không hợp lệ: $token" }
            $picked += $order[$n - 1]
        }
        $App = @($picked | Select-Object -Unique)
    }
    if ($App.Count -gt 1 -and -not $Parallel) {
        $p = (Read-Host "Build cùng lúc cho nhanh? (y/N)").Trim()
        if ($p -match '^[Yy]') { $Parallel = $true }
    }
    Write-Host "Sẽ build: $($App -join ', ')" -ForegroundColor Yellow
}

# powershell -File nhận "A,B" thành một chuỗi nên tự tách rồi kiểm tra tên
$App = @($App -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$unknown = @($App | Where-Object { -not $apps.ContainsKey($_) })
if ($unknown) { throw "Không có app: $($unknown -join ', '). Chọn trong: $($apps.Keys -join ', ')" }

$results = @()
$sequential = $App

if ($Parallel) {
    $sequential = @()
    # Hai bản Avigilon chung project và thư mục obj nên nằm cùng một nhóm, chạy nối tiếp nhau.
    $groups = $App | Group-Object { if ($apps[$_].Edition) { 'Avigilon' } else { $_ } }
    $logs = Join-Path $dist 'logs'
    New-Item -ItemType Directory -Force $logs | Out-Null

    $running = foreach ($group in $groups) {
        $log = Join-Path $logs "$($group.Name).log"
        $result = Join-Path $logs "$($group.Name).result.csv"
        if (Test-Path -LiteralPath $result) { Remove-Item -LiteralPath $result -Force }
        # đường dẫn đặt trong ngoặc kép vì Start-Process không tự thêm
        $arguments = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"",
            '-App', ($group.Group -join ','), '-MSBuild', "`"$MSBuild`"", '-ResultFile', "`"$result`"")
        if ($NoProtect) { $arguments += '-NoProtect' }
        $process = Start-Process powershell.exe -PassThru -NoNewWindow -ArgumentList $arguments `
            -RedirectStandardOutput $log -RedirectStandardError (Join-Path $logs "$($group.Name).err.log")
        Write-Host "Đang build $($group.Group -join ', ') -> $log"
        [pscustomobject]@{ Process = $process; Apps = $group.Group; Result = $result; Log = $log }
    }

    foreach ($run in $running) {
        $run.Process.WaitForExit()
        if (Test-Path -LiteralPath $run.Result) { $results += Import-Csv -LiteralPath $run.Result -Encoding UTF8 }
        else {
            # tiến trình con chết trước khi ghi kết quả
            foreach ($key in $run.Apps) {
                $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; File = "Xem $($run.Log)" }
            }
        }
        Write-Host "Xong nhóm $($run.Apps -join ', ')"
    }
}

foreach ($key in $sequential) {
    $item = $apps[$key]
    $start = Get-Date
    Write-Host "`n########## $key ##########" -ForegroundColor Yellow
    try {
        $dir = (Resolve-Path (Join-Path $src $item.Dir)).Path
        if ($item.Edition) {
            & (Join-Path $avigilon 'Installer\build_all.ps1') -Edition $item.Edition -MSBuild $MSBuild -NoProtect:$NoProtect
        }
        else {
            & $MSBuild (Join-Path $dir $item.Project) -restore:false -nologo -v:m -p:Configuration=Release "-p:Platform=$($item.Platform)"
            if ($LASTEXITCODE -ne 0) { throw "Build $key lỗi" }
            & (Join-Path $dir 'Installer\Build-Package.ps1') -App $item.Name -NoProtect:$NoProtect
        }

        # chỉ lấy bộ cài vừa tạo trong lần chạy này, không lấy nhầm file cũ
        $setup = Get-ChildItem (Join-Path $dir 'Installer\Output') -Filter '*.exe' |
            Where-Object { $_.LastWriteTime -ge $start } |
            Sort-Object LastWriteTime -Descending | Select-Object -First 1
        if (-not $setup) { throw "Không thấy bộ cài mới của $key" }
        Copy-Item -LiteralPath $setup.FullName -Destination $dist -Force
        $results += [pscustomobject]@{ App = $key; Result = 'OK'; File = $setup.Name }
    }
    catch {
        Write-Host $_.Exception.Message -ForegroundColor Red
        $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; File = $_.Exception.Message }
    }
}

Write-Host "`nThư mục bộ cài: $dist" -ForegroundColor Green
$results | Format-Table -AutoSize -Wrap | Out-String | Write-Host
if ($ResultFile) { $results | Export-Csv -LiteralPath $ResultFile -NoTypeInformation -Encoding UTF8 }
if (@($results | Where-Object { $_.Result -eq 'LỖI' }).Count -gt 0) { exit 1 }
exit 0
