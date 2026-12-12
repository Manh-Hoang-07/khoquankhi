using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace STM_CanhBao.Core.Ui
{
    /// <summary>Biểu tượng Sửa/Xóa vẽ bằng GDI+ (không cần file ảnh), dùng cho cột thao tác của các lưới danh sách.</summary>
    public static class RowIcons
    {
        const int Size = 20;

        public static Bitmap Edit(Color color)
        {
            var bmp = new Bitmap(Size, Size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var pen = new Pen(color, 1.8F))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                pen.LineJoin = LineJoin.Round;
                // thân bút chì
                g.DrawPolygon(pen, new[] { new PointF(4, 16), new PointF(4, 12.5F), new PointF(13, 3.5F), new PointF(16.5F, 7), new PointF(7.5F, 16) });
                // đầu tẩy và nét vẽ
                g.DrawLine(pen, 11, 5.5F, 14.5F, 9);
                g.DrawLine(pen, 3, 18.5F, 17, 18.5F);
            }
            return bmp;
        }

        public static Bitmap Delete(Color color)
        {
            var bmp = new Bitmap(Size, Size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var pen = new Pen(color, 1.8F))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                pen.LineJoin = LineJoin.Round;
                // nắp và quai thùng rác
                g.DrawLine(pen, 3, 5, 17, 5);
                g.DrawLines(pen, new[] { new PointF(8, 5), new PointF(8, 3), new PointF(12, 3), new PointF(12, 5) });
                // thân
                g.DrawPolygon(pen, new[] { new PointF(5, 7.5F), new PointF(15, 7.5F), new PointF(14, 18), new PointF(6, 18) });
                g.DrawLine(pen, 8.5F, 10, 8.5F, 15.5F);
                g.DrawLine(pen, 11.5F, 10, 11.5F, 15.5F);
            }
            return bmp;
        }
    }
}
