using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    /// <summary>
    /// Khung ảnh xem được chi tiết: lăn chuột để phóng to / thu nhỏ quanh vị trí con trỏ, giữ chuột trái kéo để di chuyển ảnh,
    /// nhấp đúp để về vừa khung. Rê chuột vào là nhận con lăn ngay (không cần bấm vào trước).
    /// </summary>
    public class ZoomPictureBox : PictureBox
    {
        const float MaxZoom = 12f;   // so với vừa khung
        const float Step = 1.25f;

        Image shown;   // ảnh của lần vẽ trước, đổi ảnh thì về vừa khung
        float zoom = 1f;   // bội số so với vừa khung
        bool stretch;
        PointF origin;     // vị trí góc trên trái của ảnh trên khung
        bool fitted = true;
        Point dragFrom;
        PointF dragOrigin;
        bool dragging;
        bool hover;
        Control focusBefore;

        public ZoomPictureBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.FromArgb(40, 40, 40);
            ForeColor = Color.White;
            TabStop = false;
            // tải ảnh lỗi (máy chủ không có file) thì để trống, không hiện biểu tượng chữ X mặc định
            ErrorImage = InitialImage = null;
        }

        void Sync()
        {
            if (shown == Image) return;
            shown = Image;
            dragging = false;
            Fit();
        }

        /// <summary>Đang phóng to hơn vừa khung.</summary>
        [Browsable(false)]
        public bool IsZoomed { get { return Image != null && !fitted; } }

        /// <summary>Lúc vừa khung thì kéo ảnh kín cả khung (như PictureBoxSizeMode.StretchImage), không giữ tỉ lệ.</summary>
        [Category("Behavior"), DefaultValue(false)]
        public bool Stretch
        {
            get { return stretch; }
            set { stretch = value; Fit(); }
        }

        /// <summary>Số điểm ảnh màn hình trên 1 điểm ảnh của ảnh (ngang, dọc) ở mức phóng hiện tại.</summary>
        SizeF Scales
        {
            get
            {
                if (Image == null || Image.Width == 0 || Image.Height == 0 || Width <= 0 || Height <= 0) return new SizeF(1f, 1f);
                float x = (float)Width / Image.Width, y = (float)Height / Image.Height;
                if (!stretch) x = y = Math.Min(x, y);
                return new SizeF(x * zoom, y * zoom);
            }
        }

        /// <summary>Về vừa khung, căn giữa.</summary>
        public void Fit()
        {
            fitted = true;
            zoom = 1f;
            Clamp();
            Invalidate();
        }

        void ZoomAt(PointF at, float newZoom)
        {
            if (Image == null) return;
            newZoom = Math.Max(1f, Math.Min(MaxZoom, newZoom));
            // giữ nguyên điểm ảnh nằm dưới con trỏ
            SizeF s = Scales;
            float ix = (at.X - origin.X) / s.Width, iy = (at.Y - origin.Y) / s.Height;
            zoom = newZoom;
            s = Scales;
            origin = new PointF(at.X - ix * s.Width, at.Y - iy * s.Height);
            fitted = zoom < 1.0001f;
            Clamp();
            Invalidate();
        }

        /// <summary>Không để ảnh trôi ra ngoài: ảnh nhỏ hơn khung thì căn giữa, lớn hơn thì không để lộ nền.</summary>
        void Clamp()
        {
            if (Image == null) return;
            SizeF s = Scales;
            float w = Image.Width * s.Width, h = Image.Height * s.Height;
            float x = w <= Width ? (Width - w) / 2 : Math.Min(0, Math.Max(Width - w, origin.X));
            float y = h <= Height ? (Height - h) / 2 : Math.Min(0, Math.Max(Height - h, origin.Y));
            origin = new PointF(x, y);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Clamp();
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Sync();
            if (Image == null) return;
            ZoomAt(e.Location, e.Delta > 0 ? zoom * Step : zoom / Step);
            if (e is HandledMouseEventArgs h) h.Handled = true;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hover = true;
            // nhận con lăn ngay khi rê chuột vào; rời ra thì trả lại ô đang nhập trước đó
            var form = FindForm();
            if (form != null && !Focused && form.ContainsFocus)
            {
                focusBefore = form.ActiveControl;
                while (focusBefore is ContainerControl cc && cc.ActiveControl != null) focusBefore = cc.ActiveControl;
                Focus();
            }
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover = false;
            if (Focused && focusBefore != null && focusBefore.CanFocus && !dragging) focusBefore.Focus();
            focusBefore = null;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Sync();
            if (e.Button != MouseButtons.Left || !IsZoomed) return;
            dragging = true;
            dragFrom = e.Location;
            dragOrigin = origin;
            Cursor = Cursors.SizeAll;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging)
            {
                origin = new PointF(dragOrigin.X + e.X - dragFrom.X, dragOrigin.Y + e.Y - dragFrom.Y);
                Clamp();
                Invalidate();
            }
            else Cursor = IsZoomed ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!dragging) return;
            dragging = false;
            Cursor = IsZoomed ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            Sync();
            if (Image == null || e.Button != MouseButtons.Left) return;
            if (IsZoomed) Fit(); else ZoomAt(e.Location, 2.5f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // không gọi base.OnPaint: tự vẽ ảnh theo mức phóng
            Sync();
            if (Image == null) return;
            var g = e.Graphics;
            SizeF s = Scales;
            g.InterpolationMode = s.Width >= 3 ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(Image, new RectangleF(origin.X, origin.Y, Image.Width * s.Width, Image.Height * s.Height));

            if (!hover && fitted) return;
            // gợi ý cách dùng / mức phóng hiện tại ở góc dưới
            string text = fitted
                ? ReportText.T("Lăn chuột: phóng to  ·  Nhấp đúp: phóng nhanh", "Wheel: zoom  ·  Double-click: quick zoom")
                : Math.Round(zoom * 100) + "%   ·   " + ReportText.T("Kéo để di chuyển  ·  Nhấp đúp: vừa khung", "Drag to pan  ·  Double-click: fit");
            using (var f = new Font("Segoe UI", 8.5f))
            {
                SizeF sz = g.MeasureString(text, f);
                var box = new RectangleF(Width - sz.Width - 16, Height - sz.Height - 12, sz.Width + 10, sz.Height + 4);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bg = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                    g.FillRectangle(bg, box);
                using (var fg = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                    g.DrawString(text, f, fg, box.X + 5, box.Y + 2);
            }
        }
    }
}
