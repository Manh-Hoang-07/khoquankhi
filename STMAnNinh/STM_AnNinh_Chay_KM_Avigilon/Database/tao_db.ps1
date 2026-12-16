# Dựng CSDL PostgreSQL của hệ thống STM An Ninh bằng tay (khi không dùng phần mềm CMS-AIS để tạo).
#
# Bình thường không cần script này: CMS-AIS tự tạo / nâng cấp CSDL (Hệ thống > Cấu hình CSDL > "Tạo / nâng cấp CSDL").
# Script chạy đúng các file Vxxx__*.sql trong thư mục này như CMS-AIS (cùng bảng lịch sử tbl_schema_versions,
# module anninh_xuly, cùng checksum), nên CSDL dựng bằng script này mở bằng CMS-AIS vẫn chạy và nâng cấp tiếp được.
#
# Chạy:  powershell -ExecutionPolicy Bypass -File Database\tao_db.ps1
# Tham số tùy chọn: -Server localhost -Port 5432 -User postgres -Database dbstmanninh
#   CSDL chưa có thì tạo mới; đã có thì chỉ chạy các version còn thiếu.
param(
    [string]$Server = "localhost",
    [int]$Port = 5432,
    [string]$User = "postgres",
    [string]$Database = "dbstmanninh",
    [string]$Psql = ""
)

$ErrorActionPreference = "Stop"
$Module = "anninh_xuly"

if (-not $Psql) {
    $found = Get-ChildItem "C:\Program Files\PostgreSQL\*\bin\psql.exe" -ErrorAction SilentlyContinue | Sort-Object FullName -Descending | Select-Object -First 1
    $Psql = if ($found) { $found.FullName } else { (Get-Command psql).Source }
}

# Checksum giống Migrator.cs: SHA-256 (UTF-8) của nội dung đã đổi CRLF -> LF và bỏ khoảng trắng đầu/cuối
function Get-ScriptChecksum([string]$path) {
    $text = [IO.File]::ReadAllText($path, [Text.Encoding]::UTF8).Replace("`r`n", "`n").Trim()
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return (($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($text)) | ForEach-Object { $_.ToString("x2") }) -join "") }
    finally { $sha.Dispose() }
}

# Thông báo của psql đi ra stderr: in ra màn hình, chỉ coi là lỗi khi psql trả mã khác 0
function Invoke-Psql([string]$db, [string[]]$extra) {
    $old = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    try { $out = & $Psql -h $Server -p $Port -U $User -d $db -v ON_ERROR_STOP=1 -X -q -At @extra 2>&1 }
    finally { $ErrorActionPreference = $old }
    $out | Where-Object { $_ -is [Management.Automation.ErrorRecord] } | ForEach-Object { Write-Host $_.ToString() }
    if ($LASTEXITCODE -ne 0) { throw "psql lỗi (mã $LASTEXITCODE)" }
    return $out | Where-Object { $_ -isnot [Management.Automation.ErrorRecord] }
}

$scripts = Get-ChildItem $PSScriptRoot -Filter "V*__*.sql" | ForEach-Object {
    if ($_.Name -match '^V(\d+)__(.+)\.sql$') {
        # tên được ghép vào câu SQL và lệnh \echo của psql (psql chạy lệnh shell trong dấu `): chỉ nhận chữ, số, gạch dưới
        $version, $name = [int]$Matches[1], $Matches[2]
        if ($name -notmatch '\A[A-Za-z0-9_]+\z') { throw "Tên file '$($_.Name)' không hợp lệ: phần sau V<số>__ chỉ gồm chữ không dấu, số và gạch dưới." }
        [pscustomobject]@{ Version = $version; Name = $name; Path = $_.FullName; Checksum = Get-ScriptChecksum $_.FullName }
    }
} | Sort-Object Version
if (-not $scripts) { throw "Không có file Vxxx__*.sql trong $PSScriptRoot" }

