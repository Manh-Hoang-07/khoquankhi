using System;
using System.IO;
using Databases.PostgreSql;
using Npgsql;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>
    /// Tạo database tạm (stm_test_xxxxxxxx) từ Database/01..04_*.sql, dùng chung cho cả bộ test, xóa khi xong.
    /// Cần biến môi trường STM_TEST_PG = chuỗi kết nối Npgsql tới database "postgres" bằng tài khoản có quyền CREATE DATABASE.
    /// Không có biến này thì các test bị bỏ qua (Skip), không báo lỗi.
    /// </summary>
    public class DbFixture : IDisposable
    {
        public const string EnvName = "STM_TEST_PG";

        readonly string adminCs;
        readonly string dbName;

        /// <summary>Kết nối ném lỗi (PgException) khi SQL sai: dùng cho phần lớn test để lộ lỗi SQL.</summary>
        public PgConnection Strict { get; private set; }
        /// <summary>Kết nối giống app (ThrowOnError = false): lỗi trả false/-1.</summary>
        public PgConnection Lenient { get; private set; }
        public string ConnectionString { get; private set; }
        public bool Available { get; private set; }

        public static string SolutionRoot
        {
            get
            {
                var d = new DirectoryInfo(AppContext.BaseDirectory);
                while (d != null && !File.Exists(Path.Combine(d.FullName, "STM_ANNINH_DEV.sln"))) d = d.Parent;
                if (d == null) throw new InvalidOperationException("Không tìm thấy thư mục chứa STM_ANNINH_DEV.sln");
                return d.FullName;
            }
        }

        public DbFixture()
        {
            adminCs = Environment.GetEnvironmentVariable(EnvName);
            if (string.IsNullOrWhiteSpace(adminCs)) return;

            dbName = "stm_test_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            using (var c = new NpgsqlConnection(adminCs))
            {
                c.Open();
                Exec(c, "create database \"" + dbName + "\" encoding 'UTF8' template template0");
            }

            var b = new NpgsqlConnectionStringBuilder(adminCs) { Database = dbName, Pooling = true };
            ConnectionString = b.ConnectionString;
            using (var c = new NpgsqlConnection(ConnectionString))
            {
                c.Open();
                foreach (string f in new[] { "01_rbac.sql", "02_tables.sql", "03_partitions.sql", "04_triggers.sql" })
                    Exec(c, File.ReadAllText(Path.Combine(SolutionRoot, "Database", f)));
                Exec(c, "select fn_create_all_event_partitions(12)");
            }

            Strict = new PgConnection(ConnectionString) { ThrowOnError = true };
            Lenient = new PgConnection(ConnectionString) { ThrowOnError = false };
            Available = true;
        }

        static void Exec(NpgsqlConnection c, string sql)
        {
            using (var cmd = new NpgsqlCommand(sql, c)) { cmd.CommandTimeout = 120; cmd.ExecuteNonQuery(); }
        }

        public void Dispose()
        {
            if (dbName == null) return;
            try
            {
                NpgsqlConnection.ClearAllPools();
                using (var c = new NpgsqlConnection(adminCs))
                {
                    c.Open();
                    Exec(c, "drop database if exists \"" + dbName + "\" with (force)");
                }
            }
            catch { /* database tạm, không quan trọng */ }
        }

        public void RequireDb()
        {
            Skip.IfNot(Available, "Chưa đặt biến môi trường " + EnvName + " (xem Tests/chay_test.ps1)");
        }
    }

    [CollectionDefinition("db")]
    public class DbCollection : ICollectionFixture<DbFixture> { }
}
