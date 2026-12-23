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
                    UiHelper.SetControlPropertyValue(labelTitle, "BackColor", Color.Red);
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    UiHelper.SetControlPropertyValue(labelTitle, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                UiHelper.SetControlPropertyValue(labelTitle, "Text", objectBS.BienSo);
                UiHelper.SetControlPropertyValue(labelThongTin, "Text", CameraAndTime());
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

        // nhãn tắt UseMnemonic nên lúc đo cũng phải tính "&" như một chữ thường, nếu không tên có "&" bị tràn dòng
        private int TextWidth(string text)
        {
            return TextRenderer.MeasureText(text, labelThongTin.Font, Size.Empty, TextFormatFlags.NoPrefix).Width;
        }

        // Biển số chữ đậm; camera và giờ mỗi thứ một dòng, tên camera dài thì rút gọn bằng "…" để không đẩy mất dòng giờ
        private string CameraAndTime()
        {
            string camera = objectBS.TenCam ?? "";
            // nhãn cần thêm lề quanh chữ so với số đo, chừa một chiều cao chữ cho chắc (đúng cả khi Windows phóng chữ)
            int width = labelThongTin.ClientSize.Width - labelThongTin.Font.Height;
            if (TextWidth(camera) > width)
            {
                while (camera.Length > 1 && TextWidth(camera + "…") > width)
                    camera = camera.Substring(0, camera.Length - 1);
                camera += "…";
            }
            return camera + "\n" + objectBS.EventDateTime.ToString("HH:mm:ss");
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
