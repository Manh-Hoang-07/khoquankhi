using System;
using Pg;
using STM_Monitor.Core.Logging;

namespace STM_Monitor.Data.Connection
{
    /// <summary>Kết nối PostgreSQL chính và các thao tác trên nó. Dùng qua AppState.Database.</summary>
    public class AppDatabase
    {
        public AppDatabase(Db connection)
        {
            Connection = connection;
            Connection.Error += OnError;
        }

        /// <summary>Kết nối dùng chung (Pg.Db): lấy từ pool theo từng lệnh, lệnh lỗi thì ném exception.</summary>
        public Db Connection { get; private set; }

        /// <summary>Lý do của lỗi gần nhất.</summary>
        public string LastError { get; private set; } = "";

        /// <summary>Chạy thao tác DB, lỗi thì trả false (lỗi đã ghi log). Dùng cho luồng cần chạy tiếp khi DB lỗi.</summary>
        public bool Try(Func<bool> action)
        {
            return Try(action, false);
        }

        public T Try<T>(Func<T> action, T onError)
        {
            try { return action(); }
            catch { return onError; }
        }

        public bool IsConnected()
        {
            string err;
            return Connection.Ping(out err);
        }

        /// <summary>Kiểm tra kết nối được CSDL hay không; lỗi thì ghi log và nhớ vào LastError.</summary>
        public bool CheckConnection()
        {
            string err;
            if (Connection.Ping(out err)) return true;
            LastError = err;
            AppLog.Add(LogType.Error, LogModule.Db, "Không kết nối được CSDL PostgreSQL", data: new { err = err });
            return false;
        }

        // Db bắn sự kiện trước khi ném lỗi: ghi log + nhớ lỗi cuối
        void OnError(string sql, Exception ex)
        {
            LastError = ex.Message;
            AppLog.Add(LogType.Error, LogModule.Db, "SQL lỗi", ex, new { sql = sql });
        }
    }
}
