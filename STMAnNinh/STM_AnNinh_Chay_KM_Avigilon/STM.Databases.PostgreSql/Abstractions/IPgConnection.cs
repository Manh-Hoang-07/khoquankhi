using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace STM.Databases.PostgreSql
{
    /// <summary>Delegate của <see cref="IPgConnection.DatabaseConnectionErrorEvent"/>; tham số là nội dung lỗi (kèm câu SQL).</summary>
    public delegate void PgErrorEventHandler(string errorMessage);

    /// <summary>Một câu lệnh trong giao dịch (xem <see cref="IPgConnection.ExecuteTransaction"/>).</summary>
    public sealed class PgStatement
    {
        public PgStatement(string sql, object param = null)
        {
            Sql = sql;
            Param = param;
        }

        public string Sql { get; }
        public object Param { get; }
    }

    /// <summary>
    /// Giao diện kết nối PostgreSQL dùng chung cho mọi project. Chỉ phụ thuộc Npgsql và Dapper.
    /// </summary>
    /// <remarks>
    /// <c>param</c> là đối tượng ẩn danh, ví dụ <c>new { id = 5, from = DateTime.Now }</c>, hoặc Dapper DynamicParameters,
    /// hoặc IDictionary&lt;string, object&gt;. Trong SQL viết <c>@id</c>, <c>@from</c>.
    /// Chỉ tên bảng/cột động mới được ghép chuỗi, và phải lấy từ danh sách cố định.
    ///
    /// Xử lý lỗi (xem <see cref="ThrowOnError"/>):
    ///  - true (mặc định): ném <see cref="PgException"/>.
    ///  - false: không ném; GetTable/GetDataSet/GetValue/Query trả null, ExecuteCommand trả false,
    ///    InsertAndGetId trả -1 (kiểu SqlServerConnection cũ).
    /// Cả hai chế độ đều ghi <see cref="LastError"/>, <see cref="LastException"/> và bắn <see cref="DatabaseConnectionErrorEvent"/>.
    /// Các hàm kiểu cũ (ghép tên bảng, tham số byte[] rời...) nằm ở <see cref="IPgConnectionCompat"/>.
    /// </remarks>
    public interface IPgConnection : IDisposable
    {
        #region Cấu hình

        string ServerName { get; set; }
        string DatabaseName { get; set; }
        string UserName { get; set; }
        string Password { get; set; }

        /// <summary>Cổng PostgreSQL (mặc định 5432). ServerName cũng chấp nhận dạng "host:port".</summary>
        int Port { get; set; }

        /// <summary>
        /// Chuỗi kết nối Npgsql đầy đủ. Gán giá trị thì dùng nguyên chuỗi này (bỏ qua ServerName/Port/...);
        /// đọc thì trả chuỗi đang dùng (tự ghép từ các thuộc tính nếu chưa gán).
        /// </summary>
        string ConnectionString { get; set; }

        /// <summary>true (mặc định): lỗi ném <see cref="PgException"/>. false: nuốt lỗi và trả giá trị lỗi như mô tả ở trên.</summary>
        bool ThrowOnError { get; set; }

        /// <summary>
        /// Tự đặt ngoặc kép đúng hoa/thường cho tên bảng/cột trong câu SQL (mặc định false).
        /// Chỉ cần khi schema có tên viết hoa mà câu SQL viết không đúng hoa/thường (xem <see cref="IdentifierQuoter"/>).
        /// </summary>
        bool AutoQuoteIdentifiers { get; set; }

        #endregion

        #region Trạng thái

        ConnectionState State { get; }

        /// <summary>Thông báo lỗi gần nhất (null nếu lệnh gần nhất thành công).</summary>
        string LastError { get; }

        /// <summary>Ngoại lệ gần nhất (null nếu lệnh gần nhất thành công).</summary>
        PgException LastException { get; }

        /// <summary>Câu SQL cuối cùng gửi tới PostgreSQL (sau khi đặt ngoặc kép tên bảng/cột) - dùng khi debug.</summary>
        string LastSql { get; }

        /// <summary>Sự kiện báo lỗi. Handler ném ngoại lệ sẽ bị bỏ qua.</summary>
        event PgErrorEventHandler DatabaseConnectionErrorEvent;

        #endregion

        #region Kết nối

        /// <summary>
        /// Kiểm tra kết nối được tới server (và nạp danh sách bảng/cột nếu bật AutoQuoteIdentifiers).
        /// Lỗi: ném PgException (ThrowOnError = true) hoặc trả false.
        /// </summary>
        bool Open();

        /// <summary>Đánh dấu đóng. Không đóng pool dùng chung (dùng <see cref="ClearPool"/> nếu thật sự cần).</summary>
        void Close();

        /// <summary>Đóng các connection đang nhàn rỗi trong pool của chuỗi kết nối này (ảnh hưởng mọi đối tượng cùng chuỗi).</summary>
        void ClearPool();

        /// <summary>Đọc lại danh sách bảng/cột trong DB (gọi sau khi vừa tạo bảng/cột mới; chỉ có tác dụng khi bật AutoQuoteIdentifiers).</summary>
        void RefreshIdentifiers();

        #endregion

        #region Truy vấn

        DataTable GetTable(string sql, object param = null);
        DataSet GetDataSet(string sql, object param = null);
        object GetValue(string sql, object param = null);
        bool ExecuteCommand(string sql, object param = null);

        /// <summary>Lệnh có tham số thường (param) kèm 1 tham số nhị phân (ảnh, file...) tên <paramref name="blobParam"/>.</summary>
        bool ExecuteCommand(string sql, object param, string blobParam, byte[] blob);

        /// <summary>Chạy câu SELECT count(*)... và trả số dòng. <paramref name="sql"/> là câu SQL đầy đủ.</summary>
        int GetNumberOfRecords(string sql, object param);

        /// <summary>Trả danh sách đối tượng (Dapper map theo tên cột).</summary>
        List<T> Query<T>(string sql, object param = null);

        /// <summary>Dòng đầu tiên, hoặc default(T) nếu không có dòng.</summary>
        T QueryFirstOrDefault<T>(string sql, object param = null);

        /// <summary>
        /// Chạy INSERT và trả ID vừa chèn. Nếu sql chưa có RETURNING thì tự thêm " RETURNING ID"
        /// (đổi cột khác bằng <paramref name="idColumn"/>). Lỗi (ThrowOnError = false): trả -1.
        /// </summary>
        long InsertAndGetId(string sql, object param, string idColumn = "ID");

        #endregion

        #region Giao dịch

        /// <summary>Chạy nhiều câu lệnh trong một giao dịch: tất cả thành công thì commit, một câu lỗi thì rollback tất cả.</summary>
        bool ExecuteTransaction(IEnumerable<PgStatement> statements);

        #endregion

        #region Async

        Task<DataTable> GetTableAsync(string sql, object param = null, CancellationToken cancellationToken = default);
        Task<object> GetValueAsync(string sql, object param = null, CancellationToken cancellationToken = default);
        Task<bool> ExecuteCommandAsync(string sql, object param = null, CancellationToken cancellationToken = default);
        Task<List<T>> QueryAsync<T>(string sql, object param = null, CancellationToken cancellationToken = default);

        #endregion

        #region Tiện ích

        DateTime GetServerDateTime();
        bool IsTableExist(string tableName);
        bool IsColumnExist(string columnName, string tableName);

        void BulkCopy(DataSet fromDataSet, string toTableName);

        /// <summary>Nhập hàng loạt bằng COPY ... FROM STDIN (FORMAT BINARY). Cột DataTable phải trùng tên cột đích.</summary>
        void BulkCopy(DataTable fromDataTable, string toTableName);

        #endregion
    }
}
