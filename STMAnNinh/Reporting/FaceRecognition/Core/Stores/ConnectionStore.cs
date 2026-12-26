using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using Pg;
using SilverSea.Registration;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Core.Stores
{
    /// <summary>Mã hóa mật khẩu trong connections.json bằng key\master.key.</summary>
    public static class ConnectionSecret
    {
        public static string Protect(string plain)
        {
            return STM.Shared.Security.MasterKey.Protect(plain, Configuration.connectionsFile);
        }

        /// <summary>Bản rõ. Không giải mã được thì trả rỗng và ghi log.</summary>
        public static string Unprotect(string stored)
        {
            return STM.Shared.Security.MasterKey.Unprotect(stored, ex => AppLog.Add(LogType.Error, LogModule.App, "Không giải mã được mật khẩu trong connections.json", ex));
        }
    }

    /// <summary>
    /// Đọc/ghi %ProgramData%\Silver Sea Software\CMS-AIS_Reporting\connections.json.
    /// </summary>
    public static class ConnectionStore
    {
        static readonly object gate = new object();

        static string FilePath { get { return Configuration.connectionsFile; } }

        /// <summary>Không có file: trả null, error = null. File lỗi: trả null, error = lý do.</summary>
        public static AppConnections Load(out string error)
        {
            lock (gate)
            {
                error = null;
                if (!File.Exists(FilePath)) return null;

                try
                {
                    if (!IsCurrentFormat(FilePath)) throw new UserMessageException(Lang.T("File có cấu trúc cũ, phần mềm không còn đọc được. Hãy xóa file này rồi cấu hình lại kết nối."));
                }
                catch (Exception ex)
                {
                    error = ex is InvalidOperationException ? UserError.Text(ex) : Lang.T("Không đọc được file cấu hình. Chi tiết xem trong nhật ký phần mềm.");
                    AppLog.Add(LogType.Error, LogModule.App, "Lỗi đọc file kết nối", ex, new { file = FilePath });
                    return null;
                }

                return JsonConfigFile.Load<AppConnections>(FilePath, out error);
            }
        }

        /// <summary>Máy chủ và tài khoản MQTT, chỉ lấy từ mục "mqtt" trong connections.json. null = chưa cấu hình.</summary>
        public static MqttEndpoint LoadMqtt()
        {
            string error;
            AppConnections c = Load(out error);
            return c != null ? c.Mqtt : null;
        }

        /// <summary>Ghi file. Lỗi thì ném.</summary>
        public static void Save(AppConnections c)
        {
            lock (gate)
            {
                c.Version = AppConnections.CurrentVersion;
                JsonConfigFile.Save(FilePath, c);
            }
        }

        public static bool IsCurrentFormat(string path)
        {
            return JObject.Parse(File.ReadAllText(path, Encoding.UTF8)).GetValue("version", StringComparison.OrdinalIgnoreCase) != null;
        }

        public static PgOptions ToPgOptions(DatabaseEndpoint d, string applicationName)
        {
            var o = new PgOptions
            {
                Host = (d.Host ?? "").Trim(),
                Port = d.Port > 0 ? d.Port : 5432,
                Database = (d.Name ?? "").Trim(),
                Username = d.Username ?? "",
                Password = ConnectionSecret.Unprotect(d.Password),
                ApplicationName = applicationName,
            };
            if (d.PoolMax > 0) o.MaxPoolSize = d.PoolMax.Value;
            if (d.ConnectTimeoutSeconds > 0) o.ConnectTimeoutSeconds = d.ConnectTimeoutSeconds.Value;
            if (d.CommandTimeoutSeconds >= 0) o.CommandTimeoutSeconds = d.CommandTimeoutSeconds.Value;
            return o;
        }
    }
}
