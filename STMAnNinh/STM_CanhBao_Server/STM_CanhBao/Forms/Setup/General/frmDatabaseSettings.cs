using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Logging;
using STM_CanhBao.Core.Startup;
using STM_CanhBao.Core.Stores;

namespace STM_CanhBao.Forms.Setup.General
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

            string loadError;
            AppConnections saved = ConnectionStore.Load(out loadError);
            savedMqtt = saved != null ? saved.Mqtt : null;
            MqttEndpoint m = savedMqtt ?? new MqttEndpoint();
            txtMqttHost.Text = m.Host;
            numMqttPort.Value = m.Port > 0 && m.Port <= numMqttPort.Maximum ? m.Port : 1883;
            txtMqttUser.Text = m.Username;
            txtMqttPassword.Text = ConnectionStore.Unprotect(m.Password);
            chkMqttTls.Checked = m.UseTls;
        }

        MqttEndpoint savedMqtt;

        MqttEndpoint ReadMqtt()
        {
            if (savedMqtt == null && txtMqttHost.Text.Trim() == "") return null;
            return new MqttEndpoint
            {
                Host = txtMqttHost.Text.Trim(),
                Port = (int)numMqttPort.Value,
                Username = txtMqttUser.Text.Trim(),
                Password = ConnectionStore.Protect(txtMqttPassword.Text),
                UseTls = chkMqttTls.Checked,
            };
        }

        async Task TestMqttAsync()
        {
            string host = txtMqttHost.Text.Trim();
            if (host == "")
            {
                ShowStatus("Hãy nhập địa chỉ máy chủ MQTT.", Color.Firebrick);
                return;
            }
            btnTest.Enabled = btnTestMqtt.Enabled = btnSave.Enabled = false;
            ShowStatus("Đang kết nối...", SystemColors.ControlText);
            string testError = await STM_CanhBao.Integration.Mqtt.MqttClient_Publisher.TestConnectionAsync(host, (int)numMqttPort.Value, txtMqttUser.Text.Trim(), txtMqttPassword.Text, chkMqttTls.Checked);
            if (IsDisposed) return;
            btnTest.Enabled = btnTestMqtt.Enabled = btnSave.Enabled = true;
            if (testError == null) ShowStatus("Kết nối được.", Color.Green);
            else ShowStatus("Không kết nối được: " + testError, Color.Firebrick);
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
            btnTest.Enabled = btnTestMqtt.Enabled = btnSave.Enabled = false;
            ShowStatus("Đang kết nối...", SystemColors.ControlText);
            ConnectionTestResult result = await Task.Run(() => DatabaseStartup.Test(d));
            if (IsDisposed) return result;
            btnTest.Enabled = btnTestMqtt.Enabled = btnSave.Enabled = true;
            if (result.Error == null) ShowStatus("Kết nối được.", Color.Green);
            else ShowStatus(result.Error, Color.Firebrick);
            return result;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            if (tabs.SelectedTab == tabMqtt) await TestMqttAsync();
            else if (CheckInput()) await TestAsync(ReadInput());
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!CheckInput()) { tabs.SelectedTab = tabDatabase; return; }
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
                connections.Mqtt = ReadMqtt() ?? connections.Mqtt;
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
        }
    }
}
