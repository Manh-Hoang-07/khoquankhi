
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();


          

            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {


            MainForm.configs.DisplayRoles(dataGridViewRole, "");
            btnSuaRole.Enabled = btnXoaRole.Enabled = dataGridViewRole.RowCount > 0;

            MainForm.configs.DisplayUsers(dataGridViewUser, "");
            btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;

        }

        private void btnThemUser_Click(object sender, EventArgs e)
        {
            frmUser frm = new frmUser();
            User userNew = new User();
            Role role = MainForm.configs.roles[0];
            if (dataGridViewRole.CurrentRow.Index > 0)
            {
                role = MainForm.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());                
            }
            if (role != null)
            {
                userNew.RoleId = role.ID;
                userNew.QuanLyNguoiDung = role.QuanLyNguoiDung;
                userNew.CauHinhHeThong = role.CauHinhHeThong;
                userNew.BaoCaoLog = role.BaoCaoLog;
                userNew.BaoCaoThongKe = role.BaoCaoThongKe;
                userNew.BaoCaoWeb = role.BaoCaoWeb;

                userNew.QuanLyNhanVien = role.QuanLyNhanVien;

                userNew.BCSuKien = role.BCSuKien;
                userNew.BCAnhThumbnail = role.BCAnhThumbnail;
                userNew.BCDoiChieu = role.BCDoiChieu;
            }

            frm.User = userNew;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (MainForm.configs.AddUser(frm.User))
                {
                    if (dataGridViewRole.CurrentRow.Index == 0)
                        MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login);
                    else
                    {
                        //Role role = MainForm.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                        if (role != null)
                        {
                            MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login, role.ID);
                        }
                    }
                    btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                }
            }
        }

        private void btnSuaUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUser.RowCount > 0)
            {
                DataGridViewRow row = dataGridViewUser.CurrentRow;

                User user = MainForm.configs.users.GetUserByLogin(row.Cells["Logins"].Value.ToString());
                if (user != null)
                {
                    frmUser frm = new frmUser();
                    frm.User = user;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (MainForm.configs.EditUser(user, frm.User))
                        {
                            if (dataGridViewRole.CurrentRow.Index == 0)
                                MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login);
                            else
                            {
                                Role role = MainForm.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                                if (role != null)
                                {
                                    MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login, role.ID);
                                }
                            }
                            btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                        }
                    }
                }
            }
        }

        private void btnXoaUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUser.RowCount > 0)
            {
                DataGridViewRow row = dataGridViewUser.CurrentRow;

                User user = MainForm.configs.users.GetUserByLogin(row.Cells["Logins"].Value.ToString());
                if (user != null && user != MainForm.configs.currentUser)
                {
                    if (MainForm.configs.DeleteUser(user))
                    {
                        if (dataGridViewRole.CurrentRow.Index == 0)
                            MainForm.configs.DisplayUsers(dataGridViewUser, "");
                        else
                        {
                            Role role = MainForm.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                            if (role != null)
                            {
                                MainForm.configs.DisplayUsers(dataGridViewUser, "", role.ID);
                            }
                        }
                        btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                    }
                }
            }
        }

        private void btnThemRole_Click(object sender, EventArgs e)
        {
            frmRole frm = new frmRole();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (MainForm.configs.AddRole(frm.Role))
                {
                    MainForm.configs.DisplayRoles(dataGridViewRole, frm.Role.RoleName);
                    btnSuaRole.Enabled = btnXoaRole.Enabled = dataGridViewRole.RowCount > 0;
                }
            }
        }

        private void btnSuaRole_Click(object sender, EventArgs e)
        {
            if (dataGridViewRole.RowCount > 0)
            {
                DataGridViewRow row = dataGridViewRole.CurrentRow;

                Role role = MainForm.configs.roles.GetRoleByName(row.Cells["RoleName"].Value.ToString());
                if (role != null)
                {
                    frmRole frm = new frmRole();
                    frm.Role = role;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (MainForm.configs.EditRole(role, frm.Role))
                        {
                            MainForm.configs.DisplayRoles(dataGridViewRole, frm.Role.RoleName);
                            btnSuaRole.Enabled = btnXoaRole.Enabled = dataGridViewRole.RowCount > 0;
                        }
                    }
                }
            }
        }

        private void btnXoaRole_Click(object sender, EventArgs e)
        {
            if (dataGridViewRole.RowCount > 0 && dataGridViewRole.CurrentRow.Index > 0)
            {
                DataGridViewRow row = dataGridViewRole.CurrentRow;

                Role role = MainForm.configs.roles.GetRoleByName(row.Cells["RoleName"].Value.ToString());
                if (role != null)
                {
                    if (role.ID != MainForm.configs.currentUser.RoleId)
                    {
                        frmDeleteRole frm = new frmDeleteRole();
                        frm.Role = role;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            MainForm.configs.DisplayRoles(dataGridViewRole, "");
                            btnSuaRole.Enabled = btnXoaRole.Enabled = dataGridViewRole.RowCount > 0;
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản đang sử dụng nằm trong vai trò này, do đó không xóa được" : "The account currently in use is in this role, so it cannot be deleted";
                        frm.ShowDialog();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                this.dataGridViewUser.CurrentCell = this.dataGridViewUser[0, e.RowIndex];
            }
        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSuaUser_Click(null, null);
            }
        }

        private void dataGridViewRole_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewRole.RowCount > 0)
            {
                if (dataGridViewRole.CurrentRow.Index > 0)
                {
                    Role role = MainForm.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                    if (role != null)
                    {
                        MainForm.configs.DisplayUsers(dataGridViewUser, "", role.ID);
                        btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                    }
                }
                else if (dataGridViewRole.CurrentRow.Index == 0)//hien tat ca
                {
                    MainForm.configs.DisplayUsers(dataGridViewUser, "");
                    btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                }
            }

        }

        

    }
}