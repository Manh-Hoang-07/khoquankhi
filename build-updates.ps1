# Build gói cập nhật nhỏ (chỉ file chạy đã bảo vệ) vào D:\BienBac\Softwares\Khoqk\Updates.
# Chạy:  powershell -ExecutionPolicy Bypass -File build-updates.ps1 [-App AvigilonPlate,AvigilonFireSmoke,KhaiThac,Server,Client,Monitor,Web]
# Gói cập nhật chỉ dùng khi sửa code. Đổi thư viện hoặc thêm file đi kèm thì dùng bộ cài (build-all-apps.ps1).
# Cần: Visual Studio (MSBuild), Inno Setup 6, .NET Reactor có license; web cần Node.js. NuGet đã restore sẵn.
param(
    [string[]]$App,
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk\Updates',
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [string]$Iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
)
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'STMAnNinh'

# Guid: AppId của bộ cài đầy đủ (Installer\*.iss), gói cập nhật dựa vào đó để tìm thư mục đã cài.
$apps = [ordered]@{
    AvigilonPlate     = @{ Dir = 'STM_AnNinh_Chay_KM_Avigilon'; Project = 'FaceRecognition\STM_AnNinh.csproj'; Platform = 'x64'; Edition = 'Plate'
                           Out = 'FaceRecognition\bin\x64\Update_Plate'; Exe = 'CMS-AIS.exe'; Iss = 'CMS-AIS.iss'; Protected = 'Protected_Plate'
                           Guid = '6F0B7C1E-3D0A-4C57-9B6E-2A9D4E51C7B4'; Title = 'CMS-AIS - Nhận diện biển số'; File = 'PlateRecognition' }
    AvigilonFireSmoke = @{ Dir = 'STM_AnNinh_Chay_KM_Avigilon'; Project = 'FaceRecognition\STM_AnNinh.csproj'; Platform = 'x64'; Edition = 'FireSmoke'
                           Out = 'FaceRecognition\bin\x64\Update_FireSmoke'; Exe = 'CMS-AIS.exe'; Iss = 'CMS-AIS.iss'; Protected = 'Protected_FireSmoke'
                           Guid = '6F0B7C1E-3D0A-4C57-9B6E-2A9D4E51C7B5'; Title = 'CMS-AIS - Nhận dạng khói, cháy'; File = 'FireSmokeDetection' }
    KhaiThac          = @{ Dir = 'STM_KhaiThac_AnNinh_BTL*'; Project = 'FaceRecognition\STM_ANNINH_BaoCao.csproj'; Platform = 'x64'
                           Out = 'FaceRecognition\bin\x64\Release'; Exe = 'CMS-AIS_Client.exe'; Iss = 'CMS-AIS_Client.iss'; Protected = 'Protected'
                           Guid = 'B3A94D72-8E15-4F6A-A0C9-71D2E5B83F40'; Title = 'CMS-AIS - Khai thác'; File = 'Reporting' }
    Server            = @{ Dir = 'STM_CanhBao_Server'; Project = 'STM_CanhBao\STM_CanhBao.csproj'; Platform = 'x86'
                           Out = 'STM_CanhBao\bin\x86\Release'; Exe = 'CMS-AIS_TT_ThietBi.exe'; Iss = 'Setup.iss'; Protected = 'Protected'
                           Guid = 'C1D7E2A4-5B60-4C8F-9A13-E2F4B6D80A51'; Title = 'CMS-AIS - Cảnh báo Server'; File = 'AlertServer' }
    Client            = @{ Dir = 'STM_CanhBao_Client'; Project = 'STM_CanhBao\STM_CanhBao.csproj'; Platform = 'x86'
                           Out = 'STM_CanhBao\bin\x86\Release'; Exe = 'CMS-AIS_TT_ThietBi_Client.exe'; Iss = 'Setup.iss'; Protected = 'Protected'
                           Guid = 'D8A35F19-2C74-4E0B-8B6A-5F19C3E7A264'; Title = 'CMS-AIS - Cảnh báo Client'; File = 'AlertClient' }
    Monitor           = @{ Dir = 'STM_Monitor_MayTinh'; Project = 'STM_Monitor\STM_Monitor.csproj'; Platform = 'x86'
                           Out = 'STM_Monitor\bin\x86\Release'; Exe = 'CMS-AIS_Monitor.exe'; Iss = 'Setup.iss'; Protected = 'Protected'
                           Guid = 'E4F62B8D-91A5-4D37-BC20-7A8E1D54F9C3'; Title = 'CMS-AIS - Monitor'; File = 'Monitor' }
    Web               = @{ Dir = 'WebAnNinh' }
}
$order = @($apps.Keys)

