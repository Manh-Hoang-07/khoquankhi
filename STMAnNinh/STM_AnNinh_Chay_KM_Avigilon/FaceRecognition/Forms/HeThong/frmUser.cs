
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.NguoiDung;

namespace STM_AnNinh.Forms.HeThong
{
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
            lblTieuDe.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);

            // Quyền đi theo vai trò (RBAC): bảng quyền chỉ để xem, muốn đổi quyền thì sửa Vai trò
            if (StaticPool.language == "en-US")
            {
                lblTieuDe.Text = "User";
                label1.Text = "Full name";
                label2.Text = "Login";
                label3.Text = "Password";
                label4.Text = "Role";
                label5.Text = "Description";
                lblQuyen.Text = "Permissions of the role";
                lblHint.Text = "(read only - edit the Role to change permissions)";
                btnOK.Text = "OK";
                btnCancel.Text = "Cancel";
            }
            lblHint.Left = lblQuyen.Right + 8;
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
                DungChung.configs.DisplayNhomUsers(cbxTenNhom);

                NhomUser role = DungChung.configs.nhomUsers.GetNhomUserByID(user.IdNhomUser);
                if (role != null)
                {
                    cbxTenNhom.Text = role.TenNhom;
                }
                txtName.Text = user.Name;
                txtLogin.Text = user.Login;
                // mật khẩu chỉ lưu dạng băm nên không hiển thị được; để trống khi sửa = giữ mật khẩu hiện tại
                txtPassword.Text = "";
                if (user.ID > 0) new ToolTip().SetToolTip(txtPassword, "Để trống nếu không đổi mật khẩu");
                txtDescription.Text = user.Description;

                // dựng bảng quyền từ DB rồi hiện quyền của vai trò đang chọn
                dgvPermissions.Bind(DungChung.configs.GetAllPermissions(), role != null ? role.Permissions : null);
                dgvPermissions.ClearSelection();
                btnOK.Enabled = txtName.Text != "" && txtLogin.Text != "" && cbxTenNhom.SelectedIndex >= 0;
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
                if (DungChung.configs.users.GetUserByName(txtName.Text) != null)
                {
                    MessageBox.Show("Đã tồn tại Người sử dụng này. Hãy nhập tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (txtLogin.Text != user.Login)
            {
                if (DungChung.configs.users.GetUserByLogin(txtLogin.Text) != null)
                {
                    MessageBox.Show("Đã tồn tại Người sử dụng với tên truy cập này. Hãy nhập tên truy cập khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (user.ID <= 0 && txtPassword.Text == "")
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Hãy nhập mật khẩu cho người dùng mới." : "Please enter a password for the new user.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            user.Name = txtName.Text;
            user.Login = txtLogin.Text;
            user.Password = txtPassword.Text;
            NhomUser selected = DungChung.configs.nhomUsers.GetNhomUserByName(cbxTenNhom.Text);
            if (selected == null)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Hãy chọn Vai trò cho người dùng." : "Please select a Role for the user.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            user.IdNhomUser = selected.ID;
            user.Description = txtDescription.Text;
            user.Permissions = new HashSet<string>(selected.Permissions); // quyền theo vai trò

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

        private void cbxTenNhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            NhomUser role = DungChung.configs.nhomUsers.GetNhomUserByName(cbxTenNhom.Text);
            dgvPermissions.SetSelected(role != null ? role.Permissions : null);
            txtName_TextChanged(null, null);
        }
    }
}
