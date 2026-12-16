using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Npgsql;
using STM_AnNinh.Core.Stores;

namespace STM_AnNinh.Core.Backup
{
    /// <summary>Gọi pg_dump / pg_restore / psql với kết nối của phần mềm. Mật khẩu truyền qua biến môi trường, không nằm trên dòng lệnh.</summary>
    public static class PgTools
    {
        /// <summary>Ưu tiên bản đi kèm bộ cài (thư mục pgtools cạnh exe), sau đó bản PostgreSQL mới nhất cài trên máy.</summary>
        public static string Find(string exeName)
        {
            var dirs = new List<string> { Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pgtools") };
            foreach (var folder in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
            {
                string root = Path.Combine(Environment.GetFolderPath(folder), "PostgreSQL");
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
            throw new InvalidOperationException("Không tìm thấy " + exeName + ". Cài PostgreSQL (hoặc bộ công cụ dòng lệnh) trên máy này, hoặc chép vào thư mục pgtools cạnh phần mềm.");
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
                    throw new InvalidOperationException(exeName + " lỗi (mã " + p.ExitCode + "): " + errors.ToString().Trim());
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
