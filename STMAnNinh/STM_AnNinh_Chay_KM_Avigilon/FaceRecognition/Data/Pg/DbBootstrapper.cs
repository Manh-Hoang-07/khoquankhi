using System;
using System.Diagnostics;
using Dapper;
using Npgsql;
using STM_AnNinh.Core.Common;

namespace Pg
{
    /// <summary>Kết quả kiểm tra kết nối (không ném lỗi; lỗi nằm ở <see cref="Error"/>).</summary>
    public sealed class DbTestResult
    {
        /// <summary>Kết nối được tới máy chủ PostgreSQL (qua CSDL "postgres" hoặc CSDL đích).</summary>
        public bool ServerReachable;
        /// <summary>CSDL đích đã tồn tại.</summary>
        public bool DatabaseExists;
        /// <summary>Tài khoản có quyền tạo CSDL (superuser hoặc CREATEDB). null = không xác định được.</summary>
        public bool? CanCreateDatabase;
        public string ServerVersion;
        public long LatencyMs;
        public string Error;
        /// <summary>
        /// Lỗi tạm thời (chưa tới được máy chủ, mạng chưa sẵn sàng, máy chủ đang khởi động / quá tải): thử lại sau có thể được.
        /// false khi máy chủ đã trả lời từ chối (sai mật khẩu, không có quyền...): phải sửa cấu hình.
        /// </summary>
        public bool Transient;

        public bool Ok { get { return ServerReachable && DatabaseExists && Error == null; } }
    }

    /// <summary>
    /// Kiểm tra kết nối và tạo CSDL nếu chưa có. Không biết bảng nào: tạo bảng là việc của <see cref="Migrator"/>.
    /// </summary>
    public static class DbBootstrapper
    {
        /// <summary>Chuỗi kết nối tới CSDL bảo trì "postgres" của cùng máy chủ (để kiểm tra/tạo CSDL đích).</summary>
        static string MaintenanceConnectionString(PgOptions o)
        {
            var b = new NpgsqlConnectionStringBuilder(o.Build()) { Database = "postgres", Pooling = false };
            return b.ConnectionString;
        }

        static string TargetConnectionString(PgOptions o)
        {
            var b = new NpgsqlConnectionStringBuilder(o.Build()) { Pooling = false };
            return b.ConnectionString;
        }

        public static DbTestResult Test(PgOptions o)
        {
            var r = new DbTestResult();
            if (o == null || string.IsNullOrWhiteSpace(o.Database))
            {
                r.Error = "Chưa nhập tên CSDL.";
                return r;
            }

            var sw = Stopwatch.StartNew();
            try
            {
                // Ưu tiên CSDL "postgres": biết được CSDL đích có chưa và có quyền tạo không
                using (var c = new NpgsqlConnection(MaintenanceConnectionString(o)))
                {
                    c.Open();
                    r.LatencyMs = sw.ElapsedMilliseconds;
                    r.ServerReachable = true;
                    r.ServerVersion = c.ExecuteScalar<string>("show server_version");
                    r.DatabaseExists = c.ExecuteScalar<bool>("select exists (select 1 from pg_database where datname = @d)", new { d = o.Database });
                    r.CanCreateDatabase = c.ExecuteScalar<bool>("select rolsuper or rolcreatedb from pg_roles where rolname = current_user");
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "3D000" || ex.SqlState == "42501")
            {
                // không có / không được vào CSDL "postgres": thử thẳng CSDL đích
                r.ServerReachable = true;
                TestTarget(o, r, sw);
                return r;
            }
            catch (Exception ex)
            {
                r.Error = UserError.Text(ex);
                r.Transient = IsTransient(ex);
                if (r.Transient && !(ex is PostgresException))
                    DoLoiMayChu(o, r);
                return r;
            }

            if (!r.DatabaseExists)
                return r;

            TestTarget(o, r, sw);
            return r;
        }

        static void TestTarget(PgOptions o, DbTestResult r, Stopwatch sw)
        {
            try
            {
                using (var c = new NpgsqlConnection(TargetConnectionString(o)))
                {
                    c.Open();
                    if (r.LatencyMs == 0) r.LatencyMs = sw.ElapsedMilliseconds;
                    if (r.ServerVersion == null) r.ServerVersion = c.ExecuteScalar<string>("show server_version");
                    r.DatabaseExists = true;
                    r.ServerReachable = true;
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "3D000")
            {
                r.DatabaseExists = false;
            }
            catch (Exception ex)
            {
                r.Error = UserError.Text(ex);
                r.Transient = IsTransient(ex);
            }
        }

        /// <summary>
        /// Trên Windows, khi máy chủ từ chối (sai tài khoản / mật khẩu) lúc đang thương lượng SSL, nó đóng kết nối ngay
        /// nên Npgsql chỉ thấy "connection forcibly closed" giống lỗi mạng. Dò lại một lần không SSL để đọc mã lỗi thật:
        /// máy chủ trả lời từ chối thì là lỗi cấu hình (không tự thử lại mãi).
        /// </summary>
        static void DoLoiMayChu(PgOptions o, DbTestResult r)
        {
            try
            {
                var b = new NpgsqlConnectionStringBuilder(MaintenanceConnectionString(o)) { SslMode = SslMode.Disable, Timeout = 5 };
                using (var c = new NpgsqlConnection(b.ConnectionString))
                    c.Open();
            }
            catch (PostgresException pg)
            {
                // máy chủ chỉ nhận kết nối SSL (pg_hba "no encryption"): không kết luận được, giữ là lỗi tạm thời
                if (IsTransient(pg) || (pg.MessageText ?? "").IndexOf("no encryption", StringComparison.OrdinalIgnoreCase) >= 0)
                    return;
                r.Transient = false;
                r.Error = UserError.Text(pg);
            }
            catch (Exception)
            {
                // vẫn lỗi mạng: giữ nguyên
            }
        }

        /// <summary>
        /// Lỗi kết nối có thể tự hết khi thử lại: lỗi mạng / hết thời gian chờ (không phải PostgresException),
        /// hoặc máy chủ báo đang khởi động (57P03), quá số kết nối (53300), lỗi kết nối nhóm 08.
        /// </summary>
        public static bool IsTransient(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                var pg = e as PostgresException;
                if (pg != null)
                    return pg.SqlState == "57P03" || pg.SqlState == "53300" || pg.SqlState.StartsWith("08");
            }
            return ex is NpgsqlException || ex is System.Net.Sockets.SocketException || ex is TimeoutException
                || ex is System.IO.IOException || ex.InnerException is System.Net.Sockets.SocketException
                || ex.InnerException is TimeoutException || ex.InnerException is System.IO.IOException;
        }

        /// <summary>Tạo CSDL đích (UTF8) nếu chưa có. Trả true nếu vừa tạo.</summary>
        public static bool CreateDatabaseIfMissing(PgOptions o)
        {
            using (var c = new NpgsqlConnection(MaintenanceConnectionString(o)))
            {
                c.Open();
                bool exists = c.ExecuteScalar<bool>("select exists (select 1 from pg_database where datname = @d)", new { d = o.Database });
                if (exists) return false;

                string name = o.Database.Replace("\"", "\"\"");
                c.Execute("create database \"" + name + "\" encoding 'UTF8' template template0", commandTimeout: 300);
                return true;
            }
        }
    }
}
