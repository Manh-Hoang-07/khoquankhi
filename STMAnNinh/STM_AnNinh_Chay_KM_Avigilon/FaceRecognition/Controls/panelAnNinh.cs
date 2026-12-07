using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_AnNinh.Core;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Records;

namespace STM_AnNinh.Controls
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
                if (File.Exists(objectAN.PathImageAIObj))
                {
                    AppState.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHÓI CHÁY\n" : "FIRE SMOKE\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n") +  objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "RỜI VỊ TRÍ\n" : "LEAVE POSITION\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
            }
        }
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelAnNinh()
        {
            InitializeComponent();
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
