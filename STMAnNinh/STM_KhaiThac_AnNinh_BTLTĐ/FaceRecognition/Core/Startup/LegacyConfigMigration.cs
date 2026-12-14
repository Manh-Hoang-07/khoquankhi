using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Newtonsoft.Json;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Startup
{
    /// <summary>
    /// Chuyển các file cấu hình cũ trong configFile sang 2 file JSON mới, một lần duy nhất:
    /// <list type="bullet">
    /// <item>database_AnNinh.config, database_Cam.config, dbelasticsearch.json → connections.json (cấu trúc cũ, ConnectionStore chuyển tiếp sang cấu trúc mới);</item>
    /// <item>setting_BaoCao.config → appsettings.json (thêm imageFolder, startupDelaySeconds lấy từ database_AnNinh.config).</item>
    /// </list>
    /// Mỗi mục chỉ lấy từ file cũ khi mục đó trong file mới còn trống, nên chạy lại bao nhiêu lần cũng không ghi đè.
    /// Chuyển xong file cũ đổi tên thành *.bak. Đọc XML theo tên node/thuộc tính, không phụ thuộc thứ tự;
    /// tài khoản, mật khẩu giữ nguyên chuỗi mã hóa như file cũ.
    /// </summary>
    public static class LegacyConfigMigration
    {
        static readonly object gate = new object();
        static bool done;

        /// <summary>Chạy chuyển đổi (một lần mỗi lần mở phần mềm). Lỗi thì ghi log, không ném.</summary>
        public static void Run(string configDir, string connectionsPath, string appSettingsPath)
        {
            lock (gate)
            {
                if (done) return;
                done = true;
                try
                {
                    MoveConnectionsFile(configDir, connectionsPath);
                    Migrate(configDir, connectionsPath, appSettingsPath);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Db, "Lỗi chuyển file cấu hình cũ sang JSON", ex);
                }
            }
        }

        // bản trước để connections.json cạnh phần mềm (configFile): chuyển sang ProgramData, file cũ đổi tên để khỏi sửa nhầm
        static void MoveConnectionsFile(string configDir, string connectionsPath)
        {
            string old = Path.Combine(configDir, Path.GetFileName(connectionsPath));
            if (!File.Exists(old) || File.Exists(connectionsPath)) return;

            Directory.CreateDirectory(Path.GetDirectoryName(connectionsPath));
            File.Copy(old, connectionsPath);
            string moved = old + ".moved";
            if (File.Exists(moved)) File.Delete(moved);
            File.Move(old, moved);
            AppLog.Add(LogType.Info, LogModule.Db, "Đã chuyển file cấu hình sang vị trí mới", data: new { from = old, to = connectionsPath });
        }

        static void Migrate(string dir, string connectionsPath, string appSettingsPath)
        {
            string legacyMain = Path.Combine(dir, "database_AnNinh.config");
            string legacyVms = Path.Combine(dir, "database_Cam.config");
            string legacyEs = Path.Combine(dir, "dbelasticsearch.json");
            string legacySetting = Path.Combine(dir, "setting_BaoCao.config");
            if (!File.Exists(legacyMain) && !File.Exists(legacyVms) && !File.Exists(legacyEs) && !File.Exists(legacySetting)) return;

            // file đã ở cấu trúc mới thì không chuyển kết nối từ XML nữa (file mới thắng)
            bool newFormat = File.Exists(connectionsPath) && ConnectionStore.IsCurrentFormat(connectionsPath);
            if (newFormat) legacyMain = legacyVms = legacyEs = "";

            string error = null;
            LegacyConnections conn = newFormat ? null : JsonConfigFile.Load<LegacyConnections>(connectionsPath, out error);
            if (error != null) return;   // file đang lỗi: để người dùng sửa, không đụng vào
            bool connChanged = conn == null && !newFormat;
            if (conn == null) conn = new LegacyConnections();

            AppSettings app = JsonConfigFile.Load<AppSettings>(appSettingsPath, out error);
            if (error != null) return;
            bool appChanged = false;

            var converted = new List<string>();

            if (app == null && File.Exists(legacySetting))
            {
                app = ReadAppSettings(legacySetting);
                appChanged = true;
                converted.Add(legacySetting);
            }

            if (conn.Database == null && File.Exists(legacyMain))
            {
                XElement root = Root(legacyMain);
                conn.Database = ReadConnection(root);
                conn.MainServerIp = Text(root, "IPMayChu", "ipMayChu", conn.MainServerIp);
                conn.FaceServerIp = Text(root, "IPMayXuLyKM", "ipMayXuLyKM", conn.FaceServerIp);
                if (app == null) app = new AppSettings();
                app.ImageFolder = Text(root, "TenThuMucAnh", "tenThuMucAnh", app.ImageFolder);
                app.StartupDelaySeconds = Int(root, "TimeDemNguoc", "timeDemNguoc", app.StartupDelaySeconds);
                connChanged = appChanged = true;
                converted.Add(legacyMain);
            }

            if (conn.VmsDatabase == null && File.Exists(legacyVms))
            {
                conn.VmsDatabase = ReadConnection(Root(legacyVms));
                connChanged = true;
                converted.Add(legacyVms);
            }

            if (conn.Elasticsearch == null && File.Exists(legacyEs))
            {
                List<NodeElastic> nodes = JsonConvert.DeserializeObject<List<NodeElastic>>(File.ReadAllText(legacyEs));
                NodeElastic node = nodes != null ? nodes.FirstOrDefault(n => n != null) : null;
                if (node != null)
                {
                    conn.Elasticsearch = new LegacyElasticsearch
                    {
                        Uri = (node.uriES ?? "").Trim(),
                        UserEncrypted = node.userES ?? "",
                        PasswordEncrypted = node.passES ?? "",
                        CertificateFingerprintEncrypted = node.keyES ?? "",
                    };
                    connChanged = true;
                }
                converted.Add(legacyEs);
            }

            if (converted.Count == 0) return;
            if (connChanged) JsonConfigFile.Save(connectionsPath, conn);
            if (appChanged) JsonConfigFile.Save(appSettingsPath, app);

            // ghi file mới xong mới đổi tên file cũ; file cũ không còn được đọc nữa nhưng giữ lại để đối chiếu
            foreach (string f in converted)
            {
                string bak = f + ".bak";
                if (File.Exists(bak)) File.Delete(bak);
                File.Move(f, bak);
            }
            AppLog.Add(LogType.Info, LogModule.Db, "Đã chuyển cấu hình cũ sang JSON, file cũ đổi đuôi .bak", data: new { files = string.Join(", ", converted.Select(Path.GetFileName)) });
        }

        /// <summary>Đọc setting_BaoCao.config cũ. Thiếu thuộc tính thì giữ mặc định của AppSettings.</summary>
        public static AppSettings ReadAppSettings(string path)
        {
            XElement root = Root(path);
            var s = new AppSettings();

            s.LogLevel = Text(root, "ViewSetting", "logLevel", s.LogLevel);
            s.LockMaxMinProgram = Bool(root, "ViewSetting", "isLockMaxMinProgram", s.LockMaxMinProgram);
            s.RestartAtMidnight = Bool(root, "ViewSetting", "isKhoiDongLaiPMLuc0Gio", s.RestartAtMidnight);
            s.FaceRecognitionTimer = Int(root, "ViewSetting", "timerNDKM", s.FaceRecognitionTimer);
            s.MultiFaceRecognition = Bool(root, "ViewSetting", "isNhanDangNhieuKM", s.MultiFaceRecognition);

            string json = Text(root, "ViewSetting", "jsonLuaChonCamera", "");
            if (!string.IsNullOrWhiteSpace(json)) s.CameraSelection = JsonConvert.DeserializeObject<JsonLuaChonCamera>(json) ?? new JsonLuaChonCamera();
            json = Text(root, "ViewSetting", "jsonLuaChonIODevice", "");
            if (!string.IsNullOrWhiteSpace(json)) s.IoDeviceSelection = JsonConvert.DeserializeObject<JsonLuaChonIODevice>(json) ?? new JsonLuaChonIODevice();

            s.UseIo = Bool(root, "ViewSetting", "isIO", s.UseIo);
            s.UseSms = Bool(root, "ViewSetting", "isSMS", s.UseSms);
            s.UseEmail = Bool(root, "ViewSetting", "isEmail", s.UseEmail);
            s.DataDeleteMode = Int(root, "ViewSetting", "CheDoXoaDuLieu", s.DataDeleteMode);
            s.AutoDeleteDays = Int(root, "ViewSetting", "soNgayTuDongXoaDuLieu", s.AutoDeleteDays);
            s.DiskFullDeleteGb = Int(root, "ViewSetting", "dungLuongXoaTran", s.DiskFullDeleteGb);
            s.DoorHoldSeconds = Int(root, "ViewSetting", "thoiGianGiuMoCua", s.DoorHoldSeconds);
            s.FaceApi.Ip = Text(root, "ViewSetting", "apiFaceIP", s.FaceApi.Ip);
            s.FaceApi.Port = Int(root, "ViewSetting", "apiFacePort", s.FaceApi.Port);
            s.FaceApi.Key = Text(root, "ViewSetting", "apiFaceKey", s.FaceApi.Key);
            s.VlcPath = Text(root, "ViewSetting", "vlcLink", s.VlcPath);
            s.IsCatpInternalMachine = Bool(root, "ViewSetting", "isMayNoiBoCATP", s.IsCatpInternalMachine);
            s.Vms = new VmsAccountSettings();
            s.Vms.User = Text(root, "ViewSetting", "vmsUser", s.Vms.User);
            s.Vms.PasswordProtected = Text(root, "ViewSetting", "vmsPasswordProtected", "");
            s.Vms.Password = Text(root, "ViewSetting", "vmsPassword", "");

            s.RememberLogin.Enabled = Bool(root, "RememberLogin", "rememberLogin", s.RememberLogin.Enabled);
            s.RememberLogin.Login = Text(root, "RememberLogin", "login", "");
            s.RememberLogin.PasswordProtected = Text(root, "RememberLogin", "passwordProtected", "");
            return s;
        }

        static LegacyDatabase ReadConnection(XElement root)
        {
            var s = new LegacyDatabase();
            s.Server = Text(root, "Server", "server", s.Server);
            s.Database = Text(root, "Database", "database", s.Database);
            s.UserNameEncrypted = Text(root, "UserName", "username", "");
            s.PasswordEncrypted = Text(root, "Password", "password", "");
            return s;
        }

        static XElement Root(string path)
        {
            XElement root = XDocument.Load(path).Root;
            if (root == null || root.Name.LocalName != "configuration")
                throw new FormatException("Không có node <configuration> trong " + path);
            return root;
        }

        // giá trị thuộc tính attr của node con đầu tiên tên node; không có thì trả fallback
        static string Text(XElement root, string node, string attr, string fallback)
        {
            XElement e = root.Element(node);
            XAttribute a = e != null ? e.Attribute(attr) : null;
            return a != null ? a.Value : fallback;
        }

        static bool Bool(XElement root, string node, string attr, bool fallback)
        {
            bool v;
            return bool.TryParse(Text(root, node, attr, null), out v) ? v : fallback;
        }

        static int Int(XElement root, string node, string attr, int fallback)
        {
            int v;
            return int.TryParse(Text(root, node, attr, null), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : fallback;
        }
    }
}
