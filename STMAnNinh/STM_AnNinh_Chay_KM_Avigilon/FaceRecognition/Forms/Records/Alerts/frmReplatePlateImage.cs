using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Records.Alerts
{
    public partial class frmReplatePlateImage : Form
    {
        private Bitmap vehicleImage = null;
        private Rectangle rect = new Rectangle();
        private Bitmap imageOut = null;

        public frmReplatePlateImage()
        {
            InitializeComponent();
            if (StaticPool.language == "en-US")
            {
                Text = "Edit image"; btnOK.Text = "Select"; btnCancel.Text = "Close";
            }
        }

        public Bitmap VehicleImage
        {
            get { return vehicleImage; }
            set { vehicleImage = value; }
        }


        public Bitmap ImageOut
        {
            get { return imageOut; }
            set { imageOut = value; }
        }

        private void frmReplatePlateImage_Load(object sender, EventArgs e)
        {
            picImage.Image = vehicleImage;
        }

        private void picImage_MouseDown(object sender, MouseEventArgs e)
        {
            // "e.X" and "e.Y" are used to get MousePositionX and MousePositionY
            rect = new Rectangle(e.X, e.Y, 0, 0);
            picImage.Invalidate();
        }

        private void picImage_MouseMove(object sender, MouseEventArgs e)
        {
            // This makes sure that the left mouse button is pressed.
            if (e.Button == MouseButtons.Left)
            {
                // Draws the rectangle as the mouse moves
                rect = new Rectangle(rect.Left, rect.Top, e.X - rect.Left, e.Y - rect.Top);
            }
            picImage.Invalidate();
        }

        private void picImage_Paint(object sender, PaintEventArgs e)
        {
            // Replace "Color.Red" with any color and repalce "2" with any size you like.
            using (Pen pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                imageOut = ImageService.CropImage(vehicleImage, rect);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }
        }
    }
}
