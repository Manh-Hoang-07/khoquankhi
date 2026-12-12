using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Core.Ui
{
    /// <summary>
    /// Đọc ảnh và gán ảnh cho PictureBox mà không rò bộ nhớ.
    /// Image.FromFile giữ khóa file tới khi ảnh bị Dispose (không ghi/xóa được file ảnh),
    /// còn gán PictureBox.Image mới mà không Dispose ảnh cũ thì bộ nhớ GDI+ tăng dần.
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>Đọc ảnh vào bộ nhớ rồi đóng file ngay: file không bị khóa, ảnh trả về độc lập với file.</summary>
        public static Bitmap LoadNoLock(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            using (var ms = new MemoryStream(bytes))
            using (Image img = Image.FromStream(ms))
            {
                return new Bitmap(img);
            }
        }

        /// <summary>Gán ảnh mới cho PictureBox và giải phóng ảnh cũ (nếu khác ảnh mới).</summary>
        public static void SetImage(PictureBox pic, Image image)
        {
            Image old = pic.Image;
            pic.Image = image;
            if (old != null && !ReferenceEquals(old, image)) old.Dispose();
        }
    }
}
