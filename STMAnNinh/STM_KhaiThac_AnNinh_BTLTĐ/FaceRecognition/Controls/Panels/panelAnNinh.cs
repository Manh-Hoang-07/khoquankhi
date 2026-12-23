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
                    ShowCaption(Color.DarkOrange, "VÙNG CẤM", "PROHIBITED ZONE", CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    ShowCaption(Color.Purple, "ĐÁM ĐÔNG", "CROWD", CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    ShowCaption(Color.DarkRed, "KHÓI CHÁY", "FIRE SMOKE", CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    ShowCaption(Color.Purple, "KHẨU TRANG & KÍNH RÂM", "MASKS & SUNGLASSES", objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    ShowCaption(Color.DarkOrange, "NGƯỜI NẰM", "FALL", CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "vung_cam_km")
                {
                    ShowCaption(Color.DarkOrange, "VÙNG CẤM (KM)", "PROHIBITED ZONE (KM)", CameraAndTime());
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj.Substring(0, objectAN.PathImageAIObj.Length - 4) + "KM.jpg");
                }
                AppLog.Add(LogType.Info, LogModule.UI, "Ảnh đối tượng AI", data: new { path = objectAN.PathImageAIObj });

            }
        }
        // Loại cảnh báo chữ đậm, camera và giờ bên dưới; hai nhãn tự cao theo chữ, ảnh lấy phần còn lại
        private void ShowCaption(Color color, string titleVi, string titleEn, string info)
        {
            foreach (Label label in new[] { labelTitle, labelThongTin })
            {
                UiHelper.SetControlPropertyValue(label, "BackColor", color);
                UiHelper.SetControlPropertyValue(label, "ForeColor", Color.White);
            }
            UiHelper.SetControlPropertyValue(labelTitle, "Text", StaticPool.language != "en-US" ? titleVi : titleEn);
            UiHelper.SetControlPropertyValue(labelThongTin, "Text", info);
        }

        // nhãn tắt UseMnemonic nên lúc đo cũng phải tính "&" như một chữ thường, nếu không tên có "&" bị tràn dòng
        private int TextWidth(string text)
        {
            return TextRenderer.MeasureText(text, labelThongTin.Font, Size.Empty, TextFormatFlags.NoPrefix).Width;
        }

        // Camera và giờ mỗi thứ một dòng; tên camera dài thì rút gọn bằng "…" để không đẩy mất dòng giờ
        private string CameraAndTime()
        {
            string camera = objectAN.TenCam ?? "";
            // nhãn cần thêm lề quanh chữ so với số đo, chừa một chiều cao chữ cho chắc (đúng cả khi Windows phóng chữ)
            int width = labelThongTin.ClientSize.Width - labelThongTin.Font.Height;
            if (TextWidth(camera) > width)
            {
                while (camera.Length > 1 && TextWidth(camera + "…") > width)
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
