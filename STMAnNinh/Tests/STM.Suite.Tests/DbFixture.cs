using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Npgsql;
using Pg;
using Xunit;

namespace STM.Suite.Tests
{
    /// <summary>
    /// Tạo database tạm (stm_suite_xxxxxxxx) đúng như triển khai thật: Avigilon\Database\01..04_*.sql, rồi các Migrations của
    /// STM_CanhBao_Server (module canhbao) và của KhaiThac (module khaithac) bằng chính Migrator của ứng dụng. Xóa khi xong.
    /// </summary>
    public class DbFixture : IDisposable
    {
        public const string EnvName = "STM_TEST_PG";

        readonly string adminCs;
        readonly string dbName;
        public Db Strict { get; private set; }
        public string ConnectionString { get; private set; }
        public bool Available { get; private set; }

        /// <summary>Thư mục STMAnNinh (chứa các project).</summary>
        public static string Root
        {
            get
            {
                var d = new DirectoryInfo(AppContext.BaseDirectory);
                while (d != null && !Directory.Exists(Path.Combine(d.FullName, "STM_CanhBao_Server"))) d = d.Parent;
                if (d == null) throw new InvalidOperationException("Không tìm thấy thư mục STMAnNinh");
                return d.FullName;
            }
        }

        public static string FaceRecognitionOf(string projectPrefix)
        {
            string dir = Directory.GetDirectories(Root).First(x => Path.GetFileName(x).StartsWith(projectPrefix));
            return dir;
        }

        public static List<MigrationScript> LoadMigrations(string dir)
        {
            var list = new List<MigrationScript>();
            foreach (string f in Directory.GetFiles(dir, "V*__*.sql"))
            {
                Match m = Regex.Match(Path.GetFileName(f), @"^V(\d+)__(.+)\.sql$");
                list.Add(new MigrationScript { Version = int.Parse(m.Groups[1].Value), Name = m.Groups[2].Value, Sql = File.ReadAllText(f) });
            }
            return list.OrderBy(x => x.Version).ToList();
        }

        public static string ServerMigrationsDir { get { return Path.Combine(Root, "STM_CanhBao_Server", "STM_CanhBao", "Migrations"); } }
        public static string KhaiThacMigrationsDir { get { return Path.Combine(FaceRecognitionOf("STM_KhaiThac_AnNinh_BTLT"), "FaceRecognition", "Migrations"); } }
        public static string DatabaseDir { get { return Path.Combine(Root, "STM_AnNinh_Chay_KM_Avigilon", "Database"); } }

        public DbFixture()
        {
            adminCs = Environment.GetEnvironmentVariable(EnvName);
            if (string.IsNullOrWhiteSpace(adminCs)) return;

            dbName = "stm_suite_" + Guid.NewGuid().ToString("N").Substring(0, 8);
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
                    Exec(c, File.ReadAllText(Path.Combine(DatabaseDir, f)));
            }
            Strict = new Db(ConnectionString);
            Migrator.Run(Strict, "canhbao", LoadMigrations(ServerMigrationsDir));
            Migrator.Run(Strict, "khaithac", LoadMigrations(KhaiThacMigrationsDir));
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
            catch { }
        }

        public void RequireDb()
        {
            Skip.IfNot(Available, "Chưa đặt biến môi trường " + EnvName);
        }
    }

    [CollectionDefinition("db")]
    public class DbCollection : ICollectionFixture<DbFixture> { }
}
