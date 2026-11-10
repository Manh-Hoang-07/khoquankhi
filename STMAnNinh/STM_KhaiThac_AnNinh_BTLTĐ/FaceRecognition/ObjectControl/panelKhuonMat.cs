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

namespace STM_KhaiThac_AnNinh
{
    public partial class panelKhuonMat : UserControl
    {
        public panelKhuonMat()
        {
            InitializeComponent(); 
        }

        public Bitmap FaceImage
        {
            //get
            //{
            //    if (pictureBoxFaceImage.Image != null)
            //        return (Bitmap)pictureBoxFaceImage.Image;
            //    return null;
            //}
            set
            {
                MainForm.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
            }
        }
        public string ipMayXuLy = "";
        public string FileAnhKM
        {
            //get
            //{
            //    if (pictureBoxFaceImage.Image != null)
            //        return (Bitmap)pictureBoxFaceImage.Image;
            //    return null;
            //}
            set
            {
                if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                {
                    string path = value;
                    string path2 = path.Substring(13);
                    //string path2 = path.Substring(15);

                    //if (char.IsDigit(path1[0]))
                    //    path2 = path1;

                    //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    path2 = "http://" + ipMayXuLy + ":85/" + path2;
                    pictureBoxFaceImage.LoadAsync(path2);
                }
                else
                    pictureBoxFaceImage.LoadAsync(value);
            }
        }
        private void kichDupChuot(object sender, EventArgs e)
        {
            //if (IDEvent > -1 && pictureBoxFaceImage.Image != null)
            //{
            //    if (isDoiChieuOK)
            //    {
            //        ThongTinDoiTuongGiong frm = new ThongTinDoiTuongGiong();
            //        frm.IDEvent = IDEvent;
            //        frm.dtEvent = faceDateTime;
            //        frm.ShowDialog();
            //    }
            //    else
            //    {
            //        ThongTinDoiTuongKhac frm = new ThongTinDoiTuongKhac();
            //        frm.IDEvent = IDEvent;
            //        frm.dtEvent = faceDateTime;
            //        frm.ShowDialog();
            //    }
            //}
        }
    }
}