# Không truyền -App (bấm đúp build-updates.bat): hiện menu để chọn.
if (-not $App) {
    Write-Host "`nChọn phần mềm cần build gói cập nhật:" -ForegroundColor Cyan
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

function New-EmptyDirectory([string]$Path) {
    if (Test-Path -LiteralPath $Path) { Remove-Item -LiteralPath $Path -Recurse -Force }
    New-Item -ItemType Directory -Force $Path | Out-Null
}

# Web không cài đặt: gói cập nhật chỉ có .exe và script chạy ẩn, giải nén đè lên thư mục đang chạy.
function Build-WebUpdate([string]$Dir, [string]$Stage) {
    Push-Location
    try { & (Join-Path $Dir 'build-exe.ps1') | Out-Host }
    finally { Pop-Location }
    $out = Join-Path $Dir 'dist\CMS-AIS_Web'
    $root = Join-Path $Stage 'CMS-AIS_Web'
    New-EmptyDirectory (Join-Path $root 'startup')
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
    return $file
}

function Build-DesktopUpdate($Item, [string]$Dir, [string]$Stage) {
    $installer = Join-Path $Dir 'Installer'
    $iss = Join-Path $installer $Item.Iss
    if (-not (Select-String -LiteralPath $iss -SimpleMatch $Item.Guid -Quiet)) {
        throw "AppId trong build-updates.ps1 không khớp $iss"
    }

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

    $protected = Join-Path $installer "$($Item.Protected)\$($Item.Exe)"
    & (Join-Path $installer 'Protect-Exe.ps1') -Source (Join-Path $out $Item.Exe) -Target $protected | Out-Host

    New-EmptyDirectory $Stage
    Copy-Item -LiteralPath $protected $Stage
    Copy-Item -LiteralPath (Join-Path $out "$($Item.Exe).config") $Stage
    $resources = [IO.Path]::GetFileNameWithoutExtension($Item.Exe) + '.resources.dll'
    foreach ($culture in 'en-US', 'vi', 'vi-VN') {
        $file = Join-Path $out "$culture\$resources"
        if (Test-Path -LiteralPath $file) {
            New-Item -ItemType Directory -Force (Join-Path $Stage $culture) | Out-Null
            Copy-Item -LiteralPath $file (Join-Path $Stage $culture)
        }
    }

    $version = [Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $out $Item.Exe))
    $version = '{0}.{1}.{2}.{3}' -f $version.FileMajorPart, $version.FileMinorPart, $version.FileBuildPart, $version.FilePrivatePart
    $name = "CMS-AIS_$($Item.File)_Update_$version"
    $isl = Join-Path $src 'STM_AnNinh_Chay_KM_Avigilon\Installer\Vietnamese.isl'
    & $Iscc /Q "/DAppGuid=$($Item.Guid)" "/DAppName=$($Item.Title)" "/DAppVersion=$version" "/DExeName=$($Item.Exe)" `
        "/DStage=$Stage" "/DOutDir=$Dist" "/DOutName=$name" "/DIsl=$isl" (Join-Path $PSScriptRoot 'update-package.iss') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'Đóng gói lỗi' }

    if ($Item.Edition) { Remove-Item -LiteralPath $out -Recurse -Force }
    return (Join-Path $Dist "$name.exe")
}

$results = @()
foreach ($key in $App) {
    $item = $apps[$key]
    Write-Host "`n########## $key ##########" -ForegroundColor Yellow
    $stage = Join-Path $env:TEMP "cms-update\$key"
    try {
        $dir = (Resolve-Path (Join-Path $src $item.Dir)).Path
        if ($key -eq 'Web') { $file = Build-WebUpdate $dir $stage }
        else { $file = Build-DesktopUpdate $item $dir $stage }
        $size = '{0:N1} MB' -f ((Get-Item -LiteralPath $file).Length / 1MB)
        $results += [pscustomobject]@{ App = $key; Result = 'OK'; Size = $size; File = Split-Path $file -Leaf }
    }
    catch {
        Write-Host $_.Exception.Message -ForegroundColor Red
        $results += [pscustomobject]@{ App = $key; Result = 'LỖI'; Size = ''; File = $_.Exception.Message }
    }
    finally {
        if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
    }
}

Write-Host "`nThư mục gói cập nhật: $Dist" -ForegroundColor Green
$results | Format-Table -AutoSize -Wrap | Out-String | Write-Host
if (@($results | Where-Object { $_.Result -eq 'LỖI' }).Count -gt 0) { exit 1 }
exit 0
