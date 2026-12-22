using System;
using Pg;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Data.Connection
{
    /// <summary>Kết nối PostgreSQL chính và các thao tác trên nó. Dùng qua AppState.Database.</summary>
    public class AppDatabase
    {
        public AppDatabase(Db connection)
        {
            Connection = connection;
            Connection.Error += OnError;
        }

        /// <summary>Kết nối dùng chung (Pg.Db): lệnh nào lỗi thì ném exception; lỗi cuối cùng nằm ở <see cref="LastError"/>.</summary>
        public Db Connection { get; private set; }

        public string LastError { get; private set; } = "";

        /// <summary>Chạy thao tác DB, lỗi thì trả false (lỗi đã được ghi log). Dùng cho luồng giao diện cần chạy tiếp khi DB lỗi.</summary>
        public bool Try(Func<bool> action)
        {
            return Try(action, false);
        }

        /// <summary>Lỗi của lần Try gần nhất (null nếu thành công), để giao diện báo lý do cho người dùng.</summary>
        public Exception LastTryError { get; private set; }

        // Exception vừa được OnError ghi log (theo luồng), để Try không ghi trùng
        [ThreadStatic] static Exception lastLoggedException;

        public T Try<T>(Func<T> action, T onError)
        {
            LastTryError = null;
            try { return action(); }
            catch (Exception ex)
            {
                LastTryError = ex;
                LastError = ex.Message;
                // lỗi đi qua lớp Db đã được ghi log ở OnError; lỗi khác (NullReference, định dạng...) ghi ở đây để không bị nuốt im lặng
                if (!ReferenceEquals(ex, lastLoggedException))
                {
                    try { AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong thao tác dữ liệu", ex); } catch { }
                }
                return onError;
            }
        }

        /// <summary>Mô tả ngắn lỗi của lần Try gần nhất, bằng tiếng Việt cho người dùng.</summary>
        public string DescribeLastError()
        {
            Exception ex = LastTryError;
            var pg = ex as Npgsql.PostgresException;
            if (pg != null && pg.SqlState == "23505") return Lang.T("dữ liệu bị trùng (ví dụ tên đăng nhập đã tồn tại).");
            if (pg != null && pg.SqlState == "23503") return Lang.T("dữ liệu đang được sử dụng ở nơi khác.");
            return ex != null ? UserError.Text(ex) : Lang.T("lỗi không xác định (xem nhật ký).");
        }

        public bool IsConnected()
        {
            string err;
            return Connection.Ping(out err);
        }

        /// <summary>Kết nối lấy từ pool theo từng lệnh nên không có "mở/đóng": chỉ kiểm tra lại được hay chưa, lỗi thì nhớ vào LastError.</summary>
        public bool CheckConnection()
        {
            string err;
            if (Connection.Ping(out err)) return true;
            LastError = err;
            return false;
        }

        // Db bắn sự kiện trước khi ném lỗi: ghi log + nhớ lỗi cuối
        void OnError(string sql, Exception ex)
        {
            LastError = ex.Message;
            lastLoggedException = ex;
            AppLog.Add(LogType.Error, LogModule.Db, "SQL lỗi", ex, new { sql = sql });
        }
    }
}
