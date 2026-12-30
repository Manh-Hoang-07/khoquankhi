using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

        /// <summary>
        /// Như <see cref="Deserialize{T}"/> nhưng bỏ qua phần tử / trường không chuyển được (ví dụ AI trả
        /// <c>vehicle_type</c> dạng chuỗi trong khi model khai LoaiXeAI) thay vì ném cả phản hồi:
        /// deserialize từng phần tử trong list, phần tử lỗi bị bỏ; deserialize từng trường trong object
        /// cha, trường lỗi để mặc định. Các phần còn lại vẫn dùng được.
        /// </summary>
        internal static T DeserializeLenient<T>(string json) where T : class, new()
        {
            if (string.IsNullOrWhiteSpace(json)) return default(T);
            try
            {
                return JsonSerializer.Deserialize<T>(json, Doc);
            }
            catch (JsonException)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(json))
                        return DocLenient(doc.RootElement, new T());
                }
                catch
                {
                    return new T();
                }
            }
        }

        static T DocLenient<T>(JsonElement root, T target) where T : class
        {
            foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite && p.GetIndexParameters().Length == 0))
            {
                JsonElement value;
                if (!root.TryGetProperty(prop.Name, out value)) continue;
                try
                {
                    object v = JsonSerializer.Deserialize(value.GetRawText(), prop.PropertyType, Doc);
                    if (v != null) prop.SetValue(target, v, null);
                }
                catch
                {
                    // Phần tử hỏng trong list: giữ các phần tử tốt còn lại thay vì rỗng cả list.
                    try
                    {
                        if (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(List<>)
                            && value.ValueKind == JsonValueKind.Array)
                        {
                            var itemType = prop.PropertyType.GetGenericArguments()[0];
                            var list = (System.Collections.IList)Activator.CreateInstance(prop.PropertyType);
                            foreach (var el in value.EnumerateArray())
                            {
                                try
                                {
                                    var item = JsonSerializer.Deserialize(el.GetRawText(), itemType, Doc);
                                    if (item != null) list.Add(item);
                                }
                                catch { }
                            }
                            prop.SetValue(target, list, null);
                        }
                    }
                    catch { }
                }
            }
            return target;
        }
    }
}
