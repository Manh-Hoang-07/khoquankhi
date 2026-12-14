using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core.Stores
{
    /// <summary>Đọc/ghi configFile\appsettings.json và chuyển setting.config (XML) cũ sang, một lần duy nhất.</summary>
    public static class AppSettingsFile
    {
        public const string FileName = "appsettings.json";
        /// <summary>Mục thiết lập riêng của máy do ConnectionConfigStore đọc/ghi.</summary>
        public const string MachineSection = "machine";
        const string LegacyFileName = "setting.config";

        static readonly JsonSerializerSettings json = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Formatting = Formatting.Indented,
        };

        /// <summary>null nếu chưa có file. File hỏng thì ném exception.</summary>
        public static AppSettings Load(string path)
        {
            if (!File.Exists(path)) return null;
            return JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(path, Encoding.UTF8), json);
        }

        /// <summary>Ghi file tạm rồi thay thế để mất điện giữa chừng không hỏng file.</summary>
        public static void Save(string path, AppSettings settings)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            // giữ mục "machine" đang có: AppSettings không chứa phần này
            JObject root = JObject.FromObject(settings, JsonSerializer.Create(json));
            if (File.Exists(path))
            {
                try
                {
                    JToken machine = JObject.Parse(File.ReadAllText(path, Encoding.UTF8))[MachineSection];
                    if (machine != null) root[MachineSection] = machine;
                }
                catch (JsonException) { }   // file hỏng: ghi mới
            }
            File.WriteAllText(tmp, root.ToString(Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(tmp, path, null);
            else
                File.Move(tmp, path);
        }

        /// <summary>
        /// Ghi lúc đang chạy: chỉ những gì không lưu trong CSDL. boKhoaCsdl = CSDL đã giữ đủ cấu hình máy, bỏ các khóa
        /// trùng còn trong file; chưa chắc thì giữ nguyên chúng để còn chép lên CSDL.
        /// </summary>
        public static void SaveLocal(string path, RememberLoginSettings remember, bool boKhoaCsdl)
        {
            JObject root = new JObject();
            if (File.Exists(path))
            {
                try { root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8)); }
                catch (JsonException) { }   // file hỏng: ghi mới
            }
            if (boKhoaCsdl)
            {
                JToken machine = root[MachineSection];
                root = new JObject();
                if (machine != null) root[MachineSection] = machine;
            }
            root["rememberLogin"] = JObject.FromObject(remember, JsonSerializer.Create(json));

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, root.ToString(Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(tmp, path, null);
            else
                File.Move(tmp, path);
        }

        /// <summary>
        /// Chưa có appsettings.json mà còn setting.config thì chuyển sang, file cũ đổi đuôi .bak.
        /// false = có file cũ nhưng chuyển lỗi (giữ nguyên file cũ để lần sau chuyển lại).
        /// </summary>
        public static bool MigrateLegacy(string configDir)
        {
            string path = Path.Combine(configDir, FileName);
            string legacy = Path.Combine(configDir, LegacyFileName);
            if (File.Exists(path) || !File.Exists(legacy)) return true;

            try
            {
                Save(path, ReadLegacy(legacy));

                string bak = legacy + ".bak";
                if (File.Exists(bak)) File.Delete(bak);
                File.Move(legacy, bak);
                AppLog.Add(LogType.Info, LogModule.App, "Đã chuyển file cài đặt cũ sang bản mới, file cũ đổi đuôi .bak", data: new { from = LegacyFileName, to = FileName });
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Chuyển file cài đặt cũ lỗi", ex, new { from = legacy, to = FileName });
                return false;
            }
        }

        // thiếu node/thuộc tính thì giữ mặc định của AppSettings
        static AppSettings ReadLegacy(string path)
        {
            XElement root = XDocument.Load(path).Root;
            if (root == null || root.Name.LocalName != "configuration")
                throw new FormatException("Không có node <configuration> trong " + path);

            var s = new AppSettings();
            XElement view = root.Element("ViewSetting");

            s.FaceRecognitionTimer = Int(view, "timerNDKM", s.FaceRecognitionTimer);
            s.MultiFaceRecognition = Bool(view, "isNhanDangNhieuKM", s.MultiFaceRecognition);
            s.ShowPopup = Bool(view, "hienThiPopup", s.ShowPopup);
            s.PlaySound = Bool(view, "phatAmThanh", s.PlaySound);
            s.FormattedAlert = Bool(view, "isCanhBaoFormat", s.FormattedAlert);
            s.DataDeleteMode = Int(view, "CheDoXoaDuLieu", s.DataDeleteMode);
            s.AutoDeleteDays = Int(view, "soNgayTuDongXoaDuLieu", s.AutoDeleteDays);
            s.DiskFullDeleteGb = Int(view, "dungLuongXoaTran", s.DiskFullDeleteGb);
            s.DoorHoldSeconds = Int(view, "thoiGianGiuMoCua", s.DoorHoldSeconds);
            s.ProcessedFacesShown = Int(view, "soKMXuLyHienThi", s.ProcessedFacesShown);
            s.AlertFacesShown = Int(view, "soKMCanhBaoHienThi", s.AlertFacesShown);
            s.MaskServicePort = Int(view, "congServiceKhauTrang", s.MaskServicePort);
            s.ComputerIp = Text(view, "ipMayTinh", s.ComputerIp);
            s.UsePreciseTimer = Bool(view, "isSuDungTimerChinhXac", s.UsePreciseTimer);

            ReadApi(view, "apiFace", s.FaceApi);
            ReadApi(view, "apiFaceEmotion", s.FaceEmotionApi);
            ReadApi(view, "apiHead", s.HeadApi);
            ReadApi(view, "apiVuKhi", s.WeaponApi);
            ReadApi(view, "apiDanhNhau", s.FightApi);
            ReadApi(view, "apiPose", s.PoseApi);
            ReadApi(view, "apiBienSo", s.PlateApi);

            XElement remember = root.Element("RememberLogin");
            s.RememberLogin.Enabled = Bool(remember, "rememberLogin", false);
            s.RememberLogin.Login = Text(remember, "login", "");
            s.RememberLogin.PasswordProtected = Text(remember, "passwordProtected", "");

            XElement layout = root.Element("LayoutHienThi");
            s.Layout.CameraPanel = Number(layout, "rongPanelCamera", s.Layout.CameraPanel);
            s.Layout.ObjectPanel = Number(layout, "caoPanelDoiTuong", s.Layout.ObjectPanel);
            s.Layout.FacePanel = Number(layout, "rongPanelKhuonMat", s.Layout.FacePanel);
            s.Layout.PlatePanel = Number(layout, "rongPanelBienSo", s.Layout.PlatePanel);
            return s;
        }

        static void ReadApi(XElement view, string prefix, ApiEndpointSettings api)
        {
            api.Ip = Text(view, prefix + "IP", api.Ip);
            api.Port = Int(view, prefix + "Port", api.Port);
            api.Key = Text(view, prefix + "Key", api.Key);
            api.Path = Text(view, prefix + "Path", api.Path);
        }

        static string Text(XElement e, string attr, string fallback)
        {
            XAttribute a = e != null ? e.Attribute(attr) : null;
            return a != null ? a.Value : fallback;
        }

        static bool Bool(XElement e, string attr, bool fallback)
        {
            bool v;
            return bool.TryParse(Text(e, attr, null), out v) ? v : fallback;
        }

        static int Int(XElement e, string attr, int fallback)
        {
            int v;
            return int.TryParse(Text(e, attr, null), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : fallback;
        }

        // file cũ ghi số thực theo vùng của Windows nên có thể là "26,43" hoặc "26.43"
        static double Number(XElement e, string attr, double fallback)
        {
            double v;
            string text = (Text(e, attr, null) ?? "").Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : fallback;
        }
    }
}
