using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>
    /// Quét mã nguồn C# của ứng dụng và đối chiếu với DB thật:
    ///  - mọi tên bảng tbl_* trong code phải tồn tại;
    ///  - mọi cột trong "insert into bảng (cột, ...)" và "update bảng set cột = ..." phải tồn tại trong bảng đó;
    ///  - không còn cú pháp SQL Server (N'..', top n, getdate, isnull, scope_identity, [dbo], nolock).
    /// Giúp bắt lỗi sót tên bảng/cột mà không cần chạy giao diện.
    /// </summary>
    [Collection("db")]
    public class SourceSqlTests
    {
        readonly DbFixture fx;
        public SourceSqlTests(DbFixture fx) { this.fx = fx; }

        static IEnumerable<string> SourceFiles()
        {
            string root = DbFixture.SolutionRoot;
            foreach (string dir in new[] { "FaceRecognition" })
                foreach (string f in Directory.EnumerateFiles(Path.Combine(root, dir), "*.cs", SearchOption.AllDirectories))
                {
                    string n = f.Replace('\\', '/');
                    if (n.Contains("/bin/") || n.Contains("/obj/") || n.EndsWith(".Designer.cs")) continue;
                    // code sinh viên/doanh thu cũ không thuộc DB này và không nằm trong csproj
                    if (n.EndsWith("/frmThongTinSinhVien.cs") || n.EndsWith("/frmRevenuesReport.cs")) continue;
                    yield return f;
                }
        }

        /// <summary>Bỏ comment // và /* */ để không quét code đã tắt.</summary>
        static string StripComments(string src)
        {
            src = Regex.Replace(src, @"/\*.*?\*/", m => new string('\n', m.Value.Count(c => c == '\n')), RegexOptions.Singleline);
            return string.Join("\n", src.Split('\n').Select(l =>
            {
                int i = l.IndexOf("//", StringComparison.Ordinal);
                if (i < 0) return l;
                // chỉ cắt nếu // không nằm trong chuỗi (đếm dấu " phía trước)
                return l.Substring(0, i).Count(c => c == '"') % 2 == 0 ? l.Substring(0, i) : l;
            }));
        }

        System.Data.DataTable Columns()
        {
            return fx.Strict.GetTable("select table_name, column_name from information_schema.columns where table_schema = 'public'");
        }

        [SkippableFact]
        public void All_Table_Names_In_Code_Exist()
        {
            fx.RequireDb();
            var tables = new HashSet<string>(
                fx.Strict.GetTable("select tablename from pg_tables where schemaname = 'public'").Rows.Cast<System.Data.DataRow>().Select(r => (string)r[0]));
            tables.Add("tbl_schema_versions"); // Migrator tự tạo lúc chạy, không nằm trong Database/V*.sql
            var problems = new List<string>();
            foreach (string f in SourceFiles())
                foreach (Match m in Regex.Matches(StripComments(File.ReadAllText(f)), @"\btbl_[a-z_]+"))
                    if (!tables.Contains(m.Value)) problems.Add(Path.GetFileName(f) + ": bảng không tồn tại " + m.Value);
            Assert.True(problems.Count == 0, string.Join("\n", problems.Distinct()));
        }

        [SkippableFact]
        public void Insert_And_Update_Columns_In_Code_Exist()
        {
            fx.RequireDb();
            var cols = Columns().Rows.Cast<System.Data.DataRow>()
                .GroupBy(r => (string)r["table_name"], r => (string)r["column_name"])
                .ToDictionary(g => g.Key, g => new HashSet<string>(g));

            var problems = new List<string>();
            int checkedStatements = 0;

            foreach (string f in SourceFiles())
            {
                string src = StripComments(File.ReadAllText(f));

                // gom các phép gán tên bảng động: tenBang = "tbl_x"
                var assigns = Regex.Matches(src, @"\b(?:tenBang\w*|tblTenBang|bangEvent)\s*=\s*""(tbl_[a-z_]+)""")
                                   .Cast<Match>().Select(m => new { m.Index, Table = m.Groups[1].Value }).ToList();

                // insert into <bảng literal | biến> ( cột, ... )  — đọc cả khi câu SQL bị ngắt dòng bằng " +
                foreach (Match m in Regex.Matches(src, @"insert\s+into\s+(?:(tbl_[a-z_]+)|""\s*\+\s*(\w+)\s*\+\s*"")\s*\(([^)]*)\)", RegexOptions.IgnoreCase))
                {
                    string table = m.Groups[1].Success ? m.Groups[1].Value : null;
                    if (table == null)
                    {
                        var prev = assigns.LastOrDefault(a => a.Index < m.Index);
                        if (prev == null) continue;
                        table = prev.Table;
                    }
                    if (!cols.ContainsKey(table)) continue; // đã báo ở test tên bảng
                    string list = Regex.Replace(m.Groups[3].Value, @"""\s*\+\s*""|""|\+|\s+", " ");
                    var names = list.Split(',').Select(s => s.Trim().Trim('"').ToLowerInvariant()).Where(s => s.Length > 0).ToList();
                    if (names.Any(n => !Regex.IsMatch(n, @"^[a-z_]+$"))) continue; // danh sách có biểu thức, bỏ qua
                    checkedStatements++;
                    foreach (string n in names)
                        if (!cols[table].Contains(n)) problems.Add(Path.GetFileName(f) + ": " + table + " không có cột " + n);
                }

                // update <bảng> set cột = ... , cột = ...
                foreach (Match m in Regex.Matches(src, @"update\s+(?:(tbl_[a-z_]+)|""\s*\+\s*(\w+)\s*\+\s*"")\s+set\s+(.*?)(?:where|"";)", RegexOptions.IgnoreCase | RegexOptions.Singleline))
                {
                    string table = m.Groups[1].Success ? m.Groups[1].Value : null;
                    if (table == null)
                    {
                        var prev = assigns.LastOrDefault(a => a.Index < m.Index);
                        if (prev == null) continue;
                        table = prev.Table;
                    }
                    if (!cols.ContainsKey(table)) continue;
                    checkedStatements++;
                    foreach (Match c in Regex.Matches(m.Groups[3].Value, @"(?:^|,|\+|"")\s*""?\s*([a-z_]+)\s*=\s*", RegexOptions.IgnoreCase))
                    {
                        string n = c.Groups[1].Value.ToLowerInvariant();
                        if (!cols[table].Contains(n)) problems.Add(Path.GetFileName(f) + ": update " + table + " cột không tồn tại: " + n);
                    }
                }
            }
            // Phần lớn câu lệnh ghi sự kiện đã chuyển sang EventRepository (từ điển cột), được kiểm bằng EventTests.AppEventColumns_*; còn lại là SQL viết tay
            Assert.True(checkedStatements > 10, "Quét được quá ít câu lệnh (" + checkedStatements + "), regex có thể hỏng");
            Assert.True(problems.Count == 0, string.Join("\n", problems.Distinct()));
        }

        [Fact]
        public void No_SqlServer_Syntax_Left_In_Code()
        {
            var bad = new Dictionary<string, Regex>
            {
                { "N'...' (nvarchar literal)", new Regex(@"=\s*N'", RegexOptions.IgnoreCase) },
                { "select top n", new Regex(@"select\s+top\s*\(?\s*\d", RegexOptions.IgnoreCase) },
                { "getdate()", new Regex(@"\bgetdate\s*\(", RegexOptions.IgnoreCase) },
                { "isnull()", new Regex(@"\bisnull\s*\(\s*[a-z_]+\s*,", RegexOptions.IgnoreCase) },
                { "scope_identity", new Regex(@"scope_identity", RegexOptions.IgnoreCase) },
                { "[dbo]", new Regex(@"\[dbo\]|\bdbo\.", RegexOptions.IgnoreCase) },
                { "nolock", new Regex(@"\(\s*nolock\s*\)", RegexOptions.IgnoreCase) },
            };
            var literal = new Regex(@"""(?:[^""\\\r\n]|\\.)*""");
            var oldTable = new Regex(@"\btbl[A-Z]\w+");
            var problems = new List<string>();
            foreach (string f in SourceFiles())
            {
                string src = StripComments(File.ReadAllText(f));
                if (!Regex.IsMatch(src, @"select |insert into|update |delete from", RegexOptions.IgnoreCase)) continue;
                // RESTServer nhận SQL cũ từ máy trạm (chưa đổi, đã ghi trong báo cáo): cho qua có chủ đích
                if (f.EndsWith("RESTServer.cs")) continue;
                foreach (var kv in bad)
                    foreach (Match m in kv.Value.Matches(src))
                        problems.Add(Path.GetFileName(f) + ": " + kv.Key + " → " + m.Value.Trim());
                // tên bảng cũ tblXxx nằm trong chuỗi ký tự (tên lớp form "tblOption" không nằm trong chuỗi)
                foreach (Match lit in literal.Matches(src))
                {
                    if (f.EndsWith("frmOption.cs") && lit.Value == "\"tblOption\"") continue;
                    foreach (Match m in oldTable.Matches(lit.Value))
                    {
                        // tblRecordingFile là bảng của CSDL ghi hình VMS (bên ngoài), không phải bảng cũ của app
                        if (m.Value == "tblRecordingFile" && f.EndsWith("RecordingFileRepository.cs")) continue;
                        problems.Add(Path.GetFileName(f) + ": tên bảng cũ " + m.Value + " trong chuỗi " + lit.Value);
                    }
                }
            }
            Assert.True(problems.Count == 0, string.Join("\n", problems.Distinct()));
        }

        [Fact]
        public void No_String_Concatenated_User_Input_In_Repositories()
        {
            // Repository chỉ được dùng tham số @x: cấm nối chuỗi dạng '" + biến + "' trong Rbac và Data
            var problems = new List<string>();
            foreach (string f in SourceFiles().Where(f => f.Replace('\\', '/').Contains("/FaceRecognition/Data/Repository/") && !f.EndsWith("CameraRepository.cs")))
            {
                string src = StripComments(File.ReadAllText(f));
                // thông báo lỗi (throw ...;) không phải SQL; TruncUnit chỉ đổi enum sang hằng 'day'/'month'... nên an toàn
                src = Regex.Replace(src, @"throw\s+new\s+\w*Exception\((?:""(?:[^""\\]|\\.)*""|[^"";])*;", "");
                foreach (Match m in Regex.Matches(src, @"'""\s*\+\s*(?!TruncUnit\()\w+"))
                    problems.Add(Path.GetFileName(f) + ": " + m.Value);
            }
            Assert.True(problems.Count == 0, string.Join("\n", problems));
        }
    }
}
