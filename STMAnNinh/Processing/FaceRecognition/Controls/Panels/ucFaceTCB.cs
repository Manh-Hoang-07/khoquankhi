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
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Forms.Records.Details;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Ui;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Controls.Panels
{
    public partial class ucFaceTCB : UserControl
    {
        public ucFaceTCB()
        {
            InitializeComponent();
            ClickableCursor.Attach(this, () => ObjectKM.IdEvent > -1 && picAnhHienTai.Image != null);
        }
        public string MaUID = Ulid.NewUlid().ToString();

        Bitmap napSanHienTai, napSanDK;

        /// <summary>Gán dữ liệu với ảnh đã đọc sẵn trên luồng nền (ImageService.DocAnhThuNho): luồng giao diện không đọc file.
        /// Thẻ giữ ảnh (tự giải phóng khi thay ảnh / gỡ thẻ). Chỉ gọi trên luồng giao diện.</summary>
        public void GanDuLieu(KetQuaObjectAI ketQua, Bitmap anhHienTai, Bitmap anhDangKy)
        {
            napSanHienTai = anhHienTai;
            napSanDK = anhDangKy;
            try { ObjectKM = ketQua; }
            finally { napSanHienTai = null; napSanDK = null; }
        }
        public Int64 countLapLai = 0;
        public bool isDaLuuUIDLanDau = false;
        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;

                UiHelper.SetControlPropertyValue(lblHoTen, "Text", objectKM.TenDoiTuong);
                string chucVu = objectKM.ChucVu;
                if (string.IsNullOrEmpty(chucVu))
                {
                    chucVu = "---------";
                }
                UiHelper.SetControlPropertyValue(lblChucVu, "Text", chucVu);
                string phongBan = objectKM.PhongBan + "";
                if (string.IsNullOrEmpty(phongBan))
                {
                    phongBan = "---------";
                }
                UiHelper.SetControlPropertyValue(lblPhongBan, "Text", phongBan);
                string namSinh = objectKM.NamSinh + "";
                if (string.IsNullOrEmpty(namSinh))
                {
                    namSinh = "---------";
                }
                UiHelper.SetControlPropertyValue(lblNamSinh, "Text", namSinh);
                UiHelper.SetControlPropertyValue(lblNhom, "Text", objectKM.Nhom + "");
                string diaChi = objectKM.DiaChi + "";
                if (string.IsNullOrEmpty(diaChi))
                {
                    diaChi = "---------";
                }
                UiHelper.SetControlPropertyValue(lblDiaChi, "Text", diaChi);
                string ghiChu = objectKM.GhiChu + "";
                if (string.IsNullOrEmpty(ghiChu))
                {
                    ghiChu = "---------";
                }
                UiHelper.SetControlPropertyValue(lblGhiChu, "Text", ghiChu);
                UiHelper.SetControlPropertyValue(lblDatetime, "Text",  objectKM.EventDateTime.ToString("HH:mm:ss dd/MM/yyyy"));

                if (objectKM.Nhom.ToUpper().Contains("NHÂN VIÊN") || objectKM.Nhom.ToUpper().Contains("EMPLOYEE"))
                {
                    UiHelper.SetControlPropertyValue(lblNhom, "BackColor", Color.Black);
                }
                else if (objectKM.Nhom.ToUpper().Contains("VIP"))
                {
                    UiHelper.SetControlPropertyValue(lblNhom, "BackColor", Color.FromArgb(230, 26, 35));
                }
                else
                {
                    UiHelper.SetControlPropertyValue(lblNhom, "BackColor", Color.FromArgb(170, 128, 0));
                }
                #region setAnh
                if (napSanDK != null)
                {
                    ImageService.ThayAnh(picAnhDK, napSanDK);
                }
                else if (!string.IsNullOrEmpty(value.FileAnhTrungKhop))
                {
                    ImageService.LoadAnh(value.FileAnhTrungKhop + "KM.jpg", picAnhDK);
                }

                if (napSanHienTai != null)
                {
                    ImageService.ThayAnh(picAnhHienTai, napSanHienTai);
                }
                else if (!string.IsNullOrEmpty(value.PathImageAIObj))
                {
                    ImageService.LoadAnh(value.PathImageAIObj, picAnhHienTai);
                }
                #endregion
            }
        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (ObjectKM.IdEvent > -1 && picAnhHienTai.Image != null)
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
