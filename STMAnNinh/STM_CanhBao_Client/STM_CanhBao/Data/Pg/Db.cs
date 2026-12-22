// Pg 1.0 — lớp truy cập PostgreSQL (Npgsql + Dapper), độc lập: copy từ STM_AnNinh_Chay_KM_Avigilon, project này tự sửa bản của mình.
// Copy cả thư mục Pg vào project khác; phụ thuộc NuGet: Npgsql, Dapper. Không biết bảng nào, không chứa câu SQL nào.
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using STM_CanhBao.Core.Common;

namespace Pg
{
    /// <summary>
    /// Mỗi lệnh mượn một kết nối từ pool rồi trả ngay, nên một Db dùng chung nhiều luồng được.
    /// Lỗi luôn được ném lên (kèm sự kiện <see cref="Error"/> để ghi log). Tham số: object ẩn danh, DynamicParameters hoặc IDictionary.
    /// </summary>
    public sealed class Db
    {
        public const string Version = "1.0";

        readonly string connectionString;

        /// <summary>Bắn trước khi ném lỗi: (câu SQL, exception). Handler không được ném.</summary>
        public event Action<string, Exception> Error;

        public Db(PgOptions options) : this((options ?? throw new ArgumentNullException("options")).Build()) { }

        public Db(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException("Thiếu chuỗi kết nối", "connectionString");
            PgSetup.Init();
            this.connectionString = connectionString;
        }

        /// <summary>Kiểm tra kết nối được hay không; không ném lỗi, lý do nằm trong <paramref name="error"/>.</summary>
        public bool Ping(out string error)
        {
            try
            {
                using (var c = Connect()) c.ExecuteScalar("select 1");
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                error = UserError.Text(ex);
                return false;
            }
        }

        #region Đồng bộ

        public List<T> Query<T>(string sql, object param = null)
        {
            return Run(sql, c => c.Query<T>(sql, Wrap(param)).ToList());
        }

        public T QueryFirstOrDefault<T>(string sql, object param = null)
        {
            return Run(sql, c => c.QueryFirstOrDefault<T>(sql, Wrap(param)));
        }

        /// <summary>Giá trị ô đầu tiên (NULL/không có dòng → default). Lấy id mới: "insert ... returning id".</summary>
        public T Scalar<T>(string sql, object param = null)
        {
            return Run(sql, c => c.ExecuteScalar<T>(sql, Wrap(param)));
        }

        /// <summary>Số dòng bị ảnh hưởng.</summary>
        public int Execute(string sql, object param = null)
        {
            return Run(sql, c => c.Execute(sql, Wrap(param)));
        }

        /// <summary>Kết quả vào DataTable (cho lưới/báo cáo). Cột trùng tên được thêm hậu tố _1, _2...</summary>
        public DataTable GetTable(string sql, object param = null)
        {
            return Run(sql, c =>
            {
                using (var r = c.ExecuteReader(sql, Wrap(param))) return ReadTable(r);
            });
        }

        /// <summary>Chạy nhiều lệnh trong một giao dịch: không ném lỗi thì commit, ném thì rollback rồi ném tiếp.</summary>
        public void InTransaction(Action<DbTx> work)
        {
            InTransaction<object>(tx => { work(tx); return null; });
        }

