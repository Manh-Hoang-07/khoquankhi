using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Pg
{
    /// <summary>Một bước migrate: version tăng dần, chỉ tiến (không có bước lùi; lùi bằng khôi phục sao lưu).</summary>
    public sealed class MigrationScript
    {
        public int Version { get; set; }
        public string Name { get; set; }
        public string Sql { get; set; }

        /// <summary>SHA-256 của nội dung script (bỏ khác biệt xuống dòng), dùng phát hiện script đã áp dụng bị sửa.</summary>
        public string Checksum
        {
            get
            {
                string text = (Sql ?? "").Replace("\r\n", "\n").Trim();
                using (var sha = SHA256.Create())
                    return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "").ToLowerInvariant();
            }
        }
    }

    public sealed class MigrationResult
    {
        /// <summary>Các version vừa được áp dụng trong lần chạy này (rỗng nếu DB đã mới nhất).</summary>
        public List<int> Applied = new List<int>();
        /// <summary>Version cao nhất của module sau khi chạy.</summary>
        public int CurrentVersion;
    }

    public class MigrationException : Exception
    {
        public MigrationException(string message) : base(message) { }
    }

    /// <summary>
    /// Migrate CSDL theo version. Mỗi phần mềm/module có lịch sử riêng trong tbl_schema_versions (cột module),
    /// nên nhiều phần mềm dùng chung một DB không giẫm lên nhau. Không biết bảng nào, script do app cung cấp.
    /// Toàn bộ các bước chưa áp dụng chạy trong MỘT giao dịch (PostgreSQL hỗ trợ DDL trong giao dịch):
    /// lỗi thì không có gì được áp dụng. Khóa tư vấn ngăn nhiều máy khởi động cùng lúc chạy trùng.
    /// </summary>
    public static class Migrator
    {
        const string CreateVersionTable =
            "create table if not exists tbl_schema_versions (" +
            " module varchar(50) not null," +
            " version integer not null," +
            " name varchar(200) not null," +
            " checksum varchar(64) not null," +
            " applied_at timestamp not null default now()," +
            " primary key (module, version))";

        class AppliedRow
        {
            public int Version { get; set; }
            public string Checksum { get; set; }
        }

        /// <summary>Đọc các script nhúng trong assembly có tên dạng "[prefix]V001__ten_ngan.sql" (đặt LogicalName trong csproj).</summary>
        public static List<MigrationScript> LoadEmbedded(Assembly assembly, string resourcePrefix)
        {
            var list = new List<MigrationScript>();
            var rx = new Regex(@"V(\d+)__(.+)\.sql$", RegexOptions.IgnoreCase);
            foreach (string name in assembly.GetManifestResourceNames())
            {
                if (!name.StartsWith(resourcePrefix, StringComparison.Ordinal)) continue;
                Match m = rx.Match(name.Substring(resourcePrefix.Length));
                if (!m.Success) continue;
                using (Stream s = assembly.GetManifestResourceStream(name))
                using (var r = new StreamReader(s, Encoding.UTF8))
                    list.Add(new MigrationScript { Version = int.Parse(m.Groups[1].Value), Name = m.Groups[2].Value, Sql = r.ReadToEnd() });
            }
            return list.OrderBy(x => x.Version).ToList();
        }

        /// <summary>Version cao nhất đã áp dụng của module (0 nếu chưa có gì hoặc chưa có bảng lịch sử).</summary>
        public static int GetCurrentVersion(Db db, string module)
        {
            bool exists = db.Scalar<bool>("select to_regclass('tbl_schema_versions') is not null");
            if (!exists) return 0;
            return db.Scalar<int?>("select max(version) from tbl_schema_versions where module = @module", new { module }) ?? 0;
        }

        /// <summary>Ném MigrationException nếu DB của module cũ hơn <paramref name="minVersion"/> (dùng khi app không tự migrate).</summary>
        public static void Require(Db db, string module, int minVersion)
        {
            int cur = GetCurrentVersion(db, module);
            if (cur < minVersion)
                throw new MigrationException("CSDL chưa được nâng cấp: version hiện tại " + cur + ", cần tối thiểu " + minVersion + ".");
        }

        /// <summary>Áp dụng các script chưa chạy theo thứ tự version.</summary>
        public static MigrationResult Run(Db db, string module, IEnumerable<MigrationScript> scripts)
        {
            if (string.IsNullOrWhiteSpace(module)) throw new ArgumentException("Thiếu tên module", "module");
            List<MigrationScript> ordered = scripts.OrderBy(s => s.Version).ToList();
            for (int i = 1; i < ordered.Count; i++)
                if (ordered[i].Version == ordered[i - 1].Version)
                    throw new MigrationException("Trùng version " + ordered[i].Version + " (" + ordered[i - 1].Name + ", " + ordered[i].Name + ").");

            return db.InTransaction(tx =>
            {
                tx.Execute("select pg_advisory_xact_lock(hashtext(@key))", new { key = "stm_migrate_" + module });
                tx.Execute(CreateVersionTable);

                Dictionary<int, string> applied = tx.Query<AppliedRow>(
                    "select version, checksum from tbl_schema_versions where module = @module", new { module })
                    .ToDictionary(a => a.Version, a => a.Checksum);

                var result = new MigrationResult();
                foreach (MigrationScript s in ordered)
                {
                    string sum = s.Checksum;
                    string old;
                    if (applied.TryGetValue(s.Version, out old))
                    {
                        if (!string.Equals(old, sum, StringComparison.OrdinalIgnoreCase))
                            throw new MigrationException("Script V" + s.Version.ToString("000") + "__" + s.Name +
                                " đã được áp dụng nhưng nội dung đã bị sửa (checksum khác). Không sửa script cũ; hãy thêm version mới.");
                        continue;
                    }

                    tx.Execute(s.Sql);
                    tx.Execute("insert into tbl_schema_versions (module, version, name, checksum) values (@module, @version, @name, @checksum)",
                        new { module, version = s.Version, name = s.Name, checksum = sum });
                    result.Applied.Add(s.Version);
                }

                int max = applied.Keys.Concat(result.Applied).DefaultIfEmpty(0).Max();
                result.CurrentVersion = max;
                return result;
            });
        }
    }
}
