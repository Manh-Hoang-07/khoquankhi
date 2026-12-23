using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>Lưới ảnh nhỏ của báo cáo ảnh: mỗi ô (ImageTile) một sự kiện (ảnh + thời gian, camera, biển số/loại). Ảnh tải ở luồng nền.</summary>
    public partial class ImageTileGrid : FlowLayoutPanel
    {
        public const int ThumbW = 220, ThumbH = 150;

        /// <summary>Bấm đúp vào ô.</summary>
        public event EventHandler<EventItem> ItemActivated;
        public event EventHandler SelectionChanged;

        readonly List<ImageTile> tiles = new List<ImageTile>();
        int loadSession;
        ImageTile selected;

        public ImageTileGrid()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        /// <summary>Căn giữa các ô theo chiều ngang: phần dư không đủ cho thêm một cột được chia đều hai bên thay vì dồn hết sang phải.</summary>
        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            CenterTiles();
        }

        void CenterTiles()
        {
            if (tiles.Count == 0) return;
            const int baseGap = 6;
            int cell = tiles[0].Width + tiles[0].Margin.Horizontal;
            int avail = ClientSize.Width - baseGap * 2;
            int cols = Math.Max(1, avail / cell);
            int left = baseGap + Math.Max(0, (avail - cols * cell) / 2);
            if (Padding.Left != left || Padding.Right != baseGap)
                Padding = new Padding(left, Padding.Top, baseGap, Padding.Bottom);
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
                var t = new ImageTile(e);
                t.Click += (s, a) => Select(t);
                t.DoubleClick += (s, a) => ItemActivated?.Invoke(this, t.Item);
                t.MouseDown += (s, a) => { if (a.Button == MouseButtons.Right) Select(t); };
                t.ContextMenuStrip = ContextMenuStrip;
                foreach (Control c in t.Controls) c.ContextMenuStrip = ContextMenuStrip;
                tiles.Add(t);
                Controls.Add(t);
            }
            ResumeLayout();
            CenterTiles();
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

        void Select(ImageTile t)
        {
            Focus();   // để Ctrl+Delete tác động đúng ảnh vừa bấm
            if (selected == t) return;
            if (selected != null) selected.Selected = false;
            selected = t;
            if (t != null) t.Selected = true;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            loadSession++;
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
