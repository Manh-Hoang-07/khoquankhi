using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Đặt ngoặc kép đúng chữ hoa/thường cho tên bảng/cột trong câu SQL.
    ///
    /// Vì sao cần: bảng/cột trong PostgreSQL được tạo với tên giữ nguyên chữ hoa/thường như SQL Server
    /// ("tblEvent", "EventDateTime"). PostgreSQL chỉ phân biệt hoa/thường khi tên nằm trong ngoặc kép,
    /// còn tên không ngoặc kép luôn bị đổi thành chữ thường (và sẽ báo "không tồn tại").
    /// SQL Server thì không phân biệt, nên code cũ viết lẫn lộn (<c>ID</c>, <c>id</c>, <c>tblevent</c>...).
    ///
    /// Cách làm: biết danh sách bảng/cột thật trong DB (đọc từ information_schema), duyệt câu SQL,
    /// gặp từ trùng tên (không phân biệt hoa/thường) thì thay bằng tên đúng trong ngoặc kép.
    /// Không đụng vào: chuỗi '...', tên đã có ngoặc kép "...", tham số @ten, kiểu sau ::, chú thích,
    /// và tên cột đứng ngay trước dấu ( vì đó là lời gọi hàm.
    /// </summary>
    internal sealed class IdentifierQuoter
    {
        private readonly Dictionary<string, string> _tables;
        private readonly Dictionary<string, string> _columns;
        private readonly ConcurrentDictionary<string, string> _cache = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
        private const int MaxCache = 4000;

        public IdentifierQuoter(IEnumerable<string> tables, IEnumerable<string> columns)
        {
            _tables = Build(tables);
            _columns = Build(columns);
        }

        public bool IsEmpty { get { return _tables.Count == 0 && _columns.Count == 0; } }
        public int TableCount { get { return _tables.Count; } }
        public int ColumnCount { get { return _columns.Count; } }

        /// <summary>Tên đúng của bảng (hoa/thường như trong DB), hoặc null nếu không biết.</summary>
        public string ExactTable(string name)
        {
            string v;
            return name != null && _tables.TryGetValue(name, out v) ? v : null;
        }

        /// <summary>Tên đúng của cột, hoặc null nếu không biết.</summary>
        public string ExactColumn(string name)
        {
            string v;
            return name != null && _columns.TryGetValue(name, out v) ? v : null;
        }

        private static Dictionary<string, string> Build(IEnumerable<string> names)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string n in names)
            {
                if (string.IsNullOrEmpty(n)) continue;
                // nếu hai tên chỉ khác hoa/thường thì giữ tên đầu tiên (hiếm gặp)
                if (!d.ContainsKey(n)) d[n] = n;
            }
            return d;
        }

        public string Quote(string sql)
        {
            if (string.IsNullOrEmpty(sql) || IsEmpty) return sql;

            string cached;
            if (_cache.TryGetValue(sql, out cached)) return cached;

            string result = Rewrite(sql);
            if (_cache.Count < MaxCache) _cache[sql] = result;
            return result;
        }

        private string Rewrite(string s)
        {
            var sb = new StringBuilder(s.Length + 32);
            int i = 0, n = s.Length;
            while (i < n)
            {
                char c = s[i];

                // chuỗi '...'
                if (c == '\'')
                {
                    int j = i + 1;
                    while (j < n)
                    {
                        if (s[j] == '\'')
                        {
                            if (j + 1 < n && s[j + 1] == '\'') { j += 2; continue; }
                            break;
                        }
                        j++;
                    }
                    j = Math.Min(j + 1, n);
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }

                // tên đã có ngoặc kép "..."
                if (c == '"')
                {
                    int j = i + 1;
                    while (j < n)
                    {
                        if (s[j] == '"')
                        {
                            if (j + 1 < n && s[j + 1] == '"') { j += 2; continue; }
                            break;
                        }
                        j++;
                    }
                    j = Math.Min(j + 1, n);
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }

                // chú thích -- ... và /* ... */
                if (c == '-' && i + 1 < n && s[i + 1] == '-')
                {
                    int j = s.IndexOf('\n', i);
                    if (j < 0) j = n;
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }
                if (c == '/' && i + 1 < n && s[i + 1] == '*')
                {
                    int j = s.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    j = j < 0 ? n : j + 2;
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }

                // tham số @ten
                if (c == '@')
                {
                    int j = i + 1;
                    while (j < n && IsIdentPart(s[j])) j++;
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }

                // ép kiểu ::kiểu
                if (c == ':' && i + 1 < n && s[i + 1] == ':')
                {
                    int j = i + 2;
                    while (j < n && char.IsWhiteSpace(s[j])) j++;
                    while (j < n && IsIdentPart(s[j])) j++;
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }

                // số (kể cả 1.5, 1e5)
                if (char.IsDigit(c))
                {
                    int j = i + 1;
                    while (j < n && (char.IsLetterOrDigit(s[j]) || s[j] == '.' || s[j] == '_')) j++;
                    sb.Append(s, i, j - i);
                    i = j;
                    continue;
                }

                // định danh (tên bảng/cột/từ khóa/hàm)
                if (IsIdentStart(c))
                {
                    int j = i + 1;
                    while (j < n && IsIdentPart(s[j])) j++;
                    string word = s.Substring(i, j - i);

                    string exact = ExactTable(word);
                    if (exact == null)
                    {
                        exact = ExactColumn(word);
                        if (exact != null && NextNonSpaceIs(s, j, '('))
                            exact = null; // lời gọi hàm trùng tên cột
                    }

                    // Từ khóa SQL trùng tên bảng/cột (Order, Group, User...): giữ nguyên để không làm hỏng
                    // ORDER BY / GROUP BY. Muốn dùng làm tên cột thì viết sẵn ngoặc kép, hoặc đặt sau dấu chấm (t.Order).
                    if (exact != null && Keywords.Contains(word) && PrevNonSpace(sb) != '.')
                        exact = null;

                    if (exact != null)
                    {
                        sb.Append('"').Append(exact).Append('"');
                    }
                    else
                    {
                        sb.Append(word);
                    }
                    i = j;
                    continue;
                }

                sb.Append(c);
                i++;
            }
            return sb.ToString();
        }

        private static readonly HashSet<string> Keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "all", "and", "any", "array", "as", "asc", "between", "by", "case", "cast", "check", "collate", "column",
            "constraint", "create", "cross", "current_date", "current_time", "current_timestamp", "current_user",
            "default", "delete", "desc", "distinct", "do", "else", "end", "except", "exists", "false", "fetch", "for",
            "foreign", "from", "full", "grant", "group", "having", "ilike", "in", "inner", "insert", "intersect", "into",
            "is", "join", "lateral", "left", "like", "limit", "natural", "not", "null", "offset", "on", "only", "or",
            "order", "outer", "primary", "references", "returning", "right", "select", "session_user", "set", "some",
            "table", "then", "to", "true", "union", "unique", "update", "user", "using", "values", "when", "where",
            "window", "with"
        };

        private static char PrevNonSpace(StringBuilder sb)
        {
            for (int k = sb.Length - 1; k >= 0; k--)
            {
                if (char.IsWhiteSpace(sb[k])) continue;
                return sb[k];
            }
            return '\0';
        }

        private static bool NextNonSpaceIs(string s, int from, char ch)
        {
            for (int k = from; k < s.Length; k++)
            {
                if (char.IsWhiteSpace(s[k])) continue;
                return s[k] == ch;
            }
            return false;
        }

        private static bool IsIdentStart(char c) { return char.IsLetter(c) || c == '_'; }
        private static bool IsIdentPart(char c) { return char.IsLetterOrDigit(c) || c == '_' || c == '$'; }
    }
}
