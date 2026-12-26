using System;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using Pg;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    /// <summary>Cấu hình SMS qua modem GSM/4G (cổng COM, baud). Bật/tắt kênh nằm ở ô tích trong form Tùy chọn; số điện thoại nằm ở từng người nhận.</summary>
    public partial class frmSmsSettings : Form
    {
        readonly Db db = AppState.configs.db;

        public frmSmsSettings()
        {
            InitializeComponent();
            Lang.Apply(this);
            btnSave.Enabled = AccessManager.currentUser.Has("notify.manage");
            Load += (s, e) => LoadSettings();
        }

        void LoadSettings()
        {
            try
            {
                JObject c = NotifyConfigStore.Get(db, NotifyConfigStore.Sms);
                chkModemHere.Checked = c["modem_here"] != null && c["modem_here"].Type == JTokenType.Boolean && (bool)c["modem_here"];
                RefreshPorts((string)c["com_port"]);
                string baud = (string)c["baud"] ?? "115200";
                cmbBaud.SelectedItem = cmbBaud.Items.Contains(baud) ? baud : "115200";
                txtDefaultNumber.Text = (string)c["default_number"];
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void RefreshPorts(string select)
        {
            string current = select ?? cmbPort.Text;
            cmbPort.Items.Clear();
            string[] ports = System.IO.Ports.SerialPort.GetPortNames();
            Array.Sort(ports);
            cmbPort.Items.AddRange(ports);
            cmbPort.Text = current ?? "";
        }

        private void btnRefreshPorts_Click(object sender, EventArgs e) { RefreshPorts(null); }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                NotifyConfigStore.Save(db, NotifyConfigStore.Sms, new JObject
                {
                    ["modem_here"] = chkModemHere.Checked,
                    ["com_port"] = cmbPort.Text.Trim(),
                    ["baud"] = (string)cmbBaud.SelectedItem ?? "115200",
                    ["default_number"] = txtDefaultNumber.Text.Trim()
                });
                STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("config", "notify.sms.update", "Cập nhật cấu hình SMS thông báo", permission: "notify.manage");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
