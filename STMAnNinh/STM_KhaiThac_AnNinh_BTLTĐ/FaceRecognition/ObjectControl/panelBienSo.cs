using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace STM_KhaiThac_AnNinh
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
                if (objectBS.IsDoiChieuOK)
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", objectBS.BienSo + " \n" + objectBS.TenCam + " " + objectBS.EventDateTime.ToString("HH:mm:ss"));
                #endregion

                #region setAnh
                if (!MainForm.configs.localReport)
                {
                    MainForm.configs.LoadAnh(objectBS.PathImagePhuongTien, pictureBoxFaceImage);

                }
                else
                {
                    if (File.Exists(objectBS.PathImagePhuongTien))
                    {
                        pictureBoxFaceImage.WaitOnLoad = false;
                        pictureBoxFaceImage.LoadAsync(objectBS.PathImagePhuongTien);

                    }
                    else if (File.Exists(objectBS.PathImageAIObj))
                    {
                        pictureBoxFaceImage.WaitOnLoad = false;
                        pictureBoxFaceImage.LoadAsync(objectBS.PathImageAIObj);
                    }
                }

                //if (!MainForm.configs.DoesImageExistRemotely(objectBS.PathImagePhuongTien))
                //{
                //    //MessageBox.Show("Kiểm tra server public ảnh qua mạng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //}
                //else
                //{
                //    MainForm.configs.LoadAnh(objectBS.PathImagePhuongTien, pictureBoxFaceImage,true);
                //    //MainForm.configs.LoadAnh(objectBS.PathImageAIObj, pictureBoxFaceImage, true);
                //}

                #endregion
            }
        }

        //public string MaUID = Ulid.NewUlid().ToString();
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
            set { MainForm.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value); }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                ThongTinBienSo frm = new ThongTinBienSo();
                //frm.MaUID = this.MaUID;
                frm.countLapLai = this.countLapLai;
                frm.ObjectBS = this.objectBS;
                frm.ShowDialog();
            }
        }

        //private void hienThiChiTiet(object sender, EventArgs e)
        //{
        //    if (pictureBoxFaceImage.Image != null)
        //    {
        //        ThongTinBienSo frm = new ThongTinBienSo();
        //        frm.ObjectBS = objectBS;
        //        frm.ShowDialog();
        //    }
        //}
    }


}
