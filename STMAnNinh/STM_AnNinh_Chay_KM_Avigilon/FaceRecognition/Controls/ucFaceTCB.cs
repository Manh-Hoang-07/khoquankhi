using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Forms.DuLieu;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.KetQua;

namespace STM_AnNinh.Controls
{
    public partial class ucFaceTCB : UserControl
    {
        public ucFaceTCB()
        {
            InitializeComponent();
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

                MainForm.configs.SetControlPropertyValue(lblHoTen, "Text", objectKM.TenDoiTuong);
                string chucVu = objectKM.ChucVu;
                if (string.IsNullOrEmpty(chucVu))
                {
                    chucVu = "---------";
                }
                MainForm.configs.SetControlPropertyValue(lblChucVu, "Text", chucVu);
                string phongBan = objectKM.PhongBan + "";
                if (string.IsNullOrEmpty(phongBan))
                {
                    phongBan = "---------";
                }
                MainForm.configs.SetControlPropertyValue(lblPhongBan, "Text", phongBan);
                string namSinh = objectKM.NamSinh + "";
                if (string.IsNullOrEmpty(namSinh))
                {
                    namSinh = "---------";
                }
                MainForm.configs.SetControlPropertyValue(lblNamSinh, "Text", namSinh);
                MainForm.configs.SetControlPropertyValue(lblNhom, "Text", objectKM.Nhom + "");
                string diaChi = objectKM.DiaChi + "";
                if (string.IsNullOrEmpty(diaChi))
                {
                    diaChi = "---------";
                }
                MainForm.configs.SetControlPropertyValue(lblDiaChi, "Text", diaChi);
                string ghiChu = objectKM.GhiChu + "";
                if (string.IsNullOrEmpty(ghiChu))
                {
                    ghiChu = "---------";
                }
                MainForm.configs.SetControlPropertyValue(lblGhiChu, "Text", ghiChu);
                MainForm.configs.SetControlPropertyValue(lblDatetime, "Text",  objectKM.EventDateTime.ToString("HH:mm:ss dd/MM/yyyy"));

                if (objectKM.Nhom.ToUpper().Contains("NHÂN VIÊN") || objectKM.Nhom.ToUpper().Contains("EMPLOYEE"))
                {
                    MainForm.configs.SetControlPropertyValue(lblNhom, "BackColor", Color.Black);
                }
                else if (objectKM.Nhom.ToUpper().Contains("VIP"))
                {
                    MainForm.configs.SetControlPropertyValue(lblNhom, "BackColor", Color.FromArgb(230, 26, 35));
                }
                else
                {
                    MainForm.configs.SetControlPropertyValue(lblNhom, "BackColor", Color.FromArgb(170, 128, 0));
                }
                #region setAnh
                if (File.Exists(value.FileAnhTrungKhop))
                {
                    MainForm.configs.LoadAnh(value.FileAnhTrungKhop + "KM.jpg", picAnhDK);
                }

                if (File.Exists(value.PathImageAIObj))
                {
                    MainForm.configs.LoadAnh(value.PathImageAIObj, picAnhHienTai);
                }
                #endregion
            }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (ObjectKM.IdEvent > -1 && picAnhHienTai.Image != null)
            {
                MainForm.configs.isKichHienThongTinBS = true;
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
