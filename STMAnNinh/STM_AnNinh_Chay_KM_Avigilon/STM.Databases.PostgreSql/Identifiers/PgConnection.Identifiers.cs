using System.Collections.Generic;
using Npgsql;

namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Tự đặt ngoặc kép đúng hoa/thường cho tên bảng/cột (tùy chọn, mặc định tắt).
    /// Chỉ cần khi schema giữ tên viết hoa kiểu SQL Server ("tblEvent") mà câu SQL viết lẫn lộn hoa/thường.
    /// Chi tiết cách hoạt động: xem <see cref="IdentifierQuoter"/>.
    /// </summary>
    public partial class PgConnection
    {
        private readonly object _quoterLock = new object();
        private volatile IdentifierQuoter _quoter;

        /// <summary>Bật/tắt tự đặt ngoặc kép tên bảng/cột. Mặc định false.</summary>
        public bool AutoQuoteIdentifiers { get; set; }

        public void RefreshIdentifiers()
        {
            ResetIdentifiers();
            GetQuoter();
        }

        private void ResetIdentifiers()
        {
            lock (_quoterLock) { _quoter = null; }
        }

        /// <summary>Quoter hiện hành (nạp từ DB nếu chưa có); null nếu tắt hoặc chưa đọc được.</summary>
        private IdentifierQuoter GetQuoter()
        {
            if (!AutoQuoteIdentifiers) return null;
            return _quoter ?? LoadQuoter();
        }

        private IdentifierQuoter LoadQuoter()
        {
            lock (_quoterLock)
            {
                if (_quoter != null) return _quoter;
                try
                {
                    using (var c = new NpgsqlConnection(BuildConnectionString()))
                    {
                        c.Open();
                        var nq = new IdentifierQuoter(ReadNames(c, "table_name", "tables"), ReadNames(c, "column_name", "columns"));
                        if (!nq.IsEmpty) _quoter = nq; // DB chưa có bảng thì chưa nhớ, lần sau đọc lại
                        return nq;
                    }
                }
                catch
                {
                    // Không đọc được thì để nguyên câu SQL; lệnh chính sẽ tự báo lỗi kết nối.
                    return null;
                }
            }
        }

        private static List<string> ReadNames(NpgsqlConnection c, string column, string view)
        {
            // current_schemas(false): các schema trong search_path (không gồm pg_catalog)
            string sql = "select distinct " + column + " from information_schema." + view +
                         " where table_schema = any (current_schemas(false))";
            var names = new List<string>();
            using (var cmd = new NpgsqlCommand(sql, c))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read()) names.Add(r.GetString(0));
            }
            return names;
        }

        /// <summary>Đặt ngoặc kép đúng hoa/thường cho tên bảng/cột trong câu SQL (không làm gì nếu tắt).</summary>
        private string Q(string sql)
        {
            var q = GetQuoter();
            return q == null ? sql : q.Quote(sql);
        }
    }
}
