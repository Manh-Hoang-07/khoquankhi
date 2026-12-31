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
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Core.Stores
{
    /// <summary>
    /// Cấu hình kết nối CSDL và các thông số cục bộ của máy.
    /// Các kết nối và thiết lập riêng của máy lưu ở %ProgramData%\Silver Sea Software\<tên thư mục cài>\connections.json
    /// (cùng cấu trúc connections.json của app khai thác): các kết nối ở các mục riêng, mục "machine" chứa máy xử lý,
    /// thư mục ảnh, tài khoản máy lưu, nhận dạng, VLC...
    /// Mật khẩu mã hóa bằng key\master.key (chép file sang máy khác phải kèm master.key). Đọc/ghi qua <see cref="ConnectionConfigStore"/>.
    /// </summary>
    public class ConnectionConfig
    {
        /// <summary>Máy mới cài: địa chỉ, tài khoản và thư mục ảnh để trống cho người cài tự nhập (cổng và tên CSDL giữ mặc định).</summary>
        public static ConnectionConfig Blank()
        {
            return new ConnectionConfig { Host = "", Username = "", IPMayChu = "", UriES = "" };
        }

        // ---- kết nối ----
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public string Database { get; set; } = "dbstmanninh";
        public string Username { get; set; } = "postgres";

        /// <summary>Mật khẩu đã mã hóa (base64). Dùng <see cref="Password"/> để đọc/ghi bản rõ.</summary>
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
        public string ImageFolder { get; set; } = @"D:\DuLieuAnh";
        public bool NhanDangKM { get; set; } = true;
        public int TimeDemNguoc { get; set; } = 20;
        public string UriES { get; set; } = "http://127.0.0.1:9200";
        public string UserES { get; set; } = "";
        [JsonProperty("passES")]
        public string PassESProtected { get; set; }
        public string KeyES { get; set; } = "";

        /// <summary>Xem lại video sự kiện từ máy ghi hình VMS (nút "Video VMS" trong báo cáo); null = chưa cấu hình.</summary>
        public VideoPlaybackConfig Video { get; set; }

        /// <summary>Máy chủ sự kiện MQTT (mục "mqtt"); null = chưa cấu hình.</summary>
        public MqttEndpointConfig Mqtt { get; set; }

        /// <summary>Tài khoản của máy lưu khi thư mục ảnh mặc định là đường dẫn mạng (UNC); null = thư mục local hoặc chưa lưu.</summary>
        public ShareCredentialConfig ShareCredential { get; set; }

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

        #region mã hóa mật khẩu
        internal static string Protect(string plain)
        {
            return STM.Shared.Security.MasterKey.Protect(plain, ConnectionConfigStore.FilePath);
        }

        internal static string Unprotect(string stored)
        {
            return STM.Shared.Security.MasterKey.Unprotect(stored, ex => AppLog.Add(LogType.Error, LogModule.Db, "Không giải mã được mật khẩu trong connections.json", ex));
        }
        #endregion
    }

    /// <summary>
    /// Mục "video" của connections.json: CSDL ghi hình ViewPro/VMS (tra file video theo thời điểm sự kiện), tài khoản đăng nhập máy VMS
    /// (lấy token phát video) và trình phát VLC.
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

    /// <summary>Mục "mqtt" của connections.json: máy chủ sự kiện thời gian thực. Tài khoản để trống = kết nối không đăng nhập.</summary>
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

    /// <summary>
    /// Tài khoản của máy lưu khi thư mục ảnh mặc định là đường dẫn mạng (UNC), ví dụ \\192.168.1.20\DuLieuAnh.
    /// Mật khẩu mã hóa bằng MasterKey như mật khẩu CSDL; form chỉ hiện "đã lưu", không hiện lại dạng rõ.
    /// </summary>
    public class ShareCredentialConfig
    {
        /// <summary>Tài khoản trên máy lưu: user hoặc MÁY_LƯU\user.</summary>
        public string TaiKhoan { get; set; } = "";
        [JsonProperty("password")]
        public string PasswordProtected { get; set; }

        [JsonIgnore]
        public string Password
        {
            get { return ConnectionConfig.Unprotect(PasswordProtected); }
            set { PasswordProtected = ConnectionConfig.Protect(value); }
        }
    }

    /// <summary>Đọc/ghi <see cref="ConnectionConfig"/>. Ghi nguyên tử (file tạm rồi thay thế) để mất điện giữa chừng không hỏng file.</summary>
    public static class ConnectionConfigStore
    {
        static readonly string filePath = Path.Combine(Edition.ConfigDir, "connections.json");

        public static string FilePath { get { return filePath; } }

        const int FileVersion = 1;

        /// <summary>configFile\appsettings.json của bản cũ (mục "machine" đã dời vào connections.json); chỉ đọc một lần khi chuyển máy lên.</summary>
        static string AppSettingsPath
        {
            get { return Path.Combine(System.Windows.Forms.Application.StartupPath, "configFile", AppSettingsFile.FileName); }
        }

        /// <summary>null nếu chưa có file (lần chạy đầu) hoặc file hỏng.</summary>
        public static ConnectionConfig Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;

                JObject root = JObject.Parse(File.ReadAllText(FilePath, Encoding.UTF8));
                if (root.GetValue("version", StringComparison.OrdinalIgnoreCase) == null)
                    throw new UserMessageException("File có cấu trúc cũ, phần mềm không còn đọc được. Hãy cấu hình lại kết nối.");

                ConnectionConfig cfg = FromFile(root);
                ReadMachineLegacyIfMissing(cfg);
                return cfg;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Đọc file kết nối lỗi", ex, new { file = FilePath });
                return null;
            }
        }

        /// <summary>
        /// Máy chủ và tài khoản MQTT, chỉ lấy từ mục "mqtt" trong connections.json. null = chưa cấu hình.
        /// </summary>
        public static MqttEndpointConfig LoadMqtt()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;
                JObject root = JObject.Parse(File.ReadAllText(FilePath, Encoding.UTF8));
                JObject section = Section(root, "mqtt");
                return section != null ? ReadMqtt(section) : null;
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
            // cấu hình trong bộ nhớ không có mục "mqtt": giữ mục đang có trong file
            if (cfg.Mqtt == null) cfg.Mqtt = LoadMqtt();
            // mục "machine" đã nằm trong connections.json nên ghi nguyên tử một lần;
            // lần lưu đầu sau khi chuyển từ appsettings.json, mục "machine" cũ ở đó sẽ bị xóa (xem XoaMachineCu).
            JObject file = ToFile(cfg);
            WriteAtomic(FilePath, file.ToString(Formatting.Indented));
            XoaMachineCu();
        }

        static void WriteAtomic(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, text, new UTF8Encoding(false));
            if (File.Exists(path))
            {
                // Ghi thẳng đè lên file (giữ nguyên ACL) trước: File.Replace cần quyền "đổi tên file"
                // (DELETE) trên chính file đích, mà C:\ProgramData mặc định chỉ cấp SYSTEM/Administrators.
                // Chỉ khi không ghi đè được (vd. file đang mở) mới thử File.Replace.
                try
                {
                    File.WriteAllText(path, text, new UTF8Encoding(false));
                    File.Delete(tmp);
                    return;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                File.Replace(tmp, path, null);
            }
            else
                File.Move(tmp, path);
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
            root.Add("imageServer", new JObject
            {
                { "host", c.IPMayChu ?? "" },
                { "port", c.ImageServerPort },
                { "imageFolder", c.ImageFolder },
                // Tài khoản share nằm cùng cấp với host/port/imageFolder; máy suy ra từ imageFolder (UNC), không lặp lại ở đây.
                { "shareUser", c.ShareCredential != null ? c.ShareCredential.TaiKhoan ?? "" : "" },
                { "sharePassword", c.ShareCredential != null ? c.ShareCredential.PasswordProtected ?? "" : "" },
            });
            if (c.Mqtt != null) root.Add("mqtt", MqttToFile(c.Mqtt));
            root.Add("machine", MachineToFile(c));
            return root;
        }

        /// <summary>Mục "machine" của connections.json: thiết lập riêng của máy (máy xử lý, nhận dạng, thời gian khởi động, trình phát).</summary>
        static JObject MachineToFile(ConnectionConfig c)
        {
            VideoPlaybackConfig v = c.Video;
            return new JObject
            {
                { "machineId", c.MachineId.HasValue ? new JValue(c.MachineId.Value) : JValue.CreateNull() },
                { "recognizeFace", c.NhanDangKM },
                { "startupDelaySeconds", c.TimeDemNguoc },
                { "videoSecondsBefore", v != null ? v.SecondsBefore : 7 },
                { "videoSecondsAfter", v != null ? v.SecondsAfter : 10 },
            };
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
            ReadImageServerFolder(c, image);

            JObject mqtt = Section(root, "mqtt");
            if (mqtt != null) c.Mqtt = ReadMqtt(mqtt);

            JObject machine = Section(root, "machine");
            ReadMachineSection(c, machine);
            ReadVlcPathTuMayCu(c, machine);
            // Bản ghi trước (vừa chuyển lên) để imageFolder/shareCredential trong "machine":
            // chỉ lấy từ đó khi "imageServer" chưa có, lần lưu kế tiếp sẽ nằm đúng chỗ mới.
            if (!CoThuMucAnh(image)) ReadImageServerFolder(c, machine);
            return c;
        }

        /// <summary>Đọc "imageFolder" và tài khoản share của nơi lưu ảnh. Bản hiện tại: shareUser/sharePassword nằm cùng cấp
        /// với imageFolder (máy suy ra từ đường dẫn UNC); bản cũ: mục lồng "shareCredential" (có "may") trong "imageServer" hoặc "machine".</summary>
        static void ReadImageServerFolder(ConnectionConfig c, JObject image)
        {
            if (image == null || !CoThuMucAnh(image)) return;
            c.ImageFolder = Text(image, "imageFolder", c.ImageFolder);
            if (Value(image, "shareUser") != null || Value(image, "sharePassword") != null)
            {
                string taiKhoan = Text(image, "shareUser", "");
                string password = Text(image, "sharePassword", "");
                c.ShareCredential = (string.IsNullOrWhiteSpace(taiKhoan) && string.IsNullOrWhiteSpace(password))
                    ? null
                    : new ShareCredentialConfig { TaiKhoan = taiKhoan, PasswordProtected = password };
                return;
            }
            JObject share = Section(image, "shareCredential");
            if (share != null)
            {
                c.ShareCredential = new ShareCredentialConfig
                {
                    TaiKhoan = Text(share, "taiKhoan", ""),
                    PasswordProtected = Text(share, "password", ""),
                };
            }
        }

        static bool CoThuMucAnh(JObject image)
        {
            return image != null && Value(image, "imageFolder") != null;
        }

        /// <summary>Đọc một mục "machine" (từ connections.json, hoặc từ appsettings.json của bản cũ khi chuyển lên).</summary>
        static void ReadMachineSection(ConnectionConfig c, JObject m)
        {
            if (m == null) return;
            JToken id = Value(m, "machineId");
            c.MachineId = id == null ? (int?)null : (int)id;
            c.NhanDangKM = Flag(m, "recognizeFace", c.NhanDangKM);
            c.TimeDemNguoc = Number(m, "startupDelaySeconds", c.TimeDemNguoc);
            if (c.Video != null)
            {
                c.Video.SecondsBefore = Number(m, "videoSecondsBefore", c.Video.SecondsBefore);
                c.Video.SecondsAfter = Number(m, "videoSecondsAfter", c.Video.SecondsAfter);
            }
        }

        /// <summary>vlcPath cũ nằm trong mục "machine" của connections.json; giờ thuộc appsettings.json (Tùy chọn).</summary>
        static void ReadVlcPathTuMayCu(ConnectionConfig c, JObject machine)
        {
            if (machine == null || c.Video == null) return;
            string vlc = Text(machine, "vlcPath", "");
            if (!string.IsNullOrEmpty(vlc)) c.Video.VlcPath = vlc;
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

        #region chuyển máy cũ: mục "machine" đã dời từ appsettings.json vào connections.json
        /// <summary>Chỉ đọc appsettings.json khi connections.json chưa có mục "machine" (máy cài bản cũ, hoặc file vừa được tạo lại).</summary>
        static void ReadMachineLegacyIfMissing(ConnectionConfig c)
        {
            try
            {
                // mặc định của lớp là ImageFolder = D:\DuLieuAnh nên phải đọc máy cũ bất cứ khi nào connections.json chưa có mục "machine",
                // không dùng giá trị mặc định để suy ra là đã có sẵn.
                if (!File.Exists(FilePath)) return;
                if (Section(JObject.Parse(File.ReadAllText(FilePath, Encoding.UTF8)), "machine") != null) return;
                if (!File.Exists(AppSettingsPath)) return;
                JObject m = Section(JObject.Parse(File.ReadAllText(AppSettingsPath, Encoding.UTF8)), AppSettingsFile.MachineSection);
                if (m != null)
                {
                    ReadMachineSection(c, m);
                    // Bản cũ: imageFolder/shareCredential cũng nằm trong mục "machine" của appsettings.json.
                    ReadImageServerFolder(c, m);
                    ReadVlcPathTuMayCu(c, m);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Db, "Đọc mục machine cũ trong appsettings.json lỗi", ex, new { appSettingsPath = AppSettingsPath });
            }
        }

        /// <summary>Sau khi connections.json đã chứa "machine", xóa mục cũ trong appsettings.json để không còn hai bản.</summary>
        static void XoaMachineCu()
        {
            try
            {
                // Chỉ xóa khi connections.json đã thực sự ghi được "machine"; nếu lần Save đó thất bại
                // (vd. không có quyền ghi vào C:\ProgramData) thì mục cũ vẫn là nguồn duy nhất, không được xóa.
                if (!File.Exists(FilePath)) return;
                if (Section(JObject.Parse(File.ReadAllText(FilePath, Encoding.UTF8)), "machine") == null) return;
                if (!File.Exists(AppSettingsPath)) return;
                JObject root = JObject.Parse(File.ReadAllText(AppSettingsPath, Encoding.UTF8));
                JObject machine = Section(root, AppSettingsFile.MachineSection);
                if (machine == null) return;
                // vlcPath trong mục cũ thuộc Tùy chọn: giữ lại thành khóa riêng của appsettings.json.
                if (!string.IsNullOrEmpty(Text(machine, "vlcPath", "")))
                    root["vlcPath"] = Text(machine, "vlcPath", "");
                if (root.Remove(AppSettingsFile.MachineSection))
                    WriteAtomic(AppSettingsPath, root.ToString(Formatting.Indented));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Db, "Không xóa được mục machine cũ trong appsettings.json", ex, new { appSettingsPath = AppSettingsPath });
            }
        }
        #endregion

        /// <summary>Đưa cấu hình vào các biến tĩnh cũ của <see cref="Configuration"/> (phần còn lại của app vẫn đọc các biến này).</summary>
        public static void ApplyToLegacyStatics(ConnectionConfig cfg)
        {
            // vlcPath đã dời khỏi connections.json (thuộc appsettings.json, Tùy chọn): chỉ lấy từ file cũ
            // khi file hiện tại chưa có giá trị, để không ghi đè đường dẫn đã sửa ở Tùy chọn.
            if (cfg.Video != null && string.IsNullOrEmpty(cfg.Video.VlcPath))
            {
                try
                {
                    AppSettings s = AppSettingsFile.Load(AppSettingsPath);
                    if (s != null && !string.IsNullOrEmpty(s.VlcPath)) cfg.Video.VlcPath = s.VlcPath;
                }
                catch { }
            }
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
