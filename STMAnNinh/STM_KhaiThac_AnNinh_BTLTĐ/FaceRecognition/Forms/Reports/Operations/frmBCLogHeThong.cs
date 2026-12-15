using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SilverSea.Untilities;
using STM_Shared.Reports;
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
        readonly List<string> roleCodes = new List<string>();     // roleCodes[i] = mã vai trò của mục i+1 trong cbxRole (mục 0 = tất cả)
        static readonly string[] categoryCodes = { "auth", "app", "screen", "report", "user", "role", "employee", "vehicle", "point", "camera", "config", "data", "device" };   // ứng với mục i+1 trong cbxCategory
        static readonly string[] resultCodes = { "ok", "fail", "denied" };

        static string CategoryLabel(string c)
        {
            switch (c)
            {
                case "auth": return T("Xác thực", "Authentication");
                case "app": return T("Chương trình", "Application");
                case "screen": return T("Màn hình", "Screen");
                case "report": return T("Báo cáo", "Report");
                case "user": return T("Tài khoản", "Account");
                case "role": return T("Vai trò", "Role");
                case "employee": return T("Nhân viên", "Employee");
                case "vehicle": return T("Phương tiện", "Vehicle");
                case "point": return T("Điểm giám sát", "Monitoring point");
                case "camera": return "Camera";
                case "config": return T("Cấu hình", "Settings");
                case "data": return T("Dữ liệu", "Data");
                case "device": return T("Thiết bị", "Device");
                default: return c ?? "";
            }
        }

        static string ResultLabel(string r)
        {
            switch (r)
            {
                case "ok": return T("Thành công", "Success");
                case "fail": return T("Thất bại", "Failed");
                case "denied": return T("Bị từ chối", "Denied");
                default: return r ?? "";
            }
        }

        static string ModuleLabel(string m)
        {
            switch (m)
            {
                case "anninh_xuly": return "CMS-AIS";
                case "anninh_khaithac": return T("Khai thác", "Exploitation");
                default: return m ?? "";
            }
        }

        // kết quả và điều kiện của lần tìm gần nhất, dùng khi xuất file
        readonly List<ReportRow> exportRows = new List<ReportRow>();
        readonly List<string> exportConditions = new List<string>();
        DateTime searchFrom, searchTo;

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
                btnXuatExcell.Text = "Export file ▾";
                STT.HeaderText = "No.";
                NgayGio.HeaderText = "Time";
                TenDangNhap.HeaderText = "Username";
                TenDayDu.HeaderText = "Account name";
                MoTa.HeaderText = "Action";
                VaiTro.HeaderText = "Role";
                PhanMem.HeaderText = "Software";
                Nhom.HeaderText = "Group";
                HanhDong.HeaderText = "Action code";
                KetQua.HeaderText = "Result";
            }
        }

        private void frmBaoCaoLog_Load(object sender, EventArgs e)
        {
            dataGridView.EnableDoubleBuffer();   // bớt nháy khi cuộn và nạp dữ liệu

            cbxUser.Items.Add(T("Tất cả tài khoản", "All accounts"));
            try
            {
                foreach (var u in AccessManager.VisibleUsers().OrderBy(x => x.Name, StringComparer.CurrentCulture))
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

            cbxRole.Items.Add(T("Tất cả vai trò", "All roles"));
            try
            {
                foreach (var r in AccessManager.VisibleRoles().OrderBy(x => x.Name, StringComparer.CurrentCulture))
                {
                    cbxRole.Items.Add(r.Name);
                    roleCodes.Add(r.Code);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi nạp vai trò trong frmBaoCaoLog_Load", ex);
            }
            cbxRole.SelectedIndex = 0;
            cbxCategory.Items.Add(T("Tất cả nhóm thao tác", "All action groups"));
            foreach (string c in categoryCodes) cbxCategory.Items.Add(CategoryLabel(c));
            cbxCategory.SelectedIndex = 0;
            cbxResult.Items.Add(T("Mọi kết quả", "Any result"));
            foreach (string r in resultCodes) cbxResult.Items.Add(ResultLabel(r));
            cbxResult.SelectedIndex = 0;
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

                searchFrom = dateFrom; searchTo = dateTo;
                string keyword = (txtSearch.Text ?? "").Trim();
                string roleCode = cbxRole.SelectedIndex > 0 ? roleCodes[cbxRole.SelectedIndex - 1] : "";
                string category = cbxCategory.SelectedIndex > 0 ? categoryCodes[cbxCategory.SelectedIndex - 1] : "";
                string result = cbxResult.SelectedIndex > 0 ? resultCodes[cbxResult.SelectedIndex - 1] : "";
                ActivityLog.RecordReportView(this, dateFrom, dateTo, PermissionGuard.SystemLogView, new { account = login, role = roleCode, category = category, result = result, keyword = keyword });
                exportConditions.Clear();
                if (cbxUser.SelectedIndex > 0) exportConditions.Add(T("Tài khoản: ", "Account: ") + cbxUser.Text);
                if (roleCode != "") exportConditions.Add(T("Vai trò: ", "Role: ") + cbxRole.Text);
                if (category != "") exportConditions.Add(T("Nhóm thao tác: ", "Action group: ") + cbxCategory.Text);
                if (result != "") exportConditions.Add(T("Kết quả: ", "Result: ") + cbxResult.Text);
                if (keyword != "") exportConditions.Add(T("Nội dung chứa: ", "Action contains: ") + keyword);

                DataTable dtLog = AppState.configs.Repo.Reports.Logs(dateFrom, dateTo, login, keyword, true, roleCode, category, result);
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
                exportRows.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];
                        DateTime at = Convert.ToDateTime(dtr["ngayGio"].ToString());
                        string login = dtr["tenDangNhap"].ToString(), name = dtr["tenDayDu"].ToString(), action = dtr["moTa"].ToString();
                        string role = Str(dtr, "RoleName"), module = ModuleLabel(Str(dtr, "Module")), group = CategoryLabel(Str(dtr, "Category"));
                        string code = Str(dtr, "Action"), result = ResultLabel(Str(dtr, "Result")), detail = Str(dtr, "Detail"), target = Str(dtr, "Target"), perm = Str(dtr, "Permission");
                        int row = dataGridView.Rows.Add((i + 1).ToString(), at.ToString("dd/MM/yyyy HH:mm:ss"), login, name, role, module, group, code, result, action);
                        var tip = new List<string>();
                        if (target != "") tip.Add(T("Đối tượng: ", "Target: ") + target);
                        if (perm != "") tip.Add(T("Quyền: ", "Permission: ") + perm);
                        if (detail != "") tip.Add(detail);
                        if (tip.Count > 0) dataGridView.Rows[row].Cells["MoTa"].ToolTipText = string.Join("\n", tip);
                        exportRows.Add(new ReportRow { [ReportField.Time] = at, [ReportField.UserName] = login, [ReportField.AccountName] = name, [ReportField.Role] = role, [ReportField.Module] = module, [ReportField.Category] = group, [ReportField.ActionCode] = code, [ReportField.Result] = result, [ReportField.Action] = action });
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong baoCaoLogCore", ex);
            }
        }

        static string Str(DataRow r, string col)
        {
            return r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToString(r[col]) : "";
        }

        void UpdateCount(int n)
        {
            lblCount.Text = En ? "Total: " + n + " record(s)" : "Tổng số: " + n + " bản ghi";
        }

        private void btnXuatExcell_Click(object sender, EventArgs e) { menuExport.Show(btnXuatExcell, 0, btnXuatExcell.Height); }
        private void miExportExcel_Click(object sender, EventArgs e) { ExportList(ExportFormat.Excel); }
        private void miExportPdf_Click(object sender, EventArgs e) { ExportList(ExportFormat.Pdf); }
        private void miExportCsv_Click(object sender, EventArgs e) { ExportList(ExportFormat.Csv); }

        async void ExportList(ExportFormat format)
        {
            if (!PermissionGuard.Demand(PermissionGuard.ReportExport)) return;
            try
            {
                btnXuatExcell.Enabled = false;
                var rows = exportRows.ToList();   // giữ nguyên nếu người dùng tìm lại trong lúc đang xuất
                var conditions = new List<string> { T("Thời gian: ", "Time: ") + new DateRange(searchFrom, searchTo) };
                conditions.AddRange(exportConditions);
                await ReportExport.SaveEventList(this, format, T("NhatKyHeThong", "SystemLog"), rows.Count,
                    limit => ReportTemplate.Build(T("BÁO CÁO LOG HỆ THỐNG", "SYSTEM LOG REPORT"), T("Nhật ký", "Log"), conditions,
                        new[] { ReportField.Time, ReportField.UserName, ReportField.AccountName, ReportField.Role, ReportField.Module, ReportField.Category, ReportField.ActionCode, ReportField.Result, ReportField.Action },
                        rows.Take(limit ?? int.MaxValue)));
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ExportList", ex);
                MessageBox.Show(this, ex.Message);
            }
            finally
            {
                btnXuatExcell.Enabled = true;
            }
        }
    }
}
