using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Data;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Pg;
using STM_KhaiThac_AnNinh.Controls.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Notifications
{
    /// <summary>
    /// Danh sách người nhận cảnh báo (bảng): thêm / sửa / xóa, thử gửi. Mỗi người chọn loại cảnh báo mình nhận trong form sửa.
    /// Form này KHÔNG gửi; việc gửi do CMS-AIS thực hiện. "Thử gửi" chỉ xếp một dòng vào hàng đợi (tbl_notify_queue).
    /// </summary>
    public partial class frmNotifyRecipients : Form
    {
        readonly Db db = AppState.configs.db;
        readonly bool canEdit;

        public frmNotifyRecipients()
        {
            InitializeComponent();
            gridRecipients.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            canEdit = AccessManager.currentUser.Has("notify.manage");

            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, Lang.T("Sửa"));
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, Lang.T("Xóa"));
            AppTheme.EnableActionColumns(gridRecipients);
            // Danh sách chỉ hiện STT, Họ tên, Kênh nhận, Nhận cảnh báo, Trạng thái và các nút thao tác.
            colUnit.Visible = colPhone.Visible = colZalo.Visible = colEmail.Visible = false;

            AppTheme.SetPlaceholder(txtSearch, Lang.T("Tìm theo tên, đơn vị, email..."));
            btnAdd.Enabled = btnTestEmail.Enabled = btnTestZalo.Enabled = canEdit;
            colEdit.Visible = colDelete.Visible = canEdit;

            Load += (s, e) => LoadData();
        }

        void LoadData()
        {
            try
            {
                Reload();
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void Reload()
        {
            object id = CurrentId();
            var table = db.GetTable(@"select id, full_name, unit, phone, zalo_user_id, email, case when coalesce(is_active, false) then 'Hoạt động' else 'Không hoạt động' end as status_text,
                                                             replace(replace(replace(replace(coalesce(channels, ''), 'email', 'Email'), 'zalo', 'Zalo'), 'sms', 'SMS'), ',', ', ') as channel_summary,
                                                             case when coalesce(alert_types, '') = '' then 'Tất cả'
                                                                  else array_length(string_to_array(alert_types, ','), 1)::text || ' loại' end as alert_summary
                                                      from tbl_notify_recipients order by id");
            if (StaticPool.language == "en-US")
                foreach (DataRow row in table.Rows)
                {
                    string summary = Convert.ToString(row["alert_summary"]);
                    if (summary == "Tất cả") row["alert_summary"] = Lang.T(summary);
                    else if (summary.EndsWith(" loại", StringComparison.Ordinal))
                        row["alert_summary"] = summary.Substring(0, summary.Length - " loại".Length) + Lang.T(" loại");
                }
            gridRecipients.DataSource = table;
            ApplyFilter();
            if (id != null)
                foreach (DataGridViewRow r in gridRecipients.Rows)
                    if (Convert.ToInt32(r.Cells["colId"].Value) == (int)id) { gridRecipients.CurrentCell = r.Cells["colName"]; break; }
            lblCount.Text = Lang.T("Tổng số: ") + gridRecipients.Rows.Count + Lang.T(" người nhận");
        }

        int? CurrentId()
        {
            if (gridRecipients.CurrentRow == null) return null;
            object v = gridRecipients.CurrentRow.Cells["colId"].Value;
            return v == null || v is DBNull ? (int?)null : Convert.ToInt32(v);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new frmNotifyRecipientEdit(null))
                if (frm.ShowDialog(this) == DialogResult.OK) Reload();
        }

        void EditSelected()
        {
            int? id = CurrentId();
            if (id == null) { MessageBox.Show(Lang.T("Chọn một người nhận.")); return; }
            using (var frm = new frmNotifyRecipientEdit(id))
                if (frm.ShowDialog(this) == DialogResult.OK) Reload();
        }

        void DeleteSelected()
        {
            int? id = CurrentId();
            if (id == null) { MessageBox.Show(Lang.T("Chọn một người nhận.")); return; }
            string name = Convert.ToString(gridRecipients.CurrentRow.Cells["colName"].Value);
            if (MessageBox.Show(Lang.T("Xóa người nhận \"") + name + "\"?", Lang.T("Xác nhận"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                db.Execute("delete from tbl_notify_recipients where id = @id", new { id = id.Value });
                Reload();
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void gridRecipients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = gridRecipients.Columns[e.ColumnIndex].Name;
            if (col != "colEdit" && col != "colDelete") return;
            gridRecipients.CurrentCell = gridRecipients.Rows[e.RowIndex].Cells["colName"];
            if (col == "colEdit") EditSelected(); else DeleteSelected();
        }

        private void gridRecipients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && canEdit && !(gridRecipients.Columns[e.ColumnIndex] is DataGridViewImageColumn)) EditSelected();
        }

        private void gridRecipients_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && gridRecipients.Columns[e.ColumnIndex].Name == "colStt") e.Value = (e.RowIndex + 1).ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { ApplyFilter(); }

        void ApplyFilter()
        {
            var view = (gridRecipients.DataSource as System.Data.DataTable)?.DefaultView;
            if (view == null) return;
            string kw = (txtSearch.Text ?? "").Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
            view.RowFilter = kw.Length == 0 ? "" :
                "full_name like '%" + kw + "%' or unit like '%" + kw + "%' or email like '%" + kw + "%' or phone like '%" + kw + "%' or zalo_user_id like '%" + kw + "%'";
            lblCount.Text = Lang.T("Tổng số: ") + gridRecipients.Rows.Count + Lang.T(" người nhận");
        }

        private void btnTestEmail_Click(object sender, EventArgs e) { QueueTest("email"); }
        private void btnTestZalo_Click(object sender, EventArgs e) { QueueTest("zalo"); }

        /// <summary>Thử gửi cho người nhận đang chọn qua một kênh (xem kết quả ở nhật ký).</summary>
        void QueueTest(string channel)
        {
            int? id = CurrentId();
            if (id == null) { MessageBox.Show(Lang.T("Chọn một người nhận.")); return; }
            try
            {
                int n = db.Execute(@"insert into tbl_notify_queue (source, channel, recipient_id, to_address, subject, body)
                                     select 'manual', @ch, r.id, case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end, 'THU NGHIEM CMS-AIS', 'Tin nhan thu tu CMS-AIS'
                                     from tbl_notify_recipients r
                                     where r.id = @id and coalesce(case @ch when 'email' then r.email when 'zalo' then r.zalo_user_id else r.phone end, '') <> ''",
                    new { ch = channel, id = id.Value });
                MessageBox.Show(n > 0 ? Lang.T("Đã xếp vào hàng đợi, máy gửi (CMS-AIS) sẽ gửi trong vài giây.") : Lang.T("Người nhận chưa có thông tin cho kênh này."));
            }
            catch (Exception ex) { MessageBox.Show(UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
