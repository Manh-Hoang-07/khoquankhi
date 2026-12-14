using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SilverSea.Untilities;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Operations
{
    /// <summary>Báo cáo log hệ thống: chọn thời gian (chọn nhanh / theo kỳ / tùy chọn), lọc theo tài khoản và nội dung.</summary>
    public partial class frmBCLogHeThong : Form
    {
        static bool En { get { return ReportText.En; } }
        static string T(string vi, string en) { return En ? en : vi; }

        readonly List<string> userLogins = new List<string>();   // userLogins[i] = tên đăng nhập của mục i+1 trong cbxUser (mục 0 = tất cả)
        private string printTitle1 = "";
        private string printTitle2 = "";

        public frmBCLogHeThong()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu nếu không có quyền

            if (En)
            {
                Text = "System log report";
                STM_KhaiThac_AnNinh.Controls.Common.AppTheme.SetPlaceholder(txtSearch, "Search by action content...");
                btnFind.Text = "Search";
                btnXuatExcell.Text = "Export Excel";
                STT.HeaderText = "No.";
                NgayGio.HeaderText = "Time";
                TenDangNhap.HeaderText = "Username";
                TenDayDu.HeaderText = "Account name";
                MoTa.HeaderText = "Action";
            }
        }

        private void frmBaoCaoLog_Load(object sender, EventArgs e)
        {
            dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp dữ liệu

            cbxUser.Items.Add(T("Tất cả tài khoản", "All accounts"));
            try
            {
                foreach (var u in AppState.configs.VisibleUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    cbxUser.Items.Add(string.IsNullOrEmpty(u.Name) ? u.Login : u.Name + " (" + u.Login + ")");
                    userLogins.Add(u.Login);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmBaoCaoLog_Load", ex);
            }
            cbxUser.SelectedIndex = 0;
            UpdateCount(0);
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnFind_Click(btnFind, EventArgs.Empty);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!time.IsValid)
            {
                MessageBox.Show(T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                DateTime dateFrom = time.From, dateTo = time.To;
                string login = cbxUser.SelectedIndex > 0 ? userLogins[cbxUser.SelectedIndex - 1] : "";

                printTitle1 = T("Từ ", "From ") + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + T(" đến ", " to ") + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                printTitle2 = cbxUser.SelectedIndex > 0 ? T("Tài khoản: ", "Account: ") + cbxUser.Text : "";

                DataTable dtLog = AppState.configs.Repo.Reports.Logs(dateFrom, dateTo, login, (txtSearch.Text ?? "").Trim(), true);
                baoCaoLog(dataGridView, dtLog);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnFind_Click", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void baoCaoLog(DataGridView dataGridView, DataTable dt)
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridView.BulkUpdate(() => baoCaoLogCore(dataGridView, dt));
            dataGridView.ClearSelection();
            UpdateCount(dataGridView.RowCount);
        }

        private void baoCaoLogCore(DataGridView dataGridView, DataTable dt)
        {
            try
            {
                dataGridView.Rows.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];
                        dataGridView.Rows.Add((i + 1).ToString(), Convert.ToDateTime(dtr["ngayGio"].ToString()).ToString("dd/MM/yyyy HH:mm:ss"), dtr["tenDangNhap"].ToString(), dtr["tenDayDu"].ToString(), dtr["moTa"].ToString());
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong baoCaoLogCore", ex);
            }
        }

        void UpdateCount(int n)
        {
            lblCount.Text = En ? "Total: " + n + " record(s)" : "Tổng số: " + n + " bản ghi";
        }

        private void btnXuatExcell_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            if (dataGridView.RowCount == 0)
            {
                MessageBox.Show(T("Không có dữ liệu để xuất. Hãy bấm Tìm kiếm trước.", "No data to export. Please view the report first."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ExportDGV.PrintTitle = T("BÁO CÁO LOG HỆ THỐNG", "SYSTEM LOG REPORT");
            ExportDGV.PrintTitleDetail1 = printTitle1;
            ExportDGV.PrintTitleDetail2 = printTitle2;
            ExportDGV.IsLanscape = true;
            ExportDGV.HeaderHeight = 30;
            ExportDGV.DisplayPrintOption = true;
            ExportDGV.PrintDateTime = true;
            ExportDGV.PrintNotice = false;
            ExportDGV.FitToPageWidth = false;
            ExportDGV.CompanyName = AppState.configs.companyName;
            ExportDGV.CompanyAddress = AppState.configs.companyAddress;
            ExportDGV.Export(dataGridView);
        }
    }
}
