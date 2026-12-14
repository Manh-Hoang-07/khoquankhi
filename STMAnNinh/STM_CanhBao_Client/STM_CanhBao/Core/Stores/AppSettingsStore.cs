using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using STM_CanhBao.Models.Settings;

namespace STM_CanhBao.Core.Stores
{
    /// <summary>Đọc/ghi configFile\appsettings.json. Lỗi thì ném.</summary>
    public static class AppSettingsStore
    {
        static readonly JsonSerializerSettings json = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Formatting = Formatting.Indented,
        };

        public static readonly string FilePath = Path.Combine(Application.StartupPath, "configFile", "appsettings.json");

        public static AppSettings Load()
        {
            return JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(FilePath, Encoding.UTF8), json) ?? new AppSettings();
        }

        /// <summary>Ghi file tạm rồi thay thế để mất điện giữa chừng không hỏng file.</summary>
        public static void Save(AppSettings settings)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(settings, json), new UTF8Encoding(false));
            if (File.Exists(FilePath))
                File.Replace(tmp, FilePath, null);
            else
                File.Move(tmp, FilePath);
        }
    }
}
