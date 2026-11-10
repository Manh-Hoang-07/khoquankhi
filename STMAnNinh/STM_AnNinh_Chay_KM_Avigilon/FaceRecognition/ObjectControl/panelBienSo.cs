using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Security.AccessControl;

namespace STM_AnNinh
{
    public partial class panelBienSo : UserControl
    {
        private KetQuaObjectAI objectBS = null;
        public KetQuaObjectAI ObjectBS
        {
            get { return objectBS; }
            set
            {
                objectBS = value;

                #region setText&Color
                if (objectBS.IsDoiChieuOK || !objectBS.IsDungDinhDangBS) 
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", objectBS.BienSo + " \n" + objectBS.TenCam + " " + objectBS.EventDateTime.ToString("HH:mm:ss"));
                #endregion

                #region setAnh
                if (File.Exists(objectBS.PathImagePhuongTien))
                {
                    MainForm.configs.LoadAnh(objectBS.PathImagePhuongTien, pictureBoxBSImage);
                }
                else if(File.Exists(objectBS.PathImageAIObj))
                {
                    MainForm.configs.LoadAnh(objectBS.PathImageAIObj, pictureBoxBSImage);
                }
                else if (File.Exists(objectBS.PathImageToanCanhVeHinh))
                {
                     MainForm.configs.LoadAnh(objectBS.PathImageToanCanhVeHinh, pictureBoxBSImage);
                }
                #endregion
            }
        }

        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelBienSo()
        {
            InitializeComponent();
        }
        private void panelBienSo_Load(object sender, EventArgs e)
        {

        }


        public Bitmap FaceImage
        {
            set { MainForm.configs.SetControlPropertyValue(pictureBoxBSImage, "Image", value); }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxBSImage.Image != null)
            {
                ThongTinBienSo frm = new ThongTinBienSo();
                frm.MaUID = this.MaUID;
                frm.countLapLai = this.countLapLai;
                frm.ObjectBS = this.objectBS;
                frm.ShowDialog();
            }
        }


    }
}
