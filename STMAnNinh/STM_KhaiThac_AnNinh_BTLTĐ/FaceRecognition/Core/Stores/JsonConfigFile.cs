using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Stores
{
    /// <summary>
    /// Đọc/ghi file cấu hình JSON trong configFile.
    /// Khóa viết kiểu camelCase; khi đọc không phân biệt hoa thường, khóa thiếu thì lấy giá trị mặc định của lớp.
    /// Ghi file an toàn: ghi ra file .tmp rồi thay thế, mất điện giữa chừng không làm hỏng file đang dùng.
    /// </summary>
    public static class JsonConfigFile
    {
        static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            ObjectCreationHandling = ObjectCreationHandling.Replace,   // không cộng dồn vào danh sách mặc định
        };

        /// <summary>
        /// Đọc file. Không có file: trả null, error = null. Đọc lỗi: trả null, error = lý do (đã ghi log).
        /// </summary>
        public static T Load<T>(string path, out string error) where T : class
        {
            error = null;
            if (!File.Exists(path)) return null;
            try
            {
                T result = JsonConvert.DeserializeObject<T>(File.ReadAllText(path, Encoding.UTF8), settings);
                if (result == null)
                {
                    error = Lang.T("Không đọc được file cấu hình. Chi tiết xem trong nhật ký phần mềm.");
                    AppLog.Add(LogType.Error, LogModule.App, "File cấu hình rỗng", data: new { file = path });
                }
                return result;
            }
            catch (Exception ex)
            {
                error = Lang.T("Không đọc được file cấu hình. Chi tiết xem trong nhật ký phần mềm.");
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi đọc file cấu hình JSON", ex, new { file = path });
                return null;
            }
        }

        /// <summary>Ghi ra file JSON (ghi file tạm rồi thay thế). Lỗi thì ném.</summary>
        public static void Save<T>(string path, T value)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(value, settings), new UTF8Encoding(false));
            if (!File.Exists(path))
            {
                File.Move(tmp, path);
                return;
            }
            try
            {
                File.Replace(tmp, path, null);
            }
            catch (IOException)
            {
                // ổ đĩa không hỗ trợ Replace (một số ổ mạng): chép đè rồi xóa file tạm
                File.Copy(tmp, path, true);
                File.Delete(tmp);
            }
        }
    }
}
