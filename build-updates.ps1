# Build file chạy đã bảo vệ để chép đè lên máy đã cài, vào D:\BienBac\Softwares\Khoqk\update\<phần mềm>\.
# Chạy:  powershell -ExecutionPolicy Bypass -File build-updates.ps1 [-App AvigilonPlate,AvigilonFireSmoke,KhaiThac,Server,Client,Monitor,Web]
# Chỉ chép exe khi sửa code. Đổi thư viện hoặc thêm file đi kèm thì dùng bộ cài (build-all-apps.ps1).
# Cần: Visual Studio (MSBuild), .NET Reactor có license; web cần Node.js. NuGet đã restore sẵn.
param(
    [string[]]$App,
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk\update',
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe'
)
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'STMAnNinh'

# File: tên thư mục con trong $Dist (hai bản Avigilon trùng tên exe nên phải tách thư mục).
$apps = [ordered]@{
    AvigilonPlate     = @{ Dir = 'STM_AnNinh_Chay_KM_Avigilon'; Project = 'FaceRecognition\STM_AnNinh.csproj'; Platform = 'x64'; Edition = 'Plate'
                           Out = 'FaceRecognition\bin\x64\Update_Plate'; Exe = 'CMS-AIS.exe'; Protected = 'Protected_Plate'; File = 'PlateRecognition' }
    AvigilonFireSmoke = @{ Dir = 'STM_AnNinh_Chay_KM_Avigilon'; Project = 'FaceRecognition\STM_AnNinh.csproj'; Platform = 'x64'; Edition = 'FireSmoke'
                           Out = 'FaceRecognition\bin\x64\Update_FireSmoke'; Exe = 'CMS-AIS.exe'; Protected = 'Protected_FireSmoke'; File = 'FireSmokeDetection' }
    KhaiThac          = @{ Dir = 'STM_KhaiThac_AnNinh_BTL*'; Project = 'FaceRecognition\STM_ANNINH_BaoCao.csproj'; Platform = 'x64'
                           Out = 'FaceRecognition\bin\x64\Release'; Exe = 'CMS-AIS_Client.exe'; Protected = 'Protected'; File = 'Reporting' }
    Server            = @{ Dir = 'STM_CanhBao_Server'; Project = 'STM_CanhBao\STM_CanhBao.csproj'; Platform = 'x86'
                           Out = 'STM_CanhBao\bin\x86\Release'; Exe = 'CMS-AIS_TT_ThietBi.exe'; Protected = 'Protected'; File = 'AlertServer' }
    Client            = @{ Dir = 'STM_CanhBao_Client'; Project = 'STM_CanhBao\STM_CanhBao.csproj'; Platform = 'x86'
                           Out = 'STM_CanhBao\bin\x86\Release'; Exe = 'CMS-AIS_TT_ThietBi_Client.exe'; Protected = 'Protected'; File = 'AlertClient' }
    Monitor           = @{ Dir = 'STM_Monitor_MayTinh'; Project = 'STM_Monitor\STM_Monitor.csproj'; Platform = 'x86'
                           Out = 'STM_Monitor\bin\x86\Release'; Exe = 'CMS-AIS_Monitor.exe'; Protected = 'Protected'; File = 'Monitor' }
    Web               = @{ Dir = 'WebAnNinh' }
}
$order = @($apps.Keys)

# Không truyền -App (bấm đúp build-updates.bat): hiện menu để chọn.
if (-not $App) {
    Write-Host "`nChọn phần mềm cần build bản cập nhật:" -ForegroundColor Cyan
    for ($i = 0; $i -lt $order.Count; $i++) { Write-Host ("  {0}. {1}" -f ($i + 1), $order[$i]) }
    Write-Host "  A. Tất cả"
    Write-Host "  Q. Thoát"
    $answer = (Read-Host "Nhập số (nhiều phần mềm cách nhau bằng dấu phẩy, ví dụ 1,3,6), A hoặc Q").Trim()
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
    Write-Host "Sẽ build: $($App -join ', ')" -ForegroundColor Yellow
}

