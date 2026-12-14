using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Controls.Panels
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
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                UiHelper.SetControlPropertyValue(labelThongTin, "Text", objectBS.BienSo + " \n" + objectBS.TenCam + " " + objectBS.EventDateTime.ToString("HH:mm:ss"));
                #endregion

                #region setAnh
                if (!AppState.configs.localReport)
                {
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectBS.PathImagePhuongTien);

                }
                else
                {
                    if (File.Exists(objectBS.PathImagePhuongTien))
                    {
                        ThumbnailLoader.Load(pictureBoxFaceImage, objectBS.PathImagePhuongTien);

                    }
                    else if (File.Exists(objectBS.PathImageAIObj))
                    {
                        ThumbnailLoader.Load(pictureBoxFaceImage, objectBS.PathImageAIObj);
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
            Lang.Apply(this);
        }
        private void panelBienSo_Load(object sender, EventArgs e)
        {

        }


        public Bitmap FaceImage
        {
            set { UiHelper.SetControlPropertyValue(pictureBoxFaceImage, "Image", value); }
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
