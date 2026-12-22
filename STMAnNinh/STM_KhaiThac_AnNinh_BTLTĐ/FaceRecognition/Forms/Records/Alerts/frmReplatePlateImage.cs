using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using STM_KhaiThac_AnNinh.Core;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Imaging;

namespace STM_KhaiThac_AnNinh.Forms.Records.Alerts
{
    public partial class frmReplatePlateImage : Form
    {
        public frmReplatePlateImage()
        {
            InitializeComponent();
            Lang.Apply(this);
            this.Cursor = System.Windows.Forms.Cursors.Cross;
            this.DoubleBuffered = true;
        }

        private Bitmap vehicleImage = null;
        public Bitmap VehicleImage
        {
            get { return vehicleImage; }
            set { vehicleImage = value; }
        }

        private Rectangle rect = new Rectangle();

        private Bitmap imageOut = null;
        public Bitmap ImageOut
        {
            get { return imageOut; }
            set { imageOut = value; }
        }

        private void frmReplatePlateImage_Load(object sender, EventArgs e)
        {
            this.BackgroundImage = vehicleImage;
        }

        private void frmReplatePlateImage_MouseDown(object sender, MouseEventArgs e)
        {
            // "e.X" and "e.Y" are used to get MousePositionX and MousePositionY
            rect = new Rectangle(e.X, e.Y, 0, 0);
            this.Invalidate();
        }

        private void frmReplatePlateImage_MouseMove(object sender, MouseEventArgs e)
        {
            // This makes sure that the left mouse button is pressed.
            if (e.Button == MouseButtons.Left)
            {
                // Draws the rectangle as the mouse moves
                rect = new Rectangle(rect.Left, rect.Top, e.X - rect.Left, e.Y - rect.Top);
            }
            this.Invalidate();
        }

        private void frmReplatePlateImage_Paint(object sender, PaintEventArgs e)
        {
            // Replace "Color.Red" with any color and repalce "2" with any size you like.
            using (Pen pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                imageOut = ImageService.CropImage(vehicleImage, rect);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong button1_Click", ex);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
