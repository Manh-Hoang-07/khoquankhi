using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Controls.Panels
{
    public partial class panelKhuonMat2Anh : UserControl

    {
        private bool isChoPhepKichDup = false;
        public bool IsChoPhepKichDup
        {
            get { return isChoPhepKichDup; }
            set { isChoPhepKichDup = value; }
        }

        public string MaUID = Ulid.NewUlid().ToString();
        public Int64 countLapLai = 0;
        public bool isDaLuuUIDLanDau = false;

        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set 
            { 
                objectKM = value;

                if (objectKM.Nhom.ToUpper().Contains("NHÂN VIÊN") || objectKM.Nhom.ToUpper().Contains("EMPLOYEE"))
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Black);
                }
                else if (objectKM.Nhom == "VIP")
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.FromArgb(230, 26, 35));
                }
                else
                {
                    AppState.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.FromArgb(170, 128, 0));
                }
                AppState.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                AppState.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));

                #region setAnh
                if (!string.IsNullOrEmpty(value.FileAnhTrungKhop))
                {
                    AppState.configs.LoadAnh(value.FileAnhTrungKhop + "KM.jpg", picDangKy);
                }

                if (!string.IsNullOrEmpty(value.PathImageAIObj))
                {
                    AppState.configs.LoadAnh(value.PathImageAIObj, pictureBoxFaceImage);
                }

                if (value.IsGiaMao)
                {
                    AppState.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
                }
                #endregion
            }
        }

        public panelKhuonMat2Anh()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => ObjectKM.IdEvent > -1 && pictureBoxFaceImage.Image != null);

            picGiaMao.Parent = pictureBoxFaceImage;
        }


        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (ObjectKM.IdEvent > -1 && pictureBoxFaceImage.Image != null)
            {
                AppState.configs.isKichHienThongTinBS = true;
                if (ObjectKM.IsDoiChieuOK)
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
