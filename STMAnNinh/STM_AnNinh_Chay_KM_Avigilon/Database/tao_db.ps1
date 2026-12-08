# Tạo database PostgreSQL và nạp schema (01_rbac, 02_tables, 03_partitions, 04_triggers).
#
# LƯU Ý: phần mềm xử lý (CMS-AIS) đã tự tạo và nâng cấp CSDL theo version: menu Hệ thống > Cấu hình CSDL
# (hoặc form hiện ra lúc khởi động) > "Tạo / nâng cấp CSDL". Script migrate nằm trong
# FaceRecognition\Data\Migrations\Vxxx__*.sql (nhúng trong exe, lịch sử ở tbl_schema_versions, module anninh_xuly).
# Script này chỉ còn dùng khi cần dựng CSDL bằng tay (không có phần mềm); CSDL dựng bằng script này
# khi mở bằng phần mềm sẽ được nâng cấp tiếp (V001 viết dạng idempotent, không mất dữ liệu).
# Các file 0x_*.sql ở đây KHÔNG còn được phần mềm đọc: thay đổi cấu trúc mới phải thêm file Vxxx mới.
# Chạy:  powershell -ExecutionPolicy Bypass -File Database\tao_db.ps1
# Tham số tùy chọn: -Server localhost -Port 5432 -User postgres -Database dbstmanninh -Recreate
# -Recreate: xóa database cũ (nếu có) rồi tạo lại. Không có -Recreate thì dừng nếu database đã tồn tại.
param(
    [string]$Server = "localhost",
    [int]$Port = 5432,
    [string]$User = "postgres",
    [string]$Database = "dbstmanninh",
    [switch]$Recreate,
    [string]$Psql = "C:\Program Files\PostgreSQL\18\bin\psql.exe"
)

if (-not (Test-Path $Psql)) { $Psql = (Get-Command psql -ErrorAction Stop).Source }

$secure = Read-Host "Mật khẩu PostgreSQL của user '$User'" -AsSecureString
$env:PGPASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
$env:PGCLIENTENCODING = "UTF8"

function Run-Psql([string]$db, [string[]]$extra) {
    & $Psql -h $Server -p $Port -U $User -d $db -v ON_ERROR_STOP=1 -q @extra
    if ($LASTEXITCODE -ne 0) { throw "psql lỗi (mã $LASTEXITCODE)" }
}

try {
    $exists = & $Psql -h $Server -p $Port -U $User -d postgres -Atc "select 1 from pg_database where datname = '$Database'"
    if ($LASTEXITCODE -ne 0) { throw "Không kết nối được PostgreSQL (kiểm tra server/port/user/mật khẩu)" }
    if ($exists -eq "1") {
        if (-not $Recreate) { throw "Database '$Database' đã tồn tại. Chạy lại với -Recreate để xóa và tạo lại." }
        Run-Psql "postgres" @("-c", "drop database `"$Database`" with (force)")
    }
    Run-Psql "postgres" @("-c", "create database `"$Database`" encoding 'UTF8'")

    foreach ($f in "01_rbac.sql", "02_tables.sql", "03_partitions.sql", "04_triggers.sql", "05_rbac_seed.sql", "07_seed_cau_hinh.sql", "09_thong_bao.sql", "12_index_bao_cao.sql", "13_boolean_flag_defaults.sql") {
        Write-Host "Nạp $f ..."
        Run-Psql $Database @("-f", (Join-Path $PSScriptRoot $f))
    }
    $n = & $Psql -h $Server -p $Port -U $User -d $Database -Atc "select count(*) from pg_tables where schemaname = 'public'"
    Write-Host "Xong. Database '$Database' có $n bảng (gồm các partition)."
    Write-Host "Chuyển dữ liệu từ SQL Server: dotnet run --project Tools\DbMigrator -- --sql <chuỗi SQL Server> --pg `"Host=$Server;Port=$Port;Database=$Database;Username=$User;Password=...`""
}
finally {
    Remove-Item Env:PGPASSWORD -ErrorAction SilentlyContinue
}
