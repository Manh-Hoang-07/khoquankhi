using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmRole : Form
    {
        public frmRole()
        {
            InitializeComponent();
            // Xem là điều kiện của Thêm/Sửa/Xóa
            Configuration.LinkViewCheckbox(chkQuanLyNhanVienXem, chkQuanLyNhanVienThem, chkQuanLyNhanVienSua, chkQuanLyNhanVienXoa);
            Configuration.LinkViewCheckbox(chkBaoCaoSuKienXem, chkBaoCaoSuKienSua, chkBaoCaoSuKienXoa);
            Configuration.LinkViewCheckbox(chkBaoCaoAnhThumbnailXem, chkBaoCaoAnhThumbnailSua, chkBaoCaoAnhThumbnailXoa);
            Configuration.LinkViewCheckbox(chkBaoCaoDoiChieuXem, chkBaoCaoDoiChieuSua, chkBaoCaoDoiChieuXoa);
        }

        private Role role = new Role();
        public Role Role
        {
            get { return role; }
            set { role = value; }
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            txtRoleName.Text = role.RoleName;
            txtDescription.Text = role.GhiChu;

            chkQuanLyNguoiDung.Checked = role.QuanLyNguoiDung;
            chkCauHinhHeThong.Checked = role.CauHinhHeThong;
            chkBaoCaoLOG.Checked = role.BaoCaoLog;
            //chkBaoCaoThongKe.Checked = role.BaoCaoThongKe;
            chkBaoCaoWeb.Checked = role.BaoCaoWeb;
            //quản lý nhân viên
            chkQuanLyNhanVienXem.Checked = role.QuanLyNhanVien.Contains("Xem=True");
            chkQuanLyNhanVienThem.Checked = role.QuanLyNhanVien.Contains("Them=True");
            chkQuanLyNhanVienSua.Checked = role.QuanLyNhanVien.Contains("Sua=True");
            chkQuanLyNhanVienXoa.Checked = role.QuanLyNhanVien.Contains("Xoa=True");
            
            //báo cáo sự kiện
            chkBaoCaoSuKienXem.Checked = role.BCSuKien.Contains("Xem=True");
            chkBaoCaoSuKienSua.Checked = role.BCSuKien.Contains("Sua=True");
            chkBaoCaoSuKienXoa.Checked = role.BCSuKien.Contains("Xoa=True");
            //báo cáo thẻ master
            chkBaoCaoAnhThumbnailXem.Checked = role.BCAnhThumbnail.Contains("Xem=True");
            chkBaoCaoAnhThumbnailSua.Checked = role.BCAnhThumbnail.Contains("Sua=True");
            chkBaoCaoAnhThumbnailXoa.Checked = role.BCAnhThumbnail.Contains("Xoa=True");
            //báo cáo doi chieu
            chkBaoCaoDoiChieuXem.Checked = role.BCDoiChieu.Contains("Xem=True");
            chkBaoCaoDoiChieuSua.Checked = role.BCDoiChieu.Contains("Sua=True");
            chkBaoCaoDoiChieuXoa.Checked = role.BCDoiChieu.Contains("Xoa=True");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtRoleName.Text != role.RoleName)
            {
                if (MainForm.configs.roles.GetRoleByName(txtRoleName.Text) != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại Vai trò này. Hãy nhập tên khác." : "This Role already exists. Please enter another name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            role.RoleName = txtRoleName.Text;
            role.GhiChu = txtDescription.Text;
            role.QuanLyNguoiDung = chkQuanLyNguoiDung.Checked;
            role.CauHinhHeThong = chkCauHinhHeThong.Checked;
            role.BaoCaoLog = chkBaoCaoLOG.Checked;
            //role.BaoCaoThongKe = chkBaoCaoThongKe.Checked;
            role.BaoCaoWeb = chkBaoCaoWeb.Checked;            
            role.QuanLyNhanVien = "Xem=" + chkQuanLyNhanVienXem.Checked.ToString() + ";Them=" + chkQuanLyNhanVienThem.Checked.ToString() + ";Sua=" + chkQuanLyNhanVienSua.Checked.ToString() + ";Xoa=" + chkQuanLyNhanVienXoa.Checked.ToString();
            
            role.BCSuKien = "Xem=" + chkBaoCaoSuKienXem.Checked.ToString() + ";Sua=" + chkBaoCaoSuKienSua.Checked.ToString() + ";Xoa=" + chkBaoCaoSuKienXoa.Checked.ToString();
            role.BCAnhThumbnail = "Xem=" + chkBaoCaoAnhThumbnailXem.Checked.ToString() + ";Sua=" + chkBaoCaoAnhThumbnailSua.Checked.ToString() + ";Xoa=" + chkBaoCaoAnhThumbnailXoa.Checked.ToString();
            role.BCDoiChieu = "Xem=" + chkBaoCaoDoiChieuXem.Checked.ToString() + ";Sua=" + chkBaoCaoDoiChieuSua.Checked.ToString() + ";Xoa=" + chkBaoCaoDoiChieuXoa.Checked.ToString();


            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtRoleName.Text != "")
                btnOK.Enabled = true;
            else
                btnOK.Enabled = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}