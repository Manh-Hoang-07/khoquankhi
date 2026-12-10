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

        /// <summary>Cổng web chia sẻ thư mục ảnh trên máy xử lý (cùng cách phần mềm Khai Thác lấy ảnh).</summary>
        public const int ImageWebPort = 85;

        /// <summary>
        /// Vị trí dùng để đọc ảnh: file trên máy này nếu có; không thì đường dẫn http://{máy xử lý}:85/... theo cùng quy ước
        /// với phần mềm Khai Thác (bỏ "D:\DuLieuAnh\"). Máy xử lý lấy từ sự kiện; trống hoặc 127.0.0.1 thì dùng "IP máy chủ ảnh" trong cấu hình, rồi đến máy chủ CSDL.
        /// Không kiểm tra mạng ở đây (gọi được ở luồng giao diện).
        /// </summary>
        public static string Locate(string path, string processingIp)
        {
            if (string.IsNullOrWhiteSpace(path)) return "";
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            string local = Resolve(path);
            if (local != null) return local;
            string rel = RelativeToImageRoot(path);
            if (rel == null) return path;
            string host = (processingIp ?? "").Trim();
            if (IsLoopback(host)) host = (Configuration.IPMayChu ?? "").Trim();   // "IP máy chủ ảnh" trong Cấu hình cơ sở dữ liệu
            if (IsLoopback(host)) host = DatabaseHost();
            if (host == "") return path;
            return WebUrl(rel, host);
        }

        static string WebUrl(string rel, string host)
        {
            return "http://" + host + ":" + ImageWebPort + "/" + string.Join("/", rel.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries).Select(Uri.EscapeDataString));
        }

        /// <summary>Đường dẫn http://{host}:85/... của ảnh nằm trong thư mục ảnh; null nếu host trống/127.0.0.1 hoặc ảnh không nằm trong thư mục ảnh.</summary>
        public static string ToWebUrl(string path, string host)
        {
            if (string.IsNullOrWhiteSpace(path) || IsLoopback(host)) return null;
            string rel = RelativeToImageRoot(path);
            return rel == null ? null : WebUrl(rel, host.Trim());
        }

        /// <summary>File trong thư mục ảnh của máy này ứng với đường dẫn http://...:85/... (khi chính máy này là máy xử lý); null nếu không có.</summary>
        public static string LocalFileOfWebUrl(string url)
        {
            try
            {
                string root = Configuration.imageFolder;
                if (string.IsNullOrEmpty(root)) return null;
                string rel = Uri.UnescapeDataString(new Uri(url).AbsolutePath).TrimStart('/').Replace('/', '\\');
                string file = Path.Combine(root, rel);
                return File.Exists(file) ? file : null;
            }
            catch
            {
                return null;
            }
        }

        static bool IsLoopback(string h)
        {
            return string.IsNullOrWhiteSpace(h) || h.Trim() == "127.0.0.1" || h.Trim().Equals("localhost", StringComparison.OrdinalIgnoreCase);
        }

        static string DatabaseHost()
        {
            string h = (Configuration.databaseServerName ?? "").Trim();
            int i = h.LastIndexOf(':');
            if (i > 0) h = h.Substring(0, i);
            return h.Equals("localhost", StringComparison.OrdinalIgnoreCase) || h == "127.0.0.1" ? "" : h;
        }

        /// <summary>Phần đường dẫn sau thư mục gốc chứa ảnh (D:\DuLieuAnh\ -> 2026_Thang_12\...); null nếu không nhận ra.</summary>
        static string RelativeToImageRoot(string path)
        {
            string p = path.Replace('/', '\\');
            string leaf = "";
            try { leaf = Path.GetFileName((Configuration.imageFolder ?? "").TrimEnd('\\', '/')); } catch { }
            foreach (string name in new[] { leaf, "DuLieuAnh" })
            {
                if (string.IsNullOrEmpty(name)) continue;
                int i = p.LastIndexOf("\\" + name + "\\", StringComparison.OrdinalIgnoreCase);
                if (i >= 0) return p.Substring(i + name.Length + 2);
            }
            return null;
        }

        static readonly System.Net.Http.HttpClient Http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(6) };
        static readonly System.Collections.Concurrent.ConcurrentDictionary<string, DateTime> HostDownUntil = new System.Collections.Concurrent.ConcurrentDictionary<string, DateTime>();

        /// <summary>Tải ảnh qua web của máy xử lý; máy không trả lời thì bỏ qua các ảnh sau của máy đó trong 30 giây.</summary>
        static byte[] Download(string url)
        {
            try
            {
                var uri = new Uri(url);
                DateTime until;
                if (HostDownUntil.TryGetValue(uri.Authority, out until) && until > DateTime.Now) return null;
                try
                {
                    using (var resp = Http.GetAsync(uri).GetAwaiter().GetResult())
                    {
                        if (!resp.IsSuccessStatusCode) return null;
                        return resp.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                    }
                }
                catch (Exception)
                {
                    HostDownUntil[uri.Authority] = DateTime.Now.AddSeconds(30);
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Đường dẫn file trên máy này của ảnh (cho các form cũ chỉ đọc được file): file có sẵn, hoặc ảnh tải từ máy xử lý
        /// về thư mục tạm. Chuỗi rỗng nếu không lấy được.
        /// </summary>
        public static string ToLocalFile(string path, string processingIp)
        {
            try
            {
                string where = Locate(path, processingIp);
                if (string.IsNullOrEmpty(where)) return "";
                if (!where.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return File.Exists(where) ? where : "";
                string dir = Path.Combine(Path.GetTempPath(), "STM_ReportImages");
                Directory.CreateDirectory(dir);
                string name = (uint)where.ToLowerInvariant().GetHashCode() + "_" + Uri.UnescapeDataString(Path.GetFileName(new Uri(where).AbsolutePath));
                string file = Path.Combine(dir, name);
                if (File.Exists(file)) return file;
                byte[] bytes = Download(where);
                if (bytes == null) return "";
                File.WriteAllBytes(file, bytes);
                return file;
            }
            catch
            {
                return "";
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
                byte[] bytes;
                if (path != null && path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) bytes = Download(path);
                else
                {
                    path = Resolve(path);
                    if (path == null) return null;
                    bytes = File.ReadAllBytes(path);
                }
                if (bytes == null) return null;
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
                if (path != null && path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    byte[] bytes = Download(path);
                    if (bytes == null) return null;
                    using (var ms = new MemoryStream(bytes))
                    using (var img = Image.FromStream(ms, false, false))
                        return Resize(img, maxW, maxH);
                }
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
