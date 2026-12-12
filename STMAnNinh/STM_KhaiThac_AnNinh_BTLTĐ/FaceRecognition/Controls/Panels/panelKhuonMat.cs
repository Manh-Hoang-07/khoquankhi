using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Controls.Panels
{
    public partial class panelKhuonMat : UserControl
    {
        public panelKhuonMat()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        public Bitmap FaceImage
        {
            set
            {
                AppState.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
            }
        }
        public string ipMayXuLy = "";
        public string FileAnhKM
        {
            set
            {
                if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                {
                    string path = value;
                    string path2 = path.Substring(13);


                    path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                    pictureBoxFaceImage.LoadAsync(path2);
                }
                else
                    pictureBoxFaceImage.LoadAsync(value);
            }
        }
        private void kichDupChuot(object sender, EventArgs e)
        {
        }
    }
}
