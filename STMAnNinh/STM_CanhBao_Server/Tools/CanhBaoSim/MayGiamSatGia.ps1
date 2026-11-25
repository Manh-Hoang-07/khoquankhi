<#
Máy giám sát giả: thay phần mềm STM_Monitor (agent chạy trên máy được giám sát) khi test, vì agent thật cần đăng ký bản quyền.
Cứ vài giây ghi CPU/RAM/ổ đĩa THẬT của máy này (mạng: số giả) vào tbl_monitored_computers đúng định dạng agent thật
("23%", "5.2 Mbps", "120.50/250.00(GB)"). STM_CanhBao_Server chỉ hiện thông số nếu dòng được cập nhật trong 10 giây gần nhất,
nên phải để script chạy liên tục.

Dùng:   powershell -File MayGiamSatGia.ps1                      (mã máy 9001, DB dbstmanninh, user postgres, hỏi mật khẩu)
        powershell -File MayGiamSatGia.ps1 -Code 9001 -Minutes 60
Mật khẩu PostgreSQL lấy từ biến môi trường PGPASSWORD, nếu chưa có thì hỏi.
Dừng: Ctrl+C (hoặc đóng cửa sổ). Máy mã số phải đã khai báo trong tbl_monitored_computers (script 08_du_lieu_test_canhbao.sql).
#>
param(
    [int]$Code = 9001,
    [string]$Server = "localhost",
    [int]$Port = 5432,
    [string]$Database = "dbstmanninh",
    [string]$User = "postgres",
    [int]$IntervalSeconds = 3,
    [int]$Minutes = 0,           # 0 = chạy mãi
    [string]$Psql = "C:\Program Files\PostgreSQL\18\bin\psql.exe"
)

if (-not (Test-Path $Psql)) { $Psql = (Get-Command psql -ErrorAction Stop).Source }
if (-not $env:PGPASSWORD) {
    $secure = Read-Host "Mật khẩu PostgreSQL của user '$User'" -AsSecureString
    $env:PGPASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
}
$env:PGCLIENTENCODING = "UTF8"

function Disk([string]$letter) {
    $d = Get-PSDrive -Name $letter -ErrorAction SilentlyContinue
    if (-not $d -or $null -eq $d.Free) { return "" }
    $total = ($d.Used + $d.Free) / 1GB; $used = $d.Used / 1GB
    return ("{0:N2}/{1:N2}(GB)" -f $used, $total)
}

$rnd = New-Object System.Random
$tmpSql = Join-Path $env:TEMP ("maygiamsatgia_" + $PID + ".sql")   # SQL ghi ra file UTF-8 rồi nạp bằng -f (tham số/stdin làm hỏng dấu tiếng Việt)
$end = if ($Minutes -gt 0) { (Get-Date).AddMinutes($Minutes) } else { [DateTime]::MaxValue }
Write-Host "Máy giám sát giả mã $Code -> $Database@$Server (Ctrl+C để dừng)"
$updated = 0
while ((Get-Date) -lt $end) {
    $cpu = [int](Get-CimInstance Win32_Processor | Measure-Object -Property LoadPercentage -Average).Average
    $os  = Get-CimInstance Win32_OperatingSystem
    $ram = [int](100 * ($os.TotalVisibleMemorySize - $os.FreePhysicalMemory) / $os.TotalVisibleMemorySize)
    $ssd = Disk "C"; $data = Disk "D"; if ($data -eq "") { $data = $ssd }
    $down = ("{0:N1} Mbps" -f ($rnd.NextDouble() * 8)); $up = ("{0:N1} Mbps" -f ($rnd.NextDouble() * 3))

    $sql = "update tbl_monitored_computers set updated_at = localtimestamp, cpu_status = '$cpu%', ram_status = '$ram%', " +
           "download_status = '$down', upload_status = '$up', ssd_disk_status = '$ssd', data_disk_status = '$data', " +
           "software1_name = 'STM An ninh', software1_status = 'STM An ninh đang chạy', " +
           "software2_name = 'STM Canh bao', software2_status = 'STM Canh bao đang chạy', " +
           "software3_name = '', software3_status = '' where computer_code = $Code"
    [IO.File]::WriteAllText($tmpSql, $sql, (New-Object Text.UTF8Encoding($false)))
    $out = & $Psql -h $Server -p $Port -U $User -d $Database -At -f $tmpSql 2>&1
    if ($LASTEXITCODE -ne 0) { Write-Host "Lỗi ghi DB: $out"; Start-Sleep -Seconds 5; continue }
    if ($out -match "UPDATE 0") { Write-Host "Chưa có máy mã số $Code trong tbl_monitored_computers"; break }
    $updated++
    if ($updated % 10 -eq 1) { Write-Host ("{0}  CPU {1}%  RAM {2}%  SSD {3}" -f (Get-Date -Format HH:mm:ss), $cpu, $ram, $ssd) }
    Start-Sleep -Seconds $IntervalSeconds
}
