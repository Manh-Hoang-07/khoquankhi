using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;

namespace STM_KhaiThac_AnNinh.Core.Reports
{
    /// <summary>Ảnh cho file xuất báo cáo: đọc không khóa file, thu nhỏ, mã hóa PNG/JPEG (biểu đồ thống kê dùng PNG).</summary>
    public static class ReportImages
    {
        /// <summary>Ảnh thu nhỏ vừa khung maxW x maxH (giữ tỉ lệ); path là file hoặc link máy chủ ảnh; null nếu không đọc được.</summary>
        public static Bitmap LoadThumbnail(string path, int maxW, int maxH)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return null;
                bool web = path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
                if (!web && !File.Exists(path)) return null;
                using (var fs = web ? (Stream)new MemoryStream(Download(path))
                                    : new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var img = Image.FromStream(fs, false, false))
                    return Resize(img, maxW, maxH);
            }
            catch
            {
                return null;
            }
        }

        // máy chủ ảnh không trả lời thì bỏ qua các ảnh sau của máy đó trong 30 giây, để việc xuất file không bị treo
        static readonly ConcurrentDictionary<string, DateTime> HostDownUntil = new ConcurrentDictionary<string, DateTime>();

        // chờ tối đa 5 giây mỗi ảnh
        static byte[] Download(string url)
        {
            var uri = new Uri(url);
            DateTime until;
            if (HostDownUntil.TryGetValue(uri.Authority, out until) && until > DateTime.Now) return null;
            var request = WebRequest.Create(uri);
            request.Timeout = 5000;
            try
            {
                using (var response = request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return ms.ToArray();
                }
            }
            catch (WebException ex)
            {
                // có phản hồi (ví dụ 404) nghĩa là máy vẫn chạy, chỉ thiếu ảnh này
                if (ex.Response == null) HostDownUntil[uri.Authority] = DateTime.Now.AddSeconds(30);
                return null;
            }
        }

        public static Bitmap Resize(Image img, int maxW, int maxH)
        {
            double scale = Math.Min(1.0, Math.Min((double)maxW / img.Width, (double)maxH / img.Height));
            int w = Math.Max(1, (int)(img.Width * scale)), h = Math.Max(1, (int)(img.Height * scale));
            var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, w, h);
            }
            return bmp;
        }

        /// <summary>Mã hóa JPEG với chất lượng cho trước.</summary>
        public static byte[] Jpeg(Image img, long quality = 80)
        {
            var codec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using (var ep = new EncoderParameters(1))
            using (var ms = new MemoryStream())
            {
                ep.Param[0] = new EncoderParameter(Encoder.Quality, quality);
                img.Save(ms, codec, ep);
                return ms.ToArray();
            }
        }

        public static byte[] Png(Image img)
        {
            using (var ms = new MemoryStream())
            {
                img.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}
