using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_KhaiThac_AnNinh.Forms.Records;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core;

namespace STM_KhaiThac_AnNinh.Controls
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
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectBS.BienSo + " \n" + objectBS.TenCam + " " + objectBS.EventDateTime.ToString("HH:mm:ss"));
                #endregion

                #region setAnh
                if (!AppState.configs.localReport)
                {
                    AppState.configs.LoadAnh(objectBS.PathImagePhuongTien, pictureBoxFaceImage);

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


                #endregion
            }
        }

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
            set { AppState.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value); }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                ThongTinBienSo frm = new ThongTinBienSo();
                frm.countLapLai = this.countLapLai;
                frm.ObjectBS = this.objectBS;
                frm.ShowDialog();
            }
        }

    }


}
