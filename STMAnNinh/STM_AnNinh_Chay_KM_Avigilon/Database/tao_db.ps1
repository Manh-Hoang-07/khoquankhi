# Dựng hoặc nâng cấp CSDL PostgreSQL của hệ thống STM An Ninh bằng tay (khi không dùng phần mềm CMS-AIS).
#
# Bình thường không cần script này: CMS-AIS tự tạo / nâng cấp CSDL (Hệ thống > Cấu hình CSDL > "Tạo / nâng cấp CSDL").
# Script chạy đúng các file Vxxx__*.sql trong thư mục này như CMS-AIS (cùng bảng lịch sử tbl_schema_versions,
# module anninh_xuly, cùng checksum), nên CSDL dựng bằng script này mở bằng CMS-AIS vẫn chạy và nâng cấp tiếp được.
#
# Script tự phân biệt tình trạng CSDL, không cần phân biệt:
#   - CSDL chưa có            -> tạo mới, chạy các version.
#   - CSDL cũ thiếu version   -> chạy các version còn thiếu.
#   - CSDL cũ có checksum lệch (script đã được gộp/sửa) -> cập nhật lại checksum trong lịch sử.
#   - CSDL cũ còn bảng relay tên cũ (tbl_speaker_relays), channel 'speaker' trong hàng đợi / cấu hình,
#     hoặc dòng lịch sử V003+ không còn script tương ứng (đã gộp vào V001/V002)
#     -> migrate trong cùng giao dịch: rename bảng, đổi channel, sửa mô tả quyền, dọn lịch sử.
# Mọi thay đổi chạy trong MỘT giao dịch: lỗi thì không có gì được áp dụng.
#
# Chạy:  powershell -ExecutionPolicy Bypass -File Database\tao_db.ps1
#        hoặc double-click Chay_CSDL.bat trong thư mục này.
# Tham số tùy chọn: -Server localhost -Port 5432 -User postgres -Database dbstmanninh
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
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch { }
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
    if ($current -gt $latest) {
        $extra = @($applied.Keys | Where-Object { $_ -gt $latest })
        if ($extra.Count -gt 0) { throw "CSDL đang ở version $current, có các version $extra mới hơn các script ở đây (tối đa $latest)." }
    }

    # --- Phát hiện CSDL cũ cần migrate (bảng relay tên cũ, channel 'speaker', lịch sử có version không còn script) ---
    $hasOldRelay = $false; $hasNewRelay = $false
    $speakerRows = "0"; $speakerCfg = "0"; $stalePerm = "0"
    $hasHistory = (Invoke-Psql $Database @("-c", "select to_regclass('tbl_schema_versions') is not null")) -eq "t"
    if ($hasHistory) {
        $hasOldRelay = (Invoke-Psql $Database @("-c", "select to_regclass('tbl_speaker_relays') is not null")) -eq "t"
        $hasNewRelay = (Invoke-Psql $Database @("-c", "select to_regclass('tbl_io_alert_relays') is not null")) -eq "t"
        $speakerRows = Invoke-Psql $Database @("-c", "select count(*) from tbl_notify_queue where channel = 'speaker'")
        $speakerCfg = Invoke-Psql $Database @("-c", "select count(*) from tbl_notify_channel_config where channel = 'speaker'")
        $stalePerm = Invoke-Psql $Database @("-c", "select count(*) from tbl_permissions where code = 'camera.manage' and description like '%loa%'")
    }
    $staleHist = @()
    if ($hasHistory) {
        $validVersions = $scripts | ForEach-Object Version
        $staleHist = @($applied.Keys | Where-Object { $_ -gt $latest -or $validVersions -notcontains $_ })
    }
    $needMigrate = $hasOldRelay -or [int]$speakerRows -gt 0 -or [int]$speakerCfg -gt 0 -or $stalePerm -ne "0" -or $staleHist.Count -gt 0

    # --- Script Vxxx chưa áp dụng; checksum lệch chỉ áp dụng được khi script chưa từng áp dụng ---
    $pending = @()
    $checksumFix = @()
    foreach ($s in $scripts) {
        if ($applied.ContainsKey($s.Version)) {
            if ($applied[$s.Version] -ne $s.Checksum) {
                if ($needMigrate) {
                    # CSDL cũ đã migrate: script đã được gộp / đổi nội dung có chủ đích -> ghi lại checksum
                    $checksumFix += $s
                } else {
                    throw "V$('{0:000}' -f $s.Version)__$($s.Name) đã áp dụng nhưng nội dung đã bị sửa (checksum khác). Không sửa script cũ; thêm version mới."
                }
            }
        } else { $pending += $s }
    }

    # --- Mọi việc trong MỘT giao dịch: lỗi thì không có gì được áp dụng ---
    $nothing = ($pending.Count -eq 0 -and -not $needMigrate -and $checksumFix.Count -eq 0)
    if ($nothing) {
        Write-Host "CSDL $Database đã ở version $current (mới nhất)."
    } else {
        $sb = New-Object Text.StringBuilder
        [void]$sb.AppendLine("begin;")
        [void]$sb.AppendLine("select pg_advisory_xact_lock(hashtext('stm_migrate_$Module'));")
        [void]$sb.AppendLine("create table if not exists tbl_schema_versions (module varchar(50) not null, version integer not null, name varchar(200) not null, checksum varchar(64) not null, applied_at timestamp not null default now(), primary key (module, version));")
        if ($needMigrate) {
            if ($hasOldRelay -and $hasNewRelay) { throw "Có CẢ tbl_speaker_relays lẫn tbl_io_alert_relays. Không tự gộp: kiểm tra tay rồi chạy lại." }
            [void]$sb.AppendLine("\echo --- Migrate CSDL cũ: relay loa -> relay bộ IO ---")
            if ($hasOldRelay) {
                [void]$sb.AppendLine("alter table tbl_speaker_relays rename to tbl_io_alert_relays;")
                [void]$sb.AppendLine("alter index if exists ix_tbl_speaker_relays_module rename to ix_tbl_io_alert_relays_module;")
            }
            if ([int]$speakerRows -gt 0) { [void]$sb.AppendLine("update tbl_notify_queue set channel = 'io_module' where channel = 'speaker';") }
            if ([int]$speakerCfg -gt 0) { [void]$sb.AppendLine("update tbl_notify_channel_config set channel = 'io_module' where channel = 'speaker';") }
            if ([int]$stalePerm -gt 0) { [void]$sb.AppendLine("update tbl_permissions set description = 'Thiết lập camera, bộ IO, kênh ra cảnh báo (CMS-AIS)' where code = 'camera.manage';") }
            foreach ($v in $staleHist) {
                [void]$sb.AppendLine("delete from tbl_schema_versions where module = '$Module' and version = $v;")
            }
        }
        foreach ($s in $checksumFix) {
            [void]$sb.AppendLine("update tbl_schema_versions set checksum = '$($s.Checksum)' where module = '$Module' and version = $($s.Version);")
        }
        foreach ($s in $pending) {
            [void]$sb.AppendLine("\echo Áp dụng V$('{0:000}' -f $s.Version)__$($s.Name)")
            [void]$sb.AppendLine("\i '$($s.Path.Replace('\', '/').Replace("'", "''"))'")
            [void]$sb.AppendLine("insert into tbl_schema_versions (module, version, name, checksum) values ('$Module', $($s.Version), '$($s.Name)', '$($s.Checksum)');")
        }
        [void]$sb.AppendLine("commit;")
        $tmp = [IO.Path]::GetTempFileName()
        [IO.File]::WriteAllText($tmp, $sb.ToString(), (New-Object Text.UTF8Encoding $false))
        if ($needMigrate) { Write-Host "CSDL cũ: sẽ migrate (bảng relay, channel 'speaker', $($staleHist.Count) dòng lịch sử cũ) + áp dụng $($pending.Count) version + cập nhật $($checksumFix.Count) checksum." }
        Invoke-Psql $Database @("-f", $tmp) | Write-Host
    }

    Write-Host "Tạo partition tháng cho bảng sự kiện ..."
    Invoke-Psql $Database @("-c", "select fn_create_all_event_partitions(12)") | Out-Null

    $n = Invoke-Psql $Database @("-c", "select count(*) from pg_tables where schemaname = 'public'")
    $final = Invoke-Psql $Database @("-c", "select max(version) from tbl_schema_versions where module = '$Module'")
    Write-Host "Xong. CSDL $Database ở version $final, có $n bảng (gồm các partition). Tài khoản quản trị: admin / 123456 (đổi ngay)."
}
finally {
    if ($tmp) { Remove-Item $tmp -ErrorAction SilentlyContinue }
    Remove-Item Env:PGPASSWORD, Env:PGOPTIONS -ErrorAction SilentlyContinue
}
