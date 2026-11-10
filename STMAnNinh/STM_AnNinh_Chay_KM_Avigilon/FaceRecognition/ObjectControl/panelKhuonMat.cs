using System;
using System.Drawing;
using System.Windows.Forms;

namespace STM_AnNinh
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
                    //MessageBox.Show("a");
                    MainForm.configs.LoadAnh(value, pictureBoxFaceImage, Configuration.IPMayChu);
                }
                else
                {
                    //MessageBox.Show("b");
                    MainForm.configs.LoadAnh(value, pictureBoxFaceImage);
                }
            }
        }
        
    }
}
