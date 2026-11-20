// Chuyển dữ liệu SQL Server (DBSTMANNINH_KhoQuanKhi) -> PostgreSQL theo Database/*.sql và column_map.tsv.
// Chạy sau khi đã tạo schema (01_rbac.sql .. 04_triggers.sql). Chỉ ĐỌC từ SQL Server.
//
//   dotnet run -- --sql "Server=localhost;Database=DBSTMANNINH_KhoQuanKhi;Integrated Security=true;TrustServerCertificate=true" \
//                 --pg  "Host=localhost;Port=5432;Database=dbstmanninh_test;Username=postgres;Password=..." [--truncate]
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Npgsql;
using NpgsqlTypes;

namespace DbMigrator;

record ColMap(string OldCol, string NewCol, string PgType);
class TableMap
{
    public string OldTable, NewTable;
    public bool Partitioned;
    public List<ColMap> Cols = new();
}

static class Program
{
    static int warnings;

    // Sự kiện cảnh báo AI đã gộp vào tbl_events (docs\KE_HOACH_GOP_BANG_SU_KIEN.md): column_map.tsv vẫn dùng tên bảng cũ làm khóa,
    // khi chép được đổi đích sang tbl_events + event_type, cột riêng của loại vào extra (jsonb), id cũ vào legacy_id.
    // Bảng tạm tbl_temp_*_events không chuyển (dữ liệu trong ngày, tự xóa hàng ngày).
    static readonly Dictionary<string, (short Type, string[] Extra)> AiTables = new()
    {
        ["tbl_fire_smoke_events"] = (1, Array.Empty<string>()),
        ["tbl_crowd_events"] = (2, new[] { "person_count" }),
        ["tbl_restricted_area_events"] = (3, Array.Empty<string>()),
        ["tbl_fight_events"] = (4, new[] { "ai_person_response_json", "rec_crop_image" }),
        ["tbl_fall_events"] = (5, new[] { "left_angle", "right_angle", "limit_angle" }),
    };
    static readonly HashSet<string> RetiredTempTables = new()
    {
        "tbl_temp_crowd_events", "tbl_temp_restricted_area_events", "tbl_temp_fight_events", "tbl_temp_fire_smoke_events", "tbl_temp_fall_events", "tbl_temp_weapon_events"
    };
    static bool IsSkipped(TableMap m) => RetiredTempTables.Contains(m.NewTable);
    static string Target(TableMap m) => AiTables.ContainsKey(m.NewTable) ? "tbl_events" : m.NewTable;

