# Chạy bộ test repository trên PostgreSQL thật (database tạm, tự tạo và tự xóa).
#
#   powershell -ExecutionPolicy Bypass -File Tests\chay_test.ps1
#   Tham số tùy chọn: -Server localhost -Port 5432 -User postgres
#   Mặc định lấy user/mật khẩu từ file database.config của app (đã mã hóa CryptorEngine) nếu tìm thấy,
#   nếu không thì hỏi mật khẩu. Mật khẩu chỉ nằm trong biến môi trường của tiến trình này.
param(
    [string]$Server = "localhost",
    [int]$Port = 5432,
    [string]$User = "",
    [string]$Config = "",
    [string]$Filter = ""
)

$root = Split-Path -Parent $PSScriptRoot

function Unprotect-Config([string]$cipher) {
    $md5 = [Security.Cryptography.MD5]::Create()
    $key = $md5.ComputeHash([Text.Encoding]::UTF8.GetBytes('Le Hong Thai STM - 2011 - 1'))
    $t = [Security.Cryptography.TripleDES]::Create(); $t.Key = $key; $t.Mode = 'ECB'; $t.Padding = 'PKCS7'
    $d = [Convert]::FromBase64String($cipher)
    [Text.Encoding]::UTF8.GetString($t.CreateDecryptor().TransformFinalBlock($d, 0, $d.Length))
}

if (-not $Config) {
    $Config = Get-ChildItem -Path (Join-Path $root "FaceRecognition") -Recurse -Filter database.config -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -match 'configFile' } | Select-Object -First 1 -ExpandProperty FullName
}

$password = $null
if ($Config -and (Test-Path $Config) -and -not $User) {
    $xml = Get-Content $Config -Raw
    $User = Unprotect-Config ([regex]::Match($xml, 'username="([^"]*)"').Groups[1].Value)
    $password = Unprotect-Config ([regex]::Match($xml, 'password="([^"]*)"').Groups[1].Value)
    Write-Host "Dùng tài khoản '$User' từ $Config"
}
if (-not $password) {
    if (-not $User) { $User = "postgres" }
    $secure = Read-Host "Mật khẩu PostgreSQL của '$User'" -AsSecureString
    $password = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
}

$env:STM_TEST_PG = "Host=$Server;Port=$Port;Database=postgres;Username=$User;Password=$password"
try {
    $args = @("test", (Join-Path $PSScriptRoot "STM.Data.Tests"), "--nologo", "--logger", "console;verbosity=normal")
    if ($Filter) { $args += @("--filter", $Filter) }
    & dotnet @args
    exit $LASTEXITCODE
}
finally {
    Remove-Item Env:\STM_TEST_PG -ErrorAction SilentlyContinue
}
