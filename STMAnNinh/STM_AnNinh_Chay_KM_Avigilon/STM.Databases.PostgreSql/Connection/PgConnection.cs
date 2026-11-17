using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Npgsql;

namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Kết nối PostgreSQL dùng chung (Npgsql + Dapper). Mỗi lời gọi mượn một NpgsqlConnection từ pool
    /// của Npgsql rồi trả ngay, nên nhiều luồng dùng chung một đối tượng PgConnection an toàn.
    ///
    /// Lớp chia thành nhiều file:
    ///   PgConnection.cs                  trạng thái, Open/Close, chạy lệnh + xử lý lỗi (file này)
    ///   PgConnection.ConnectionString.cs cấu hình và dựng chuỗi kết nối
    ///   PgConnection.Queries.cs          truy vấn đồng bộ, Query&lt;T&gt;, InsertAndGetId, giao dịch
    ///   PgConnection.Async.cs            truy vấn async
    ///   PgConnection.Schema.cs           giờ server, kiểm tra bảng/cột tồn tại
    ///   PgConnection.BulkCopy.cs         nhập hàng loạt
    ///   PgConnection.Identifiers.cs      tự đặt ngoặc kép tên bảng/cột (tùy chọn)
    ///   PgConnection.Compat.cs           các hàm kiểu cũ
    /// </summary>
    public partial class PgConnection : IPgConnectionCompat
    {
        private volatile ConnectionState _state = ConnectionState.Closed;

        static PgConnection()
        {
            // DateTime ghi vào cột timestamp (không múi giờ): bỏ Kind để Npgsql 6+ không báo lỗi với Utc/Local.
            // Lưu ý: đây là cấu hình toàn cục của Dapper (SqlMapper), áp dụng cho cả process.
            SqlMapper.AddTypeHandler(new DateTimeHandler());
        }

        public PgConnection() { }

        public PgConnection(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public PgConnection(string serverName, string databaseName, string userName, string password, int port = 5432)
        {
            ServerName = serverName;
            DatabaseName = databaseName;
            UserName = userName;
            Password = password;
            Port = port;
        }

        #region Trạng thái và lỗi

        public bool ThrowOnError { get; set; } = true;

        public ConnectionState State { get { return _state; } }
        public string LastError { get; private set; }
        public PgException LastException { get; private set; }
        public string LastSql { get; private set; }

        public event PgErrorEventHandler DatabaseConnectionErrorEvent;

        #endregion

        #region Kết nối

        public bool Open()
        {
            try
            {
                using (var c = new NpgsqlConnection(BuildConnectionString()))
                {
                    c.Open();
                }
                _state = ConnectionState.Open;
                ClearError();
                RefreshIdentifiers();
                return true;
            }
            catch (Exception ex)
            {
                return Fail("Open", null, ex, false);
            }
        }

        public void Close()
        {
            _state = ConnectionState.Closed;
        }

        public void ClearPool()
        {
            try
            {
                using (var c = new NpgsqlConnection(BuildConnectionString()))
                {
                    NpgsqlConnection.ClearPool(c);
                }
            }
            catch { /* không có gì để dọn */ }
            _state = ConnectionState.Closed;
        }

        public void Dispose()
        {
            // Không ClearPool: pool dùng chung với các đối tượng khác cùng chuỗi kết nối.
            Close();
        }

        #endregion

        #region Chạy lệnh và xử lý lỗi

        /// <summary>Lấy connection từ pool, chạy `work`, trả connection. Lỗi: xem <see cref="Fail{T}"/>.</summary>
        private T Run<T>(string operation, string sql, Func<NpgsqlConnection, T> work, T onError)
        {
            LastSql = sql;
            try
            {
                using (var c = new NpgsqlConnection(BuildConnectionString()))
                {
                    c.Open();
                    T result = work(c);
                    _state = ConnectionState.Open;
                    ClearError();
                    return result;
                }
            }
            catch (Exception ex)
            {
                return Fail(operation, sql, ex, onError);
            }
        }

        private async Task<T> RunAsync<T>(string operation, string sql, Func<NpgsqlConnection, Task<T>> work, T onError, CancellationToken ct)
        {
            LastSql = sql;
            try
            {
                using (var c = new NpgsqlConnection(BuildConnectionString()))
                {
                    await c.OpenAsync(ct).ConfigureAwait(false);
                    T result = await work(c).ConfigureAwait(false);
                    _state = ConnectionState.Open;
                    ClearError();
                    return result;
                }
            }
            catch (OperationCanceledException)
            {
                throw; // người gọi chủ động hủy: không phải lỗi kết nối
            }
            catch (Exception ex)
            {
                return Fail(operation, sql, ex, onError);
            }
        }

        /// <summary>
        /// Xử lý một lỗi: cập nhật trạng thái, ghi LastError/LastException, bắn sự kiện.
        /// Sau đó ném <see cref="PgException"/> (ThrowOnError = true) hoặc trả <paramref name="onError"/>.
        /// </summary>
        private T Fail<T>(string operation, string sql, Exception ex, T onError)
        {
            var pe = new PgException(operation, sql, ex);

            if (pe.IsConnectionError) _state = ConnectionState.Broken;
            else if (operation == "Open") _state = ConnectionState.Closed;

            LastException = pe;
            LastError = pe.Message;

            try { DatabaseConnectionErrorEvent?.Invoke(pe.Message); }
            catch { /* handler lỗi không được làm hỏng luồng gọi */ }

            if (ThrowOnError) throw pe;
            return onError;
        }

        private void ClearError()
        {
            LastError = null;
            LastException = null;
        }

        #endregion
    }
}