        public T InTransaction<T>(Func<DbTx, T> work)
        {
            string last = "(transaction)";
            try
            {
                using (var c = Connect())
                using (var t = c.BeginTransaction())
                {
                    try
                    {
                        var tx = new DbTx(c, t, s => last = s);
                        T result = work(tx);
                        t.Commit();
                        return result;
                    }
                    catch
                    {
                        try { t.Rollback(); } catch { /* kết nối đã hỏng */ }
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Raise(last, ex);
                throw;
            }
        }

        #endregion

        #region Async

        public async Task<List<T>> QueryAsync<T>(string sql, object param = null, CancellationToken ct = default(CancellationToken))
        {
            return await RunAsync(sql, async c => (await c.QueryAsync<T>(new CommandDefinition(sql, Wrap(param), cancellationToken: ct))).ToList()).ConfigureAwait(false);
        }

        public async Task<T> ScalarAsync<T>(string sql, object param = null, CancellationToken ct = default(CancellationToken))
        {
            return await RunAsync(sql, c => c.ExecuteScalarAsync<T>(new CommandDefinition(sql, Wrap(param), cancellationToken: ct))).ConfigureAwait(false);
        }

        public async Task<int> ExecuteAsync(string sql, object param = null, CancellationToken ct = default(CancellationToken))
        {
            return await RunAsync(sql, c => c.ExecuteAsync(new CommandDefinition(sql, Wrap(param), cancellationToken: ct))).ConfigureAwait(false);
        }

        public async Task<DataTable> GetTableAsync(string sql, object param = null, CancellationToken ct = default(CancellationToken))
        {
            return await RunAsync(sql, async c =>
            {
                using (var r = await c.ExecuteReaderAsync(new CommandDefinition(sql, Wrap(param), cancellationToken: ct)).ConfigureAwait(false))
                    return ReadTable(r);
            }).ConfigureAwait(false);
        }

        #endregion

        #region Nội bộ

        NpgsqlConnection Connect()
        {
            var c = new NpgsqlConnection(connectionString);
            try { c.Open(); }
            catch { c.Dispose(); throw; }
            return c;
        }

        T Run<T>(string sql, Func<NpgsqlConnection, T> action)
        {
            try
            {
                using (var c = Connect()) return action(c);
            }
            catch (Exception ex)
            {
                Raise(sql, ex);
                throw;
            }
        }

        async Task<T> RunAsync<T>(string sql, Func<NpgsqlConnection, Task<T>> action)
        {
            try
            {
                using (var c = new NpgsqlConnection(connectionString))
                {
                    await c.OpenAsync().ConfigureAwait(false);
                    return await action(c).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Raise(sql, ex);
                throw;
            }
        }

        void Raise(string sql, Exception ex)
        {
            if (ex is OperationCanceledException) return;   // hủy chủ động không phải lỗi
            try { var h = Error; if (h != null) h(sql, ex); } catch { }
        }

        internal static object Wrap(object param)
        {
            if (param == null || param is DynamicParameters) return param;
            if (param is IEnumerable<KeyValuePair<string, object>>) return new DynamicParameters(param);
            return param;
        }

        internal static DataTable ReadTable(IDataReader r)
        {
            var dt = new DataTable("Table");
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < r.FieldCount; i++)
            {
                string name = r.GetName(i);
                if (string.IsNullOrEmpty(name)) name = "Column" + i;
                string unique = name;
                int n = 1;
                while (!used.Add(unique)) unique = name + "_" + n++;
                dt.Columns.Add(unique, r.GetFieldType(i));
            }
            dt.BeginLoadData();
            try
            {
                var values = new object[r.FieldCount];
                while (r.Read())
                {
                    r.GetValues(values);
                    dt.LoadDataRow(values, true);
                }
            }
            finally { dt.EndLoadData(); }
            return dt;
        }

        #endregion
    }

    /// <summary>Các lệnh chạy trong một giao dịch (xem <see cref="Db.InTransaction"/>).</summary>
    public sealed class DbTx
    {
        readonly NpgsqlConnection conn;
        readonly NpgsqlTransaction tx;
        readonly Action<string> track;

        internal DbTx(NpgsqlConnection conn, NpgsqlTransaction tx, Action<string> track)
        {
            this.conn = conn; this.tx = tx; this.track = track;
        }

        public int Execute(string sql, object param = null) { track(sql); return conn.Execute(sql, Db.Wrap(param), tx); }
        public List<T> Query<T>(string sql, object param = null) { track(sql); return conn.Query<T>(sql, Db.Wrap(param), tx).ToList(); }
        public T Scalar<T>(string sql, object param = null) { track(sql); return conn.ExecuteScalar<T>(sql, Db.Wrap(param), tx); }
        public DataTable GetTable(string sql, object param = null)
        {
            track(sql);
            using (var r = conn.ExecuteReader(sql, Db.Wrap(param), tx)) return Db.ReadTable(r);
        }
    }
}
