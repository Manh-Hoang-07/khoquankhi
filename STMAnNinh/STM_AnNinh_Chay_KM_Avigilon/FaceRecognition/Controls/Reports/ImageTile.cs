using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>Một ô của lưới ảnh: ảnh nhỏ và dòng mô tả (thời gian, camera, biển số / loại).</summary>
    public partial class ImageTile : UserControl
    {
        public EventItem Item { get; private set; }
        bool selectedState;

        public ImageTile()
        {
            InitializeComponent();
            // bấm vào ảnh / chữ cũng như bấm vào ô
            foreach (Control c in new Control[] { pic, caption })
            {
                c.Click += (s, e) => OnClick(e);
                c.DoubleClick += (s, e) => OnDoubleClick(e);
                c.MouseDown += (s, e) => OnMouseDown(e);
            }
        }

        public ImageTile(EventItem item) : this()
        {
            Item = item;
            caption.Text = item.Caption;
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
    }
}
