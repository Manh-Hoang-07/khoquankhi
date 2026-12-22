using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Backup
{
    public class RestoreResult
    {
        /// <summary>Tên mới của CSDL trước khi phục hồi, còn nguyên trên máy chủ để quay lại.</summary>
        public string PreviousDatabase { get; set; }
        /// <summary>Bản sao lưu tạo ngay trước khi phục hồi.</summary>
        public string SafetyBackup { get; set; }
    }

    /// <summary>
    /// Phục hồi vào một CSDL tạm, kiểm tra xong mới đổi tên vào chỗ CSDL đang dùng.
    /// Lỗi ở bất kỳ bước nào trước khi đổi tên thì CSDL đang dùng không bị thay đổi.
    /// </summary>
    public static class RestoreService
    {
        public static RestoreResult Restore(ConnectionConfig cfg, BackupSettings settings, string dumpPath, Action<string> progress)
        {
            Action<string> report = progress ?? (s => { });
            using (NpgsqlConnection admin = BackupService.AcquireLock(cfg))
            {
                report("Kiểm tra file sao lưu...");
                BackupService.Verify(cfg, dumpPath);

                report("Sao lưu CSDL hiện tại trước khi phục hồi...");
                string warning;
                BackupFile safety = BackupService.CreateLocked(cfg, settings, BackupKind.BeforeRestore, out warning);

                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string staging = DerivedName(cfg.Database, "_restoring_" + stamp);
                string previous = DerivedName(cfg.Database, "_before_restore_" + stamp);
                string work = Path.Combine(settings.Folder, "restore_" + stamp);

                Execute(admin, "create database " + Ident(staging) + " encoding 'UTF8' template template0");
                bool swapped = false;
                try
                {
                    report("Phục hồi vào CSDL tạm...");
                    Directory.CreateDirectory(work);
                    string raw = Path.Combine(work, "raw.sql"), clean = Path.Combine(work, "clean.sql");
                    PgTools.Run("pg_restore.exe", cfg, new[] { "-f", raw, dumpPath });
                    RemoveVendorColumnOptions(raw, clean);
                    var args = PgTools.ConnectionArguments(cfg, staging);
                    args.AddRange(new[] { "-X", "-q", "-o", "NUL", "-v", "ON_ERROR_STOP=1", "--single-transaction", "-f", clean });
                    PgTools.Run("psql.exe", cfg, args);

                    report("Kiểm tra CSDL tạm...");
                    Validate(cfg, staging);

                    report("Chuyển sang dữ liệu đã phục hồi...");
                    Swap(admin, cfg.Database, staging, previous);
                    swapped = true;
                }
                finally
                {
                    try { if (Directory.Exists(work)) Directory.Delete(work, true); }
                    catch (Exception ex) { AppLog.Add(LogType.Warning, LogModule.Db, "Không xóa được thư mục tạm khi phục hồi", ex, new { work }); }
                    if (!swapped)
                    {
                        try { Execute(admin, "drop database if exists " + Ident(staging) + " with (force)"); }
                        catch (Exception ex) { AppLog.Add(LogType.Warning, LogModule.Db, "Không xóa được CSDL tạm", ex, new { staging }); }
                    }
                }

                AppLog.Add(LogType.Info, LogModule.Db, "Đã phục hồi CSDL", data: new { file = dumpPath, previous, safety = safety.Path });
                return new RestoreResult { PreviousDatabase = previous, SafetyBackup = safety.Path };
            }
        }

        /// <summary>
        /// PostgreSQL 18 bản mới gắn tùy chọn cột pg_attver, bản cũ hơn không nhận và từ chối cả bản sao lưu.
        /// Bỏ các dòng đó, trừ khi chúng nằm trong dữ liệu của khối COPY.
        /// </summary>
        static void RemoveVendorColumnOptions(string source, string target)
        {
            var copyStart = new Regex(@"^COPY .+ FROM stdin;$");
            var option = new Regex(@"^ALTER TABLE (ONLY )?.+ ALTER COLUMN .+ SET \(pg_attver=\d+\);$");
            var utf8 = new UTF8Encoding(false);
            using (var reader = new StreamReader(source, utf8))
            using (var writer = new StreamWriter(target, false, utf8) { NewLine = "\n" })
            {
                bool inCopy = false;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (inCopy) { if (line == @"\.") inCopy = false; }
                    else if (copyStart.IsMatch(line)) inCopy = true;
                    else if (option.IsMatch(line)) continue;
                    writer.WriteLine(line);
                }
            }
        }

        static void Validate(ConnectionConfig cfg, string database)
        {
            var b = new NpgsqlConnectionStringBuilder(cfg.ToPgOptions("CMS-AIS/restore").Build()) { Database = database, Pooling = false };
            using (var c = new NpgsqlConnection(b.ConnectionString))
            {
                c.Open();
                foreach (string table in new[] { "tbl_schema_versions", "tbl_users", "tbl_roles", "tbl_permissions", "tbl_options", "tbl_cameras", "tbl_events" })
                    using (var cmd = new NpgsqlCommand("select to_regclass(@t) is not null", c))
                    {
                        cmd.Parameters.AddWithValue("t", "public." + table);
                        if (!(bool)cmd.ExecuteScalar())
                            throw new UserMessageException("File này không phải bản sao lưu của hệ thống: thiếu bảng " + table + ".");
                    }
                using (var cmd = new NpgsqlCommand("select count(*) from tbl_users", c))
                    if ((long)cmd.ExecuteScalar() == 0)
                        throw new UserMessageException("Bản sao lưu không có tài khoản nào, phục hồi xong sẽ không đăng nhập được.");
            }
        }

        static void Swap(NpgsqlConnection admin, string live, string staging, string previous)
        {
            Execute(admin, "alter database " + Ident(live) + " allow_connections false");
            string current = live;
            try
            {
                // phần mềm khác tự kết nối lại liên tục nên đã chặn kết nối mới ở trên trước khi ngắt
                using (var cmd = new NpgsqlCommand("select pg_terminate_backend(pid) from pg_stat_activity where datname = @d and pid <> pg_backend_pid()", admin))
                {
                    cmd.Parameters.AddWithValue("d", live);
                    cmd.ExecuteNonQuery();
                }
                for (int attempt = 1; ; attempt++)
                {
                    try
                    {
                        // hai lần đổi tên trong một giao dịch: hoặc cả hai, hoặc không lần nào
                        using (var tx = admin.BeginTransaction())
                        {
                            Execute(admin, "alter database " + Ident(live) + " rename to " + Ident(previous));
                            Execute(admin, "alter database " + Ident(staging) + " rename to " + Ident(live));
                            tx.Commit();
                        }
                        current = previous;
                        break;
                    }
                    catch (PostgresException ex) when (ex.SqlState == "55006" && attempt < 10)
                    {
                        System.Threading.Thread.Sleep(500);   // kết nối vừa bị ngắt chưa thoát hẳn
                    }
                }
            }
            finally
            {
                try { Execute(admin, "alter database " + Ident(current) + " allow_connections true"); }
                catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.Db, "Không mở lại được kết nối cho CSDL", ex, new { database = current }); }
            }
        }

        // tên CSDL trong PostgreSQL tối đa 63 byte
        static string DerivedName(string database, string suffix)
        {
            string head = database;
            while (Encoding.UTF8.GetByteCount(head + suffix) > 63) head = head.Substring(0, head.Length - 1);
            return head + suffix;
        }

        static string Ident(string name)
        {
            return "\"" + name.Replace("\"", "\"\"") + "\"";
        }

        static void Execute(NpgsqlConnection c, string sql)
        {
            using (var cmd = new NpgsqlCommand(sql, c) { CommandTimeout = 120 }) cmd.ExecuteNonQuery();
        }
    }
}
