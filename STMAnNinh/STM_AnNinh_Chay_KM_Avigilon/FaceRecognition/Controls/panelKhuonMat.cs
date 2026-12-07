using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;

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
                if (MainForm.configs.ipMayTinh != "127.0.0.1" && Configuration.IPMayChu != "127.0.0.1" && MainForm.configs.ipMayTinh != Configuration.IPMayChu)
                {
                    MainForm.configs.LoadAnh(value, pictureBoxFaceImage, Configuration.IPMayChu);
                }
                else
                {
                    MainForm.configs.LoadAnh(value, pictureBoxFaceImage);
                }
            }
        }
    }
}
