using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace STM_AnNinh.Controls
{
    /// <summary>Ô nhập văn bản bo góc, viền xanh khi đang nhập, có chữ gợi ý (PlaceholderText) và icon tùy chọn.</summary>
    [DefaultEvent("TextChanged")]
    public class AppTextBox : Control
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        const int EM_SETCUEBANNER = 0x1501;

        readonly TextBox inner = new TextBox();
        IconChar icon = IconChar.None;
        string placeholder = "";
        int radius = 6;
        Bitmap iconBmp;

        public AppTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.ContainerControl, true);
            inner.BorderStyle = BorderStyle.None;
            inner.BackColor = Color.White;
            inner.TextChanged += (s, e) => OnTextChanged(e);
            inner.KeyPress += (s, e) => OnKeyPress(e);
            inner.GotFocus += (s, e) => Invalidate();
            inner.LostFocus += (s, e) => Invalidate();
            inner.HandleCreated += (s, e) => ApplyPlaceholder();
            Controls.Add(inner);
            Font = new Font("Segoe UI", 10F);
            Size = new Size(240, 36);
        }

        [DefaultValue("")]
        public string PlaceholderText { get { return placeholder; } set { placeholder = value ?? ""; ApplyPlaceholder(); } }

        [DefaultValue(IconChar.None)]
        public IconChar Icon { get { return icon; } set { icon = value; if (iconBmp != null) { iconBmp.Dispose(); iconBmp = null; } LayoutInner(); Invalidate(); } }

        [DefaultValue(6)]
        public int CornerRadius { get { return radius; } set { radius = value; Invalidate(); } }

        [DefaultValue(false)]
        public bool ReadOnly { get { return inner.ReadOnly; } set { inner.ReadOnly = value; inner.BackColor = value ? Color.FromArgb(246, 247, 250) : Color.White; Invalidate(); } }

        [DefaultValue(CharacterCasing.Normal)]
        public CharacterCasing CharacterCasing { get { return inner.CharacterCasing; } set { inner.CharacterCasing = value; } }

        [DefaultValue(32767)]
        public int MaxLength { get { return inner.MaxLength; } set { inner.MaxLength = value; } }

        /// <summary>Nhiều dòng (ô ghi chú): ô tự giãn theo chiều cao, có thanh cuộn dọc khi dài.</summary>
        [DefaultValue(false)]
        public bool Multiline
        {
            get { return inner.Multiline; }
            set { inner.Multiline = value; inner.WordWrap = value; inner.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None; LayoutInner(); }
        }

        [DefaultValue(false)]
        public bool UseSystemPasswordChar { get { return inner.UseSystemPasswordChar; } set { inner.UseSystemPasswordChar = value; } }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text { get { return inner.Text; } set { inner.Text = value; } }

        public override Font Font { get { return base.Font; } set { base.Font = value; inner.Font = value; LayoutInner(); } }

        void ApplyPlaceholder()
        {
            if (inner.IsHandleCreated) SendMessage(inner.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
        }

        void LayoutInner()
        {
            int left = icon != IconChar.None ? 34 : 12;
            inner.Left = left;
            inner.Width = Math.Max(10, Width - left - 12);
            if (inner.Multiline) { inner.Top = 7; inner.Height = Math.Max(10, Height - 14); }
            else inner.Top = Math.Max(0, (Height - inner.Height) / 2);
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutInner(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); inner.Enabled = Enabled; inner.BackColor = Enabled ? Color.White : Color.FromArgb(240, 242, 245); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { inner.Focus(); }
        public new void Focus() { inner.Focus(); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Rounded.Create(r, radius))
            {
                using (SolidBrush b = new SolidBrush(inner.BackColor)) g.FillPath(b, path);
                using (Pen p = new Pen(inner.Focused ? AppTheme.EditIcon : AppTheme.Border, inner.Focused ? 1.6F : 1F)) g.DrawPath(p, path);
            }
            if (icon != IconChar.None)
            {
                if (iconBmp == null) iconBmp = FormsIconHelper.ToBitmap(icon, IconFont.Auto, 15, AppTheme.TextMuted);
                g.DrawImage(iconBmp, 11, (Height - iconBmp.Height) / 2);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && iconBmp != null) iconBmp.Dispose();
            base.Dispose(disposing);
        }
    }

    internal static class Rounded
    {
        public static GraphicsPath Create(Rectangle r, int rad)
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
    }
}
