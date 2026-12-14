using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Controls.Panels
{
    
    public partial class panelKhuonMat1Anh : UserControl
    {
        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;
                if (objectKM.IsDoiChieuOK)
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                else
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                }

                AppLog.Add(LogType.Info, LogModule.UI, "km", data: new { pathImageAIObj = objectKM.PathImageAIObj });
                ThumbnailLoader.Load(pictureBoxFaceImage, objectKM.PathImageAIObj);
            }
        }
        public string MaUID = "";//Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;
        public bool IsChon
        {
            get { return chkChon.Checked; }
            set { chkChon.Checked = value; }
        }
        public bool IsGiaMao
        {
            set
            {
                if (value)
                    AppState.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
            }
        }
        public bool HienLuaChon
        {
            set { chkChon.Visible = value; }
        }
        public Bitmap FaceImage
        {
            set
            {
                AppState.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
            }
        }
        public void setColor(Color color)
        {
            labelThongTin.BackColor = color;
        }
        public panelKhuonMat1Anh()
        {
            InitializeComponent();
            Lang.Apply(this);
            picGiaMao.Parent = pictureBoxFaceImage;
        }

        private void panelKhuonMat1Anh_Load(object sender, EventArgs e)
        {

        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                if (objectKM.IsDoiChieuOK)
                {
                    ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                    if(this.MaUID != "")
                        frm.MaUID = this.MaUID;
                    else if (this.objectKM.MaUID != "")
                        frm.MaUID = this.objectKM.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
                else
                {
                    ThongTinKhuonMatKhac2 frm = new ThongTinKhuonMatKhac2();
                    if (this.MaUID != "")
                        frm.MaUID = this.MaUID;
                    else if (this.objectKM.MaUID != "")
                        frm.MaUID = this.objectKM.MaUID;

                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
            }
        }

    }

}
