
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


            MainForm.configs.DisplayNhomUsers(dataGridViewNhomUser, "");
            btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;

            MainForm.configs.DisplayUsers(dataGridViewUser, "");
            btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;

        }

        private void btnThemUser_Click(object sender, EventArgs e)
        {
            frmUser frm = new frmUser();
            User userNew = new User();
            NhomUser nhomUser = MainForm.configs.nhomUsers[0];
            if (dataGridViewNhomUser.CurrentRow.Index > 0)
            {
                nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());                
            }
            if (nhomUser != null)
            {
                userNew.IdNhomUser = nhomUser.ID;
                userNew.QuanLyNguoiDung = nhomUser.QuanLyNguoiDung;
                userNew.CauHinhHeThong = nhomUser.CauHinhHeThong;
                userNew.BaoCaoLog = nhomUser.BaoCaoLog;
                userNew.BaoCaoThongKe = nhomUser.BaoCaoThongKe;
                userNew.BaoCaoWeb = nhomUser.BaoCaoWeb;

                userNew.QuanLyNhanVien = nhomUser.QuanLyNhanVien;

                userNew.BCSuKien = nhomUser.BCSuKien;
                userNew.BCAnhThumbnail = nhomUser.BCAnhThumbnail;
                userNew.BCDoiChieu = nhomUser.BCDoiChieu;
            }

            frm.User = userNew;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (MainForm.configs.AddUser(frm.User))
                {
                    if (dataGridViewNhomUser.CurrentRow.Index == 0)
                        MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login);
                    else
                    {
                        //NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                        if (nhomUser != null)
                        {
                            MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login, nhomUser.ID);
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
                            if (dataGridViewNhomUser.CurrentRow.Index == 0)
                                MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login);
                            else
                            {
                                NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                                if (nhomUser != null)
                                {
                                    MainForm.configs.DisplayUsers(dataGridViewUser, frm.User.Login, nhomUser.ID);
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
                        if (dataGridViewNhomUser.CurrentRow.Index == 0)
                            MainForm.configs.DisplayUsers(dataGridViewUser, "");
                        else
                        {
                            NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                            if (nhomUser != null)
                            {
                                MainForm.configs.DisplayUsers(dataGridViewUser, "", nhomUser.ID);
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
                if (MainForm.configs.AddNhomUser(frm.NhomUser))
                {
                    MainForm.configs.DisplayNhomUsers(dataGridViewNhomUser, frm.NhomUser.TenNhom);
                    btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;
                }
            }
        }

        private void btnSuaNhomUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewNhomUser.RowCount > 0)
            {
                DataGridViewRow row = dataGridViewNhomUser.CurrentRow;

                NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(row.Cells["TenNhomUser"].Value.ToString());
                if (nhomUser != null)
                {
                    frmNhomUser frm = new frmNhomUser();
                    frm.NhomUser = nhomUser;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (MainForm.configs.EditNhomUser(nhomUser, frm.NhomUser))
                        {
                            MainForm.configs.DisplayNhomUsers(dataGridViewNhomUser, frm.NhomUser.TenNhom);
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

                NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(row.Cells["TenNhomUser"].Value.ToString());
                if (nhomUser != null)
                {
                    if (nhomUser.ID != MainForm.configs.currentUser.IdNhomUser)
                    {
                        frmXoaNhomNguoiDung frm = new frmXoaNhomNguoiDung();
                        frm.NhomUser = nhomUser;
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            MainForm.configs.DisplayNhomUsers(dataGridViewNhomUser, "");
                            btnSuaNhomUser.Enabled = btnXoaNhomUser.Enabled = dataGridViewNhomUser.RowCount > 0;
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản đang sử dụng nằm trong nhóm này, do đó không xóa được" : "The account currently in use is in this group, so it cannot be deleted";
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
                    NhomUser nhomUser = MainForm.configs.nhomUsers.GetNhomUserByName(dataGridViewNhomUser.CurrentRow.Cells["TenNhomUser"].Value.ToString());
                    if (nhomUser != null)
                    {
                        MainForm.configs.DisplayUsers(dataGridViewUser, "", nhomUser.ID);
                        btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                    }
                }
                else if (dataGridViewNhomUser.CurrentRow.Index == 0)//hien tat ca
                {
                    MainForm.configs.DisplayUsers(dataGridViewUser, "");
                    btnSuaUser.Enabled = btnXoaUser.Enabled = dataGridViewUser.RowCount > 0;
                }
            }

        }

        

    }
}