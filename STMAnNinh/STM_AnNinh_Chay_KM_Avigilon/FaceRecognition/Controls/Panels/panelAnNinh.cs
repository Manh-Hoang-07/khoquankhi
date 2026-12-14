using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Controls.Panels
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
                if (napSanAnh != null)
                {
                    ImageService.ThayAnh(pictureBoxFaceImage, napSanAnh);
                }
                else if (!string.IsNullOrEmpty(objectAN.PathImageAIObj))
                {
                    ImageService.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "vu_khi")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Crimson);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VŨ KHÍ\n" : "WEAPON\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHÓI CHÁY\n" : "FIRE SMOKE\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n") +  objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "RỜI VỊ TRÍ\n" : "LEAVE POSITION\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
            }
        }
        public string MaUID = Ulid.NewUlid().ToString();

        Bitmap napSanAnh;

        /// <summary>Gán dữ liệu với ảnh đã đọc sẵn trên luồng nền (ImageService.DocAnhThuNho). Chỉ gọi trên luồng giao diện.</summary>
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anh)
        {
            napSanAnh = anh;
            try { ObjectAN = ketQua; }
            finally { napSanAnh = null; }
        }
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelAnNinh()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => pictureBoxFaceImage.Image != null);
        }
        private void panelAnNinh_Load(object sender, EventArgs e)
        {
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                AppState.configs.isKichHienThongTinBS = true;
                ThongTinAnNinh frm = new ThongTinAnNinh();
                frm.MaUID = this.MaUID;
                frm.countLapLai = this.countLapLai;
                frm.ObjectAN = this.objectAN;
                frm.ShowDialog();
            }
        }
    }
}
