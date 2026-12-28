# Bảo vệ một file .exe bằng .NET Reactor, chống dịch ngược. File gốc giữ nguyên.
# Chạy:  powershell -ExecutionPolicy Bypass -File Protect-Exe.ps1 -Source <file .exe> -Target <file ra>
# Không đổi tên class / thuộc tính (-obfuscation 0): phần mềm đọc JSON và CSDL theo tên nên đổi tên sẽ hỏng.
# Cần .NET Reactor đã kích hoạt license; bản dùng thử bị từ chối (-licensed) vì file tạo ra không phát hành được.
param(
    [Parameter(Mandatory = $true)][string]$Source,
    [Parameter(Mandatory = $true)][string]$Target,
    [string]$Reactor = "${env:ProgramFiles(x86)}\Eziriz\.NET Reactor\dotNET_Reactor.Console.exe"
)
$ErrorActionPreference = 'Stop'
if (-not (Test-Path -LiteralPath $Reactor)) { throw "Không thấy .NET Reactor: $Reactor" }
$Source = (Resolve-Path -LiteralPath $Source).Path
$Target = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Target)
if ($Source -eq $Target) { throw 'File ra phải khác file gốc.' }

New-Item -ItemType Directory -Force (Split-Path $Target) | Out-Null
# xóa bản cũ để lỗi giữa chừng không để lại file lần trước cho bộ cài lấy nhầm
if (Test-Path -LiteralPath $Target) { Remove-Item -LiteralPath $Target -Force }

$thamSo = @(
    '-file', "`"$Source`"", '-targetfile', "`"$Target`"", '-licensed', '-nodialog', '-quiet',
    '-necrobit', '0', '-suppressildasm', '1', '-antitamp', '1', '-control_flow', '1', '-flow_level', '9',
    '-stringencryption', '1', '-resourceencryption', '1', '-obfuscation', '0'
)
# Thư viện SilverSea (kể cả bản ngôn ngữ trong en-US, vi, vi-VN) là của công ty, không được giao ra ngoài:
# nhúng hết vào file exe, bộ cài loại các file này ra (xem ProtectedExe.iss).
$srcDir = Split-Path $Source
$silverSea = @(Get-ChildItem -LiteralPath $srcDir -File -Filter 'SilverSea*.dll') +
    @(Get-ChildItem -LiteralPath $srcDir -Directory | ForEach-Object { Get-ChildItem -LiteralPath $_.FullName -File -Filter 'SilverSea*.resources.dll' })
if (-not $silverSea) { throw "Không thấy DLL SilverSea cạnh $Source để nhúng vào file chạy." }
$thamSo += '-embed', '1', '-files', "`"$($silverSea.FullName -join ';')`""
Write-Host "Nhúng $($silverSea.Count) file SilverSea vào $(Split-Path $Source -Leaf)"
$p = Start-Process -FilePath $Reactor -ArgumentList $thamSo -Wait -PassThru -NoNewWindow
if ($p.ExitCode -eq 101) { throw '.NET Reactor chưa kích hoạt license nên không bảo vệ được. Kích hoạt license rồi chạy lại.' }
if ($p.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $Target)) { throw ".NET Reactor lỗi (mã $($p.ExitCode)): $Source" }
Write-Host "Đã bảo vệ: $Target"
