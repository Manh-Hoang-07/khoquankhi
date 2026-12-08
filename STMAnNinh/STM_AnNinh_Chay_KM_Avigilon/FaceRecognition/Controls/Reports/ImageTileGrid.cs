using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>Lưới ảnh nhỏ của báo cáo ảnh: mỗi ô một sự kiện (ảnh + thời gian, camera, biển số/loại). Ảnh tải ở luồng nền.</summary>
    public class ImageTileGrid : FlowLayoutPanel
    {
        public const int ThumbW = 220, ThumbH = 150;

        /// <summary>Bấm đúp vào ô.</summary>
        public event EventHandler<EventItem> ItemActivated;
        public event EventHandler SelectionChanged;

        readonly List<Tile> tiles = new List<Tile>();
        int loadSession;
        Tile selected;

        public ImageTileGrid()
        {
            AutoScroll = true;
            BackColor = Color.FromArgb(245, 245, 245);
            Padding = new Padding(6);
            DoubleBuffered = true;
        }

        public EventItem Selected { get { return selected == null ? null : selected.Item; } }

        public void SetItems(IList<EventItem> items)
        {
            int my = ++loadSession;
            SuspendLayout();
            foreach (var t in tiles) t.Dispose();
            tiles.Clear();
            Controls.Clear();
            selected = null;
            foreach (var e in items)
            {
                var t = new Tile(e);
                t.Click += (s, a) => Select(t);
                t.DoubleClick += (s, a) => ItemActivated?.Invoke(this, t.Item);
                t.MouseDown += (s, a) => { if (a.Button == MouseButtons.Right) Select(t); };
                t.ContextMenuStrip = ContextMenuStrip;
                foreach (Control c in t.Controls) c.ContextMenuStrip = ContextMenuStrip;
                tiles.Add(t);
                Controls.Add(t);
            }
            ResumeLayout();
            AutoScrollPosition = new Point(0, 0);
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            LoadThumbnails(my);
        }

        async void LoadThumbnails(int my)
        {
            foreach (var t in tiles.ToArray())
            {
                string path = t.Item.BestImage();
                Bitmap bmp = await Task.Run(() => ReportImages.LoadThumbnail(path, ThumbW, ThumbH));
                if (my != loadSession || IsDisposed || t.IsDisposed)
                {
                    bmp?.Dispose();
                    return;
                }
                t.SetImage(bmp ?? ReportImages.Placeholder(ThumbW, ThumbH, ReportText.T("Không tìm thấy file ảnh\n(ảnh nằm trên máy khác?)", "Image file not found\n(stored on another machine?)")));
            }
        }

        void Select(Tile t)
        {
            if (selected == t) return;
            if (selected != null) selected.Selected = false;
            selected = t;
            if (t != null) t.Selected = true;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            loadSession++;
            base.Dispose(disposing);
        }

        sealed class Tile : Panel
        {
            public readonly EventItem Item;
            readonly PictureBox pic = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(40, 40, 40) };
            readonly Label caption = new Label { TextAlign = ContentAlignment.TopCenter, Font = ReportUi.NormalFont };
            bool selectedState;

            public Tile(EventItem item)
            {
                Item = item;
                Size = new Size(ThumbW + 12, ThumbH + 64);
                Margin = new Padding(4);
                Padding = new Padding(5);
                BackColor = Color.White;
                pic.SetBounds(5, 5, ThumbW, ThumbH);
                caption.SetBounds(5, ThumbH + 7, ThumbW, 54);
                caption.Text = item.Caption;
                Controls.Add(pic);
                Controls.Add(caption);
                // bấm vào ảnh / chữ cũng như bấm vào ô
                foreach (Control c in new Control[] { pic, caption })
                {
                    c.Click += (s, e) => OnClick(e);
                    c.DoubleClick += (s, e) => OnDoubleClick(e);
                    c.MouseDown += (s, e) => OnMouseDown(e);
                }
            }

            public bool Selected
            {
                get { return selectedState; }
                set
                {
                    selectedState = value;
                    BackColor = value ? ReportUi.Blue : Color.White;
                    caption.ForeColor = value ? Color.White : Color.Black;
                }
            }

            public void SetImage(Image img)
            {
                var old = pic.Image;
                pic.Image = img;
                old?.Dispose();
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) SetImage(null);
                base.Dispose(disposing);
            }
        }
    }
}
