# Mã hóa mật khẩu PostgreSQL theo đúng cách app đọc database.config (CryptorEngine, key "STM - 2011 - 1")
# rồi ghi vào thuộc tính password của file cấu hình.
# Chạy:  powershell -ExecutionPolicy Bypass -File Tools\MaHoaMatKhauDB.ps1 -Config "FaceRecognition\bin\x64\Debug\configFile\database.config"
# Có thể truyền nhiều file:  -Config a.config,b.config.  Thêm -User postgres để đổi luôn user.
param(
    [Parameter(Mandatory = $true)][string[]]$Config,
    [string]$User
)
# chạy từ cmd thì "a","b" tới đây thành một chuỗi "a,b": tách theo dấu phẩy
$Config = @($Config | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })

function Protect-Text([string]$text) {
    $md5 = [System.Security.Cryptography.MD5]::Create()
    $key = $md5.ComputeHash([Text.Encoding]::UTF8.GetBytes('Le Hong Thai STM - 2011 - 1'))
    $t = [System.Security.Cryptography.TripleDES]::Create()
    $t.Key = $key; $t.Mode = 'ECB'; $t.Padding = 'PKCS7'
    $b = [Text.Encoding]::UTF8.GetBytes($text)
    [Convert]::ToBase64String($t.CreateEncryptor().TransformFinalBlock($b, 0, $b.Length))
}

$secure = Read-Host "Mật khẩu PostgreSQL" -AsSecureString
$plain = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
$encPass = Protect-Text $plain
$encUser = if ($User) { Protect-Text $User } else { $null }

foreach ($path in $Config) {
    if (-not (Test-Path $path)) { Write-Warning "Không thấy file: $path"; continue }
    $text = [IO.File]::ReadAllText($path)
    $text = [regex]::Replace($text, '(<Password\s+password=")[^"]*(")', "`${1}$encPass`${2}")
    if ($encUser) { $text = [regex]::Replace($text, '(<UserName\s+username=")[^"]*(")', "`${1}$encUser`${2}") }
    [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding($true)))
    Write-Host "Đã cập nhật: $path"
}
