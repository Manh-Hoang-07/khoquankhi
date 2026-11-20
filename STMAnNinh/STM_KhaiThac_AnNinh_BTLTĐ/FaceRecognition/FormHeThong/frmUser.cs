
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
            this.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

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
        #region FOr customize form
        bool isTopPanelDragged = false;
        bool isLeftPanelDragged = false;
        bool isRightPanelDragged = false;
        bool isBottomPanelDragged = false;
        bool isTopBorderPanelDragged = false;
        bool isWindowMaximized = false;
        Point offset;
        Size _normalWindowSize;
        Point _normalWindowLocation = Point.Empty;




        private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isTopPanelDragged = true;
                Point pointStartPosition = this.PointToScreen(new Point(e.X, e.Y));
                offset = new Point();
                offset.X = this.Location.X - pointStartPosition.X;
                offset.Y = this.Location.Y - pointStartPosition.Y;
            }
            else
            {
                isTopPanelDragged = false;
            }
            if (e.Clicks == 2)
            {
                isTopPanelDragged = false;
                _MaxButton_Click(sender, e);
            }
        }

        private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isTopPanelDragged)
            {
                Point newPoint = lblTieuDe.PointToScreen(new Point(e.X, e.Y));
                newPoint.Offset(offset);
                this.Location = newPoint;

                if (this.Location.X > 2 || this.Location.Y > 2)
                {
                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        this.Location = _normalWindowLocation;
                        this.Size = _normalWindowSize;
                       // _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
                        isWindowMaximized = false;
                    }
                }
            }
        }

        private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isTopPanelDragged = false;
            if (this.Location.Y <= 5)
            {
                if (!isWindowMaximized)
                {
                    _normalWindowSize = this.Size;
                    _normalWindowLocation = this.Location;

                    Rectangle rect = Screen.PrimaryScreen.WorkingArea;
                    this.Location = new Point(0, 0);
                    this.Size = new System.Drawing.Size(rect.Width, rect.Height);
                    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
                    isWindowMaximized = true;
                }
            }
        }


        private void _CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _MaxButton_Click(object sender, EventArgs e)
        {
            //if (isWindowMaximized)
            //{
            //    this.Location = _normalWindowLocation;
            //    this.Size = _normalWindowSize;
            //    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
            //    isWindowMaximized = false;
            //}
            //else
            //{
            //    _normalWindowSize = this.Size;
            //    _normalWindowLocation = this.Location;

            //    Rectangle rect = Screen.PrimaryScreen.WorkingArea;
            //    this.Location = new Point(0, 0);
            //    this.Size = new System.Drawing.Size(rect.Width, rect.Height);
            //    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
            //    isWindowMaximized = true;
            //}
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #endregion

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
                MainForm.configs.DisplayRoles(cbxRole);

                Role role = MainForm.configs.roles.GetRoleById(user.RoleId);
                if (role != null)
                {
                    cbxRole.Text = role.RoleName;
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
                    MessageBox.Show("Đã tồn tại Người sử dụng này. Hãy nhập tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (txtLogin.Text != user.Login)
            {
                if (MainForm.configs.users.GetUserByLogin(txtLogin.Text) != null)
                {
                    MessageBox.Show("Đã tồn tại Người sử dụng với tên truy cập này. Hãy nhập tên truy cập khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            user.Name = txtName.Text;
            user.Login = txtLogin.Text;
            user.Password = txtPassword.Text;
            user.RoleId = MainForm.configs.roles.GetRoleByName(cbxRole.Text).ID;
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
            Role role = MainForm.configs.roles.GetRoleByName(cbxRole.Text);
            if (role != null)
            {
                //hien tich chon quyen
                chkQuanLyNguoiDung.Checked = role.QuanLyNguoiDung;
                chkCauHinhHeThong.Checked = role.CauHinhHeThong;
                chkBaoCaoLOG.Checked = role.BaoCaoLog;
                //chkBaoCaoThongKe.Checked = role.BaoCaoThongKe;
                chkBaoCaoWeb.Checked = role.BaoCaoWeb;

                //quản lý thẻ tháng sinh viên
                chkQuanLyNhanVienXem.Checked = role.QuanLyNhanVien.Contains("Xem=True");
                chkQuanLyNhanVienThem.Checked = role.QuanLyNhanVien.Contains("Them=True");
                chkQuanLyNhanVienSua.Checked = role.QuanLyNhanVien.Contains("Sua=True");
                chkQuanLyNhanVienXoa.Checked = role.QuanLyNhanVien.Contains("Xoa=True");
                //báo cáo quan ly hoc vien
                chkBaoCaoSuKienXem.Checked = role.BCSuKien.Contains("Xem=True");
                chkBaoCaoSuKienSua.Checked = role.BCSuKien.Contains("Sua=True");
                chkBaoCaoSuKienXoa.Checked = role.BCSuKien.Contains("Xoa=True");
                //báo cáo quan ly can bo
                chkBaoCaoAnhThumbnailXem.Checked = role.BCAnhThumbnail.Contains("Xem=True");
                chkBaoCaoAnhThumbnailSua.Checked = role.BCAnhThumbnail.Contains("Sua=True");
                chkBaoCaoAnhThumbnailXoa.Checked = role.BCAnhThumbnail.Contains("Xoa=True");
                //báo cáo đối chiếu
                chkBaoCaoDoiChieuXem.Checked = role.BCDoiChieu.Contains("Xem=True");
                chkBaoCaoDoiChieuSua.Checked = role.BCDoiChieu.Contains("Sua=True");
                chkBaoCaoDoiChieuXoa.Checked = role.BCDoiChieu.Contains("Xoa=True");
            }
        }
    }
}