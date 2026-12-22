using System;
using System.Collections.Generic;
using System.Globalization;
using SilverSea.Video.Tools;

namespace STM_KhaiThac_AnNinh.Core.Video
{
    /// <summary>
    /// Dựng camera của thư viện SilverSea.Video.Tools từ cấu hình phần mềm nhận dạng đã lưu (tbl_cameras),
    /// để xem trực tiếp đúng như bên đó: thư viện tự chọn link và trình phát theo loại camera.
    /// </summary>
    public static class LiveCameraFactory
    {
        // chỉ các thiết lập kết nối và hình ảnh; vùng nhận diện, ngưỡng AI... không cần khi xem
        static readonly string[][] Map =
        {
            new[] {"name", "Name"}, new[] {"videoSource", "VideoSource"}, new[] {"chanel", "Chanel"}, new[] {"streamIndex", "StreamIndex"},
            new[] {"login", "Login"}, new[] {"password", "Password"}, new[] {"cameraType", "CameraType"},
            new[] {"streamType", "StreamType"}, new[] {"protocolType", "ProtocolType"}, new[] {"resolution", "Resolution"},
            new[] {"quality", "Quality"}, new[] {"frameRate", "FrameRate"}, new[] {"enableDualStream", "EnableDualStream"},
            new[] {"streamType2", "StreamType2"}, new[] {"flipX", "FlipX"}, new[] {"flipY", "FlipY"}, new[] {"rotare90", "Rotare90"},
            new[] {"displayRate", "DisplayRate"}, new[] {"displayStream", "DisplayStream"},
            new[] {"usingDeinterlaceFilter", "UsingDeinterlaceFilter"}, new[] {"deinterlaceFilterName", "DeinterlaceFilterName"},
            new[] {"description", "Description"}, new[] {"videoPath", "VideoPath"}, new[] {"videoPath2", "VideoPath2"}
        };

        public static Camera Create(IDictionary<string, string> settings)
        {
            var camera = new Camera();
            foreach (var m in Map)
            {
                string value;
                if (!settings.TryGetValue(m[0], out value) || value == null) continue;
                var property = typeof(Camera).GetProperty(m[1]);
                if (property == null || !property.CanWrite) continue;
                try
                {
                    object converted = Convert(property.PropertyType, m[1], value);
                    if (converted != null) property.SetValue(camera, converted, null);
                }
                catch (Exception ex)
                {
                    // không ghi giá trị: có thể là mật khẩu
                    Logging.AppLog.Add(Logging.LogType.Warning, Logging.LogModule.Camera, "Gán thiết lập camera lỗi", ex, new { property = m[1] });
                }
            }
            camera.Enable = true;
            return camera;
        }

        // cách đổi chuỗi giống phần mềm nhận dạng (CameraRepository)
        static object Convert(Type type, string property, string value)
        {
            if (type == typeof(string)) return value;
            switch (property)
            {
                case "CameraType": return CameraTypes.GetType(value);
                case "StreamType":
                case "StreamType2": return StreamTypes.GetType(value);
                case "ProtocolType": return ProtocolTypes.GetType(value);
            }
            if (value.Length == 0) return null;
            if (type.IsEnum) return Enum.ToObject(type, int.Parse(value, CultureInfo.InvariantCulture));
            return System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }
    }
}