    static async Task<int> Main(string[] args)
    {
        string Arg(string n) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
        string sqlCs = Arg("--sql"), pgCs = Arg("--pg");
        bool truncate = args.Contains("--truncate");
        // --pg-config <database.config>: lấy kết nối PostgreSQL từ file cấu hình của app (giải mã user/mật khẩu)
        string pgConfig = Arg("--pg-config");
        if (pgCs == null && pgConfig != null) pgCs = PgFromConfig(pgConfig);
        if (sqlCs == null || pgCs == null)
        {
            Console.WriteLine("Cú pháp: DbMigrator --sql <chuỗi kết nối SQL Server> (--pg <chuỗi kết nối PostgreSQL> | --pg-config <database.config>) [--truncate]");
            return 2;
        }

        var maps = LoadMap(Path.Combine(AppContext.BaseDirectory, "column_map.tsv"));
        // --only <regex theo tên bảng PostgreSQL cũ trong column_map.tsv>: chỉ chuyển các bảng khớp (không chuyển RBAC), vd --only "_events$"
        string only = Arg("--only");
        if (only != null) maps = maps.Where(m => Regex.IsMatch(m.NewTable, only)).ToList();
        await using var src = new SqlConnection(sqlCs);
        await using var dst = new NpgsqlConnection(pgCs);
        try { await src.OpenAsync(); }
        catch (Exception ex)
        {
            Console.WriteLine("LỖI: không kết nối được SQL Server (nguồn). Kiểm tra dịch vụ SQL Server đã chạy chưa (services.msc → SQL Server (MSSQLSERVER) → Start), tên server/instance trong chuỗi kết nối.");
            Console.WriteLine("Chi tiết: " + ex.Message);
            return 1;
        }
        try { await dst.OpenAsync(); }
        catch (Exception ex)
        {
            Console.WriteLine("LỖI: không kết nối được PostgreSQL (đích). Kiểm tra dịch vụ PostgreSQL, host/port/database/user/mật khẩu trong chuỗi kết nối.");
            Console.WriteLine("Chi tiết: " + ex.Message);
            return 1;
        }

        var srcTables = new List<string>();
        using (var cmd = new SqlCommand("SELECT name FROM sys.tables", src))
        using (var r = await cmd.ExecuteReaderAsync())
            while (await r.ReadAsync()) srcTables.Add(r.GetString(0));

        if (truncate)
        {
            foreach (var t in maps.Where(m => !IsSkipped(m)).Select(Target).Distinct())
                await Exec(dst, $"TRUNCATE TABLE {t} CASCADE");
            await Exec(dst, "TRUNCATE TABLE tbl_user_roles, tbl_users, tbl_role_permissions CASCADE");
            await Exec(dst, "DELETE FROM tbl_roles");
        }

        // 1. Bảng dữ liệu thường + bảng sự kiện (gom bảng tháng cũ vào bảng partition)
        foreach (var m in maps)
        {
            try { await CopyTable(src, dst, m, srcTables); }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                Console.WriteLine($"\nLỖI: bảng '{ex.TableName}' trong PostgreSQL đã có dữ liệu trùng khóa ({ex.ConstraintName}).");
                Console.WriteLine("PostgreSQL đích không rỗng. Chạy lại và trả lời 'y' ở câu hỏi xóa dữ liệu cũ (tham số --truncate) để xóa rồi chép lại từ đầu.");
                return 1;
            }
        }

        // 2. Người dùng / phân quyền -> RBAC
        if (only == null) await MigrateRbac(src, dst);

        // 3. Đặt lại sequence identity
        foreach (var t in maps.Where(m => !IsSkipped(m)).Select(Target).Distinct()) await ResetSequence(dst, t);
        if (only == null)
        {
            await ResetSequence(dst, "tbl_users");
            await ResetSequence(dst, "tbl_roles");
        }

