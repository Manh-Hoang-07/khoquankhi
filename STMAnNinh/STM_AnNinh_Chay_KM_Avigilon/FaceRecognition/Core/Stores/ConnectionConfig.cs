using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pg;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core.Stores
{
    /// <summary>
    /// Cấu hình kết nối CSDL và các thông số cục bộ của máy (thay configFile\database.config + machine.config).
    /// Kết nối lưu ở %ProgramData%\STM\STM_AnNinh_KM\connection.json (cùng cấu trúc connections.json của app khai thác);
    /// thiết lập riêng của máy (máy xử lý, thư mục ảnh, nhận dạng, VLC...) ở mục "machine" của configFile\appsettings.json.
    /// Mật khẩu mã hóa DPAPI theo máy (copy file sang máy khác không giải được). Đọc/ghi qua <see cref="ConnectionConfigStore"/>.
    /// </summary>
    public class ConnectionConfig
    {
        /// <summary>Máy mới cài: địa chỉ, tài khoản và thư mục ảnh để trống cho người cài tự nhập (cổng và tên CSDL giữ mặc định).</summary>
        public static ConnectionConfig Blank()
        {
            return new ConnectionConfig { Host = "", Username = "", IPMayChu = "", UriES = "", ImageFolder = "" };
        }

        // ---- kết nối ----
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public string Database { get; set; } = "dbstmanninh";
        public string Username { get; set; } = "postgres";

        /// <summary>Mật khẩu đã mã hóa ("dpapi:" + base64). Dùng <see cref="Password"/> để đọc/ghi bản rõ.</summary>
        [JsonProperty("password")]
        public string PasswordProtected { get; set; }

        public int PoolMax { get; set; } = 50;
        public int ConnectTimeout { get; set; } = 15;
        public int CommandTimeout { get; set; } = 60;

        // ---- máy xử lý (id trong tbl_processing_machines, = machine_id của tbl_cameras); null = chưa chọn ----
        public int? MachineId { get; set; }

        // ---- các giá trị trước đây nằm trong database.config ----
        public string IPMayChu { get; set; } = "127.0.0.1";
        /// <summary>Cổng web chia sẻ ảnh trên máy chủ ảnh.</summary>
        public int ImageServerPort { get; set; } = 85;
        public string ImageFolder { get; set; } = "DuLieuAnh";
        public bool NhanDangKM { get; set; } = true;
        public int TimeDemNguoc { get; set; } = 20;
        public string UriES { get; set; } = "http://127.0.0.1:9200";
        public string UserES { get; set; } = "";
        [JsonProperty("passES")]
        public string PassESProtected { get; set; }
        public string KeyES { get; set; } = "";

        /// <summary>Xem lại video sự kiện từ máy ghi hình VMS (nút "Xem video" trong báo cáo); null = chưa cấu hình.</summary>
        public VideoPlaybackConfig Video { get; set; }

        /// <summary>Máy chủ sự kiện MQTT (mục "mqtt"); null = chưa cấu hình.</summary>
        public MqttEndpointConfig Mqtt { get; set; }

        [JsonIgnore]
        public string Password
        {
            get { return Unprotect(PasswordProtected); }
            set { PasswordProtected = Protect(value); }
        }

        [JsonIgnore]
        public string PassES
        {
            get { return Unprotect(PassESProtected); }
            set { PassESProtected = Protect(value); }
        }

        public PgOptions ToPgOptions(string applicationName)
        {
            return new PgOptions
            {
                Host = Host,
                Port = Port,
                Database = Database,
                Username = Username,
                Password = Password,
                MaxPoolSize = PoolMax > 0 ? PoolMax : 50,
                ConnectTimeoutSeconds = ConnectTimeout > 0 ? ConnectTimeout : 15,
                CommandTimeoutSeconds = CommandTimeout >= 0 ? CommandTimeout : 60,
                ApplicationName = applicationName,
            };
        }

        public ConnectionConfig Clone()
        {
            return (ConnectionConfig)MemberwiseClone();
        }

        #region DPAPI
        static readonly byte[] Entropy = Encoding.UTF8.GetBytes("STM_AnNinh_KM.ConnectionConfig.v1");
        internal const string Prefix = "dpapi:";

        internal static string Protect(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            byte[] data = ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), Entropy, DataProtectionScope.LocalMachine);
            return Prefix + Convert.ToBase64String(data);
        }

        internal static string Unprotect(string stored)
        {
            if (string.IsNullOrEmpty(stored)) return "";
            if (!stored.StartsWith(Prefix, StringComparison.Ordinal)) return stored;   // sửa tay bằng bản rõ
            try
            {
                byte[] data = ProtectedData.Unprotect(Convert.FromBase64String(stored.Substring(Prefix.Length)), Entropy, DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(data);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Không giải mã được mật khẩu trong connection.json (file chép từ máy khác?)", ex);
                return "";
            }
        }
        #endregion
    }

    /// <summary>
    /// Mục "video" của connection.json: CSDL ghi hình ViewPro/VMS (tra file video theo thời điểm sự kiện), tài khoản đăng nhập máy VMS
    /// (lấy token phát video) và trình phát VLC. Mật khẩu có thể gõ dạng rõ vào file, lần đọc đầu sẽ mã hóa DPAPI rồi ghi lại.
    /// </summary>
    public class VideoPlaybackConfig
    {
        public string VmsDbHost { get; set; } = "";
        public int VmsDbPort { get; set; } = 5432;
        public string VmsDbName { get; set; } = "";
        public string VmsDbUsername { get; set; } = "postgres";
        [JsonProperty("vmsDbPassword")]
        public string VmsDbPasswordProtected { get; set; }

        /// <summary>Địa chỉ máy VMS; để trống thì dùng máy chủ CSDL ghi hình.</summary>
        public string ServerHost { get; set; } = "";
        public int ApiPort { get; set; } = 10243;
        public int RecordPort { get; set; } = 10248;

        [JsonIgnore]
        public string RecorderHost
        {
            get { return (string.IsNullOrWhiteSpace(ServerHost) ? VmsDbHost ?? "" : ServerHost).Trim(); }
        }

        /// <summary>Tài khoản API của máy VMS (POST /vms/get_token).</summary>
        public string VmsUser { get; set; } = "admin";
        [JsonProperty("vmsPassword")]
        public string VmsPasswordProtected { get; set; }

        /// <summary>Đường dẫn vlc.exe; để trống thì tìm ở Program Files và Program Files (x86).</summary>
        public string VlcPath { get; set; } = "";
        /// <summary>Số giây video phát trước / sau thời điểm sự kiện.</summary>
        public int SecondsBefore { get; set; } = 7;
        public int SecondsAfter { get; set; } = 10;

        [JsonIgnore]
        public string VmsDbPassword
        {
            get { return ConnectionConfig.Unprotect(VmsDbPasswordProtected); }
            set { VmsDbPasswordProtected = ConnectionConfig.Protect(value); }
        }

        [JsonIgnore]
        public string VmsPassword
        {
            get { return ConnectionConfig.Unprotect(VmsPasswordProtected); }
            set { VmsPasswordProtected = ConnectionConfig.Protect(value); }
        }

        /// <summary>Có mật khẩu đang để dạng rõ trong file (người vận hành gõ tay) cần mã hóa lại.</summary>
        [JsonIgnore]
        public bool HasPlainSecrets
        {
            get { return IsPlain(VmsDbPasswordProtected) || IsPlain(VmsPasswordProtected); }
        }

        static bool IsPlain(string stored)
        {
            return !string.IsNullOrEmpty(stored) && !stored.StartsWith(ConnectionConfig.Prefix, StringComparison.Ordinal);
        }

        /// <summary>Mã hóa các mật khẩu đang để dạng rõ.</summary>
        public void ProtectSecrets()
        {
            if (IsPlain(VmsDbPasswordProtected)) VmsDbPassword = VmsDbPasswordProtected;
            if (IsPlain(VmsPasswordProtected)) VmsPassword = VmsPasswordProtected;
        }

        /// <summary>Đã khai báo CSDL ghi hình.</summary>
        [JsonIgnore]
        public bool HasVmsDatabase
        {
            get { return !string.IsNullOrWhiteSpace(VmsDbHost) && !string.IsNullOrWhiteSpace(VmsDbName); }
        }

        public PgOptions ToPgOptions()
        {
            return new PgOptions
            {
                Host = VmsDbHost.Trim(),
                Port = VmsDbPort > 0 ? VmsDbPort : 5432,
                Database = VmsDbName.Trim(),
                Username = VmsDbUsername,
                Password = VmsDbPassword,
                MaxPoolSize = 5,
                ConnectTimeoutSeconds = 10,
                CommandTimeoutSeconds = 30,
                ApplicationName = "STM-AnNinh-VMS",
            };
        }
    }

    /// <summary>Mục "mqtt" của connection.json: máy chủ sự kiện thời gian thực. Tài khoản để trống = kết nối không đăng nhập.</summary>
    public class MqttEndpointConfig
    {
        public string Host { get; set; } = "";
        public int Port { get; set; } = 1883;
        public string Username { get; set; } = "";
        public string PasswordProtected { get; set; }
        public bool UseTls { get; set; }

        public string Password
        {
            get { return ConnectionConfig.Unprotect(PasswordProtected); }
            set { PasswordProtected = ConnectionConfig.Protect(value); }
        }

        public bool SameAs(MqttEndpointConfig o)
        {
            if (o == null) return string.IsNullOrEmpty(Host);
            return Host == o.Host && Port == o.Port && Username == o.Username && Password == o.Password && UseTls == o.UseTls;
        }
    }

    /// <summary>Đọc/ghi <see cref="ConnectionConfig"/>. Ghi nguyên tử (file tạm rồi thay thế) để mất điện giữa chừng không hỏng file.</summary>
    public static class ConnectionConfigStore
    {
        public static string FilePath
        {
            get
            {
                return Path.Combine(Edition.ConfigDir, "connection.json");
            }
        }

        /// <summary>Bản tách chạy lần đầu: chép connection.json từ thư mục cũ (STM\STM_AnNinh_KM) nếu có. Không chép features.json.</summary>
        static void MigrateFromLegacyDir()
        {
            try
            {
                if (!Edition.IsSplit || File.Exists(FilePath)) return;
                string old = Path.Combine(Edition.LegacyConfigDir, "connection.json");
                if (!File.Exists(old)) return;
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.Copy(old, FilePath);
                AppLog.Add(LogType.Info, LogModule.Db, "Đã chép cấu hình kết nối", data: new { from = old, to = FilePath });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Chép cấu hình cũ lỗi", ex);
            }
        }

        const int FileVersion = 1;

        static string AppConfigDir
        {
            get { return Path.Combine(System.Windows.Forms.Application.StartupPath, "configFile"); }
        }

        static string AppSettingsPath
        {
            get { return Path.Combine(AppConfigDir, AppSettingsFile.FileName); }
        }

        /// <summary>null nếu chưa có file (lần chạy đầu) hoặc file hỏng.</summary>
        public static ConnectionConfig Load()
        {
            try
            {
                // chuyển setting.config cũ trước, vì bên dưới có thể phải ghi vào appsettings.json
                AppSettingsFile.MigrateLegacy(AppConfigDir);
                MigrateFromLegacyDir();
                if (!File.Exists(FilePath)) return null;

                string text = File.ReadAllText(FilePath, Encoding.UTF8);
                JObject root = JObject.Parse(text);
                if (root.GetValue("version", StringComparison.OrdinalIgnoreCase) == null)
                {
                    // cấu trúc phẳng cũ: đọc như trước rồi ghi lại theo cấu trúc mới
                    var old = JsonConvert.DeserializeObject<ConnectionConfig>(text);
                    ProtectPlainSecrets(old);
                    try
                    {
                        File.Copy(FilePath, FilePath + ".bak", true);
                        Save(old);
                        AppLog.Add(LogType.Info, LogModule.Db, "Đã chuyển connection.json sang cấu trúc mới, bản cũ đổi đuôi .bak", data: new { file = FilePath });
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.Db, "Chưa chuyển được connection.json sang cấu trúc mới", ex);
                    }
                    return old;
                }

                ConnectionConfig cfg = FromFile(root);
                ReadMachine(cfg);
                if (ProtectPlainSecrets(cfg))
                {
                    try { Save(cfg); }
                    catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.Db, "Không ghi lại được mật khẩu đã mã hóa", ex); }
                }
                return cfg;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Đọc file kết nối lỗi", ex, new { file = FilePath });
                return null;
            }
        }

        /// <summary>
        /// Máy chủ MQTT trong connection.json. File chưa có mục "mqtt" (bản cũ lưu IP, cổng trong CSDL và viết cứng tài khoản)
        /// thì ghi IP, cổng cũ kèm tài khoản cũ vào file để cập nhật phần mềm không mất kết nối. null = chưa cấu hình.
        /// </summary>
        public static MqttEndpointConfig LoadMqtt(string legacyHost, int legacyPort)
        {
            try
            {
                if (!File.Exists(FilePath)) return null;
                JObject root = JObject.Parse(File.ReadAllText(FilePath, Encoding.UTF8));
                JObject section = Section(root, "mqtt");
                if (section != null) return ReadMqtt(section);
                if (string.IsNullOrWhiteSpace(legacyHost) || root.GetValue("version", StringComparison.OrdinalIgnoreCase) == null) return null;

                var m = new MqttEndpointConfig { Host = legacyHost.Trim(), Port = legacyPort, Username = "username", Password = "password" };
                root["mqtt"] = MqttToFile(m);
                WriteAtomic(FilePath, root.ToString(Formatting.Indented));
                AppLog.Add(LogType.Info, LogModule.Db, "Đã chuyển cấu hình MQTT sang connection.json", data: new { host = m.Host, port = m.Port });
                return m;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Đọc cấu hình MQTT lỗi", ex, new { file = FilePath });
                return null;
            }
        }

        static MqttEndpointConfig ReadMqtt(JObject o)
        {
            string password = Text(o, "password", "");
            if (password.Length > 0 && !password.StartsWith(ConnectionConfig.Prefix, StringComparison.Ordinal))
                password = ConnectionConfig.Protect(password);   // gõ tay dạng rõ: lần ghi sau sẽ là bản mã hóa
            return new MqttEndpointConfig
            {
                Host = Text(o, "host", ""), Port = Number(o, "port", 1883), Username = Text(o, "username", ""),
                PasswordProtected = password, UseTls = Flag(o, "useTls", false),
            };
        }

        static JObject MqttToFile(MqttEndpointConfig m)
        {
            return new JObject
            {
                { "host", m.Host ?? "" }, { "port", m.Port }, { "username", m.Username ?? "" },
                { "password", m.PasswordProtected ?? "" }, { "useTls", m.UseTls },
            };
        }

        public static void Save(ConnectionConfig cfg)
        {
            // cấu hình trong bộ nhớ có thể nạp trước khi mục "mqtt" được chuyển sang file: không làm mất mục đó
            if (cfg.Mqtt == null) cfg.Mqtt = LoadMqtt(null, 0);
            // ghi phần riêng của máy trước: lỗi thì giữ nguyên connection.json đang có
            WriteMachine(cfg);
            JObject file = ToFile(cfg);
            string dataKey = STM.Shared.Security.DbSecrets.ReadStoredKey(FilePath);
            if (dataKey != null) file[STM.Shared.Security.DbSecrets.FileProperty] = dataKey;
            WriteAtomic(FilePath, file.ToString(Formatting.Indented));
        }

        static void WriteAtomic(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, text, new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(tmp, path, null);
            else
                File.Move(tmp, path);
        }

        static bool ProtectPlainSecrets(ConnectionConfig c)
        {
            bool changed = false;
            Func<string, string> protect = v =>
            {
                if (string.IsNullOrEmpty(v) || v.StartsWith(ConnectionConfig.Prefix, StringComparison.Ordinal)) return v;
                changed = true;
                return ConnectionConfig.Protect(v);
            };
            c.PasswordProtected = protect(c.PasswordProtected);
            c.PassESProtected = protect(c.PassESProtected);
            if (c.Video != null && c.Video.HasPlainSecrets)
            {
                c.Video.ProtectSecrets();
                changed = true;
            }
            return changed;
        }

        #region cấu trúc file
        static JObject ToFile(ConnectionConfig c)
        {
            var root = new JObject
            {
                { "version", FileVersion },
                { "database", new JObject
                    {
                        { "host", c.Host }, { "port", c.Port }, { "name", c.Database }, { "username", c.Username },
                        { "password", c.PasswordProtected ?? "" }, { "poolMax", c.PoolMax },
                        { "connectTimeoutSeconds", c.ConnectTimeout }, { "commandTimeoutSeconds", c.CommandTimeout },
                    } },
            };

            VideoPlaybackConfig v = c.Video;
            if (v != null)
            {
                JToken vmsDatabase = JValue.CreateNull();
                if (!string.IsNullOrWhiteSpace(v.VmsDbHost) || !string.IsNullOrWhiteSpace(v.VmsDbName))
                    vmsDatabase = new JObject
                    {
                        { "host", v.VmsDbHost }, { "port", v.VmsDbPort }, { "name", v.VmsDbName }, { "username", v.VmsDbUsername },
                        { "password", v.VmsDbPasswordProtected ?? "" },
                    };
                root.Add("vms", new JObject
                {
                    { "database", vmsDatabase },
                    { "server", new JObject
                        {
                            { "host", v.RecorderHost }, { "apiPort", v.ApiPort }, { "recordPort", v.RecordPort },
                            { "username", v.VmsUser }, { "password", v.VmsPasswordProtected ?? "" },
                        } },
                });
            }

            root.Add("elasticsearch", new JObject
            {
                { "uri", c.UriES ?? "" }, { "username", c.UserES ?? "" }, { "password", c.PassESProtected ?? "" },
                { "certificateFingerprint", c.KeyES ?? "" },
            });
            root.Add("imageServer", new JObject { { "host", c.IPMayChu ?? "" }, { "port", c.ImageServerPort } });
            if (c.Mqtt != null) root.Add("mqtt", MqttToFile(c.Mqtt));
            return root;
        }

        // khóa thiếu thì giữ mặc định của lớp
        static ConnectionConfig FromFile(JObject root)
        {
            var c = new ConnectionConfig();

            JObject d = Section(root, "database");
            c.Host = Text(d, "host", c.Host);
            c.Port = Number(d, "port", c.Port);
            c.Database = Text(d, "name", c.Database);
            c.Username = Text(d, "username", c.Username);
            c.PasswordProtected = Text(d, "password", "");
            c.PoolMax = Number(d, "poolMax", c.PoolMax);
            c.ConnectTimeout = Number(d, "connectTimeoutSeconds", c.ConnectTimeout);
            c.CommandTimeout = Number(d, "commandTimeoutSeconds", c.CommandTimeout);

            JObject vms = Section(root, "vms");
            if (vms != null)
            {
                var v = new VideoPlaybackConfig();
                JObject db = Section(vms, "database");
                v.VmsDbHost = Text(db, "host", "");
                v.VmsDbPort = Number(db, "port", v.VmsDbPort);
                v.VmsDbName = Text(db, "name", "");
                v.VmsDbUsername = Text(db, "username", v.VmsDbUsername);
                v.VmsDbPasswordProtected = Text(db, "password", "");
                JObject server = Section(vms, "server");
                v.ServerHost = Text(server, "host", "");
                v.ApiPort = Number(server, "apiPort", v.ApiPort);
                v.RecordPort = Number(server, "recordPort", v.RecordPort);
                v.VmsUser = Text(server, "username", v.VmsUser);
                v.VmsPasswordProtected = Text(server, "password", "");
                c.Video = v;
            }

            JObject es = Section(root, "elasticsearch");
            c.UriES = Text(es, "uri", c.UriES);
            c.UserES = Text(es, "username", c.UserES);
            c.PassESProtected = Text(es, "password", "");
            c.KeyES = Text(es, "certificateFingerprint", c.KeyES);

            JObject image = Section(root, "imageServer");
            c.IPMayChu = Text(image, "host", c.IPMayChu);
            c.ImageServerPort = Number(image, "port", c.ImageServerPort);

            JObject mqtt = Section(root, "mqtt");
            if (mqtt != null) c.Mqtt = ReadMqtt(mqtt);
            return c;
        }

        static JObject Section(JObject o, string name)
        {
            return o == null ? null : o.GetValue(name, StringComparison.OrdinalIgnoreCase) as JObject;
        }

        static JToken Value(JObject o, string name)
        {
            JToken t = o == null ? null : o.GetValue(name, StringComparison.OrdinalIgnoreCase);
            return t == null || t.Type == JTokenType.Null ? null : t;
        }

        static string Text(JObject o, string name, string fallback)
        {
            JToken t = Value(o, name);
            return t == null ? fallback : (string)t;
        }

        static int Number(JObject o, string name, int fallback)
        {
            JToken t = Value(o, name);
            return t == null ? fallback : (int)t;
        }

        static bool Flag(JObject o, string name, bool fallback)
        {
            JToken t = Value(o, name);
            return t == null ? fallback : (bool)t;
        }
        #endregion

        #region thiết lập riêng của máy (appsettings.json, mục "machine")
        static void ReadMachine(ConnectionConfig c)
        {
            try
            {
                if (!File.Exists(AppSettingsPath)) return;
                JObject m = Section(JObject.Parse(File.ReadAllText(AppSettingsPath, Encoding.UTF8)), AppSettingsFile.MachineSection);
                if (m == null) return;
                JToken id = Value(m, "machineId");
                c.MachineId = id == null ? (int?)null : (int)id;
                c.ImageFolder = Text(m, "imageFolder", c.ImageFolder);
                c.NhanDangKM = Flag(m, "recognizeFace", c.NhanDangKM);
                c.TimeDemNguoc = Number(m, "startupDelaySeconds", c.TimeDemNguoc);
                if (c.Video != null)
                {
                    c.Video.VlcPath = Text(m, "vlcPath", c.Video.VlcPath);
                    c.Video.SecondsBefore = Number(m, "videoSecondsBefore", c.Video.SecondsBefore);
                    c.Video.SecondsAfter = Number(m, "videoSecondsAfter", c.Video.SecondsAfter);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Đọc mục machine trong lỗi", ex, new { appSettingsPath = AppSettingsPath });
            }
        }

        static void WriteMachine(ConnectionConfig c)
        {
            // setting.config cũ chưa chuyển được thì không tạo appsettings.json (sẽ làm mất thiết lập cũ)
            if (!AppSettingsFile.MigrateLegacy(AppConfigDir))
                throw new InvalidOperationException("Chưa chuyển được setting.config sang appsettings.json (xem log).");

            JObject root = File.Exists(AppSettingsPath) ? JObject.Parse(File.ReadAllText(AppSettingsPath, Encoding.UTF8)) : new JObject();
            JObject old = Section(root, AppSettingsFile.MachineSection);
            VideoPlaybackConfig v = c.Video;
            var m = new JObject
            {
                { "machineId", c.MachineId.HasValue ? new JValue(c.MachineId.Value) : JValue.CreateNull() },
                { "imageFolder", c.ImageFolder },
                { "recognizeFace", c.NhanDangKM },
                { "startupDelaySeconds", c.TimeDemNguoc },
                { "vlcPath", v != null ? v.VlcPath : Text(old, "vlcPath", "") },
                { "videoSecondsBefore", v != null ? v.SecondsBefore : Number(old, "videoSecondsBefore", 7) },
                { "videoSecondsAfter", v != null ? v.SecondsAfter : Number(old, "videoSecondsAfter", 10) },
            };
            root[AppSettingsFile.MachineSection] = m;
            WriteAtomic(AppSettingsPath, root.ToString(Formatting.Indented));
        }
        #endregion

        /// <summary>
        /// Chuyển cấu hình cũ (configFile\database.config + configFile\machine.config) sang <see cref="ConnectionConfig"/>.
        /// null nếu không có file cũ hoặc đọc lỗi. Không xóa file cũ.
        /// </summary>
        public static ConnectionConfig ImportLegacy(string configDir)
        {
            string dbFile = Path.Combine(configDir, "database.config");
            if (!File.Exists(dbFile)) return null;

            string error;
            if (!Configuration.TryLoadDatabaseConfigFile(dbFile, out error))
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Không đọc được", data: new { dbFile = dbFile, error = error });
                return null;
            }

            var cfg = new ConnectionConfig
            {
                Database = Configuration.databaseName,
                Username = Configuration.databaseUserName,
                MachineId = CameraRepository.LoadMachineId(configDir),
                IPMayChu = Configuration.IPMayChu,
                ImageFolder = Configuration.imageFolder,
                NhanDangKM = Configuration.nhanDangKM,
                TimeDemNguoc = Configuration.timeDemNguoc,
                UriES = Configuration.uriES,
                UserES = Configuration.userES,
                KeyES = Configuration.keyES,
            };
            cfg.Password = Configuration.databasePassword;
            cfg.PassES = Configuration.passES;

            // "host" hoặc "host:port"
            string host = (Configuration.databaseServerName ?? "localhost").Trim();
            int i = host.LastIndexOf(':');
            int p;
            if (i > 0 && host.IndexOf(':') == i && int.TryParse(host.Substring(i + 1), out p))
            {
                cfg.Host = host.Substring(0, i);
                cfg.Port = p;
            }
            else
            {
                cfg.Host = host;
            }
            return cfg;
        }

        /// <summary>Đưa cấu hình vào các biến tĩnh cũ của <see cref="Configuration"/> (phần còn lại của app vẫn đọc các biến này).</summary>
        public static void ApplyToLegacyStatics(ConnectionConfig cfg)
        {
            Configuration.databaseServerName = cfg.Host + ":" + cfg.Port;
            Configuration.databaseName = cfg.Database;
            Configuration.databaseUserName = cfg.Username;
            Configuration.databasePassword = cfg.Password;
            Configuration.IPMayChu = cfg.IPMayChu;
            Configuration.imageServerPort = cfg.ImageServerPort > 0 ? cfg.ImageServerPort : 85;
            Configuration.imageFolder = cfg.ImageFolder;
            Configuration.nhanDangKM = cfg.NhanDangKM;
            Configuration.timeDemNguoc = cfg.TimeDemNguoc;
            Configuration.uriES = string.IsNullOrWhiteSpace(cfg.UriES) ? "http://127.0.0.1:9200" : cfg.UriES;   // để trống thì ElasticClient không tạo được
            Configuration.userES = cfg.UserES ?? "";
            Configuration.passES = cfg.PassES;
            Configuration.keyES = cfg.KeyES ?? "";
        }
    }
}
