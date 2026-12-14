using System;
using System.ServiceProcess;
using Pg;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Data.Connection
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

        public T Try<T>(Func<T> action, T onError)
        {
            try { return action(); }
            catch (Exception ex)
            {
                // Trước đây nuốt lỗi im lặng → lỗi DB (ví dụ insert sự kiện) không ai biết. Giờ ghi log.
                try { AppLog.Add(LogType.Error, LogModule.Db, "DB/Try error", ex); } catch { }
                return onError;
            }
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
            AppLog.Add(LogType.Error, LogModule.Db, "SQL lỗi", ex, new { sql = sql });
        }

        /// <summary>CSDL nằm trên máy này (localhost) mà dịch vụ postgresql* đang dừng thì bật lên (chờ tối đa 30 giây).</summary>
        public static void StartLocalPostgresServiceIfNeeded(string host)
        {
            host = (host ?? "").Split(':')[0].Trim().ToLower();
            if (host != "localhost" && host != "127.0.0.1" && host != "." && host != "::1")
                return;
            try
            {
                foreach (ServiceController sc in ServiceController.GetServices())
                {
                    if (sc.ServiceName.StartsWith("postgresql", StringComparison.OrdinalIgnoreCase) && sc.Status == ServiceControllerStatus.Stopped)
                    {
                        sc.Start();
                        sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Lỗi trong StartLocalPostgresServiceIfNeeded", ex);
            }
        }
    }
}
