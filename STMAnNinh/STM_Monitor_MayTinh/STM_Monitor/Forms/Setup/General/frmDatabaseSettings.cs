using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_Monitor.Core.Logging;
using STM_Monitor.Core.Startup;
using STM_Monitor.Core.Stores;

namespace STM_Monitor.Forms.Setup.General
{
    /// <summary>Nhập kết nối PostgreSQL, lưu vào connections.json.</summary>
    public partial class frmDatabaseSettings : Form
    {
        readonly DatabaseEndpoint current;
        readonly string error;

        /// <summary>Constructor cho Designer.</summary>
        public frmDatabaseSettings() : this(null, null) { }

        public frmDatabaseSettings(DatabaseEndpoint current, string error)
        {
            InitializeComponent();
            this.current = current;
            this.error = error;
        }

        private void frmDatabaseSettings_Load(object sender, EventArgs e)
        {
            DatabaseEndpoint d = current ?? new DatabaseEndpoint();
            txtHost.Text = d.Host;
            numPort.Value = d.Port > 0 && d.Port <= numPort.Maximum ? d.Port : 5432;
            txtDatabase.Text = d.Name;
            txtUsername.Text = d.Username;
            lblPasswordHint.Visible = current != null && !string.IsNullOrEmpty(current.Password);
            if (!string.IsNullOrEmpty(error)) ShowStatus(error, Color.Firebrick);
        }

        /// <summary>
        /// Ô mật khẩu để trống = giữ mật khẩu đã lưu, chỉ khi máy chủ và tài khoản không đổi
        /// (đổi máy chủ thì phải gõ lại, để mật khẩu cũ không bị gửi sang máy khác).
        /// </summary>
        DatabaseEndpoint ReadInput()
        {
            var d = new DatabaseEndpoint
            {
                Host = txtHost.Text.Trim(),
                Port = (int)numPort.Value,
                Name = txtDatabase.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = ConnectionStore.Protect(txtPassword.Text),
            };
            if (txtPassword.Text == "" && current != null && current.Port == d.Port && current.Username == d.Username
                && string.Equals(current.Host, d.Host, StringComparison.OrdinalIgnoreCase))
                d.Password = current.Password;
            return d;
        }

        bool CheckInput()
        {
            if (txtHost.Text.Trim() != "" && txtDatabase.Text.Trim() != "" && txtUsername.Text.Trim() != "") return true;
            ShowStatus("Hãy nhập đủ máy chủ, tên CSDL và tài khoản.", Color.Firebrick);
            return false;
        }

        void ShowStatus(string text, Color color)
        {
            lblStatus.ForeColor = color;
            lblStatus.Text = text;
            toolTip.SetToolTip(lblStatus, text);
        }

        async Task<ConnectionTestResult> TestAsync(DatabaseEndpoint d)
        {
            btnTest.Enabled = btnSave.Enabled = false;
            ShowStatus("Đang kết nối...", SystemColors.ControlText);
            ConnectionTestResult result = await Task.Run(() => DatabaseStartup.Test(d));
            if (IsDisposed) return result;
            btnTest.Enabled = btnSave.Enabled = true;
            if (result.Error == null) ShowStatus("Kết nối được.", Color.Green);
            else ShowStatus(result.Error, Color.Firebrick);
            return result;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            if (CheckInput()) await TestAsync(ReadInput());
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!CheckInput()) return;
            DatabaseEndpoint d = ReadInput();
            ConnectionTestResult result = await TestAsync(d);
            if (IsDisposed) return;
            if (result.Error != null && MessageBox.Show(this, "Chưa kết nối được với thông số này:\n" + result.Error + "\n\nVẫn lưu?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                string loadError;
                AppConnections connections = ConnectionStore.Load(out loadError) ?? new AppConnections();
                connections.Database = d;
                ConnectionStore.Save(connections);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Không ghi được file kết nối", ex, new { file = ConnectionStore.FilePath });
                ShowStatus("Không ghi được file cấu hình kết nối. Chi tiết xem trong nhật ký phần mềm.", Color.Firebrick);
                return;
            }
            AppLog.Add(LogType.Info, LogModule.Db, "Đã lưu cấu hình kết nối CSDL", data: new { host = d.Host, port = d.Port, database = d.Name });
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
