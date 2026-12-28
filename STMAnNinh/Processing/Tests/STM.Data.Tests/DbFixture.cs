using System;
using System.IO;
using System.Linq;
using Pg;
using Npgsql;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>
    /// Tạo database tạm (stm_test_xxxxxxxx) từ Database/V*.sql, dùng chung cho cả bộ test, xóa khi xong.
    /// Cần biến môi trường STM_TEST_PG = chuỗi kết nối Npgsql tới database "postgres" bằng tài khoản có quyền CREATE DATABASE.
    /// Không có biến này thì các test bị bỏ qua (Skip), không báo lỗi.
    /// </summary>
    public class DbFixture : IDisposable
    {
        public const string EnvName = "STM_TEST_PG";

        readonly string adminCs;
        readonly string dbName;

        /// <summary>Kết nối Db dùng chung cho cả bộ test (lỗi SQL ném exception).</summary>
        public Db Strict { get; private set; }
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
                foreach (string f in Directory.GetFiles(Path.Combine(SolutionRoot, "Database"), "V*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
                    Exec(c, File.ReadAllText(f));
                Exec(c, "select fn_create_all_event_partitions(12)");
            }

            Strict = new Db(ConnectionString);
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
