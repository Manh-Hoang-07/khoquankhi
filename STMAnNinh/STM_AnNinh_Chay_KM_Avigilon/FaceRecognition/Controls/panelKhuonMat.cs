using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core;

namespace STM_AnNinh.Controls
{
    public partial class panelKhuonMat : UserControl
    {
        public panelKhuonMat()
        {
            InitializeComponent(); 
        }

        public string FileAnhKM
        {
            set
            {
                if (AppState.configs.ipMayTinh != "127.0.0.1" && Configuration.IPMayChu != "127.0.0.1" && AppState.configs.ipMayTinh != Configuration.IPMayChu)
                {
                    AppState.configs.LoadAnh(value, pictureBoxFaceImage, Configuration.IPMayChu);
                }
                else
                {
                    AppState.configs.LoadAnh(value, pictureBoxFaceImage);
                }
            }
        }
    }
}
