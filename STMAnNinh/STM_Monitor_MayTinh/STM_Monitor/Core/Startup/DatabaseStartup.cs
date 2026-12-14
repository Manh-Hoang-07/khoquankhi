using System;
using System.Diagnostics;
using System.Windows.Forms;
using Npgsql;
using Pg;
using STM_Monitor.Core.Common;
using STM_Monitor.Core.Logging;
using STM_Monitor.Core.Stores;
using STM_Monitor.Forms.Setup.General;

namespace STM_Monitor.Core.Startup
{
    /// <summary>Kết quả thử kết nối CSDL.</summary>
    public class ConnectionTestResult
    {
        /// <summary>null nếu kết nối được.</summary>
        public string Error;
        /// <summary>Lỗi tạm thời (máy chủ / mạng chưa sẵn sàng): chờ rồi thử lại là được, không cần sửa cấu hình.</summary>
        public bool Transient;
    }

    /// <summary>
    /// Chưa có cấu hình thì mở form nhập, không kết nối được thì hiện màn hình chờ tự kết nối lại.
    /// Cả hai đều không chặn màn hình chính: việc giám sát máy vẫn chạy khi CSDL chưa sẵn sàng.
    /// </summary>
    public static class DatabaseStartup
    {
        /// <summary>Tham số dòng lệnh khi phần mềm tự mở lại sau khi đổi cấu hình.</summary>
        public const string RestartArgument = "/restart";

        static Form window;   // form cấu hình hoặc màn hình chờ đang mở
        static bool dismissed;

        public static ConnectionTestResult Test(DatabaseEndpoint endpoint)
        {
            try
            {
                PgOptions options = endpoint.ToPgOptions();
                options.ConnectTimeoutSeconds = 5;
                var builder = new NpgsqlConnectionStringBuilder(options.Build()) { Pooling = false };
                using (var connection = new NpgsqlConnection(builder.ConnectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand("select 1", connection))
                        command.ExecuteScalar();
                }
                return new ConnectionTestResult();
            }
            catch (Exception ex)
            {
                return new ConnectionTestResult { Error = ex.Message, Transient = IsTransient(ex) };
            }
        }

        static bool IsTransient(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                var pg = e as PostgresException;
                // máy chủ đã trả lời: chỉ "đang khởi động", "hết kết nối" và lỗi đường truyền là chờ được
                if (pg != null)
                    return pg.SqlState == "57P03" || pg.SqlState == "53300" || pg.SqlState.StartsWith("08");
            }
            return ex is NpgsqlException || ex is System.Net.Sockets.SocketException || ex is TimeoutException
                || ex is System.IO.IOException;
        }

        /// <summary>Gọi trên luồng giao diện sau mỗi lần kiểm tra kết nối.</summary>
        public static void ReportConnection(bool connected)
        {
            if (window != null) return;

            string error;
            AppConnections connections = ConnectionStore.Load(out error);
            bool configured = connections != null && connections.Database != null;
            if (connected && configured)
            {
                dismissed = false;
                return;
            }
            if (dismissed) return;

            if (configured) ShowWaiting(connections.Database);
            else ShowSettings(null, error);
        }

        static void ShowWaiting(DatabaseEndpoint endpoint)
        {
            var form = new frmDatabaseWaiting(endpoint, AppState.Database.LastError, false);
            form.FormClosed += (s, e) =>
            {
                window = null;
                if (form.Result == WaitingResult.Exit)
                    dismissed = true;   // đã đóng: chỉ hiện lại ở lần mất kết nối sau
                else if (form.Result == WaitingResult.Configure)
                    ShowSettings(endpoint, null);
            };
            window = form;
            form.Show();
        }

        static void ShowSettings(DatabaseEndpoint current, string error)
        {
            var form = new frmDatabaseSettings(current, error);
            form.FormClosed += (s, e) =>
            {
                window = null;
                if (form.DialogResult == DialogResult.OK) Restart();
                else if (current == null) dismissed = true;   // chưa cấu hình mà bỏ qua: không hỏi lại tới lần mở sau
            };
            window = form;
            form.Show();
        }

        static void Restart()
        {
            AppLog.Add(LogType.Info, LogModule.App, "Mở lại phần mềm để dùng cấu hình kết nối mới");
            Process.Start(Application.ExecutablePath, RestartArgument);
            AppState.configs.isLogin = true;   // thoát để mở lại, không hỏi mật khẩu
            Application.Exit();
        }
    }
}
