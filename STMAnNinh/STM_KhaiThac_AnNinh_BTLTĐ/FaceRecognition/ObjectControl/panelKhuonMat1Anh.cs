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

namespace STM_KhaiThac_AnNinh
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
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                }
                else
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));
                }

                Configuration.logger.Information("km " + objectKM.PathImageAIObj);
                MainForm.configs.LoadAnh(objectKM.PathImageAIObj, pictureBoxFaceImage);
                //if (File.Exists(objectKM.PathImageAIObj))
                //{
                //    pictureBoxFaceImage.Load(objectKM.PathImageAIObj);
                //}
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
                    MainForm.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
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
                MainForm.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value);
            }
        }
        public void setColor(Color color)
        {
            labelThongTin.BackColor = color;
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
