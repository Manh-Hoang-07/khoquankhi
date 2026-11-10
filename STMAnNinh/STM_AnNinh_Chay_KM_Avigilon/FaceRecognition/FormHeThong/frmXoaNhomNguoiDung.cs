using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh
{
    public partial class frmXoaNhomNguoiDung : Form
    {
        public frmXoaNhomNguoiDung()
        {
            InitializeComponent();
        }

        private NhomUser nhomUser = new NhomUser();
        public NhomUser NhomUser
        {
            set { nhomUser = value; }
        }
        private void frmQuestion_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            labelMessage.Text = StaticPool.language != "en-US" ? "Tùy chọn khi xóa nhóm: " : "Option to delete: " + nhomUser.TenNhom;
            MainForm.configs.DisplayNhomUsers(cbxTenNhomUser);
            if (cbxTenNhomUser.Items.Count > 0)
                cbxTenNhomUser.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (radXoa.Checked)
                {
                    //xoa tài khoản user
                    MainForm.configs.ExecuteCommand("Delete from tblUser where IDNhomUser = " + nhomUser.ID + "");
                    //xoa tài khoản nhóm user
                    MainForm.configs.ExecuteCommand("Delete from tblNhomUser where ID = " + nhomUser.ID + "");
                    string mota = StaticPool.language != "en-US" ? "Xóa toàn bộ tài khoản liên quan nhóm " : "Delete all accounts related to the group" + nhomUser.TenNhom;
                    MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
                }
                else if (radChuyen.Checked)
                {
                    //chuyen IDuser sang nhóm ID khac
                    NhomUser nhomUserChuyen = MainForm.configs.nhomUsers.GetNhomUserByName(cbxTenNhomUser.Text);
                    MainForm.configs.ExecuteCommand("Update tblUser set IDNhomUser = " + nhomUserChuyen.ID + " where IDNhomUser = " + nhomUser.ID + "");
                    //xoa tài khoản nhóm user
                    MainForm.configs.ExecuteCommand("Delete from tblNhomUser where ID = " + nhomUser.ID + "");
                    string mota = StaticPool.language != "en-US" ? "Chuyển toàn bộ tài khoản liên quan nhóm " : "Transfer all related accounts to group " + nhomUser.TenNhom + StaticPool.language != "en-US" ? "; sang nhóm " : "; to group: " + nhomUserChuyen.TenNhom ;
                    MainForm.configs.ExecuteCommand("insert into tblLog (IPMayTinh, NgayGio, TenDangNhap, TenDayDu, MoTa, GhiChu) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer() + "', '" + MainForm.configs.currentUser.Login + "', N'" + MainForm.configs.currentUser.Name + "', N'" + mota + "', '')");
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

    }
}
