using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_AnNinh.Models.KetQua;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.DuLieu;


namespace STM_AnNinh.Controls
{
    public partial class panelKhuonMat1Anh : UserControl
    {
        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set { 
                objectKM = value;
                if (objectKM.IsDoiChieuOK )
                {
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                else
                {
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                }

                if (File.Exists(objectKM.PathImageAIObj))
                {
                    DungChung.configs.LoadAnh(objectKM.PathImageAIObj, pictureBoxFaceImage);
                }
            }
        }
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public Bitmap FaceImage
        {
            set
            {
                DungChung.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
            }
        }

        public panelKhuonMat1Anh()
        {
            InitializeComponent();
            picGiaMao.Parent = pictureBoxFaceImage;
        }

        private void panelKhuonMat1Anh_Load(object sender, EventArgs e)
        {

        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                DungChung.configs.isKichHienThongTinBS = true;
                if (objectKM.IsDoiChieuOK)
                {
                    ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
                else
                {
                    ThongTinKhuonMatKhac frm = new ThongTinKhuonMatKhac();
                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;
               
                    frm.ShowDialog();
                }
            }
        }

    }
}
