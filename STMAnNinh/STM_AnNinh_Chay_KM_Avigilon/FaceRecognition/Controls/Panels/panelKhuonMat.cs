using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;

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
            set { AppState.configs.LoadAnh(value, pictureBoxFaceImage); }
        }
    }
}
