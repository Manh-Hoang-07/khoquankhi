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
            labelMessage.Text = StaticPool.language != "en-US" ? "Tùy chọn khi xóa vai trò: " : "Option to delete: " + nhomUser.TenNhom;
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
                    MainForm.configs.DeleteUsersOfGroup(nhomUser.ID);
                    //xoa tài khoản nhóm user
                    MainForm.configs.ExecuteCommand("delete from tbl_roles where id = " + nhomUser.ID + "");
                    string mota = StaticPool.language != "en-US" ? "Xóa toàn bộ tài khoản liên quan vai trò " : "Delete all accounts related to the role" + nhomUser.TenNhom;
                    MainForm.configs.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");
                }
                else if (radChuyen.Checked)
                {
                    //chuyen IDuser sang nhóm ID khac
                    NhomUser nhomUserChuyen = MainForm.configs.nhomUsers.GetNhomUserByName(cbxTenNhomUser.Text);
                    MainForm.configs.MoveUsersToGroup(nhomUser.ID, nhomUserChuyen.ID);
                    //xoa tài khoản nhóm user
                    MainForm.configs.ExecuteCommand("delete from tbl_roles where id = " + nhomUser.ID + "");
                    string mota = StaticPool.language != "en-US" ? "Chuyển toàn bộ tài khoản liên quan vai trò " : "Transfer all related accounts to role " + nhomUser.TenNhom + StaticPool.language != "en-US" ? "; sang vai trò " : "; to group: " + nhomUserChuyen.TenNhom ;
                    MainForm.configs.ExecuteCommand("insert into tbl_logs (computer_ip, logged_at, login_name, full_name, description, note) values ('" + MainForm.configs.thisComputerIP + "','" + MainForm.configs.GetDateTimeFromServer().ToString("yyyy-MM-dd HH:mm:ss") + "', '" + MainForm.configs.currentUser.Login + "', '" + MainForm.configs.currentUser.Name + "', '" + mota + "', '')");
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

    }
}
