using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Controls.Panels
{
    public partial class panelAnNinh : UserControl
    {
        private KetQuaObjectAI objectAN = null;
        public KetQuaObjectAI ObjectAN
        {
            get { return objectAN; }
            set
            {
                objectAN = value;

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n") + CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n") + CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHÓI CHÁY \n" : "FIRE SMOKE \n") + CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n") + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n") + CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "vung_cam_km")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VÙNG CẤM (KM) \n" : "PROHIBITED ZONE (KM) \n") + CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj.Substring(0, objectAN.PathImageAIObj.Length - 4) + "KM.jpg");
                }
                AppLog.Add(LogType.Info, LogModule.UI, "Ảnh đối tượng AI", data: new { path = objectAN.PathImageAIObj });

            }
        }
        // Camera và giờ mỗi thứ một dòng; tên camera dài thì rút gọn bằng "…" để không đẩy mất dòng giờ
        private string CameraAndTime()
        {
            string camera = objectAN.TenCam ?? "";
            int width = labelThongTin.ClientSize.Width - 4;
            if (TextRenderer.MeasureText(camera, labelThongTin.Font).Width > width)
            {
                while (camera.Length > 1 && TextRenderer.MeasureText(camera + "…", labelThongTin.Font).Width > width)
                    camera = camera.Substring(0, camera.Length - 1);
                camera += "…";
            }
            return camera + "\n" + objectAN.EventDateTime.ToString("HH:mm:ss");
        }

        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelAnNinh()
        {
            InitializeComponent();
            Lang.Apply(this);
        }
        private void panelAnNinh_Load(object sender, EventArgs e)
        {

        }

        /// <summary>Nếu được gán thì bấm vào thẻ mở form này thay cho ThongTinAnNinh (Báo cáo ảnh an ninh).</summary>
        public Action<KetQuaObjectAI> DetailOpener;

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                if (DetailOpener != null)
                {
                    DetailOpener(this.objectAN);
                    return;
                }
                // giống màn mở từ báo cáo; sự kiện không lưu bản ghi thì dùng màn gọn
                using (var detail = ThongTinChiTietCanhBao.ForLiveEvent(this.objectAN))
                {
                    if (detail != null) { detail.ShowDialog(); return; }
                }

                ThongTinAnNinh frm = new ThongTinAnNinh();
                frm.countLapLai = this.countLapLai;
                frm.ObjectAN = this.objectAN;

                frm.ShowDialog();
            }

        }


    }




















}
