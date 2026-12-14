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
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "KHÓI CHÁY \n" : "FIRE SMOKE \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n" + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj);
                }
                else if (objectAN.LoaiBaoCao == "vung_cam_km")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "VÙNG CẤM (KM) \n" : "FALL \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    ThumbnailLoader.Load(pictureBoxFaceImage, objectAN.PathImageAIObj.Substring(0, objectAN.PathImageAIObj.Length - 4) + "KM.jpg");
                }
                AppLog.Add(LogType.Info, LogModule.UI, "Ảnh đối tượng AI", data: new { path = objectAN.PathImageAIObj });

            }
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
