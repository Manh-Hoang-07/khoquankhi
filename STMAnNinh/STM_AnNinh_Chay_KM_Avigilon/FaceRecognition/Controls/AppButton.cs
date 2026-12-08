using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace STM_AnNinh.Controls
{
    public enum AppButtonStyle { Primary, Secondary, Danger, Success, Ghost }

    /// <summary>
    /// Nút kiểu phẳng hiện đại: bo góc, đổi màu khi rê chuột / nhấn, có thể kèm biểu tượng FontAwesome.
    /// Chỉ có biểu tượng (không chữ) thì dùng làm nút icon nhỏ. Dùng chung cho mọi form.
    /// </summary>
    public class AppButton : Button
    {
        AppButtonStyle style = AppButtonStyle.Primary;
        IconChar icon = IconChar.None;
        int radius = 6;
        bool hover, pressed;
        Bitmap iconBmp;
        Color iconBmpColor;
        Rectangle iconInk;   // phần có nét vẽ thật của icon (glyph FontAwesome có lề không đối xứng nên phải căn theo phần này)

        public AppButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Size = new Size(110, 34);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        [DefaultValue(AppButtonStyle.Primary)]
        public AppButtonStyle ButtonStyle { get { return style; } set { style = value; Invalidate(); } }

        [DefaultValue(IconChar.None)]
        public IconChar Icon { get { return icon; } set { icon = value; ClearIconCache(); Invalidate(); } }

        [DefaultValue(6)]
        public int CornerRadius { get { return radius; } set { radius = value; Invalidate(); } }

        void ClearIconCache() { if (iconBmp != null) { iconBmp.Dispose(); iconBmp = null; } }

        static Rectangle InkBounds(Bitmap b)
        {
            int minX = b.Width, minY = b.Height, maxX = -1, maxY = -1;
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                    if (b.GetPixel(x, y).A > 24)
                    {
                        if (x < minX) minX = x; if (x > maxX) maxX = x;
                        if (y < minY) minY = y; if (y > maxY) maxY = y;
                    }
            return maxX < 0 ? new Rectangle(0, 0, b.Width, b.Height) : new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        // ---- màu theo kiểu ----
        Color Back()
        {
            Color c;
            switch (style)
            {
                case AppButtonStyle.Primary: c = Color.FromArgb(0, 102, 204); break;
                case AppButtonStyle.Danger: c = Color.FromArgb(220, 53, 69); break;
                case AppButtonStyle.Success: c = Color.FromArgb(25, 135, 84); break;
                case AppButtonStyle.Secondary: c = Color.White; break;
                default: c = Color.Transparent; break;
            }
            if (!Enabled) return style == AppButtonStyle.Ghost ? Color.Transparent : Color.FromArgb(225, 228, 233);
            if (pressed) return Shade(c, style == AppButtonStyle.Secondary || style == AppButtonStyle.Ghost ? -22 : -28);
            if (hover) return style == AppButtonStyle.Secondary || style == AppButtonStyle.Ghost ? Color.FromArgb(232, 240, 250) : Shade(c, -14);
            return c;
        }

        Color Fore()
        {
            if (!Enabled) return Color.FromArgb(150, 155, 165);
            switch (style)
            {
                case AppButtonStyle.Secondary: return Color.FromArgb(40, 50, 70);
                case AppButtonStyle.Ghost: return Color.FromArgb(0, 102, 204);
                default: return Color.White;
            }
        }

        static Color Shade(Color c, int delta)
        {
            if (c == Color.Transparent) return Color.FromArgb(Math.Max(0, 255 + delta), Math.Max(0, 255 + delta), Math.Max(0, 255 + delta));
            Func<int, int> f = v => Math.Max(0, Math.Min(255, v + delta));
            return Color.FromArgb(f(c.R), f(c.G), f(c.B));
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color back = Back(), fore = Fore();

            using (GraphicsPath path = RoundRect(r, radius))
            {
                if (back != Color.Transparent)
                    using (SolidBrush b = new SolidBrush(back)) g.FillPath(b, path);
                if (style == AppButtonStyle.Secondary)
                    using (Pen p = new Pen(Enabled ? Color.FromArgb(200, 206, 216) : Color.FromArgb(225, 228, 233))) g.DrawPath(p, path);
                if (Focused && ShowFocusCues)
                {
                    Rectangle fr = Rectangle.Inflate(r, -3, -3);
                    using (GraphicsPath fp = RoundRect(fr, Math.Max(2, radius - 2)))
                    using (Pen p = new Pen(Color.FromArgb(120, fore)) { DashStyle = DashStyle.Dot }) g.DrawPath(p, fp);
                }
            }

            // biểu tượng + chữ, căn giữa theo cặp
            int iconSize = Math.Max(12, Math.Min(Height - 14, 18));
            Bitmap bmp = null;
            if (icon != IconChar.None)
            {
                if (iconBmp == null || iconBmpColor != fore)
                {
                    ClearIconCache();
                    iconBmp = FormsIconHelper.ToBitmap(icon, IconFont.Auto, iconSize, fore);
                    iconBmpColor = fore;
                    iconInk = InkBounds(iconBmp);
                }
                bmp = iconBmp;
            }
            string text = Text ?? "";
            Size ts = text.Length > 0 ? TextRenderer.MeasureText(g, text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding) : Size.Empty;
            int gap = (bmp != null && ts.Width > 0) ? 7 : 0;
            int iw = bmp != null ? iconInk.Width : 0, ih = bmp != null ? iconInk.Height : 0;
            int total = iw + gap + ts.Width;
            int x = (Width - total) / 2;
            if (bmp != null)
            {
                g.DrawImage(bmp, new Rectangle(x, (Height - ih) / 2, iw, ih), iconInk, GraphicsUnit.Pixel);
                x += iw + gap;
            }
            if (ts.Width > 0)
                TextRenderer.DrawText(g, text, Font, new Rectangle(x, 0, ts.Width + 2, Height), fore, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        }

        static GraphicsPath RoundRect(Rectangle r, int rad)
        {
            GraphicsPath p = new GraphicsPath();
            if (rad <= 0) { p.AddRectangle(r); return p; }
            int d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) ClearIconCache();
            base.Dispose(disposing);
        }
    }
}
