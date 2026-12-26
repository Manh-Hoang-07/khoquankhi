using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;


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
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                    UiHelper.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    UiHelper.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                else
                {
                    UiHelper.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                }

                if (!string.IsNullOrEmpty(objectKM.PathImageAIObj))
                {
                    ImageService.LoadAnh(objectKM.PathImageAIObj, pictureBoxFaceImage);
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
                UiHelper.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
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
