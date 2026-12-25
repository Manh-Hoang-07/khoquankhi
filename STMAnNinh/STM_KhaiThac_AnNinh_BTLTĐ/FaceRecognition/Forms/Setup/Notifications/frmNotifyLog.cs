using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Data;
using System.Windows.Forms;
using Pg;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    /// <summary>Nhật ký gửi thông báo (tbl_notify_queue) + chọn máy gửi (chỉ máy này chạy luồng gửi trong CMS-AIS).</summary>
    public partial class frmNotifyLog : Form
    {
        readonly Db db = AppState.configs.db;
        readonly bool canEdit;

        public frmNotifyLog()
        {
            InitializeComponent();
            gridLog.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            canEdit = AccessManager.currentUser.Has("notify.manage");
            AppTheme.StyleGrid(gridLog);
            txtSenderMachine.Enabled = btnUseThisMachine.Enabled = btnSaveSender.Enabled = btnRetry.Enabled = canEdit;
            Load += (s, e) => LoadData();
        }

        void LoadData()
        {
            try
            {
                LoadSender();
                LoadLog();
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void LoadSender()
        {
            var t = db.GetTable("select sender_machine, sender_heartbeat from tbl_notify_settings where id = 0");
            if (t.Rows.Count == 0) return;
            txtSenderMachine.Text = t.Rows[0]["sender_machine"] is DBNull ? "" : t.Rows[0]["sender_machine"].ToString();
            lblHeartbeat.Text = t.Rows[0]["sender_heartbeat"] is DBNull ? Lang.T("(chưa có)") : ((DateTime)t.Rows[0]["sender_heartbeat"]).ToString("HH:mm:ss dd/MM/yyyy");
        }

        void LoadLog()
        {
            // Kênh bộ IO (speaker) không có người nhận: to_address là id bộ IO bật relay, hiện tên bộ IO thay cho người nhận.
            // tbl_io_modules do phần mềm CMS-AIS_TT_ThietBi tạo: chưa có bảng thì chỉ hiện id.
            bool coBoIO = db.Scalar<bool>("select to_regclass('tbl_io_modules') is not null");
            var table = db.GetTable(@"select q.id, q.created_at, q.source, q.channel,
                                                      coalesce(r.full_name, case when q.channel = 'io_module' then 'Bộ IO - ' || "
                                                      + (coBoIO ? "coalesce(m.name, 'bộ IO #' || q.to_address)" : "'bộ IO #' || q.to_address") + @" end) as full_name,
                                                      q.to_address, q.subject,
                                                      case q.status when 0 then 'Chờ' when 1 then 'Đang gửi' when 2 then 'Đã gửi' else 'Thất bại' end as status,
                                                      q.attempts, q.sent_at, q.last_error
                                               from tbl_notify_queue q
                                               left join tbl_notify_recipients r on r.id = q.recipient_id "
                                               + (coBoIO ? "left join tbl_io_modules m on q.channel = 'io_module' and m.id::text = q.to_address " : "") + @"
                                               order by q.id desc limit 300");
            if (StaticPool.language == "en-US")
                foreach (DataRow row in table.Rows)
                {
                    row["status"] = Lang.T(Convert.ToString(row["status"]));
                    string name = Convert.ToString(row["full_name"]);
                    if (name.StartsWith("Bộ IO - ", StringComparison.Ordinal))
                        row["full_name"] = Lang.T("Bộ IO -") + " " + name.Substring("Bộ IO - ".Length);
                    else if (name.StartsWith("bộ IO #", StringComparison.Ordinal))
                        row["full_name"] = Lang.T("bộ IO #") + name.Substring("bộ IO #".Length);
                }
            gridLog.DataSource = table;
        }

        private void btnUseThisMachine_Click(object sender, EventArgs e) { txtSenderMachine.Text = Environment.MachineName; }

        private void btnSaveSender_Click(object sender, EventArgs e)
        {
            try
            {
                string m = string.IsNullOrWhiteSpace(txtSenderMachine.Text) ? null : txtSenderMachine.Text.Trim();
                db.Execute("update tbl_notify_settings set sender_machine = @m where id = 0", new { m });
                MessageBox.Show(Lang.T("Đã lưu máy gửi."));
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try { LoadSender(); LoadLog(); }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow r in gridLog.SelectedRows)
                {
                    long id = Convert.ToInt64(r.Cells["colLogId"].Value);
                    db.Execute("update tbl_notify_queue set status = 0, attempts = 0, next_attempt_at = now(), last_error = null where id = @id and status = 3", new { id });
                }
                LoadLog();
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