# powershell -File nhận "A,B" thành một chuỗi nên tự tách rồi kiểm tra tên
$App = @($App -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$unknown = @($App | Where-Object { $order -notcontains $_ })
if ($unknown) { throw "Không có phần mềm: $($unknown -join ', '). Chọn trong: $($order -join ', ')" }

New-Item -ItemType Directory -Force $Dist | Out-Null
$Dist = (Resolve-Path -LiteralPath $Dist).Path

# Web không cài đặt: gói cập nhật chỉ có .exe và script chạy ẩn, giải nén đè lên thư mục đang chạy.
function Build-WebUpdate([string]$Dir) {
    Push-Location
    try { & (Join-Path $Dir 'build-exe.ps1') | Out-Host }
    finally { Pop-Location }
    $out = Join-Path $Dir 'dist\CMS-AIS_Web'
    $stage = Join-Path $env:TEMP 'cms-web-update'
    $root = Join-Path $stage 'CMS-AIS_Web'
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
    New-Item -ItemType Directory -Force (Join-Path $root 'startup') | Out-Null
    Copy-Item -LiteralPath (Join-Path $out 'CMS-AIS_Web.exe') $root
    Copy-Item -LiteralPath (Join-Path $out 'startup\start-web-hidden.vbs') (Join-Path $root 'startup')

    $rar = "$env:ProgramFiles\WinRAR\Rar.exe"
    $name = "CMS-AIS_Web_Update_$(Get-Date -Format yyyyMMdd)"
    if (Test-Path -LiteralPath $rar) {
        $file = Join-Path $Dist "$name.rar"
        if (Test-Path -LiteralPath $file) { Remove-Item -LiteralPath $file -Force }
        & $rar a -r -ep1 -idq $file $root | Out-Host
        if ($LASTEXITCODE -ne 0) { throw 'Nén gói web lỗi' }
    }
    else {
        $file = Join-Path $Dist "$name.zip"
        Compress-Archive -LiteralPath $root -DestinationPath $file -Force
    }
    Remove-Item -LiteralPath $stage -Recurse -Force
    return $file
}

function Build-ExeUpdate($Item, [string]$Dir) {
    $installer = Join-Path $Dir 'Installer'
    $target = Join-Path $Dist "$($Item.File)\$($Item.Exe)"
    # xóa bản lần trước: build lỗi thì không để lại file cũ cho người chép nhầm
    if (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Force }

    # thư viện đổi sau lần đóng bộ cài gần nhất thì chỉ chép file chạy sẽ thiếu DLL
    $packages = Join-Path (Split-Path (Join-Path $Dir $Item.Project)) 'packages.config'
    $setup = Get-ChildItem (Join-Path $installer 'Output') -Filter '*.exe' -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($setup -and (Test-Path -LiteralPath $packages) -and (Get-Item -LiteralPath $packages).LastWriteTime -gt $setup.LastWriteTime) {
        Write-Warning "packages.config đã đổi sau bộ cài gần nhất: nên phát hành bằng bộ cài đầy đủ."
    }

    $out = Join-Path $Dir $Item.Out
    $buildArgs = @((Join-Path $Dir $Item.Project), '-restore:false', '-nologo', '-v:m', '-p:Configuration=Release', "-p:Platform=$($Item.Platform)")
    if ($Item.Edition) { $buildArgs += "-p:Edition=$($Item.Edition)", "-p:OutputPath=$out\" }
    & $MSBuild @buildArgs | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'Build lỗi' }

    if ($Item.Edition) {
        # thư mục build riêng của bản tách thiếu DLL SilverSea không được tham chiếu: lấy đủ như khi đóng bộ cài
        & robocopy (Join-Path $Dir 'FaceRecognition\bin\x64\Release') $out 'SilverSea*.dll' /E /XC /XN /XO /NFL /NDL /NJH /NJS /NP | Out-Null
        if ($LASTEXITCODE -ge 8) { throw 'Bổ sung DLL SilverSea lỗi' }
        $global:LASTEXITCODE = 0
    }

    # bảo vệ vào Installer\Protected* rồi chỉ chép exe ra: .NET Reactor để .pdb cạnh file đích
    $protected = Join-Path $installer "$($Item.Protected)\$($Item.Exe)"
    & (Join-Path $installer 'Protect-Exe.ps1') -Source (Join-Path $out $Item.Exe) -Target $protected | Out-Host

    New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
    Copy-Item -LiteralPath $protected $target
    if ($Item.Edition) { Remove-Item -LiteralPath $out -Recurse -Force }
    return $target
}

$results = @()
foreach ($key in $App) {
    $item = $apps[$key]
    Write-Host "`n########## $key ##########" -ForegroundColor Yellow
    try {
        $dir = (Resolve-Path (Join-Path $src $item.Dir)).Path
        if ($key -eq 'Web') { $file = Build-WebUpdate $dir }
        else { $file = Build-ExeUpdate $item $dir }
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
if (@($results | Where-Object { $_.Result -eq 'LỖI' }).Count -gt 0) { exit 1 }
exit 0
