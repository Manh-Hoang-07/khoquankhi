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
                if (DungChung.configs.ipMayTinh != "127.0.0.1" && Configuration.IPMayChu != "127.0.0.1" && DungChung.configs.ipMayTinh != Configuration.IPMayChu)
                {
                    DungChung.configs.LoadAnh(value, pictureBoxFaceImage, Configuration.IPMayChu);
                }
                else
                {
                    DungChung.configs.LoadAnh(value, pictureBoxFaceImage);
                }
            }
        }
    }
}
