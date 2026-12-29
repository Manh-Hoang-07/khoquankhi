using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
using System.Security.AccessControl;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Controls.Panels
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
                HienChu();

                ImageService.ThayAnh(pictureBoxBSImage, NapAnhThuNho(objectBS));
            }
        }

        // Gán dữ liệu với ảnh đã nạp sẵn (NapAnhThuNho) để luồng giao diện không phải đọc và giải mã file
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anh)
        {
            objectBS = ketQua;
            HienChu();
            ImageService.ThayAnh(pictureBoxBSImage, anh);
        }

        // Gọi được trên luồng nền. Ảnh được thu nhỏ về cỡ thẻ để mỗi lần vẽ lại danh sách không phải co giãn ảnh lớn
        public static Bitmap NapAnhThuNho(KetQuaObjectAI ketQua)
        {
            try
            {
                // thử lần lượt: ảnh phương tiện, ảnh biển số, ảnh toàn cảnh
                foreach (string fileAnh in new[] { ketQua.PathImagePhuongTien, ketQua.PathImageAIObj, ketQua.PathImageToanCanhVeHinh })
                {
                    Bitmap nho = STM_AnNinh.Core.Reports.ReportImages.LoadThumbnail(fileAnh, 320, 240);
                    if (nho != null) return nho;
                }
                return null;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong NapAnhThuNho", ex);
                return null;
            }
        }

        private void HienChu()
        {
            if (objectBS.IsDoiChieuOK || !objectBS.IsDungDinhDangBS)
            {
                UiHelper.SetControlPropertyValue(labelTitle, "BackColor", Color.Red);
                UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                UiHelper.SetControlPropertyValue(labelTitle, "ForeColor", Color.White);
                UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
            }
            UiHelper.SetControlPropertyValue(labelTitle, "Text", objectBS.BienSo);
            UiHelper.SetControlPropertyValue(labelThongTin, "Text", CameraAndTime());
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

        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelBienSo()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => pictureBoxBSImage.Image != null);
        }
        private void panelBienSo_Load(object sender, EventArgs e)
        {

        }


        public Bitmap FaceImage
        {
            set { UiHelper.SetControlPropertyValue(pictureBoxBSImage, "Image", value); }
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
