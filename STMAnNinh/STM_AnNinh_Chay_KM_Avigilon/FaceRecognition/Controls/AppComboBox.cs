using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace STM_AnNinh.Controls
{
    /// <summary>Ô chọn (select box) bo góc, mũi tên ở bên phải, danh sách xổ xuống dạng menu phẳng.</summary>
    [DefaultEvent("SelectedIndexChanged")]
    public class AppComboBox : Control
    {
        readonly List<object> items = new List<object>();
        int selected = -1;
        bool hover;
        Bitmap arrow;

        public AppComboBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Font = new Font("Segoe UI", 10F);
            Size = new Size(200, 36);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public event EventHandler SelectedIndexChanged;

        /// <summary>Danh sách mục; gọi Items.Add / Items.Clear trong code, sau đó đặt SelectedIndex.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IList<object> Items { get { return items; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get { return selected; }
            set
            {
                if (value < -1 || value >= items.Count) value = -1;
                if (value == selected) return;
                selected = value;
                Invalidate();
                var h = SelectedIndexChanged; if (h != null) h(this, EventArgs.Empty);
            }
        }

        public override string Text
        {
            get { return selected >= 0 ? Convert.ToString(items[selected]) : ""; }
            set { SelectedIndex = items.FindIndex(x => Convert.ToString(x) == (value ?? "")); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object SelectedItem { get { return selected >= 0 ? items[selected] : null; } }

        public void BeginUpdate() { }
        public void EndUpdate() { Invalidate(); }

        public void ClearItems() { items.Clear(); selected = -1; Invalidate(); }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (e.Button == MouseButtons.Left) ShowList(); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Down || k == Keys.Up || base.IsInputKey(k); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Down && selected < items.Count - 1) SelectedIndex = selected + 1;
            else if (e.KeyCode == Keys.Up && selected > 0) SelectedIndex = selected - 1;
            else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) ShowList();
        }

        void ShowList()
        {
            if (items.Count == 0) return;
            var list = new DropList(items, selected, Font, Width - 2);
            var host = new ToolStripControlHost(list) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = list.Size };
            var drop = new ToolStripDropDown { Padding = new Padding(1), BackColor = AppTheme.Border, DropShadowEnabled = true };
            drop.Items.Add(host);
            list.Picked += i => { drop.Close(); SelectedIndex = i; };
            drop.Closed += (s, e) => drop.BeginInvoke(new Action(drop.Dispose));
            drop.Show(this, new Point(0, Height + 2));
        }

        /// <summary>Danh sách xổ xuống: dòng cao 32, chữ căn giữa chiều cao, dòng rê chuột tô xanh nhạt, dòng đang chọn in đậm.</summary>
        class DropList : Control
        {
            const int RowH = 32, MaxRows = 8;
            readonly IList<object> items;
            readonly int selected;
            int hot = -1, top;

            public event Action<int> Picked;

            public DropList(IList<object> items, int selected, Font font, int width)
            {
                this.items = items; this.selected = selected; Font = font;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                BackColor = Color.White;
                Cursor = Cursors.Hand;
                Size = new Size(width, Math.Min(items.Count, MaxRows) * RowH + 8);
                top = Math.Max(0, Math.Min(items.Count - MaxRows, selected - MaxRows / 2));
            }

            int Index(Point p) { int i = top + (p.Y - 4) / RowH; return p.Y >= 4 && i >= 0 && i < items.Count ? i : -1; }

            protected override void OnMouseMove(MouseEventArgs e) { int i = Index(e.Location); if (i != hot) { hot = i; Invalidate(); } base.OnMouseMove(e); }
            protected override void OnMouseLeave(EventArgs e) { hot = -1; Invalidate(); base.OnMouseLeave(e); }
            protected override void OnMouseUp(MouseEventArgs e) { int i = Index(e.Location); if (e.Button == MouseButtons.Left && i >= 0 && Picked != null) Picked(i); base.OnMouseUp(e); }
            protected override void OnMouseWheel(MouseEventArgs e)
            {
                top = Math.Max(0, Math.Min(Math.Max(0, items.Count - MaxRows), top + (e.Delta > 0 ? -1 : 1)));
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bold = new Font(Font, FontStyle.Bold))
                    for (int n = 0; n < MaxRows && top + n < items.Count; n++)
                    {
                        int i = top + n;
                        Rectangle r = new Rectangle(4, 4 + n * RowH, Width - 8, RowH - 2);
                        bool sel = i == selected;
                        if (i == hot || sel)
                            using (var path = Rounded.Create(r, 5))
                            using (var b = new SolidBrush(i == hot ? Color.FromArgb(219, 234, 254) : Color.FromArgb(238, 244, 252)))
                                g.FillPath(b, path);
                        TextRenderer.DrawText(g, Convert.ToString(items[i]), sel ? bold : Font, new Rectangle(r.X + 8, r.Y, r.Width - 16, r.Height),
                            sel ? AppTheme.EditIcon : AppTheme.TextMain,
                            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                    }
            }
        }


        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Rounded.Create(r, 6))
            {
                using (SolidBrush b = new SolidBrush(Enabled ? Color.White : Color.FromArgb(240, 242, 245))) g.FillPath(b, path);
                using (Pen p = new Pen(Focused || hover ? AppTheme.EditIcon : AppTheme.Border, Focused ? 1.6F : 1F)) g.DrawPath(p, path);
            }
            if (arrow == null) arrow = FormsIconHelper.ToBitmap(IconChar.ChevronDown, IconFont.Auto, 12, AppTheme.TextMuted);
            g.DrawImage(arrow, Width - arrow.Width - 12, (Height - arrow.Height) / 2);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(12, 0, Width - arrow.Width - 28, Height), Enabled ? AppTheme.TextMain : AppTheme.TextMuted,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && arrow != null) arrow.Dispose();
            base.Dispose(disposing);
        }
    }
}
