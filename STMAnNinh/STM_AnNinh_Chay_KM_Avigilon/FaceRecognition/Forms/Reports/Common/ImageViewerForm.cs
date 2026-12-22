using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Reports.Common
{
    /// <summary>Xem ảnh lớn của một sự kiện (có thể nhiều ảnh: phương tiện, toàn cảnh, biển số) và lưu ảnh ra file.</summary>
    public partial class ImageViewerForm : Form
    {
        readonly List<KeyValuePair<string, string>> images;
        string currentPath;

        public ImageViewerForm() : this("", new KeyValuePair<string, string>[0])
        {
        }

        /// <param name="images">(tên ảnh, đường dẫn) — ảnh không tồn tại sẽ bị bỏ qua.</param>
        public ImageViewerForm(string title, IEnumerable<KeyValuePair<string, string>> images)
        {
            InitializeComponent();
            this.images = images.Where(i => !string.IsNullOrEmpty(i.Value) && SafeExists(i.Value)).ToList();
            Text = title;
            if (ReportText.En) { btnSave.Text = "Save image"; btnClose.Text = "Close"; }

            // nút chuyển ảnh đặt sẵn trong Designer: gán tên, đường dẫn; thừa thì ẩn (sự kiện có tối đa 3 ảnh)
            var tabs = new[] { btnImage1, btnImage2, btnImage3 };
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Visible = i < this.images.Count;
                if (i >= this.images.Count) continue;
                tabs[i].Text = this.images[i].Key;
                tabs[i].Tag = this.images[i].Value;
            }
            flowTabs.Visible = this.images.Count > 1;

            if (this.images.Count > 0) ShowImage(this.images[0].Value);
            else btnSave.Enabled = false;
        }

        void btnImage_Click(object sender, EventArgs e) { ShowImage((string)((Button)sender).Tag); }

        void ImageViewerForm_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); }

        void bar_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(222, 226, 232)))
                e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
        }

        /// <summary>Tô thẻ của ảnh đang xem.</summary>
        void MarkTab(string path)
        {
            foreach (Button b in flowTabs.Controls)
            {
                bool on = (string)b.Tag == path;
                b.BackColor = on ? Color.FromArgb(230, 240, 252) : Color.White;
                b.ForeColor = on ? Color.FromArgb(0, 79, 159) : Color.FromArgb(45, 52, 62);
                b.FlatAppearance.BorderColor = on ? Color.FromArgb(0, 79, 159) : Color.FromArgb(200, 206, 214);
                b.Font = on ? new Font(Font, FontStyle.Bold) : Font;
            }
        }

        void btnSave_Click(object sender, EventArgs e) { SaveCurrent(); }
        void btnClose_Click(object sender, EventArgs e) { Close(); }

        void ShowImage(string path)
        {
            var old = pic.Image;
            pic.Image = ReportImages.Load(path);
            old?.Dispose();
            currentPath = path;
            MarkTab(path);
        }

        void SaveCurrent()
        {
            if (string.IsNullOrEmpty(currentPath)) return;
            using (var dlg = new SaveFileDialog { FileName = System.Uri.UnescapeDataString(Path.GetFileName(currentPath)), Filter = "JPEG (*.jpg)|*.jpg|" + ReportText.T("Tất cả", "All") + " (*.*)|*.*" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (currentPath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        if (pic.Image == null) return;
                        File.WriteAllBytes(dlg.FileName, ReportImages.Jpeg(pic.Image, 95));
                    }
                    else File.Copy(currentPath, dlg.FileName, true);
                }
                catch (Exception ex) { MessageBox.Show(this, UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            pic.Image?.Dispose();
            base.OnFormClosed(e);
        }

        static bool SafeExists(string p)
        {
            try { return p.StartsWith("http", StringComparison.OrdinalIgnoreCase) || File.Exists(p); } catch { return false; }
        }

        /// <summary>Các ảnh của một sự kiện để xem lớn.</summary>
        public static List<KeyValuePair<string, string>> ImagesOf(EventItem e)
        {
            var list = new List<KeyValuePair<string, string>>();
            if (e.Kind == SourceKind.Plate)
            {
                list.Add(new KeyValuePair<string, string>(ReportText.T("Ảnh phương tiện", "Vehicle"), e.Locate(e.ImagePath)));
                list.Add(new KeyValuePair<string, string>(ReportText.T("Ảnh toàn cảnh", "Overview"), e.Locate(e.FullImagePath)));
                list.Add(new KeyValuePair<string, string>(ReportText.T("Ảnh biển số", "Plate"), e.Locate(e.PlateImagePath)));
            }
            else
            {
                list.Add(new KeyValuePair<string, string>(ReportText.T("Ảnh sự kiện", "Event image"), e.Locate(e.ImagePath)));
                list.Add(new KeyValuePair<string, string>(ReportText.T("Ảnh gốc", "Original"), e.Locate(e.FullImagePath)));
            }
            return list;
        }
    }
}
