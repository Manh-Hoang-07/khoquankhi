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

namespace STM_KhaiThac_AnNinh.Core.Stores
{
    /// <summary>Mã hóa mật khẩu trong connections.json bằng DPAPI theo máy (cùng định dạng connection.json của app Avigilon).</summary>
    public static class ConnectionSecret
    {
        const string Prefix = "dpapi:";
        static readonly byte[] entropy = Encoding.UTF8.GetBytes("STM_AnNinh_KM.ConnectionConfig.v1");

        public static string Protect(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            byte[] data = ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), entropy, DataProtectionScope.LocalMachine);
            return Prefix + Convert.ToBase64String(data);
        }

        /// <summary>Bản rõ; chuỗi không có "dpapi:" coi là gõ tay dạng rõ. Không giải mã được thì trả rỗng và ghi log.</summary>
        public static string Unprotect(string stored)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            if (IsPlain(stored)) return stored;
            try
            {
                byte[] data = ProtectedData.Unprotect(Convert.FromBase64String(stored.Substring(Prefix.Length)), entropy, DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(data);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không giải mã được mật khẩu trong connections.json (file chép từ máy khác?)", ex);
                return "";
            }
        }

        public static bool IsPlain(string stored)
        {
            return !string.IsNullOrEmpty(stored) && !stored.StartsWith(Prefix, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Đọc/ghi %ProgramData%\STM\STM_AnNinh_KhaiThac\connections.json.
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
                    if (!IsCurrentFormat(FilePath)) throw new InvalidOperationException(Lang.T("File có cấu trúc cũ, phần mềm không còn đọc được. Hãy xóa file này rồi cấu hình lại kết nối."));
                }
                catch (Exception ex)
                {
                    error = Lang.T("Không đọc được file cấu hình ") + FilePath + ": " + ex.Message;
                    AppLog.Add(LogType.Error, LogModule.App, "Lỗi đọc file kết nối", data: new { error = error });
                    return null;
                }

                AppConnections c = JsonConfigFile.Load<AppConnections>(FilePath, out error);
                if (c != null && ProtectPlainSecrets(c))
                {
                    try { Save(c); }
                    catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.App, "Không ghi lại được mật khẩu đã mã hóa", ex); }
                }
                return c;
            }
        }

        /// <summary>
        /// Máy chủ MQTT trong connections.json. File chưa có mục "mqtt" (bản cũ lấy IP, cổng từ CSDL và viết cứng tài khoản)
        /// thì ghi IP, cổng cũ kèm tài khoản cũ vào file để cập nhật phần mềm không mất kết nối. null = chưa cấu hình.
        /// </summary>
        public static MqttEndpoint LoadMqtt(string legacyHost, int legacyPort)
        {
            lock (gate)
            {
                string error;
                AppConnections c = Load(out error);
                if (c == null) return null;
                if (c.Mqtt != null || string.IsNullOrWhiteSpace(legacyHost)) return c.Mqtt;

                c.Mqtt = new MqttEndpoint { Host = legacyHost.Trim(), Port = legacyPort, Username = "username", Password = ConnectionSecret.Protect("password") };
                try
                {
                    Save(c);
                    AppLog.Add(LogType.Info, LogModule.App, "Đã chuyển cấu hình MQTT sang connections.json", data: new { host = c.Mqtt.Host, port = c.Mqtt.Port });
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Không ghi được cấu hình MQTT", ex);
                }
                return c.Mqtt;
            }
        }

        /// <summary>Ghi file. Lỗi thì ném.</summary>
        public static void Save(AppConnections c)
        {
            lock (gate)
            {
                c.Version = AppConnections.CurrentVersion;
                // key chỉ do DbSecrets ghi: luôn giữ giá trị đang có trong file
                c.DataKey = STM.Shared.Security.DbSecrets.ReadStoredKey(FilePath);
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

        static bool ProtectPlainSecrets(AppConnections c)
        {
            bool changed = false;
            Func<string, string> protect = s =>
            {
                if (!ConnectionSecret.IsPlain(s)) return s;
                changed = true;
                return ConnectionSecret.Protect(s);
            };
            if (c.Database != null) c.Database.Password = protect(c.Database.Password);
            if (c.Vms != null && c.Vms.Database != null) c.Vms.Database.Password = protect(c.Vms.Database.Password);
            if (c.Vms != null && c.Vms.Server != null) c.Vms.Server.Password = protect(c.Vms.Server.Password);
            if (c.Elasticsearch != null) c.Elasticsearch.Password = protect(c.Elasticsearch.Password);
            if (c.Mqtt != null) c.Mqtt.Password = protect(c.Mqtt.Password);
            return changed;
        }
    }
}
