using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Npgsql;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Backup
{
    public enum BackupKind { Auto, Manual, BeforeRestore }

    public class BackupFile
    {
        public string Path { get; set; }
        public DateTime At { get; set; }
        public BackupKind Kind { get; set; }
        public long Size { get; set; }
    }

    /// <summary>Đang có một lượt sao lưu hoặc phục hồi khác trên CSDL này.</summary>
    public class BackupBusyException : Exception
    {
        public BackupBusyException() : base("Đang có một lượt sao lưu hoặc phục hồi khác chạy trên CSDL này. Thử lại sau ít phút.") { }
    }

    /// <summary>
    /// Sao lưu CSDL bằng pg_dump (định dạng custom). Tên file: &lt;csdl&gt;_&lt;yyyyMMdd_HHmmss&gt;_&lt;auto|manual|before-restore&gt;.dump.
    /// File chỉ mang đuôi .dump sau khi đã đọc kiểm tra được, nên danh sách không bao giờ có bản dở dang.
    /// </summary>
    public static class BackupService
    {
        const string Extension = ".dump";
        const string TimeFormat = "yyyyMMdd_HHmmss";
        static readonly Dictionary<BackupKind, string> kindNames = new Dictionary<BackupKind, string>
        {
            { BackupKind.Auto, "auto" }, { BackupKind.Manual, "manual" }, { BackupKind.BeforeRestore, "before-restore" },
        };

        /// <summary>Tạo một bản sao lưu, chép sang nơi thứ hai (nếu có) và dọn bản cũ.</summary>
        /// <param name="warning">Bản chính đã tốt nhưng bước phụ (chép, dọn) lỗi.</param>
        public static BackupFile Create(ConnectionConfig cfg, BackupSettings settings, BackupKind kind, out string warning)
        {
            using (AcquireLock(cfg))
                return CreateLocked(cfg, settings, kind, out warning);
        }

        internal static BackupFile CreateLocked(ConnectionConfig cfg, BackupSettings settings, BackupKind kind, out string warning)
        {
            warning = null;
            if (string.IsNullOrWhiteSpace(settings.Folder))
                throw new UserMessageException("Chưa chọn thư mục lưu bản sao lưu.");
            Directory.CreateDirectory(settings.Folder);

            DateTime now = DateTime.Now;
            string name = FilePrefix(cfg.Database) + now.ToString(TimeFormat) + "_" + kindNames[kind] + Extension;
            string target = System.IO.Path.Combine(settings.Folder, name);
            string partial = target + ".partial";
            try
            {
                var args = PgTools.ConnectionArguments(cfg, cfg.Database);
                args.AddRange(new[] { "-Fc", "-f", partial });
                PgTools.Run("pg_dump.exe", cfg, args);
                Verify(cfg, partial);
                File.Move(partial, target);
            }
            finally
            {
                if (File.Exists(partial)) File.Delete(partial);
            }

            var warnings = new List<string>();
            if (!string.IsNullOrWhiteSpace(settings.CopyFolder))
            {
                try
                {
                    Directory.CreateDirectory(settings.CopyFolder);
                    string copy = System.IO.Path.Combine(settings.CopyFolder, name);
                    File.Copy(target, copy + ".partial", true);
                    File.Move(copy + ".partial", copy);
                    Rotate(settings.CopyFolder, cfg.Database, settings);
                }
                catch (Exception ex)
                {
                    warnings.Add("Không chép được sang nơi lưu thứ hai: " + UserError.Text(ex));
                }
            }
            try { Rotate(settings.Folder, cfg.Database, settings); }
            catch (Exception ex) { warnings.Add("Không dọn được bản cũ: " + UserError.Text(ex)); }

            if (warnings.Count > 0) warning = string.Join("\r\n", warnings);
            AppLog.Add(LogType.Info, LogModule.Db, "Đã sao lưu CSDL", data: new { file = target, warning });
            return new BackupFile { Path = target, At = now, Kind = kind, Size = new FileInfo(target).Length };
        }

        /// <summary>Đọc toàn bộ file bằng pg_restore (giải nén mọi bảng): file cụt hoặc hỏng thì ném lỗi.</summary>
        public static void Verify(ConnectionConfig cfg, string path)
        {
            PgTools.Run("pg_restore.exe", cfg, new[] { "-f", "NUL", path });
        }

        /// <summary>Các bản sao lưu của CSDL này trong thư mục, mới nhất trước.</summary>
        public static List<BackupFile> List(string folder, string database)
        {
            var list = new List<BackupFile>();
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return list;
            string prefix = FilePrefix(database);
            var rx = new Regex("^" + Regex.Escape(prefix) + @"(\d{8}_\d{6})_(auto|manual|before-restore)\.dump$", RegexOptions.IgnoreCase);
            foreach (var f in new DirectoryInfo(folder).GetFiles(prefix + "*" + Extension))
            {
                Match m = rx.Match(f.Name);
                DateTime at;
                if (!m.Success || !DateTime.TryParseExact(m.Groups[1].Value, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out at)) continue;
                string kind = m.Groups[2].Value.ToLowerInvariant();
                list.Add(new BackupFile { Path = f.FullName, At = at, Size = f.Length, Kind = kindNames.First(k => k.Value == kind).Key });
            }
            return list.OrderByDescending(x => x.At).ToList();
        }

        /// <summary>
        /// Chỉ dọn bản tự động: giữ bản mới nhất của mỗi ngày trong KeepDaily ngày có sao lưu gần nhất,
        /// và bản cũ nhất của mỗi tháng trong KeepMonthly tháng gần nhất. Bản thủ công và bản trước khi phục hồi do người dùng tự xóa.
        /// </summary>
        public static void Rotate(string folder, string database, BackupSettings settings)
        {
            var autos = List(folder, database).Where(x => x.Kind == BackupKind.Auto).ToList();
            var keep = new HashSet<string>();
            foreach (var day in autos.GroupBy(x => x.At.Date).Take(Math.Max(1, settings.KeepDaily)))
                keep.Add(day.First().Path);
            foreach (var month in autos.GroupBy(x => new DateTime(x.At.Year, x.At.Month, 1)).Take(Math.Max(0, settings.KeepMonthly)))
                keep.Add(month.Last().Path);
            foreach (var f in autos.Where(x => !keep.Contains(x.Path)))
                File.Delete(f.Path);
        }

        static string FilePrefix(string database)
        {
            string safe = new string(database.Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) || c == '*' || c == '?' ? '_' : c).ToArray());
            return safe + "_";
        }

        /// <summary>
        /// Khóa tư vấn trên CSDL bảo trì "postgres" (không phải CSDL đích, vì phục hồi sẽ đổi tên CSDL đích):
        /// mọi máy cùng máy chủ thấy chung một khóa. Trả kết nối đang giữ khóa, Dispose là nhả.
        /// </summary>
        internal static NpgsqlConnection AcquireLock(ConnectionConfig cfg)
        {
            var c = OpenMaintenance(cfg);
            try
            {
                using (var cmd = new NpgsqlCommand("select pg_try_advisory_lock(hashtext(@k))", c))
                {
                    cmd.Parameters.AddWithValue("k", "stm_backup_" + cfg.Database);
                    if (!(bool)cmd.ExecuteScalar()) throw new BackupBusyException();
                }
                return c;
            }
            catch
            {
                c.Dispose();
                throw;
            }
        }

        internal static NpgsqlConnection OpenMaintenance(ConnectionConfig cfg)
        {
            var b = new NpgsqlConnectionStringBuilder(cfg.ToPgOptions("CMS-AIS/backup").Build()) { Database = "postgres", Pooling = false };
            var c = new NpgsqlConnection(b.ConnectionString);
            try { c.Open(); }
            catch { c.Dispose(); throw; }
            return c;
        }
    }
}
