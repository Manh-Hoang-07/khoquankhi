using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using Pg;
using SilverSea.Registration;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Startup;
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
    /// Đọc/ghi %ProgramData%\STM\STM_AnNinh_KhaiThac\connections.json. File cấu trúc cũ (chưa có "version") được chuyển sang cấu trúc mới ở lần đọc đầu,
    /// bản cũ giữ lại thành connections.json.bak.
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
                LegacyConfigMigration.Run(Configuration.configFolder, FilePath, Configuration.appSettingsFile);
                error = null;
                if (!File.Exists(FilePath)) return null;

                try
                {
                    if (!IsCurrentFormat(FilePath)) Upgrade();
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

        #region chuyển cấu trúc cũ
        static void Upgrade()
        {
            string error;
            LegacyConnections old = JsonConfigFile.Load<LegacyConnections>(FilePath, out error);
            if (old == null) throw new InvalidOperationException(error);

            // tài khoản máy VMS trước đây nằm trong appsettings.json (mục "vms")
            AppSettings app = JsonConfigFile.Load<AppSettings>(Configuration.appSettingsFile, out error);
            VmsAccountSettings account = app != null ? app.Vms : null;

            var c = new AppConnections();
            if (old.Database != null) c.Database = Convert(old.Database, true);

            string imageHost = (old.MainServerIp ?? "").Trim();
            c.ImageServer.Host = imageHost;
            string faceHost = (old.FaceServerIp ?? "").Trim();
            if (faceHost != "" && faceHost != imageHost)
                AppLog.Add(LogType.Warning, LogModule.App, "faceServerIp khác mainServerIp, cấu trúc mới chỉ dùng một máy chủ ảnh", data: new { faceHost = faceHost, imageHost = imageHost });

            if (old.VmsDatabase != null || account != null)
            {
                c.Vms = new VmsConnection();
                if (old.VmsDatabase != null) c.Vms.Database = Convert(old.VmsDatabase, false);
                c.Vms.Server.Host = c.Vms.Database != null ? c.Vms.Database.Host : imageHost;
                if (account != null)
                {
                    if (!string.IsNullOrEmpty(account.User)) c.Vms.Server.Username = account.User;
                    string pass = !string.IsNullOrEmpty(account.Password) ? account.Password : LocalSecret.Unprotect(account.PasswordProtected);
                    c.Vms.Server.Password = ConnectionSecret.Protect(pass);
                }
            }

            if (old.Elasticsearch != null)
            {
                c.Elasticsearch = new ElasticsearchConnection
                {
                    Uri = old.Elasticsearch.Uri ?? "",
                    Username = TextCrypto.Decrypt(old.Elasticsearch.UserEncrypted),
                    Password = ConnectionSecret.Protect(TextCrypto.Decrypt(old.Elasticsearch.PasswordEncrypted)),
                    CertificateFingerprint = TextCrypto.Decrypt(old.Elasticsearch.CertificateFingerprintEncrypted),
                };
            }

            File.Copy(FilePath, FilePath + ".bak", true);
            Save(c);
            AppLog.Add(LogType.Info, LogModule.App, "Đã chuyển connections.json sang cấu trúc mới, bản cũ đổi đuôi .bak", data: new { file = FilePath });

            // đã chuyển tài khoản VMS sang connections.json thì bỏ khỏi appsettings.json (giữ bản sao)
            if (account != null)
            {
                File.Copy(Configuration.appSettingsFile, Configuration.appSettingsFile + ".bak", true);
                app.Vms = null;
                JsonConfigFile.Save(Configuration.appSettingsFile, app);
            }
        }

        static DatabaseEndpoint Convert(LegacyDatabase old, bool main)
        {
            var d = new DatabaseEndpoint { Name = old.Database ?? "" };
            SplitServer(old.Server, d);
            try
            {
                d.Username = DecryptOld(old.UserNameEncrypted);
                d.Password = ConnectionSecret.Protect(DecryptOld(old.PasswordEncrypted));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không giải mã được tài khoản CSDL trong file cũ, cần nhập lại", ex, new { dName = d.Name });
            }
            if (main)
            {
                d.PoolMax = 50;
                d.ConnectTimeoutSeconds = 15;
                d.CommandTimeoutSeconds = 60;
            }
            return d;
        }

        /// <summary>"host" hoặc "host:port" → Host, Port.</summary>
        public static void SplitServer(string server, DatabaseEndpoint d)
        {
            string host = (server ?? "").Trim();
            int i = host.LastIndexOf(':');
            int port;
            if (i > 0 && host.IndexOf(':') == i && int.TryParse(host.Substring(i + 1), out port))
            {
                d.Host = host.Substring(0, i);
                d.Port = port;
            }
            else d.Host = host;
        }

        static string DecryptOld(string encrypted)
        {
            return string.IsNullOrEmpty(encrypted) ? "" : CryptorEngine.Decrypt(encrypted, true);
        }
        #endregion
    }
}
