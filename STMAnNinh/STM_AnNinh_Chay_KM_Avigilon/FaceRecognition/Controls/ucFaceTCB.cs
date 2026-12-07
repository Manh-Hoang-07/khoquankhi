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
using STM_AnNinh.Models.KetQua;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.DuLieu;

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

                DungChung.configs.SetControlPropertyValue(lblHoTen, "Text", objectKM.TenDoiTuong);
                string chucVu = objectKM.ChucVu;
                if (string.IsNullOrEmpty(chucVu))
                {
                    chucVu = "---------";
                }
                DungChung.configs.SetControlPropertyValue(lblChucVu, "Text", chucVu);
                string phongBan = objectKM.PhongBan + "";
                if (string.IsNullOrEmpty(phongBan))
                {
                    phongBan = "---------";
                }
                DungChung.configs.SetControlPropertyValue(lblPhongBan, "Text", phongBan);
                string namSinh = objectKM.NamSinh + "";
                if (string.IsNullOrEmpty(namSinh))
                {
                    namSinh = "---------";
                }
                DungChung.configs.SetControlPropertyValue(lblNamSinh, "Text", namSinh);
                DungChung.configs.SetControlPropertyValue(lblNhom, "Text", objectKM.Nhom + "");
                string diaChi = objectKM.DiaChi + "";
                if (string.IsNullOrEmpty(diaChi))
                {
                    diaChi = "---------";
                }
                DungChung.configs.SetControlPropertyValue(lblDiaChi, "Text", diaChi);
                string ghiChu = objectKM.GhiChu + "";
                if (string.IsNullOrEmpty(ghiChu))
                {
                    ghiChu = "---------";
                }
                DungChung.configs.SetControlPropertyValue(lblGhiChu, "Text", ghiChu);
                DungChung.configs.SetControlPropertyValue(lblDatetime, "Text",  objectKM.EventDateTime.ToString("HH:mm:ss dd/MM/yyyy"));

                if (objectKM.Nhom.ToUpper().Contains("NHÂN VIÊN") || objectKM.Nhom.ToUpper().Contains("EMPLOYEE"))
                {
                    DungChung.configs.SetControlPropertyValue(lblNhom, "BackColor", Color.Black);
                }
                else if (objectKM.Nhom.ToUpper().Contains("VIP"))
                {
                    DungChung.configs.SetControlPropertyValue(lblNhom, "BackColor", Color.FromArgb(230, 26, 35));
                }
                else
                {
                    DungChung.configs.SetControlPropertyValue(lblNhom, "BackColor", Color.FromArgb(170, 128, 0));
                }
                #region setAnh
                if (File.Exists(value.FileAnhTrungKhop))
                {
                    DungChung.configs.LoadAnh(value.FileAnhTrungKhop + "KM.jpg", picAnhDK);
                }

                if (File.Exists(value.PathImageAIObj))
                {
                    DungChung.configs.LoadAnh(value.PathImageAIObj, picAnhHienTai);
                }
                #endregion
            }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (ObjectKM.IdEvent > -1 && picAnhHienTai.Image != null)
            {
                DungChung.configs.isKichHienThongTinBS = true;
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
