using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Pg;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Core
{
    /// <summary>
    /// Cấu hình kết nối CSDL và các thông số cục bộ của máy (thay configFile\database.config + machine.config).
    /// Lưu ở %ProgramData%\STM\STM_AnNinh_KM\connection.json; mật khẩu mã hóa DPAPI theo máy (copy file sang máy khác không giải được).
    /// </summary>
    public class ConnectionConfig
    {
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
        public string ImageFolder { get; set; } = "DuLieuAnh";
        public bool NhanDangKM { get; set; } = true;
        public bool NhanDangNhieuKM { get; set; } = true;
        public int TimeDemNguoc { get; set; } = 20;
        public string UriES { get; set; } = "http://127.0.0.1:9200";
        public string UserES { get; set; } = "";
        [JsonProperty("passES")]
        public string PassESProtected { get; set; }
        public string KeyES { get; set; } = "";

        /// <summary>Xem lại video sự kiện từ máy ghi hình VMS (nút "Xem video" trong báo cáo); null = chưa cấu hình.</summary>
        public VideoPlaybackConfig Video { get; set; }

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
                Configuration.logger.Error("Không giải mã được mật khẩu trong connection.json (file chép từ máy khác?): " + ex.Message);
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

        /// <summary>Tài khoản API của máy VMS (POST /vms/get_token, cổng 10243).</summary>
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
                Configuration.logger.Information("Đã chép cấu hình kết nối từ " + old + " sang " + FilePath);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Chép cấu hình cũ lỗi: " + ex.Message);
            }
        }

        /// <summary>null nếu chưa có file (lần chạy đầu) hoặc file hỏng.</summary>
        public static ConnectionConfig Load()
        {
            try
            {
                MigrateFromLegacyDir();
                if (!File.Exists(FilePath)) return null;
                return JsonConvert.DeserializeObject<ConnectionConfig>(File.ReadAllText(FilePath, Encoding.UTF8));
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Đọc " + FilePath + " lỗi: " + ex.Message);
                return null;
            }
        }

        public static void Save(ConnectionConfig cfg)
        {
            string path = FilePath;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(cfg, Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(tmp, path, null);
            else
                File.Move(tmp, path);
        }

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
                Configuration.logger.Error("Không đọc được " + dbFile + ": " + error);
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
                NhanDangNhieuKM = Configuration.nhanDangNhieuKM,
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
            Configuration.imageFolder = cfg.ImageFolder;
            Configuration.nhanDangKM = cfg.NhanDangKM;
            Configuration.nhanDangNhieuKM = cfg.NhanDangNhieuKM;
            Configuration.timeDemNguoc = cfg.TimeDemNguoc;
            Configuration.uriES = cfg.UriES ?? "";
            Configuration.userES = cfg.UserES ?? "";
            Configuration.passES = cfg.PassES;
            Configuration.keyES = cfg.KeyES ?? "";
        }
    }
}