        Console.WriteLine($"\nXong. Cảnh báo: {warnings}");
        return 0;
    }

    // Giải mã giá trị trong database.config (CryptorEngine: TripleDES-ECB, khóa MD5 của "Le Hong Thai STM - 2011 - 1")
    static string DecryptConfig(string cipher)
    {
        var key = System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes("Le Hong Thai STM - 2011 - 1"));
        using var tdes = System.Security.Cryptography.TripleDES.Create();
        tdes.Key = key; tdes.Mode = System.Security.Cryptography.CipherMode.ECB; tdes.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
        var data = Convert.FromBase64String(cipher);
        return System.Text.Encoding.UTF8.GetString(tdes.CreateDecryptor().TransformFinalBlock(data, 0, data.Length));
    }

    static string PgFromConfig(string path)
    {
        var xml = File.ReadAllText(path);
        string Attr(string tag, string attr) => Regex.Match(xml, "<" + tag + @"\s+" + attr + "=\"([^\"]*)\"").Groups[1].Value;
        var server = Attr("Server", "server");
        string host = server, port = "5432";
        if (server.Contains(':')) { host = server.Split(':')[0]; port = server.Split(':')[1]; }
        return $"Host={host};Port={port};Database={Attr("Database", "database")};Username={DecryptConfig(Attr("UserName", "username"))};Password={DecryptConfig(Attr("Password", "password"))}";
    }

    static List<TableMap> LoadMap(string path)
    {
        var dict = new Dictionary<string, TableMap>();
        var list = new List<TableMap>();
        foreach (var line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split('\t');
            if (!dict.TryGetValue(p[0], out var tm))
            {
                tm = new TableMap { OldTable = p[0], NewTable = p[1], Partitioned = p[5] == "1" };
                dict[p[0]] = tm; list.Add(tm);
            }
            tm.Cols.Add(new ColMap(p[2], p[3], p[4]));
        }
        return list;
    }

    // Tên bảng nguồn thực tế ứng với một bảng mẫu (bảng tháng: tblEvent_2026_11 -> mọi tblEvent_yyyy_MM)
    static List<(string table, short? slot)> ResolveSources(TableMap m, List<string> existing)
    {
        var res = new List<(string, short?)>();
        var monthly = Regex.Match(m.OldTable, @"^(.*)_\d{4}_\d{2}$");
        if (monthly.Success)
        {
            var re = new Regex("^" + Regex.Escape(monthly.Groups[1].Value) + @"_\d{4}_\d{2}$");
            foreach (var t in existing.Where(t => re.IsMatch(t)).OrderBy(t => t)) res.Add((t, null));
        }
        else if (m.OldTable == "tblEventChupAnhTemp0")
        {
            var re = new Regex(@"^tblEventChupAnhTemp(\d+)$");
            foreach (var t in existing)
            {
                var mm = re.Match(t);
                if (mm.Success) res.Add((t, short.Parse(mm.Groups[1].Value)));
            }
        }
        else if (existing.Contains(m.OldTable)) res.Add((m.OldTable, null));
        return res;
    }

    // Tạo partition tháng cho tbl_events từ tháng của dữ liệu cũ nhất đến 12 tháng tới (dữ liệu cũ không vào partition DEFAULT)
    static async Task EnsureEventPartitions(NpgsqlConnection dst, DateTime from)
    {
        await Exec(dst, @"DO $$ DECLARE m date := date_trunc('month', @from::timestamp)::date; part text; BEGIN
            WHILE m <= (date_trunc('month', now()) + interval '12 months')::date LOOP
              part := 'tbl_events_' || to_char(m, 'YYYY_MM');
              IF to_regclass(part) IS NULL THEN
                EXECUTE format('CREATE TABLE %I PARTITION OF tbl_events FOR VALUES FROM (%L) TO (%L)', part, m, (m + interval '1 month')::date);
              END IF;
              m := (m + interval '1 month')::date;
            END LOOP; END $$;".Replace("@from::timestamp", "'" + from.ToString("yyyy-MM-dd") + "'::timestamp"));
    }

    static async Task CopyTable(SqlConnection src, NpgsqlConnection dst, TableMap m, List<string> existing)
    {
        if (IsSkipped(m)) { Console.WriteLine($"{m.OldTable,-28} -> (bỏ qua: bảng tạm, không chuyển)"); return; }
        var sources = ResolveSources(m, existing);
        long total = 0, srcTotal = 0;
        bool hasSlot = m.NewTable == "tbl_temp_snapshot_events";
        bool ai = AiTables.TryGetValue(m.NewTable, out var aiInfo);
        string target = Target(m);
        foreach (var (table, slot) in sources)
        {
            var srcCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqlCommand("SELECT c.name FROM sys.columns c WHERE c.object_id = OBJECT_ID(@t)", src))
            {
                cmd.Parameters.AddWithValue("@t", "dbo." + table);
                using var r = await cmd.ExecuteReaderAsync();
                while (await r.ReadAsync()) srcCols.Add(r.GetString(0));
            }
            // chỉ copy cột có ở cả nguồn lẫn ánh xạ (bảng tháng cũ có thể thiếu cột)
            var cols = m.Cols.Where(c => srcCols.Contains(c.OldCol)).ToList();
            foreach (var c in m.Cols.Where(c => !srcCols.Contains(c.OldCol)))
                Warn($"{table}: thiếu cột nguồn {c.OldCol} (bỏ qua)");

            long n;
            using (var cmd = new SqlCommand($"SELECT COUNT_BIG(*) FROM [{table}]", src)) n = (long)await cmd.ExecuteScalarAsync();
            srcTotal += n;
            if (n == 0) continue;

            if (ai)
            {
                var minCol = cols.FirstOrDefault(c => c.NewCol == "event_time");
                if (minCol != null)
                {
                    using var mc = new SqlCommand($"SELECT MIN([{minCol.OldCol}]) FROM [{table}]", src);
                    var min = await mc.ExecuteScalarAsync();
                    if (min is DateTime dtMin) await EnsureEventPartitions(dst, dtMin);
                }
            }

            // AI: id cũ -> legacy_id (id mới do identity của tbl_events cấp), cột riêng của loại -> extra, thêm event_type
            var write = ai ? cols.Where(c => c.NewCol != "id" && !aiInfo.Extra.Contains(c.NewCol)).ToList() : cols;
            var colList = string.Join(", ", write.Select(c => c.NewCol)) + (hasSlot ? ", slot" : "") + (ai ? ", event_type, extra, legacy_id" : "");
            var sel = string.Join(", ", cols.Select(c => $"[{c.OldCol}]"));
            using var scmd = new SqlCommand($"SELECT {sel} FROM [{table}]", src) { CommandTimeout = 0 };
            using var reader = await scmd.ExecuteReaderAsync();
            await using var writer = await dst.BeginBinaryImportAsync($"COPY {target} ({colList}) FROM STDIN (FORMAT BINARY)");
            while (await reader.ReadAsync())
            {
                await writer.StartRowAsync();
                for (int i = 0; i < cols.Count; i++)
                    if (write.Contains(cols[i])) await WriteValue(writer, cols[i], reader.GetValue(i), table);
                if (hasSlot) await writer.WriteAsync(slot ?? 0, NpgsqlDbType.Smallint);
                if (ai)
                {
                    await writer.WriteAsync(aiInfo.Type, NpgsqlDbType.Smallint);
                    var extra = new Dictionary<string, object>();
                    long? legacyId = null;
                    for (int i = 0; i < cols.Count; i++)
                    {
                        object v = reader.GetValue(i);
                        if (cols[i].NewCol == "id" && v is not DBNull) legacyId = Convert.ToInt64(v);
                        else if (aiInfo.Extra.Contains(cols[i].NewCol) && v is not DBNull)
                            extra[cols[i].NewCol] = cols[i].PgType == "double precision" && double.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture)?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var dv)
                                ? dv : Convert.ToString(v, CultureInfo.InvariantCulture).Replace("\0", "");
                    }
                    if (extra.Count == 0) await writer.WriteNullAsync();
                    else await writer.WriteAsync(System.Text.Json.JsonSerializer.Serialize(extra), NpgsqlDbType.Jsonb);
                    if (legacyId.HasValue) await writer.WriteAsync(legacyId.Value, NpgsqlDbType.Bigint); else await writer.WriteNullAsync();
                }
                total++;
            }
            await writer.CompleteAsync();
        }
        Console.WriteLine($"{m.OldTable,-28} -> {target,-34} nguồn {srcTotal,6}  đã chép {total,6}  ({sources.Count} bảng nguồn)");
        if (srcTotal != total) Warn($"{target}: số dòng không khớp");
    }

    static async Task WriteValue(NpgsqlBinaryImporter w, ColMap c, object v, string table)
    {
        if (v == null || v is DBNull) { await w.WriteNullAsync(); return; }
        switch (c.PgType)
        {
            case "integer":
                if (v is string si)
                {
                    if (int.TryParse(si.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var iv)) await w.WriteAsync(iv, NpgsqlDbType.Integer);
                    else { if (si.Trim().Length > 0) Warn($"{table}.{c.OldCol}: '{si}' không phải số -> NULL"); await w.WriteNullAsync(); }
                }
                else await w.WriteAsync(Convert.ToInt32(v), NpgsqlDbType.Integer);
                break;
            case "bigint": await w.WriteAsync(Convert.ToInt64(v), NpgsqlDbType.Bigint); break;
            case "boolean": await w.WriteAsync(Convert.ToBoolean(v), NpgsqlDbType.Boolean); break;
            case "double precision":
                if (v is string sd)
                {
                    var t = sd.Trim().Replace(',', '.');
                    if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var dv)) await w.WriteAsync(dv, NpgsqlDbType.Double);
                    else { if (t.Length > 0) Warn($"{table}.{c.OldCol}: '{sd}' không phải số -> NULL"); await w.WriteNullAsync(); }
                }
                else await w.WriteAsync(Convert.ToDouble(v), NpgsqlDbType.Double);
                break;
            case "timestamp": await w.WriteAsync(Convert.ToDateTime(v), NpgsqlDbType.Timestamp); break;
            case "bytea": await w.WriteAsync((byte[])v, NpgsqlDbType.Bytea); break;
            default: // varchar / text
                await w.WriteAsync(Convert.ToString(v, CultureInfo.InvariantCulture).Replace("\0", ""), NpgsqlDbType.Text);
                break;
        }
    }

    // ---------------- RBAC ----------------
    static HashSet<string> Perms(IDataRecord r)
    {
        var s = new HashSet<string>();
        bool B(string n) => r[n] != DBNull.Value && Convert.ToBoolean(r[n]);
        string T(string n) => r[n] == DBNull.Value ? "" : r[n].ToString();
        if (B("QuanLyNguoiDung")) s.Add("user.manage");
        if (B("CauHinhHeThong")) s.Add("system.manage");
        if (B("BaoCaoLog")) s.Add("log_report.view");
        if (B("BaoCaoThongKe")) s.Add("statistic_report.view");
        if (B("BaoCaoWeb")) s.Add("web_report.view");
        var nv = T("QuanLyNhanVien");
        if (nv.Contains("Xem=True")) s.Add("employee.view");
        if (nv.Contains("Them=True")) s.Add("employee.create");
        if (nv.Contains("Sua=True")) s.Add("employee.update");
        if (nv.Contains("Xoa=True")) s.Add("employee.delete");
        foreach (var (col, res) in new[] { ("BCSuKien", "event_report"), ("BCAnhThumbnail", "thumbnail_report"), ("BCDoiChieu", "match_report") })
        {
            var v = T(col);
            if (v.Contains("Xem=True")) s.Add(res + ".view");
            if (v.Contains("Sua=True")) s.Add(res + ".update");
            if (v.Contains("Xoa=True")) s.Add(res + ".delete");
        }
        return s;
    }

    static async Task MigrateRbac(SqlConnection src, NpgsqlConnection dst)
    {
        var rolePerms = new Dictionary<int, HashSet<string>>();
        var roleIds = new Dictionary<int, int>();   // id nhóm cũ -> id role mới (tránh trùng id với role seed)
        int roles = 0, users = 0;

        using (var cmd = new SqlCommand("SELECT * FROM tblNhomUser", src))
        using (var r = await cmd.ExecuteReaderAsync())
            while (await r.ReadAsync())
            {
                int id = Convert.ToInt32(r["ID"]);
                var perms = Perms(r);
                rolePerms[id] = perms;
                int newId = await Scalar(dst, "INSERT INTO tbl_roles (code, name, description, is_system) VALUES (@c, @n, @d, @s) RETURNING id",
                    ("c", "legacy_" + id), ("n", r["TenNhom"].ToString()), ("d", r["GhiChu"] == DBNull.Value ? null : r["GhiChu"].ToString()), ("s", id == 0));
                roleIds[id] = newId;
                foreach (var p in perms)
                    await Exec(dst, "INSERT INTO tbl_role_permissions (role_id, permission_id) SELECT @r, id FROM tbl_permissions WHERE code = @p", ("r", newId), ("p", p));
                roles++;
            }

        using (var cmd = new SqlCommand("SELECT * FROM tblUser", src))
        using (var r = await cmd.ExecuteReaderAsync())
            while (await r.ReadAsync())
            {
                int id = Convert.ToInt32(r["ID"]);
                // password_hash tạm giữ nguyên chuỗi mã hóa CryptorEngine của hệ cũ (xem KE_HOACH_CHUYEN_DB.md)
                await Exec(dst, "INSERT INTO tbl_users (id, name, login, password_hash, web_login, web_password_hash, description) VALUES (@id,@n,@l,@p,@wl,@wp,@d)",
                    ("id", id), ("n", r["Name"].ToString()), ("l", r["Logins"].ToString()), ("p", r["Passwords"].ToString()),
                    ("wl", r["LoginWeb"] == DBNull.Value || r["LoginWeb"].ToString() == "" ? null : r["LoginWeb"].ToString()),
                    ("wp", r["PasswordWeb"] == DBNull.Value ? null : r["PasswordWeb"].ToString()),
                    ("d", r["Description"] == DBNull.Value ? null : r["Description"].ToString()));
                if (r["IDNhomUser"] != DBNull.Value && rolePerms.TryGetValue(Convert.ToInt32(r["IDNhomUser"]), out var gp))
                {
                    int gid = Convert.ToInt32(r["IDNhomUser"]);
                    var up = Perms(r);
                    int roleId = roleIds[gid];
                    if (!gp.SetEquals(up))
                    {
                        // quyền riêng khác nhóm: tạo vai trò riêng cho user để giữ đúng quyền cũ
                        roleId = await Scalar(dst, "INSERT INTO tbl_roles (code, name, description, is_system) VALUES (@c, @n, @d, false) RETURNING id",
                            ("c", "legacy_user_" + id), ("n", "Quyền riêng của " + r["Name"]), ("d", "Tạo khi migrate: quyền khác vai trò " + gid));
                        foreach (var p in up)
                            await Exec(dst, "INSERT INTO tbl_role_permissions (role_id, permission_id) SELECT @r, id FROM tbl_permissions WHERE code = @p", ("r", roleId), ("p", p));
                        Warn($"tblUser {id} ({r["Name"]}): quyền khác nhóm {gid} -> tạo vai trò riêng legacy_user_{id}");
                    }
                    await Exec(dst, "INSERT INTO tbl_user_roles (user_id, role_id) VALUES (@u, @r)", ("u", id), ("r", roleId));
                }
                else Warn($"tblUser {id}: nhóm {r["IDNhomUser"]} không tồn tại - user không có vai trò");
                users++;
            }
        Console.WriteLine($"{"tblNhomUser/tblUser",-28} -> RBAC                              vai trò {roles}, người dùng {users}");
    }

    static async Task ResetSequence(NpgsqlConnection dst, string table)
    {
        await using var cmd = new NpgsqlCommand(
            $"SELECT setval(pg_get_serial_sequence('{table}', 'id'), COALESCE((SELECT MAX(id) FROM {table}), 0) + 1, false) WHERE pg_get_serial_sequence('{table}', 'id') IS NOT NULL", dst);
        await cmd.ExecuteNonQueryAsync();
    }

    static async Task<int> Scalar(NpgsqlConnection c, string sql, params (string, object)[] ps)
    {
        await using var cmd = new NpgsqlCommand(sql, c);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    static async Task Exec(NpgsqlConnection c, string sql, params (string, object)[] ps)
    {
        await using var cmd = new NpgsqlCommand(sql, c);
        foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync();
    }

    static void Warn(string msg) { warnings++; Console.WriteLine("  [CẢNH BÁO] " + msg); }
}
