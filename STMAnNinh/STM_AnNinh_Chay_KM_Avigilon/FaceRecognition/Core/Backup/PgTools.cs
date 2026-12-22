using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Npgsql;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Backup
{
    /// <summary>Gọi pg_dump / pg_restore / psql với kết nối của phần mềm. Mật khẩu truyền qua biến môi trường, không nằm trên dòng lệnh.</summary>
    public static class PgTools
    {
        /// <summary>Tìm công cụ theo thư mục đã thiết lập trên máy này (backup.json).</summary>
        public static string Find(string exeName)
        {
            return Find(exeName, BackupSettings.Load().PgToolsFolder);
        }

        /// <summary>
        /// Có chỉ định thư mục thì chỉ lấy ở đó, sai thì báo lỗi chứ không tự dùng bản khác.
        /// Để trống thì lấy bản PostgreSQL mới nhất cài trên máy. Phần mềm không kèm các công cụ này.
        /// </summary>
        public static string Find(string exeName, string folder)
        {
            if (!string.IsNullOrWhiteSpace(folder))
            {
                string configured = Path.Combine(folder.Trim(), exeName);
                if (File.Exists(configured)) return configured;
                throw new UserMessageException("Không tìm thấy " + exeName + " trong thư mục công cụ PostgreSQL đã thiết lập. Kiểm tra lại thư mục ở tab Cài đặt của Sao lưu & phục hồi.");
            }

            var dirs = new List<string>();
            foreach (var special in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
            {
                string root = Path.Combine(Environment.GetFolderPath(special), "PostgreSQL");
                if (!Directory.Exists(root)) continue;
                dirs.AddRange(Directory.GetDirectories(root)
                    .OrderByDescending(d => { int v; return int.TryParse(Path.GetFileName(d), out v) ? v : 0; })
                    .Select(d => Path.Combine(d, "bin")));
            }
            foreach (string d in dirs)
            {
                string path = Path.Combine(d, exeName);
                if (File.Exists(path)) return path;
            }
            throw new UserMessageException("Không tìm thấy " + exeName + ". Cài PostgreSQL trên máy này, hoặc chọn thư mục chứa " + exeName + " ở tab Cài đặt của Sao lưu & phục hồi.");
        }

        /// <summary>Chạy công cụ và chờ xong; mã thoát khác 0 thì ném lỗi kèm phần cuối của stderr.</summary>
        public static void Run(string exeName, ConnectionConfig cfg, IEnumerable<string> arguments)
        {
            var info = new ProcessStartInfo(Find(exeName), string.Join(" ", arguments.Select(Quote)))
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                StandardErrorEncoding = Encoding.UTF8,
            };
            info.EnvironmentVariables["PGPASSWORD"] = cfg.Password ?? "";
            info.EnvironmentVariables["PGCLIENTENCODING"] = "UTF8";
            info.EnvironmentVariables["PGCONNECT_TIMEOUT"] = "15";

            var errors = new StringBuilder();
            using (var p = new Process { StartInfo = info })
            {
                p.ErrorDataReceived += (s, e) =>
                {
                    if (e.Data == null) return;
                    lock (errors)
                    {
                        errors.AppendLine(e.Data);
                        if (errors.Length > 8000) errors.Remove(0, errors.Length - 4000);
                    }
                };
                p.Start();
                p.BeginErrorReadLine();
                p.WaitForExit();
                if (p.ExitCode != 0)
                    throw new UserMessageException("Công cụ sao lưu / phục hồi của PostgreSQL báo lỗi (mã " + p.ExitCode + "). Chi tiết xem trong nhật ký phần mềm.",
                        new Exception(exeName + ": " + errors.ToString().Trim()));
            }
        }

        public static List<string> ConnectionArguments(ConnectionConfig cfg, string database)
        {
            var b = new NpgsqlConnectionStringBuilder(cfg.ToPgOptions("backup").Build());
            // tên CSDL truyền dạng conninfo để tên chứa '=' hay dấu cách không bị hiểu thành tham số khác
            string dbname = "dbname='" + database.Replace(@"\", @"\\").Replace("'", @"\'") + "'";
            return new List<string> { "-h", b.Host, "-p", b.Port.ToString(), "-U", cfg.Username, "-w", "-d", dbname };
        }

        // Quy tắc tách tham số của Windows: dấu \ đứng trước " (hoặc trước dấu " đóng) phải nhân đôi
        static string Quote(string value)
        {
            if (value.Length > 0 && value.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return value;
            var sb = new StringBuilder("\"");
            int slashes = 0;
            foreach (char c in value)
            {
                if (c == '\\') { slashes++; continue; }
                if (c == '"') sb.Append('\\', slashes * 2 + 1);
                else sb.Append('\\', slashes);
                slashes = 0;
                sb.Append(c);
            }
            sb.Append('\\', slashes * 2).Append('"');
            return sb.ToString();
        }
    }
}
