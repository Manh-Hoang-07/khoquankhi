using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_CanhBao.Core;
using STM_CanhBao.Models.Users;

namespace STM_CanhBao.Forms.Admin
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                // Kiểm tra kết nối database trước khi load
                if (!AppState.configs.IsDatabaseConnected())
                {
                    try
                    {
                        AppState.configs.OpenDatabase();
                    }
                    catch (Exception dbEx)
                    {
                        MessageBox.Show("Không thể kết nối đến cơ sở dữ liệu!\n\nChi tiết: " + dbEx.Message, 
                            "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Configuration.logger.Error("Database connection error in LoadUsers: " + dbEx.ToString());
                        return;
                    }
                }

                AppState.configs.LoadUser();
                dataGridViewUser.Rows.Clear();

                int stt = 1;
                foreach (User user in AppState.configs.users)
                {
                    dataGridViewUser.Rows.Add(
                        stt.ToString(),
                        user.Name,
                        user.Login,
                        user.Description
                    );
                    stt++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách người dùng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Configuration.logger.Error("Error in LoadUsers: " + ex.ToString());
            }
        }

        private User GetSelectedUser()
        {
            if (dataGridViewUser.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridViewUser.SelectedRows[0].Index;
                if (selectedIndex >= 0 && selectedIndex < AppState.configs.users.Count)
                {
                    // Lấy STT từ cột đầu tiên để tìm user đúng
                    string sttStr = dataGridViewUser.Rows[selectedIndex].Cells[0].Value?.ToString();
                    if (!string.IsNullOrEmpty(sttStr) && int.TryParse(sttStr, out int stt))
                    {
                        // STT bắt đầu từ 1, index trong collection bắt đầu từ 0
                        int userIndex = stt - 1;
                        if (userIndex >= 0 && userIndex < AppState.configs.users.Count)
                        {
                            return AppState.configs.users[userIndex];
                        }
                    }
                    // Fallback: dùng index trực tiếp
                    return AppState.configs.users[selectedIndex];
                }
            }
            return null;
        }

        private void btnThemUser_Click(object sender, EventArgs e)
        {
            try
            {
                frmUser frm = new frmUser();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaUser_Click(object sender, EventArgs e)
        {
            try
            {
                User selectedUser = GetSelectedUser();
                if (selectedUser == null)
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                frmUser frm = new frmUser(selectedUser);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaUser_Click(object sender, EventArgs e)
        {
            try
            {
                User selectedUser = GetSelectedUser();
                if (selectedUser == null)
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra không cho phép xóa admin
                if (selectedUser.IsSystemRole || selectedUser.Login.ToLower() == "admin")
                {
                    MessageBox.Show("Không được phép xóa tài khoản admin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show(
                    string.Format("Bạn có chắc chắn muốn xóa người dùng '{0}'?", selectedUser.Name),
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool deleteResult = AppState.configs.DeleteUser(selectedUser);
                    if (deleteResult)
                    {
                        MessageBox.Show("Xóa người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show("Xóa người dùng thất bại! Có thể đây là tài khoản admin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewUser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSuaUser_Click(sender, e);
            }
        }
    }
}
