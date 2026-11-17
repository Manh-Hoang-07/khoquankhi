using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh
{
    public partial class frmNhomUser : Form
    {
        public frmNhomUser()
        {
            InitializeComponent();
            // Xem là điều kiện của Thêm/Sửa/Xóa
            Configuration.LinkViewCheckbox(chkQuanLyNhanVienXem, chkQuanLyNhanVienThem, chkQuanLyNhanVienSua, chkQuanLyNhanVienXoa);
            Configuration.LinkViewCheckbox(chkBaoCaoSuKienXem, chkBaoCaoSuKienSua, chkBaoCaoSuKienXoa);
            Configuration.LinkViewCheckbox(chkBaoCaoAnhThumbnailXem, chkBaoCaoAnhThumbnailSua, chkBaoCaoAnhThumbnailXoa);
            Configuration.LinkViewCheckbox(chkBaoCaoDoiChieuXem, chkBaoCaoDoiChieuSua, chkBaoCaoDoiChieuXoa);

 
        }

        private NhomUser nhomUser = new NhomUser();
        public NhomUser NhomUser
        {
            get { return nhomUser; }
            set { nhomUser = value; }
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            txtTenNhom.Text = nhomUser.TenNhom;
            txtDescription.Text = nhomUser.GhiChu;

            chkQuanLyNguoiDung.Checked = nhomUser.QuanLyNguoiDung;
            chkCauHinhHeThong.Checked = nhomUser.CauHinhHeThong;
            chkBaoCaoLOG.Checked = nhomUser.BaoCaoLog;
            //chkBaoCaoThongKe.Checked = nhomUser.BaoCaoThongKe;
            chkBaoCaoWeb.Checked = nhomUser.BaoCaoWeb;
            //quản lý nhân viên
            chkQuanLyNhanVienXem.Checked = nhomUser.QuanLyNhanVien.Contains("Xem=True");
            chkQuanLyNhanVienThem.Checked = nhomUser.QuanLyNhanVien.Contains("Them=True");
            chkQuanLyNhanVienSua.Checked = nhomUser.QuanLyNhanVien.Contains("Sua=True");
            chkQuanLyNhanVienXoa.Checked = nhomUser.QuanLyNhanVien.Contains("Xoa=True");

            //báo cáo sự kiện
            chkBaoCaoSuKienXem.Checked = nhomUser.BCSuKien.Contains("Xem=True");
            chkBaoCaoSuKienSua.Checked = nhomUser.BCSuKien.Contains("Sua=True");
            chkBaoCaoSuKienXoa.Checked = nhomUser.BCSuKien.Contains("Xoa=True");
            //báo cáo thẻ master
            chkBaoCaoAnhThumbnailXem.Checked = nhomUser.BCAnhThumbnail.Contains("Xem=True");
            chkBaoCaoAnhThumbnailSua.Checked = nhomUser.BCAnhThumbnail.Contains("Sua=True");
            chkBaoCaoAnhThumbnailXoa.Checked = nhomUser.BCAnhThumbnail.Contains("Xoa=True");
            //báo cáo doi chieu
            chkBaoCaoDoiChieuXem.Checked = nhomUser.BCDoiChieu.Contains("Xem=True");
            chkBaoCaoDoiChieuSua.Checked = nhomUser.BCDoiChieu.Contains("Sua=True");
            chkBaoCaoDoiChieuXoa.Checked = nhomUser.BCDoiChieu.Contains("Xoa=True");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtTenNhom.Text != nhomUser.TenNhom)
            {
                if (MainForm.configs.nhomUsers.GetNhomUserByName(txtTenNhom.Text) != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại Vai trò này. Hãy nhập tên khác." : "This Role already exists. Please enter another name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            nhomUser.TenNhom = txtTenNhom.Text;
            nhomUser.GhiChu = txtDescription.Text;
            nhomUser.QuanLyNguoiDung = chkQuanLyNguoiDung.Checked;
            nhomUser.CauHinhHeThong = chkCauHinhHeThong.Checked;
            nhomUser.BaoCaoLog = chkBaoCaoLOG.Checked;
            //nhomUser.BaoCaoThongKe = chkBaoCaoThongKe.Checked;
            nhomUser.BaoCaoWeb = chkBaoCaoWeb.Checked;
            nhomUser.QuanLyNhanVien = "Xem=" + chkQuanLyNhanVienXem.Checked.ToString() + ";Them=" + chkQuanLyNhanVienThem.Checked.ToString() + ";Sua=" + chkQuanLyNhanVienSua.Checked.ToString() + ";Xoa=" + chkQuanLyNhanVienXoa.Checked.ToString();

            nhomUser.BCSuKien = "Xem=" + chkBaoCaoSuKienXem.Checked.ToString() + ";Sua=" + chkBaoCaoSuKienSua.Checked.ToString() + ";Xoa=" + chkBaoCaoSuKienXoa.Checked.ToString();
            nhomUser.BCAnhThumbnail = "Xem=" + chkBaoCaoAnhThumbnailXem.Checked.ToString() + ";Sua=" + chkBaoCaoAnhThumbnailSua.Checked.ToString() + ";Xoa=" + chkBaoCaoAnhThumbnailXoa.Checked.ToString();
            nhomUser.BCDoiChieu = "Xem=" + chkBaoCaoDoiChieuXem.Checked.ToString() + ";Sua=" + chkBaoCaoDoiChieuSua.Checked.ToString() + ";Xoa=" + chkBaoCaoDoiChieuXoa.Checked.ToString();


            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtTenNhom.Text != "")
                btnOK.Enabled = true;
            else
                btnOK.Enabled = false;
        }

    }
}