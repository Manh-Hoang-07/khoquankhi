using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Controls.Common
{
    /// <summary>Thẻ bo góc: một TableLayoutPanel có góc tròn và viền mảnh, dùng được ngay trong Designer.</summary>
    public class CardTable : TableLayoutPanel
    {
        Color borderColor = Color.FromArgb(228, 232, 238);
        int radius = 12;

        public CardTable()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "228, 232, 238")]
        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(12)]
        public int Radius
        {
            get { return radius; }
            set { radius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            RoundedPaint.Corners(e.Graphics, this, radius, borderColor);
        }
    }

    /// <summary>Vẽ góc bo (khử răng cưa) đè lên một điều khiển chữ nhật.</summary>
    static class RoundedPaint
    {
        public static GraphicsPath Path(RectangleF r, float radius)
        {
            float d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Corners(Graphics g, Control c, int radius, Color border)
        {
            if (c.Width <= radius * 2 || c.Height <= radius * 2) return;
            Color outside = c.Parent == null ? SystemColors.Control : c.Parent.BackColor;
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            using (var path = Path(new RectangleF(0, 0, c.Width, c.Height), radius))
            {
                // phần nằm ngoài đường bo tô theo màu nền của khung chứa
                using (var corner = (GraphicsPath)path.Clone())
                using (var brush = new SolidBrush(outside))
                {
                    corner.AddRectangle(new RectangleF(-1, -1, c.Width + 2, c.Height + 2));
                    g.FillPath(brush, corner);
                }
            }
            using (var path = Path(new RectangleF(0.5f, 0.5f, c.Width - 1, c.Height - 1), radius))
            using (var pen = new Pen(border))
                g.DrawPath(pen, path);
            g.Restore(state);
        }
    }
}
