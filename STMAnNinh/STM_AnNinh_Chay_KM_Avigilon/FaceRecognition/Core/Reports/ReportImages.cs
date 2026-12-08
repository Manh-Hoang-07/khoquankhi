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
        /// <summary>Ảnh đầy đủ (bản sao trong bộ nhớ, không giữ file); null nếu không đọc được.</summary>
        public static Image Load(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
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
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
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
