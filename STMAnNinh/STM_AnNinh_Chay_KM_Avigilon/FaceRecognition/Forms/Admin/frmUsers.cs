using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh.Forms.Admin
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            AdminUi.DisplayNhomUsers(dataGridViewNhomUser, "");
            btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;

            AdminUi.DisplayUsers(dataGridViewUser, "");
            btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
        }

        private void btnThemUser_Click(object sender, EventArgs e)
        {
            frmUser frm = new frmUser();
            User userNew = new User();
            NhomUser nhomUser = AccessManager.nhomUsers[0];
            if (dataGridViewNhomUser.CurrentRow.Index > 0)
            {
                nhomUser = AccessManager.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());                
            }
            if (nhomUser != null)
            {
                userNew.IdNhomUser = nhomUser.ID;
                userNew.Permissions = new HashSet<string>(nhomUser.Permissions);
            }

            frm.User = userNew;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (AccessManager.AddUser(frm.User))
                {
                    if (dataGridViewNhomUser.CurrentRow.Index == 0)
                        AdminUi.DisplayUsers(dataGridViewUser, frm.User.Login);
                    else
                    {
                        if (nhomUser != null)
                        {
                            AdminUi.DisplayUsers(dataGridViewUser, frm.User.Login, nhomUser.ID);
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

                User user = AccessManager.users.GetUserByLogin(row.Cells["Logins"].Value.ToString());
                if (user != null)
                {
                    frmUser frm = new frmUser();
                    frm.User = user;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (AccessManager.EditUser(user, frm.User))
                        {
                            if (dataGridViewNhomUser.CurrentRow.Index == 0)
                                AdminUi.DisplayUsers(dataGridViewUser, frm.User.Login);
                            else
                            {
                                NhomUser nhomUser = AccessManager.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                                if (nhomUser != null)
                                {
                                    AdminUi.DisplayUsers(dataGridViewUser, frm.User.Login, nhomUser.ID);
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

                User user = AccessManager.users.GetUserByLogin(row.Cells["Logins"].Value.ToString());
                if (user != null && user != AccessManager.currentUser)
                {
                    if (AdminUi.DeleteUser(user))
                    {
                        if (dataGridViewNhomUser.CurrentRow.Index == 0)
                            AdminUi.DisplayUsers(dataGridViewUser, "");
                        else
                        {
                            NhomUser nhomUser = AccessManager.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                            if (nhomUser != null)
                            {
                                AdminUi.DisplayUsers(dataGridViewUser, "", nhomUser.ID);
                            }
                        }
                        btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                    }
                }
            }
        }

        private void btnThemNhomUser_Click(object sender, EventArgs e)
        {
            frmNhomUser frm = new frmNhomUser();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (AccessManager.AddNhomUser(frm.NhomUser))
                {
                    AdminUi.DisplayNhomUsers(dataGridViewNhomUser, frm.NhomUser.TenNhom);
                    btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;
                }
            }
        }

        private void btnSuaNhomUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewNhomUser.RowCount > 0)
            {
                DataGridViewRow row = dataGridViewNhomUser.CurrentRow;

                NhomUser nhomUser = AccessManager.nhomUsers.GetNhomUserByName(row.Cells["TenNhomUser"].Value.ToString());
                if (nhomUser != null)
                {
                    frmNhomUser frm = new frmNhomUser();
                    frm.NhomUser = nhomUser;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (AccessManager.EditNhomUser(nhomUser, frm.NhomUser))
                        {
                            AdminUi.DisplayNhomUsers(dataGridViewNhomUser, frm.NhomUser.TenNhom);
                            btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;
                        }
                    }
                }
            }
        }

        private void btnXoaNhomUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewNhomUser.RowCount > 0 && dataGridViewNhomUser.CurrentRow.Index > 0)
            {
                DataGridViewRow row = dataGridViewNhomUser.CurrentRow;

                NhomUser nhomUser = AccessManager.nhomUsers.GetNhomUserByName(row.Cells["TenNhomUser"].Value.ToString());
                if (nhomUser != null)
                {
                    if (nhomUser.ID != AccessManager.currentUser.IdNhomUser)
                    {
                        frmXoaNhomNguoiDung frm = new frmXoaNhomNguoiDung();
                        frm.NhomUser = nhomUser;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            AdminUi.DisplayNhomUsers(dataGridViewNhomUser, "");
                            btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản đang sử dụng nằm trong vai trò này, do đó không xóa được" : "The account currently in use has this role, so it cannot be deleted";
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

        private void dataGridViewNhomUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewNhomUser.RowCount > 0)
            {
                if (dataGridViewNhomUser.CurrentRow.Index > 0)
                {
                    NhomUser nhomUser = AccessManager.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                    if (nhomUser != null)
                    {
                        AdminUi.DisplayUsers(dataGridViewUser, "", nhomUser.ID);
                        btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                    }
                }
                else if (dataGridViewNhomUser.CurrentRow.Index == 0)//hien tat ca
                {
                    AdminUi.DisplayUsers(dataGridViewUser, "");
                    btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                }
            }
        }

        private void dataGridViewUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}