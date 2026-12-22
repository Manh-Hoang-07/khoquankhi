using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Pg;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    /// <summary>
    /// Thêm / sửa một người nhận cảnh báo: thông tin, kênh nhận (email / zalo / sms: tích kênh nào thì gửi kênh đó) và loại cảnh báo người này nhận.
    /// channels: các kênh cách nhau dấu phẩy.
    /// alert_types: mã loại sự kiện camera (tbl_event_types.code), "face", "plate" cách nhau dấu phẩy; rỗng = nhận tất cả.
    /// </summary>
    public partial class frmNotifyRecipientEdit : Form
    {
        readonly Db db = AppState.configs.db;
        readonly int? recipientId;

        List<string> hiddenTypes = new List<string>();

        class AlertTypeItem
        {
            public string Token; public string Text;
            public override string ToString() { return Text; }
        }

        public frmNotifyRecipientEdit(int? id)
        {
            InitializeComponent();
            Lang.Apply(this);
            recipientId = id;
            Text = id == null ? Lang.T("Thêm người nhận cảnh báo") : Lang.T("Sửa người nhận cảnh báo");
            Load += (s, e) => LoadData();
        }

        void LoadData()
        {
            try
            {
                var tokens = new List<AlertTypeItem>();
                // Chỉ hiện các loại đang bật, cùng nguồn với danh sách ở báo cáo (ẩn loại / tính năng đã tắt)
                foreach (var s in STM_KhaiThac_AnNinh.Core.Reports.ReportSource.ForStatistics())
                {
                    string token = s.Kind == STM_KhaiThac_AnNinh.Core.Reports.SourceKind.Plate ? "plate"
                                 : s.Kind == STM_KhaiThac_AnNinh.Core.Reports.SourceKind.Face ? "face"
                                 : s.AiType.ToString();
                    tokens.Add(new AlertTypeItem { Token = token, Text = s.Name });
                }
                var chosen = new HashSet<string>();
                bool all = true;
                if (recipientId != null)
                {
                    var t = db.GetTable("select full_name, unit, phone, zalo_user_id, email, note, is_active, alert_types, channels from tbl_notify_recipients where id = @id", new { id = recipientId.Value });
                    if (t.Rows.Count == 0) throw new UserMessageException(Lang.T("Người nhận không còn tồn tại."));
                    DataRow r = t.Rows[0];
                    txtName.Text = S(r["full_name"]); txtUnit.Text = S(r["unit"]); txtPhone.Text = S(r["phone"]);
                    txtZalo.Text = S(r["zalo_user_id"]); txtEmail.Text = S(r["email"]); txtNote.Text = S(r["note"]);
                    chkActive.Checked = r["is_active"] is DBNull || (bool)r["is_active"];
                    var ch = new HashSet<string>((S(r["channels"])).Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim().ToLowerInvariant()));
                    chkEmail.Checked = ch.Contains("email"); chkZalo.Checked = ch.Contains("zalo"); chkSms.Checked = false;   // kênh SMS đang ẩn: lưu lại thì bỏ SMS
                    string csv = S(r["alert_types"]);
                    all = string.IsNullOrWhiteSpace(csv);
                    if (!all) foreach (string p in csv.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)) chosen.Add(p.Trim());
                }

                var shown = new HashSet<string>(tokens.Select(x => x.Token));
                hiddenTypes = chosen.Where(c => !shown.Contains(c)).ToList();   // loại đang ẩn: không hiện, nhưng giữ nguyên khi lưu
                foreach (var it in tokens) lstAlertTypes.Items.Add(it, chosen.Contains(it.Token));
                chkAllTypes.Checked = all;
                chkChannel_CheckedChanged(null, null);
                lstAlertTypes.Enabled = !all;
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        static string S(object o) { return o == null || o is DBNull ? "" : o.ToString().Trim(); }
        static string N(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }

        /// <summary>Chỉ nhập được địa chỉ của kênh đã tích.</summary>
        private void chkChannel_CheckedChanged(object sender, EventArgs e)
        {
            txtEmail.Enabled = chkEmail.Checked;
            txtZalo.Enabled = chkZalo.Checked;
            txtPhone.Enabled = chkSms.Checked;
        }

        private void chkAllTypes_CheckedChanged(object sender, EventArgs e)
        {
            lstAlertTypes.Enabled = !chkAllTypes.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show(Lang.T("Nhập họ tên người nhận.")); txtName.Focus(); return; }
            if (!chkEmail.Checked && !chkZalo.Checked && !chkSms.Checked) { MessageBox.Show(Lang.T("Chọn ít nhất một kênh nhận (Email / Zalo).")); return; }
            if (chkEmail.Checked && string.IsNullOrWhiteSpace(txtEmail.Text)) { MessageBox.Show(Lang.T("Nhập địa chỉ Email.")); txtEmail.Focus(); return; }
            if (chkZalo.Checked && string.IsNullOrWhiteSpace(txtZalo.Text)) { MessageBox.Show(Lang.T("Nhập Zalo user id.")); txtZalo.Focus(); return; }
            if (chkSms.Checked && string.IsNullOrWhiteSpace(txtPhone.Text)) { MessageBox.Show(Lang.T("Nhập số điện thoại.")); txtPhone.Focus(); return; }
            string channels = string.Join(",", new[] { chkEmail.Checked ? "email" : null, chkZalo.Checked ? "zalo" : null, chkSms.Checked ? "sms" : null }.Where(x => x != null));
            string types = null;
            if (!chkAllTypes.Checked)
            {
                types = string.Join(",", lstAlertTypes.CheckedItems.Cast<AlertTypeItem>().Select(i => i.Token).Concat(hiddenTypes));
                if (types.Length == 0) { MessageBox.Show(Lang.T("Chọn ít nhất một loại cảnh báo, hoặc tích \"Tất cả các loại cảnh báo\".")); return; }
            }
            try
            {
                var p = new
                {
                    name = txtName.Text.Trim(), unit = N(txtUnit.Text), phone = N(txtPhone.Text), zalo = N(txtZalo.Text), email = N(txtEmail.Text),
                    note = N(txtNote.Text), active = chkActive.Checked, types, channels, id = recipientId ?? 0
                };
                if (recipientId == null)
                    db.Execute(@"insert into tbl_notify_recipients (full_name, unit, phone, zalo_user_id, email, note, is_active, alert_types, channels)
                                 values (@name, @unit, @phone, @zalo, @email, @note, @active, @types, @channels)", p);
                else
                    db.Execute(@"update tbl_notify_recipients set full_name=@name, unit=@unit, phone=@phone, zalo_user_id=@zalo, email=@email,
                                 note=@note, is_active=@active, alert_types=@types, channels=@channels where id=@id", p);
                STM_KhaiThac_AnNinh.Core.Logging.ActivityLog.Record("config", "notify.recipient.save", "Lưu người nhận thông báo", permission: "notify.manage");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
