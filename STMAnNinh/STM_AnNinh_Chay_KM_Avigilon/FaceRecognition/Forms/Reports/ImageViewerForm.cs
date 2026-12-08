using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Forms.Reports
{
    /// <summary>Xem ảnh lớn của một sự kiện (có thể nhiều ảnh: phương tiện, toàn cảnh, biển số) và lưu ảnh ra file.</summary>
    public class ImageViewerForm : Form
    {
        readonly PictureBox pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(30, 30, 30) };
        readonly FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(6, 6, 6, 0), BackColor = Color.FromArgb(245, 245, 245) };
        readonly List<KeyValuePair<string, string>> images;
        string currentPath;

        /// <param name="images">(tên ảnh, đường dẫn) — ảnh không tồn tại sẽ bị bỏ qua.</param>
        public ImageViewerForm(string title, IEnumerable<KeyValuePair<string, string>> images)
        {
            this.images = images.Where(i => !string.IsNullOrEmpty(i.Value) && SafeExists(i.Value)).ToList();
            Text = title;
            Font = ReportUi.NormalFont;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1200, 820);
            KeyPreview = true;
            ShowIcon = false;
            ShowInTaskbar = false;

            foreach (var img in this.images)
            {
                var b = ReportUi.Button(img.Key);
                string path = img.Value;
                b.Click += (s, e) => ShowImage(path);
                bar.Controls.Add(b);
            }
            var btnSave = ReportUi.Button(ReportText.T("Lưu ảnh...", "Save image..."));
            btnSave.Click += (s, e) => SaveCurrent();
            bar.Controls.Add(btnSave);
            var btnClose = ReportUi.Button(ReportText.T("Đóng", "Close"), 80);
            btnClose.Click += (s, e) => Close();
            bar.Controls.Add(btnClose);

            Controls.Add(pic);
            Controls.Add(bar);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            pic.DoubleClick += (s, e) => WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;

            if (this.images.Count > 0) ShowImage(this.images[0].Value);
            else btnSave.Enabled = false;
        }

        void ShowImage(string path)
        {
            var old = pic.Image;
            pic.Image = ReportImages.Load(path);
            old?.Dispose();
            currentPath = path;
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
                catch (Exception ex) { MessageBox.Show(this, ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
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
