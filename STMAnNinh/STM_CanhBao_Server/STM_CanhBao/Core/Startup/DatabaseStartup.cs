using System;
using System.Diagnostics;
using System.Windows.Forms;
using Npgsql;
using Pg;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Stores;
using STM_CanhBao.Forms.Setup.General;

namespace STM_CanhBao.Core.Startup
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
    /// Kết nối CSDL lúc mở phần mềm và khi đang chạy: chưa có cấu hình thì mở form nhập,
    /// không kết nối được thì hiện màn hình chờ tự kết nối lại.
    /// </summary>
    public static class DatabaseStartup
    {
        /// <summary>Tham số dòng lệnh khi phần mềm tự mở lại sau khi đổi cấu hình.</summary>
        public const string RestartArgument = "/restart";

        static frmDatabaseWaiting waiting;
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

        /// <summary>Gọi trước khi mở màn hình chính. false: người dùng chọn thoát.</summary>
        public static bool Run()
        {
            while (true)
            {
                string error;
                AppConnections connections = ConnectionStore.Load(out error);
                if (connections == null || connections.Database == null)
                {
                    if (!ShowSettings(null, error)) return false;
                    continue;
                }

                ConnectionTestResult test = Test(connections.Database);
                if (test.Error == null) return true;
                AppLog.Add(LogType.Warning, LogModule.Db, "Chưa kết nối được CSDL lúc mở phần mềm", data: new { error = test.Error });

                if (!test.Transient)
                {
                    if (!ShowSettings(connections.Database, test.Error)) return false;
                    continue;
                }

                using (var form = new frmDatabaseWaiting(connections.Database, test.Error, true))
                {
                    form.ShowDialog();
                    if (form.Result == WaitingResult.Connected) return true;
                    if (form.Result == WaitingResult.Exit) return false;
                }
                ShowSettings(connections.Database, null);   // bỏ qua thì quay lại màn hình chờ
            }
        }

        /// <summary>Gọi trên luồng giao diện sau mỗi lần kiểm tra kết nối khi phần mềm đang chạy.</summary>
        public static void ReportConnection(bool connected)
        {
            if (connected)
            {
                dismissed = false;
                return;
            }
            if (dismissed || waiting != null) return;

            string error;
            AppConnections connections = ConnectionStore.Load(out error);
            if (connections == null || connections.Database == null) return;

            waiting = new frmDatabaseWaiting(connections.Database, AppState.Database.LastError, false);
            waiting.FormClosed += (s, e) =>
            {
                var form = (frmDatabaseWaiting)s;
                if (form.Result == WaitingResult.Exit)
                    dismissed = true;   // đã đóng: chỉ hiện lại ở lần mất kết nối sau
                else if (form.Result == WaitingResult.Configure && ShowSettings(connections.Database, null))
                    Restart();
                waiting = null;
            };
            waiting.Show();
        }

        static bool ShowSettings(DatabaseEndpoint current, string error)
        {
            using (var form = new frmDatabaseSettings(current, error))
                return form.ShowDialog() == DialogResult.OK;
        }

        static void Restart()
        {
            AppLog.Add(LogType.Info, LogModule.App, "Mở lại phần mềm để dùng cấu hình kết nối mới");
            Process.Start(Application.ExecutablePath, RestartArgument);
            Application.Exit();
        }
    }
}
