using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Pg;
using STM_CanhBao.Core.Logging;

namespace STM_CanhBao.Core.Stores
{
    /// <summary>
    /// %ProgramData%\STM\&lt;tên phần mềm&gt;\connections.json: các kết nối hạ tầng, cùng cấu trúc với app Avigilon và khai thác.
    /// Mật khẩu lưu dạng "mk:v1:..." (mã hóa bằng key\master.key, chép file sang máy khác phải kèm master.key); gõ tay dạng rõ cũng được.
    /// </summary>
    public class AppConnections
    {
        public const int CurrentVersion = 1;

        public int Version { get; set; } = CurrentVersion;
        public DatabaseEndpoint Database { get; set; }
        /// <summary>Máy chủ sự kiện thời gian thực (MQTT); null = chưa cấu hình.</summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public MqttEndpoint Mqtt { get; set; }
    }

    /// <summary>Máy chủ MQTT. Tài khoản để trống = kết nối không đăng nhập; mật khẩu mã hóa bằng master.key.</summary>
    public class MqttEndpoint
    {
        public string Host { get; set; } = "";
        public int Port { get; set; } = 1883;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public bool UseTls { get; set; }
    }

    public class DatabaseEndpoint
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public string Name { get; set; } = "dbstmanninh";
        public string Username { get; set; } = "postgres";
        public string Password { get; set; } = "";

        public PgOptions ToPgOptions()
        {
            return new PgOptions
            {
                Host = (Host ?? "").Trim(),
                Port = Port > 0 ? Port : 5432,
                Database = (Name ?? "").Trim(),
                Username = Username ?? "",
                Password = ConnectionStore.Unprotect(Password),
            };
        }
    }

    /// <summary>Đọc/ghi connections.json.</summary>
    public static class ConnectionStore
    {
        const string AppFolder = "STM_CanhBao_Server";

        static readonly JsonSerializerSettings json = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Formatting = Formatting.Indented,
        };

        public static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "STM", AppFolder, "connections.json");

        /// <summary>null nếu chưa có file (error = null) hoặc file hỏng (error = lý do).</summary>
        public static AppConnections Load(out string error)
        {
            error = null;
            if (!File.Exists(FilePath)) return null;
            try
            {
                return JsonConvert.DeserializeObject<AppConnections>(File.ReadAllText(FilePath, Encoding.UTF8), json);
            }
            catch (Exception ex)
            {
                error = "Không đọc được file cấu hình " + FilePath + ": " + ex.Message;
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi đọc file kết nối", ex, new { file = FilePath });
                return null;
            }
        }

        /// <summary>Máy chủ và tài khoản MQTT, chỉ lấy từ mục "mqtt" trong connections.json. null = chưa cấu hình.</summary>
        public static MqttEndpoint LoadMqtt()
        {
            string error;
            AppConnections c = Load(out error);
            return c != null ? c.Mqtt : null;
        }

        /// <summary>Ghi file tạm rồi thay thế để mất điện giữa chừng không hỏng file. Lỗi thì ném.</summary>
        public static void Save(AppConnections connections)
        {
            connections.Version = AppConnections.CurrentVersion;
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(connections, json), new UTF8Encoding(false));
            if (File.Exists(FilePath))
                File.Replace(tmp, FilePath, null);
            else
                File.Move(tmp, FilePath);
        }

        public static string Protect(string plain)
        {
            return STM.Shared.Security.MasterKey.Protect(plain, FilePath);
        }

        /// <summary>Bản rõ; chuỗi gõ tay dạng rõ trả nguyên. Không giải mã được thì trả rỗng và ghi log.</summary>
        public static string Unprotect(string stored)
        {
            return STM.Shared.Security.MasterKey.Unprotect(stored, ex => AppLog.Add(LogType.Error, LogModule.App, "Không giải mã được mật khẩu trong file cấu hình", ex));
        }
    }
}
