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
using STM_KhaiThac_AnNinh.Core.Ui;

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
                UiHelper.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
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
                    string path2 = STM_KhaiThac_AnNinh.Core.Imaging.ImageService.RelativeImagePath(path);


                    path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                    pictureBoxFaceImage.ErrorImage = pictureBoxFaceImage.InitialImage = null;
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
