using System;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using Pg;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    /// <summary>Cấu hình Email (SMTP). Bật/tắt kênh nằm ở ô tích trong form Tùy chọn; địa chỉ nhận nằm ở từng người nhận.</summary>
    public partial class frmEmailSettings : Form
    {
        readonly Db db = AppState.configs.db;

        public frmEmailSettings()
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
                JObject c = NotifyConfigStore.Get(db, NotifyConfigStore.Email);
                txtHost.Text = (string)c["host"] ?? "smtp.gmail.com";
                txtPort.Text = (string)c["port"] ?? "587";
                chkSsl.Checked = c["ssl"] == null || (bool)c["ssl"];
                txtUser.Text = (string)c["user"];
                txtPassword.Text = (string)c["password"];
                txtFrom.Text = (string)c["from"];
                txtFromName.Text = (string)c["from_name"];
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int port;
                if (!int.TryParse(txtPort.Text, out port)) { MessageBox.Show(Lang.T("Cổng SMTP không hợp lệ.")); return; }
                NotifyConfigStore.Save(db, NotifyConfigStore.Email, new JObject
                {
                    ["host"] = txtHost.Text.Trim(),
                    ["port"] = port,
                    ["ssl"] = chkSsl.Checked,
                    ["user"] = txtUser.Text.Trim(),
                    ["password"] = txtPassword.Text,
                    ["from"] = txtFrom.Text.Trim(),
                    ["from_name"] = txtFromName.Text.Trim()
                });
                STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("config", "notify.email.update", "Cập nhật cấu hình Email thông báo", permission: "notify.manage");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
