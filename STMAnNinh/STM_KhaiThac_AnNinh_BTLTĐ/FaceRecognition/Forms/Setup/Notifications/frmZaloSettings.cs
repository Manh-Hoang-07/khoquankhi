using System;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using Pg;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    /// <summary>Cấu hình Zalo Official Account. Bật/tắt kênh nằm ở ô tích trong form Tùy chọn; Zalo user id nằm ở từng người nhận.</summary>
    public partial class frmZaloSettings : Form
    {
        readonly Db db = AppState.configs.db;

        public frmZaloSettings()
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
                JObject c = NotifyConfigStore.Get(db, NotifyConfigStore.Zalo);
                txtAppId.Text = (string)c["app_id"];
                txtSecret.Text = (string)c["secret_key"];
                txtAccessToken.Text = (string)c["access_token"];
                txtRefreshToken.Text = (string)c["refresh_token"];
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                JObject old = NotifyConfigStore.Get(db, NotifyConfigStore.Zalo);
                var values = new JObject
                {
                    ["app_id"] = txtAppId.Text.Trim(),
                    ["secret_key"] = txtSecret.Text.Trim(),
                    ["access_token"] = txtAccessToken.Text.Trim(),
                    ["refresh_token"] = txtRefreshToken.Text.Trim()
                };
                // Access token nhập tay: coi là còn hạn tới 24 giờ; CMS-AIS làm mới khi sắp hết.
                if ((string)old["access_token"] != (string)values["access_token"])
                    values["expires_at"] = DateTime.UtcNow.AddHours(24).ToString("o");
                NotifyConfigStore.Save(db, NotifyConfigStore.Zalo, values);
                STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("config", "notify.zalo.update", "Cập nhật cấu hình Zalo thông báo", permission: "notify.manage");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
