using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Core.Maps
{
    /// <summary>
    /// Máy chủ bản đồ trong mạng LAN (ảnh ô bản đồ dạng {z}/{x}/{y}), dùng khi máy không có internet.
    /// Địa chỉ nhập trong Tùy chọn: chỉ cần "http://máy:cổng", hoặc cả đường dẫn mẫu có {z} {x} {y}.
    /// </summary>
    public static class MapServer
    {
        const string DefaultTilePath = "/styles/light/{z}/{x}/{y}.png";
        const int TimeoutMs = 6000;

        /// <summary>Đường dẫn mẫu có {z} {x} {y}; chuỗi rỗng khi chưa cấu hình hoặc địa chỉ không hợp lệ.</summary>
        public static string TileTemplate(string address)
        {
            string url = (address ?? "").Trim();
            if (url == "") return "";
            if (url.IndexOf("://", StringComparison.Ordinal) < 0) url = "http://" + url;
            if (!url.Contains("{z}")) url = url.TrimEnd('/') + DefaultTilePath;

            Uri uri;
            bool valid = url.Contains("{x}") && url.Contains("{y}")
                && Uri.TryCreate(TileUrl(url, 0, 0, 0), UriKind.Absolute, out uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
            return valid ? url : "";
        }

        public static string TileUrl(string template, int zoom, long x, long y)
        {
            return template.Replace("{z}", zoom.ToString()).Replace("{x}", x.ToString()).Replace("{y}", y.ToString());
        }

        /// <summary>Lấy thử một ô bản đồ (miền Bắc Việt Nam). Trả về null nếu được, ngược lại là lý do lỗi.</summary>
        public static Task<string> CheckAsync(string address)
        {
            return Task.Run(() =>
            {
                string template = TileTemplate(address);
                if (template == "") return "Địa chỉ không hợp lệ.";
                try
                {
                    var request = (HttpWebRequest)WebRequest.Create(TileUrl(template, 6, 50, 28));
                    request.Proxy = null;   // máy chủ trong mạng LAN
                    request.Timeout = request.ReadWriteTimeout = TimeoutMs;
                    using (var response = request.GetResponse())
                    using (var stream = response.GetResponseStream())
                    using (var buffer = new MemoryStream())
                    {
                        stream.CopyTo(buffer);
                        buffer.Position = 0;
                        using (Image.FromStream(buffer)) return null;
                    }
                }
                catch (ArgumentException)
                {
                    return "Máy chủ không trả về ảnh bản đồ.";
                }
                catch (Exception ex)
                {
                    return UserError.Text(ex);
                }
            });
        }
    }
}
