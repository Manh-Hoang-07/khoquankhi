using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace STM_AnNinh.Core.Reports
{
    /// <summary>Đọc ảnh sự kiện cho báo cáo: không khóa file, thu nhỏ trước khi dùng để tiết kiệm bộ nhớ và dung lượng file xuất.</summary>
    public static class ReportImages
    {
        /// <summary>
        /// Đường dẫn ảnh dùng được trên máy này; null nếu không có file. Sự kiện lưu đường dẫn tuyệt đối theo máy xử lý
        /// (ví dụ D:\DuLieuAnh\2026_Thang_12\...); nếu không có đúng đường dẫn đó thì thử ghép phần sau tên thư mục ảnh
        /// với thư mục ảnh đang cấu hình ở máy này (khác ổ đĩa / khác thư mục gốc).
        /// </summary>
        public static string Resolve(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path)) return null;
                if (File.Exists(path)) return path;
                string root = Configuration.imageFolder;
                if (string.IsNullOrEmpty(root)) return null;
                string leaf = Path.GetFileName(root.TrimEnd('\\', '/'));
                if (string.IsNullOrEmpty(leaf)) return null;
                string marker = "\\" + leaf + "\\";
                int i = path.Replace('/', '\\').LastIndexOf(marker, StringComparison.OrdinalIgnoreCase);
                if (i < 0) return null;
                string alt = Path.Combine(root, path.Replace('/', '\\').Substring(i + marker.Length));
                return File.Exists(alt) ? alt : null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Khung báo "không có ảnh" thay cho ô đen khi không đọc được file.</summary>
        public static Bitmap Placeholder(int w, int h, string text)
        {
            var bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using (var g = Graphics.FromImage(bmp))
            using (var f = new Font("Segoe UI", 9F))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.Clear(Color.FromArgb(70, 70, 70));
                g.DrawString(text, f, Brushes.Gainsboro, new RectangleF(4, 4, w - 8, h - 8), sf);
            }
            return bmp;
        }

        /// <summary>Ảnh đầy đủ (bản sao trong bộ nhớ, không giữ file); null nếu không đọc được.</summary>
        public static Image Load(string path)
        {
            try
            {
                path = Resolve(path);
                if (path == null) return null;
                byte[] bytes = File.ReadAllBytes(path);
                using (var ms = new MemoryStream(bytes))
                using (var img = Image.FromStream(ms))
                    return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Ảnh thu nhỏ vừa khung maxW x maxH (giữ tỉ lệ); null nếu không đọc được.</summary>
        public static Bitmap LoadThumbnail(string path, int maxW, int maxH)
        {
            try
            {
                path = Resolve(path);
                if (path == null) return null;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var img = Image.FromStream(fs, false, false))
                    return Resize(img, maxW, maxH);
            }
            catch
            {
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
