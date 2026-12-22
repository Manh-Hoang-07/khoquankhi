using System;
using System.Drawing;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Common
{
    /// <summary>Xem ảnh lớn: lăn chuột để phóng to, kéo để di chuyển, lưu ảnh ra file.</summary>
    public partial class ImageViewerForm : Form
    {
        public ImageViewerForm()
        {
            InitializeComponent();
            if (ReportText.En) { btnSave.Text = "Save image"; btnClose.Text = "Close"; }
        }

        /// <summary>Xem lớn một ảnh đang có sẵn trong bộ nhớ (form giữ bản sao riêng).</summary>
        public static void Show(IWin32Window owner, string title, Image image)
        {
            if (image == null) return;
            using (var f = new ImageViewerForm())
            using (var copy = new Bitmap(image))
            {
                f.Text = title;
                f.pic.Image = copy;
                f.ShowDialog(owner);
            }
        }

        void ImageViewerForm_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) Close(); }

        void bar_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(222, 226, 232)))
                e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
        }

        void btnClose_Click(object sender, EventArgs e) { Close(); }

        void btnSave_Click(object sender, EventArgs e)
        {
            if (pic.Image == null) return;
            using (var dlg = new SaveFileDialog { FileName = "image_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".jpg", Filter = "JPEG (*.jpg)|*.jpg" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try { System.IO.File.WriteAllBytes(dlg.FileName, ReportImages.Jpeg(pic.Image, 95)); }
                catch (Exception ex) { MessageBox.Show(this, UserError.Text(ex), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }
    }
}
