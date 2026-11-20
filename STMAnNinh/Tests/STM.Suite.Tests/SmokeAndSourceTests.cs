using System.Reflection;
using System.Text.RegularExpressions;
using Npgsql;

namespace STM.Suite.Tests
{
    [Collection("db")]
    public class SmokeAndSourceTests
    {
        readonly DbFixture fx;
        public SmokeAndSourceTests(DbFixture fx) { this.fx = fx; }

        static readonly string[] Namespaces = { "STM_KhaiThac_AnNinh", "STM_CanhBao", "STM_Monitor" };

        // Giá trị mẫu cho tham số; null = không biết tạo => bỏ qua phương thức
        static bool TryArg(ParameterInfo p, out object value)
        {
            Type t = Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType;
            string n = (p.Name ?? "").ToLowerInvariant();
            value = null;
            if (t == typeof(string)) { value = n == "table" ? "tbl_face_events" : n == "tablename" ? "tbl_face_events" : "x"; return true; }
            if (t == typeof(int)) { value = 1; return true; }
            if (t == typeof(long)) { value = 1L; return true; }
            if (t == typeof(double)) { value = 1.0; return true; }
            if (t == typeof(bool)) { value = false; return true; }
            if (t == typeof(DateTime)) { value = DateTime.Now; return true; }
            if (t == typeof(TimeSpan)) { value = TimeSpan.FromHours(8); return true; }
            if (t == typeof(string[])) { value = null; return true; }
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>)) { value = null; return true; }
            if (t.IsClass && !t.IsAbstract && t.GetConstructor(Type.EmptyTypes) != null && t.Namespace != null && Namespaces.Contains(t.Namespace)) { value = Activator.CreateInstance(t); return true; }
            return false;
        }

        /// <summary>
        /// Gọi từng phương thức public của mọi *Repository (KhaiThac, Server/Client, Monitor) với tham số mẫu trên DB thật.
        /// Lỗi PostgreSQL kiểu bảng/cột không tồn tại, sai cú pháp, sai kiểu (SQLSTATE 42xxx, 0A000, XX000...) là lỗi thật của câu lệnh.
        /// Lỗi ràng buộc dữ liệu (23xxx) hay dữ liệu mẫu không hợp lệ (22xxx) và ArgumentException kiểm tra tham số là bình thường.
        /// </summary>
        [SkippableFact]
        public void Every_Repository_Method_Runs_Valid_Sql()
        {
            fx.RequireDb();
            var bad = new List<string>();
            int called = 0, skipped = 0;
            foreach (Type t in typeof(DbFixture).Assembly.GetTypes().Where(x => x.IsClass && !x.IsAbstract && x.Name.EndsWith("Repository") && Namespaces.Contains(x.Namespace) && !x.IsGenericTypeDefinition))
            {
                ConstructorInfo ctor = t.GetConstructor(new[] { typeof(Db) });
                if (ctor == null) continue;
                object repo = ctor.Invoke(new object[] { fx.Strict });
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.FlattenHierarchy).Concat(t.BaseType != null && t.BaseType.IsGenericType ? t.BaseType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) : new MethodInfo[0]))
                {
                    if (m.IsSpecialName || m.Name == "Equals" || m.Name == "GetHashCode" || m.Name == "ToString" || m.Name == "GetType") continue;
                    if (m.Name == "Delete") continue;   // không xóa dữ liệu của test khác
                    if (t.Name == "RawSqlRepository") continue;   // cổng SQL thô: câu lệnh do bên gửi soạn, không có SQL của ứng dụng để kiểm
                    var args = new List<object>();
                    bool ok = true;
                    foreach (ParameterInfo p in m.GetParameters())
                    {
                        object v;
                        if (!TryArg(p, out v)) { ok = false; break; }
                        args.Add(v);
                    }
                    if (!ok) { skipped++; continue; }
                    try { called++; m.Invoke(repo, args.ToArray()); }
                    catch (TargetInvocationException ex)
                    {
                        Exception e = ex.InnerException;
                        PostgresException pg = e as PostgresException ?? e.InnerException as PostgresException;
                        if (pg != null && !pg.SqlState.StartsWith("23") && !pg.SqlState.StartsWith("22"))
                            bad.Add(t.Name + "." + m.Name + ": " + pg.SqlState + " " + pg.MessageText);
                        // các exception khác (ArgumentException, NullReference do tham số mẫu rỗng...) không phải lỗi SQL
                    }
                }
            }
            Assert.True(called > 40, "Chỉ gọi được " + called + " phương thức (bỏ qua " + skipped + "), phản xạ có thể hỏng");
            Assert.True(bad.Count == 0, string.Join("\n", bad));
        }

        // ----- quét mã nguồn: tên bảng/cột trong chuỗi SQL phải có thật trong schema (đã áp mọi migrate) -----
        // Chỉ các file thật sự nằm trong build (khai báo <Compile Include> của csproj), bỏ file *_bak không còn được biên dịch
        static IEnumerable<string> CompiledFiles(string projectDir)
        {
            foreach (string csproj in Directory.EnumerateFiles(projectDir, "*.csproj", SearchOption.AllDirectories))
            {
                string c = csproj.Replace('\\', '/');
                if (c.Contains("/Tests/") || c.Contains("/Tools/") || c.Contains("/bin/") || c.Contains("/obj/")) continue;
                string baseDir = Path.GetDirectoryName(csproj);
                var xml = System.Xml.Linq.XDocument.Load(csproj);
                foreach (var el in xml.Descendants().Where(e => e.Name.LocalName == "Compile"))
                {
                    string inc = (string)el.Attribute("Include");
                    if (inc == null || inc.Contains("*")) continue;
                    string full = Path.GetFullPath(Path.Combine(baseDir, inc.Replace('\\', Path.DirectorySeparatorChar)));
                    if (File.Exists(full)) yield return full;
                }
            }
        }

        static IEnumerable<string> SourceFiles(string projectDir)
        {
            foreach (string f in CompiledFiles(projectDir))
            {
                string n = f.Replace('\\', '/');
                if (n.Contains("/bin/") || n.Contains("/obj/") || n.Contains("/Tests/") || n.Contains("/Tools/") || n.EndsWith(".Designer.cs") || n.EndsWith(".designer.cs")) continue;
                if (n.EndsWith("/frmThongTinSinhVien.cs") || n.EndsWith("/frmRevenuesReport.cs") || n.EndsWith("/RESTServer.cs")) continue;   // RESTServer nhận SQL cũ từ máy trạm (đã ghi trong báo cáo)
                yield return f;
            }
        }

        static string StripComments(string src)
        {
            src = Regex.Replace(src, @"/\*.*?\*/", m => new string('\n', m.Value.Count(c => c == '\n')), RegexOptions.Singleline);
            return string.Join("\n", src.Split('\n').Select(l =>
            {
                int i = l.IndexOf("//", StringComparison.Ordinal);
                if (i < 0) return l;
                return l.Substring(0, i).Count(c => c == '"') % 2 == 0 ? l.Substring(0, i) : l;
            }));
        }

        public static IEnumerable<object[]> Projects()
        {
            yield return new object[] { "STM_AnNinh_Chay_KM_Avigilon" };
            yield return new object[] { "STM_CanhBao_Server" };
            yield return new object[] { "STM_CanhBao_Client" };
            yield return new object[] { "STM_Monitor_MayTinh" };
            yield return new object[] { "STM_KhaiThac_AnNinh_BTLT" };
        }

        [SkippableTheory]
        [MemberData(nameof(Projects))]
        public void Table_Names_And_Insert_Update_Columns_In_Code_Exist(string projectPrefix)
        {
            fx.RequireDb();
            string dir = Directory.GetDirectories(DbFixture.Root).First(d => Path.GetFileName(d).StartsWith(projectPrefix));
            var tables = new HashSet<string>(fx.Strict.GetTable("select tablename from pg_tables where schemaname = 'public' union select viewname from pg_views where schemaname = 'public'")
                .Rows.Cast<DataRow>().Select(r => (string)r[0]));
            var cols = fx.Strict.GetTable("select table_name, column_name from information_schema.columns where table_schema = 'public'").Rows.Cast<DataRow>()
                .GroupBy(r => (string)r["table_name"], r => (string)r["column_name"]).ToDictionary(g => g.Key, g => new HashSet<string>(g));

            var problems = new List<string>();
            int statements = 0;
            foreach (string f in SourceFiles(dir))
            {
                string src = StripComments(File.ReadAllText(f));
                string name = Path.GetFileName(f);
                foreach (Match m in Regex.Matches(src, @"\btbl_[a-z_]+"))
                    if (!tables.Contains(m.Value) && !Regex.IsMatch(m.Value, @"_$")) problems.Add(name + ": bảng không tồn tại " + m.Value);

                foreach (Match m in Regex.Matches(src, @"insert\s+into\s+(tbl_[a-z_]+)\s*\(([^)]*)\)", RegexOptions.IgnoreCase))
                {
                    string table = m.Groups[1].Value;
                    if (!cols.ContainsKey(table)) continue;
                    string list = Regex.Replace(m.Groups[2].Value, @"""\s*\+\s*""|""|\+|\s+", " ");
                    var names = list.Split(',').Select(s => s.Trim().ToLowerInvariant()).Where(s => s.Length > 0).ToList();
                    if (names.Any(n => !Regex.IsMatch(n, @"^[a-z_0-9]+$"))) continue;
                    statements++;
                    foreach (string n in names) if (!cols[table].Contains(n)) problems.Add(name + ": " + table + " không có cột " + n);
                }
                foreach (Match m in Regex.Matches(src, @"update\s+(tbl_[a-z_]+)\s+set\s+(.*?)(?:where|"";|""\s*\+)", RegexOptions.IgnoreCase | RegexOptions.Singleline))
                {
                    string table = m.Groups[1].Value;
                    if (!cols.ContainsKey(table)) continue;
                    statements++;
                    foreach (Match c in Regex.Matches(m.Groups[2].Value, @"(?:^|,|\+|"")\s*""?\s*([a-z_0-9]+)\s*=\s*", RegexOptions.IgnoreCase))
                        if (!cols[table].Contains(c.Groups[1].Value.ToLowerInvariant())) problems.Add(name + ": update " + table + " cột không tồn tại: " + c.Groups[1].Value);
                }
            }
            Assert.True(problems.Count == 0, string.Join("\n", problems.Distinct()));
        }

        [Fact]
        public void No_Reference_To_Removed_Tables_Or_Sql_Server_Syntax()
        {
            // bảng sự kiện cũ đã gộp vào tbl_events: không project nào còn dùng tên cũ trong chuỗi SQL/hằng
            var removed = new Regex(@"\btbl_(temp_)?(crowd|restricted_area|fight|fire_smoke|fall|weapon)_events\b|\btbl_temp_(crowd|restricted_area|fight|fire_smoke|fall|weapon)_events\b");
            var problems = new List<string>();
            foreach (string proj in new[] { "STM_AnNinh_Chay_KM_Avigilon", "STM_CanhBao_Server", "STM_CanhBao_Client", "STM_Monitor_MayTinh", "STM_KhaiThac_AnNinh_BTLT" })
            {
                string dir = Directory.GetDirectories(DbFixture.Root).First(d => Path.GetFileName(d).StartsWith(proj));
                foreach (string f in SourceFiles(dir))
                {
                    string src = StripComments(File.ReadAllText(f));
                    foreach (Match m in removed.Matches(src)) problems.Add(Path.GetFileName(f) + ": còn dùng bảng cũ " + m.Value);
                    foreach (Match m in Regex.Matches(src, @"=\s*N'|select\s+top\s*\(?\s*\d|\bgetdate\s*\(|\bscope_identity|\[dbo\]|\(\s*nolock\s*\)", RegexOptions.IgnoreCase))
                        problems.Add(Path.GetFileName(f) + ": cú pháp SQL Server " + m.Value.Trim());
                }
            }
            Assert.True(problems.Count == 0, string.Join("\n", problems.Distinct()));
        }
    }
}