$secure = Read-Host "Mật khẩu PostgreSQL của user '$User'" -AsSecureString
$env:PGPASSWORD = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
$env:PGCLIENTENCODING = "UTF8"
$env:PGOPTIONS = "-c client_min_messages=warning"
$tmp = $null

try {
    $exists = Invoke-Psql "postgres" @("-c", "select 1 from pg_database where datname = '$($Database.Replace("'", "''"))'")
    if ($exists -ne "1") {
        Write-Host "Tạo CSDL $Database ..."
        Invoke-Psql "postgres" @("-c", "create database `"$($Database.Replace('"', '""'))`" encoding 'UTF8' template template0") | Out-Null
    }

    # version đã áp dụng (bảng lịch sử chưa có = chưa áp dụng gì)
    $applied = @{}
    if ((Invoke-Psql $Database @("-c", "select to_regclass('tbl_schema_versions') is not null")) -eq "t") {
        $rows = Invoke-Psql $Database @("-c", "select version || '|' || checksum from tbl_schema_versions where module = '$Module'")
        foreach ($r in @($rows)) { if ($r) { $v, $c = $r.Split('|'); $applied[[int]$v] = $c } }
    }

    $latest = ($scripts | Measure-Object Version -Maximum).Maximum
    $current = if ($applied.Count) { ($applied.Keys | Measure-Object -Maximum).Maximum } else { 0 }
    if ($current -gt $latest) { throw "CSDL đang ở version $current, mới hơn các script ở đây (tối đa $latest)." }

    $pending = @()
    foreach ($s in $scripts) {
        if ($applied.ContainsKey($s.Version)) {
            if ($applied[$s.Version] -ne $s.Checksum) { throw "V$('{0:000}' -f $s.Version)__$($s.Name) đã áp dụng nhưng nội dung đã bị sửa (checksum khác). Không sửa script cũ; thêm version mới." }
        } else { $pending += $s }
    }

    if ($pending.Count -eq 0) {
        Write-Host "CSDL $Database đã ở version $current (mới nhất)."
    } else {
        # mọi version còn thiếu chạy trong MỘT giao dịch: lỗi thì không có gì được áp dụng
        $sb = New-Object Text.StringBuilder
        [void]$sb.AppendLine("begin;")
        [void]$sb.AppendLine("select pg_advisory_xact_lock(hashtext('stm_migrate_$Module'));")
        [void]$sb.AppendLine("create table if not exists tbl_schema_versions (module varchar(50) not null, version integer not null, name varchar(200) not null, checksum varchar(64) not null, applied_at timestamp not null default now(), primary key (module, version));")
        foreach ($s in $pending) {
            [void]$sb.AppendLine("\echo Áp dụng V$('{0:000}' -f $s.Version)__$($s.Name)")
            [void]$sb.AppendLine("\i '$($s.Path.Replace('\', '/').Replace("'", "''"))'")
            [void]$sb.AppendLine("insert into tbl_schema_versions (module, version, name, checksum) values ('$Module', $($s.Version), '$($s.Name)', '$($s.Checksum)');")
        }
        [void]$sb.AppendLine("commit;")
        $tmp = [IO.Path]::GetTempFileName()
        [IO.File]::WriteAllText($tmp, $sb.ToString(), (New-Object Text.UTF8Encoding $false))
        Invoke-Psql $Database @("-f", $tmp) | Write-Host
    }

    Write-Host "Tạo partition tháng cho bảng sự kiện ..."
    Invoke-Psql $Database @("-c", "select fn_create_all_event_partitions(12)") | Out-Null

    $n = Invoke-Psql $Database @("-c", "select count(*) from pg_tables where schemaname = 'public'")
    Write-Host "Xong. CSDL $Database ở version $latest, có $n bảng (gồm các partition). Tài khoản quản trị: admin / 123456 (đổi ngay)."
}
finally {
    if ($tmp) { Remove-Item $tmp -ErrorAction SilentlyContinue }
    Remove-Item Env:PGPASSWORD, Env:PGOPTIONS -ErrorAction SilentlyContinue
}
