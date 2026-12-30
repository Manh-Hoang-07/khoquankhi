using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using STM_AnNinh.Models.Settings;

namespace STM_AnNinh.Core.Stores
{
    /// <summary>Đọc/ghi configFile\appsettings.json.</summary>
    public static class AppSettingsFile
    {
        public const string FileName = "appsettings.json";
        /// <summary>Mục "machine" của bản cũ (đã dời vào connections.json); chỉ còn đọc một lần khi chuyển máy và xóa sau khi ghi.</summary>
        public const string MachineSection = "machine";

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
        public static void SaveLocal(string path, RememberLoginSettings remember, bool boKhoaCsdl, int aiMaxRequestsPerServer)
        {
            SaveLocal(path, remember, boKhoaCsdl, aiMaxRequestsPerServer, null);
        }

        public static void SaveLocal(string path, RememberLoginSettings remember, bool boKhoaCsdl, int aiMaxRequestsPerServer, string vlcPath)
        {
            JObject root = new JObject();
            if (File.Exists(path))
            {
                try { root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8)); }
                catch (JsonException) { }   // file hỏng: ghi mới
            }
            if (boKhoaCsdl)
            {
                // vlcPath là cài đặt của máy (Tùy chọn), không thuộc CSDL: giữ lại như mục "machine" cũ.
                JToken machine = root[MachineSection];
                JToken vlcCu = root["vlcPath"];
                root = new JObject();
                if (machine != null) root[MachineSection] = machine;
                if (vlcCu != null && vlcCu.Type != JTokenType.Null) root["vlcPath"] = vlcCu;
            }
            root["rememberLogin"] = JObject.FromObject(remember, JsonSerializer.Create(json));
            root["aiMaxRequestsPerServer"] = aiMaxRequestsPerServer;
            if (!string.IsNullOrEmpty(vlcPath)) root["vlcPath"] = vlcPath;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, root.ToString(Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(tmp, path, null);
            else
                File.Move(tmp, path);
        }
    }
}
