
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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.NguoiDung;

namespace STM_KhaiThac_AnNinh.Forms.HeThong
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


            DungChung.configs.DisplayRoles(dataGridViewRole, "");
            btnSuaRole.Enabled = btnXoaRole.Enabled = dataGridViewRole.RowCount > 0;

            DungChung.configs.DisplayUsers(dataGridViewUser, "");
            btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;

        }

        private void btnThemUser_Click(object sender, EventArgs e)
        {
            frmUser frm = new frmUser();
            User userNew = new User();
            Role role = DungChung.configs.roles[0];
            if (dataGridViewRole.CurrentRow.Index > 0)
            {
                role = DungChung.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());                
            }
            if (role != null)
            {
                userNew.RoleId = role.ID;
                userNew.Permissions = new HashSet<string>(role.Permissions);
            }

            frm.User = userNew;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (DungChung.configs.AddUser(frm.User))
                {
                    if (dataGridViewRole.CurrentRow.Index == 0)
                        DungChung.configs.DisplayUsers(dataGridViewUser, frm.User.Login);
                    else
                    {
                        if (role != null)
                        {
                            DungChung.configs.DisplayUsers(dataGridViewUser, frm.User.Login, role.ID);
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

                User user = DungChung.configs.users.GetUserByLogin(row.Cells["Logins"].Value.ToString());
                if (user != null)
                {
                    frmUser frm = new frmUser();
                    frm.User = user;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (DungChung.configs.EditUser(user, frm.User))
                        {
                            if (dataGridViewRole.CurrentRow.Index == 0)
                                DungChung.configs.DisplayUsers(dataGridViewUser, frm.User.Login);
                            else
                            {
                                Role role = DungChung.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                                if (role != null)
                                {
                                    DungChung.configs.DisplayUsers(dataGridViewUser, frm.User.Login, role.ID);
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

                User user = DungChung.configs.users.GetUserByLogin(row.Cells["Logins"].Value.ToString());
                if (user != null && user != DungChung.configs.currentUser)
                {
                    if (DungChung.configs.DeleteUser(user))
                    {
                        if (dataGridViewRole.CurrentRow.Index == 0)
                            DungChung.configs.DisplayUsers(dataGridViewUser, "");
                        else
                        {
                            Role role = DungChung.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                            if (role != null)
                            {
                                DungChung.configs.DisplayUsers(dataGridViewUser, "", role.ID);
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
                if (DungChung.configs.AddRole(frm.Role))
                {
                    DungChung.configs.DisplayRoles(dataGridViewRole, frm.Role.RoleName);
                    btnSuaRole.Enabled = btnXoaRole.Enabled = dataGridViewRole.RowCount > 0;
                }
            }
        }

        private void btnSuaRole_Click(object sender, EventArgs e)
        {
            if (dataGridViewRole.RowCount > 0)
            {
                DataGridViewRow row = dataGridViewRole.CurrentRow;

                Role role = DungChung.configs.roles.GetRoleByName(row.Cells["RoleName"].Value.ToString());
                if (role != null)
                {
                    frmRole frm = new frmRole();
                    frm.Role = role;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (DungChung.configs.EditRole(role, frm.Role))
                        {
                            DungChung.configs.DisplayRoles(dataGridViewRole, frm.Role.RoleName);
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

                Role role = DungChung.configs.roles.GetRoleByName(row.Cells["RoleName"].Value.ToString());
                if (role != null)
                {
                    if (role.ID != DungChung.configs.currentUser.RoleId)
                    {
                        frmDeleteRole frm = new frmDeleteRole();
                        frm.Role = role;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            DungChung.configs.DisplayRoles(dataGridViewRole, "");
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
                    Role role = DungChung.configs.roles.GetRoleByName(dataGridViewRole.CurrentRow.Cells["RoleName"].Value.ToString());
                    if (role != null)
                    {
                        DungChung.configs.DisplayUsers(dataGridViewUser, "", role.ID);
                        btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                    }
                }
                else if (dataGridViewRole.CurrentRow.Index == 0)//hien tat ca
                {
                    DungChung.configs.DisplayUsers(dataGridViewUser, "");
                    btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                }
            }

        }

        

    }
}