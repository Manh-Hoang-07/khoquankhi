using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;


namespace STM_AnNinh.Controls.Panels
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
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                else
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                }

                if (!string.IsNullOrEmpty(objectKM.PathImageAIObj))
                {
                    AppState.configs.LoadAnh(objectKM.PathImageAIObj, pictureBoxFaceImage);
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
                AppState.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
            }
        }

        public panelKhuonMat1Anh()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => pictureBoxFaceImage.Image != null);
            picGiaMao.Parent = pictureBoxFaceImage;
        }

        private void panelKhuonMat1Anh_Load(object sender, EventArgs e)
        {

        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                AppState.configs.isKichHienThongTinBS = true;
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
