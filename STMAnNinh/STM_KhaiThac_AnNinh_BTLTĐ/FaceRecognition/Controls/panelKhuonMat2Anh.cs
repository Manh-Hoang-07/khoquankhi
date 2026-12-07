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
using STM_KhaiThac_AnNinh.Forms.DuLieu;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core;

namespace STM_KhaiThac_AnNinh.Controls
{
    public partial class panelKhuonMat2Anh : UserControl

    {

        private bool isChoPhepKichDup = false;
        public bool IsChoPhepKichDup
        {
            get { return isChoPhepKichDup; }
            set { isChoPhepKichDup = value; }
        }

        public string MaUID = "";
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
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Black);
                }
                else if (objectKM.Nhom == "VIP")
                {
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.FromArgb(230, 26, 35));
                }
                else
                {
                    DungChung.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.FromArgb(170, 128, 0));
                }
                DungChung.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                DungChung.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));




                DungChung.configs.LoadAnh(value.FileAnhTrungKhop + "KM.jpg", picDangKy);
                DungChung.configs.LoadAnh(value.PathImageAIObj, pictureBoxFaceImage);

                if (value.IsGiaMao)
                {
                    DungChung.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);

                }
            }
        }

        public panelKhuonMat2Anh()
        {
            InitializeComponent();

            picGiaMao.Parent = pictureBoxFaceImage;
        }


        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (ObjectKM.IdEvent > -1 && pictureBoxFaceImage.Image != null)
            {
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
                    ThongTinKhuonMatKhac2 frm = new ThongTinKhuonMatKhac2();

                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
            }
        }
    }



































}
