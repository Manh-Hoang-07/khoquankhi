using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.DuLieu;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.AI;

namespace STM_KhaiThac_AnNinh.Controls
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
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "KHÓI CHÁY \n" : "FIRE SMOKE \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n" + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "vung_cam_km")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "VÙNG CẤM (KM) \n" : "FALL \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj.Substring(0, objectAN.PathImageAIObj.Length - 4) + "KM.jpg", pictureBoxFaceImage);
                }
                Configuration.logger.Information(objectAN.PathImageAIObj);

            }
        }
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
                ThongTinAnNinh frm = new ThongTinAnNinh();
                frm.countLapLai = this.countLapLai;
                frm.ObjectAN = this.objectAN;

                frm.ShowDialog();
            }

        }


    }




















}
