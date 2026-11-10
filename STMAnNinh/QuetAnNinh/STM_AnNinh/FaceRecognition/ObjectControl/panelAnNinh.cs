using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace STM_AnNinh
{
    public partial class panelAnNinh : UserControl
    {
        public event EventHandler XoaItem;
        private KetQuaObjectAI objectAN = null;
        public KetQuaObjectAI ObjectAN
        {
            get { return objectAN; }
            set
            {
                objectAN = value;
                if (File.Exists(objectAN.PathImageAIObj))
                {
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHÓI CHÁY\n" : "FIRE SMOKE\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    //MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", "KHẨU TRANG & KÍNH RÂM \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n") +  objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "roi_di")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    //MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "RỜI VỊ TRÍ\n" : "LEAVE POSITION\n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "RỜI VỊ TRÍ\n" : "LEAVE POSITION\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                }
                else if (objectAN.LoaiBaoCao == "danh_nhau")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", (StaticPool.language != "en-US" ? "ĐÁNH NHAU\n" : "FIGHT DETECTION\n") + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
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
                MainForm.configs.isKichHienThongTinBS = true;
                ThongTinAnNinh frm = new ThongTinAnNinh();
                frm.MaUID = this.MaUID;
                frm.countLapLai = this.countLapLai;
                frm.ObjectAN = this.objectAN;
                if (frm.ShowDialog() == DialogResult.OK && frm.IsRemove)
                {
                    if (XoaItem != null)
                    {
                        XoaItem(this, e);
                    }
                } 
            }
        }


    }

}
