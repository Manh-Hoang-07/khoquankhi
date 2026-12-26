using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Controls.Panels
{
    public partial class panelKhuonMat : UserControl
    {
        public panelKhuonMat()
        {
            InitializeComponent(); 
        }

        public string FileAnhKM
        {
            set { ImageService.LoadAnh(value, pictureBoxFaceImage); }
        }
    }
}
