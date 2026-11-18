using System;
using System.Collections.Generic;
using System.Linq;
using STM.Data;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>Đối chiếu lớp C# với bảng thật: thiếu/thừa cột hoặc sai kiểu sẽ báo ngay.</summary>
    [Collection("db")]
    public class SchemaTests
    {
        readonly DbFixture fx;
        public SchemaTests(DbFixture fx) { this.fx = fx; }

        public static IEnumerable<object[]> Entities()
        {
            yield return new object[] { typeof(LogRecord) };
            yield return new object[] { typeof(EmployeeRecord) };
            yield return new object[] { typeof(VehicleRecord) };
            yield return new object[] { typeof(DoorScheduleRecord) };
            yield return new object[] { typeof(MonitoringPointRecord) };
        }

        static bool Compatible(Type t, string pgType)
        {
            if (t == typeof(string)) return pgType == "character varying" || pgType == "text";
            if (t == typeof(int)) return pgType == "integer" || pgType == "smallint";
            if (t == typeof(long)) return pgType == "bigint" || pgType == "integer";
            if (t == typeof(bool)) return pgType == "boolean";
            if (t == typeof(DateTime)) return pgType == "timestamp without time zone";
            if (t == typeof(byte[])) return pgType == "bytea";
            if (t == typeof(double)) return pgType == "double precision";
            return false;
        }

        [SkippableTheory]
        [MemberData(nameof(Entities))]
        public void Entity_Matches_Table_Columns_And_Types(Type entity)
        {
            fx.RequireDb();
            var map = EntityMap.For(entity);
            var cols = fx.Strict.GetTable(
                "select column_name, data_type from information_schema.columns where table_schema = 'public' and table_name = @t",
                new { t = map.Table });
            Assert.True(cols.Rows.Count > 0, "Bảng " + map.Table + " không tồn tại");

            var db = cols.Rows.Cast<System.Data.DataRow>().ToDictionary(r => (string)r["column_name"], r => (string)r["data_type"]);

            var problems = new List<string>();
            foreach (var kv in map.Columns)
            {
                if (!db.ContainsKey(kv.Value)) { problems.Add("Thiếu cột trong DB: " + kv.Value + " (thuộc tính " + kv.Key + ")"); continue; }
                var pt = entity.GetProperty(kv.Key).PropertyType;
                if (!Compatible(pt, db[kv.Value])) problems.Add("Sai kiểu " + kv.Value + ": C# " + pt.Name + " vs DB " + db[kv.Value]);
            }
            var known = new HashSet<string>(map.Columns.Select(c => c.Value)) { "id" };
            foreach (var c in db.Keys.Where(c => !known.Contains(c)))
                problems.Add("Cột DB chưa có thuộc tính: " + c);

            Assert.True(problems.Count == 0, map.Table + ":\n" + string.Join("\n", problems));
        }

        [Fact]
        public void ToSnake_Convention()
        {
            Assert.Equal("full_name", EntityMap.ToSnake("FullName"));
            Assert.Equal("is_blacklist", EntityMap.ToSnake("IsBlacklist"));
            Assert.Equal("computer_ip", EntityMap.ToSnake("ComputerIp"));
            Assert.Equal("id", EntityMap.ToSnake("Id"));
        }
    }
}
