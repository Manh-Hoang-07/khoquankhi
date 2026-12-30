using System.Text.Json;

namespace STM_AnNinh.Core.Common
{
    /// <summary>
    /// System.Text.Json cho các DTO thuần (TraLoiAI, YeuCauAI, JsonLichMoCua, MQTTCauHinh...).
    /// PropertyNameCaseInsensitive để đọc JSON của server AI theo đúng cách Newtonsoft trước đây.
    /// Không dùng cho HieuUngAI (chứa Point/TimeSpan/DateTime) và cho JObject cấu hình.
    /// </summary>
    internal static class Json
    {
        internal static readonly JsonSerializerOptions Doc = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        internal static readonly JsonSerializerOptions GonNgang = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>Serialize giữ nguyên tên property như tên khai báo, không indent.</summary>
        internal static string Serialize(object value)
        {
            return JsonSerializer.Serialize(value, GonNgang);
        }

        /// <summary>Serialize giữ nguyên tên property, có indent (dùng khi lưu DB / file cấu hình).</summary>
        internal static string SerializeIndented(object value)
        {
            return JsonSerializer.Serialize(value, Doc);
        }

        /// <summary>Deserialize không phân biệt hoa thường. JSON rỗng trả default(T);
        /// JSON hỏng vẫn ném JsonException như JsonConvert cũ, để caller dựa trên try/catch vẫn chạy đúng.</summary>
        internal static T Deserialize<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return default(T);
            return JsonSerializer.Deserialize<T>(json, Doc);
        }
    }
}
