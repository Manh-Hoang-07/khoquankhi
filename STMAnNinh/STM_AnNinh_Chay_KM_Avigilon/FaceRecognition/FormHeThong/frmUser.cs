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
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
            // Quyền đi theo vai trò: chỉ hiển thị, không cho chỉnh riêng từng người dùng (muốn đổi quyền thì sửa Vai trò)
            ToolTip tipQuyen = new ToolTip();
            foreach (CheckBox c in new CheckBox[] { chkQuanLyNguoiDung, chkCauHinhHeThong, chkBaoCaoLOG, chkBaoCaoWeb,
                chkQuanLyNhanVienXem, chkQuanLyNhanVienThem, chkQuanLyNhanVienSua, chkQuanLyNhanVienXoa,
                chkBaoCaoSuKienXem, chkBaoCaoSuKienSua, chkBaoCaoSuKienXoa,
                chkBaoCaoAnhThumbnailXem, chkBaoCaoAnhThumbnailSua, chkBaoCaoAnhThumbnailXoa,
                chkBaoCaoDoiChieuXem, chkBaoCaoDoiChieuSua, chkBaoCaoDoiChieuXoa })
            {
                c.AutoCheck = false;
                tipQuyen.SetToolTip(c, "Quyền được quy định theo Vai trò, không chỉnh riêng cho từng người dùng. Muốn đổi quyền, hãy sửa Vai trò.");
            }
        }
        private User user = new User();
        public User User
        {
            get { return user; }
            set { user = value; }
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            try
            {
                MainForm.configs.DisplayNhomUsers(cbxTenNhom);

                NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByID(user.IdNhomUser);
                if (nhomUser != null)
                {
                    cbxTenNhom.Text = nhomUser.TenNhom;
                }
                txtName.Text = user.Name;
                txtLogin.Text = user.Login;
                txtPassword.Text = user.Password;
                txtDescription.Text = user.Description;

                //hien tich chon quyen
                chkQuanLyNguoiDung.Checked = user.QuanLyNguoiDung;
                chkCauHinhHeThong.Checked = user.CauHinhHeThong;
                chkBaoCaoLOG.Checked = user.BaoCaoLog;
                //chkBaoCaoThongKe.Checked = user.BaoCaoThongKe;
                chkBaoCaoWeb.Checked = user.BaoCaoWeb;
                //quản lý thẻ tháng sinh viên
                chkQuanLyNhanVienXem.Checked = user.QuanLyNhanVien.Contains("Xem=True");
                chkQuanLyNhanVienThem.Checked = user.QuanLyNhanVien.Contains("Them=True");
                chkQuanLyNhanVienSua.Checked = user.QuanLyNhanVien.Contains("Sua=True");
                chkQuanLyNhanVienXoa.Checked = user.QuanLyNhanVien.Contains("Xoa=True");
                //báo cáo quan ly hoc vien
                chkBaoCaoSuKienXem.Checked = user.BCSuKien.Contains("Xem=True");
                chkBaoCaoSuKienSua.Checked = user.BCSuKien.Contains("Sua=True");
                chkBaoCaoSuKienXoa.Checked = user.BCSuKien.Contains("Xoa=True");
                //báo cáo quan ly can bo
                chkBaoCaoAnhThumbnailXem.Checked = user.BCAnhThumbnail.Contains("Xem=True");
                chkBaoCaoAnhThumbnailSua.Checked = user.BCAnhThumbnail.Contains("Sua=True");
                chkBaoCaoAnhThumbnailXoa.Checked = user.BCAnhThumbnail.Contains("Xoa=True");
                //báo cáo doi chieu
                chkBaoCaoDoiChieuXem.Checked = user.BCDoiChieu.Contains("Xem=True");
                chkBaoCaoDoiChieuSua.Checked = user.BCDoiChieu.Contains("Sua=True");
                chkBaoCaoDoiChieuXoa.Checked = user.BCDoiChieu.Contains("Xoa=True");

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtName.Text != user.Name)
            {
                if (MainForm.configs.users.GetUserByName(txtName.Text) != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại Người sử dụng này. Hãy nhập tên khác." : "This User already exists. Please enter another name.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (txtLogin.Text != user.Login)
            {
                if (MainForm.configs.users.GetUserByLogin(txtLogin.Text) != null)
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại Người sử dụng với tên truy cập này. Hãy nhập tên truy cập khác." : "This username already exists. Please enter another username.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            user.Name = txtName.Text;
            user.Login = txtLogin.Text;
            user.Password = txtPassword.Text;
            user.IdNhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(cbxTenNhom.Text).ID;
            user.Description = txtDescription.Text;

            user.QuanLyNguoiDung = chkQuanLyNguoiDung.Checked;
            user.CauHinhHeThong = chkCauHinhHeThong.Checked;
            user.BaoCaoLog = chkBaoCaoLOG.Checked;
            //user.BaoCaoThongKe = chkBaoCaoThongKe.Checked;
            user.BaoCaoWeb = chkBaoCaoWeb.Checked;

            user.QuanLyNhanVien = "Xem=" + chkQuanLyNhanVienXem.Checked.ToString() + ";Them=" + chkQuanLyNhanVienThem.Checked.ToString() + ";Sua=" + chkQuanLyNhanVienSua.Checked.ToString() + ";Xoa=" + chkQuanLyNhanVienXoa.Checked.ToString();

            user.BCSuKien = "Xem=" + chkBaoCaoSuKienXem.Checked.ToString() + ";Sua=" + chkBaoCaoSuKienSua.Checked.ToString() + ";Xoa=" + chkBaoCaoSuKienXoa.Checked.ToString();
            user.BCAnhThumbnail = "Xem=" + chkBaoCaoAnhThumbnailXem.Checked.ToString() + ";Sua=" + chkBaoCaoAnhThumbnailSua.Checked.ToString() + ";Xoa=" + chkBaoCaoAnhThumbnailXoa.Checked.ToString();
            user.BCDoiChieu = "Xem=" + chkBaoCaoDoiChieuXem.Checked.ToString() + ";Sua=" + chkBaoCaoDoiChieuSua.Checked.ToString() + ";Xoa=" + chkBaoCaoDoiChieuXoa.Checked.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text != "" && txtLogin.Text != "")
                btnOK.Enabled = true;
            else
                btnOK.Enabled = false;
        }

        private void cbxTenhNhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(cbxTenNhom.Text);
            if (nhomUser != null)
            {
                //hien tich chon quyen
                chkQuanLyNguoiDung.Checked = nhomUser.QuanLyNguoiDung;
                chkCauHinhHeThong.Checked = nhomUser.CauHinhHeThong;
                chkBaoCaoLOG.Checked = nhomUser.BaoCaoLog;
                //chkBaoCaoThongKe.Checked = nhomUser.BaoCaoThongKe;
                chkBaoCaoWeb.Checked = nhomUser.BaoCaoWeb;

                //quản lý thẻ tháng sinh viên
                chkQuanLyNhanVienXem.Checked = nhomUser.QuanLyNhanVien.Contains("Xem=True");
                chkQuanLyNhanVienThem.Checked = nhomUser.QuanLyNhanVien.Contains("Them=True");
                chkQuanLyNhanVienSua.Checked = nhomUser.QuanLyNhanVien.Contains("Sua=True");
                chkQuanLyNhanVienXoa.Checked = nhomUser.QuanLyNhanVien.Contains("Xoa=True");
                //báo cáo quan ly hoc vien
                chkBaoCaoSuKienXem.Checked = nhomUser.BCSuKien.Contains("Xem=True");
                chkBaoCaoSuKienSua.Checked = nhomUser.BCSuKien.Contains("Sua=True");
                chkBaoCaoSuKienXoa.Checked = nhomUser.BCSuKien.Contains("Xoa=True");
                //báo cáo quan ly can bo
                chkBaoCaoAnhThumbnailXem.Checked = nhomUser.BCAnhThumbnail.Contains("Xem=True");
                chkBaoCaoAnhThumbnailSua.Checked = nhomUser.BCAnhThumbnail.Contains("Sua=True");
                chkBaoCaoAnhThumbnailXoa.Checked = nhomUser.BCAnhThumbnail.Contains("Xoa=True");
                //báo cáo đối chiếu
                chkBaoCaoDoiChieuXem.Checked = nhomUser.BCDoiChieu.Contains("Xem=True");
                chkBaoCaoDoiChieuSua.Checked = nhomUser.BCDoiChieu.Contains("Sua=True");
                chkBaoCaoDoiChieuXoa.Checked = nhomUser.BCDoiChieu.Contains("Xoa=True");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}