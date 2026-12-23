using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using STM_KhaiThac_AnNinh.Controls.Reports;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_Shared.Reports;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Common
{
    /// <summary>
    /// Báo cáo thống kê: số sự kiện theo Ngày / Tuần / Tháng / Quý / Năm, theo camera hoặc theo biển số,
    /// trong khoảng thời gian chọn nhanh hoặc tùy chọn; bảng + biểu đồ; xuất Excel / PDF (kèm biểu đồ) / CSV.
    /// </summary>
    public partial class StatisticsReportForm : Form
    {
        static readonly PeriodKind[] Groupings = { PeriodKind.Day, PeriodKind.Week, PeriodKind.Month, PeriodKind.Quarter, PeriodKind.Year };

        readonly List<ReportSource> sources = ReportSource.ForStatistics();
        readonly List<KeyValuePair<string, string[]>> vehicleTypes = PlateCodes.VehicleTypeChoices();
        readonly Dictionary<int, string> cameraNames = new Dictionary<int, string>();
        bool groupingTouched;
        bool settingGrouping;
        StatisticsResult result;
        string resultChartTitle;
        int session;

        public StatisticsReportForm()
        {
            InitializeComponent();
            grid.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            ApplyLanguage();
            ReportUi.StyleGrid(grid);
            StatisticsChart.Style(chart);

            PermissionGuard.ApplyTo(this);   // ẩn nút xuất file nếu không có quyền
            // nút Thống kê thẳng hàng với các ô (bỏ qua chiều cao nhãn phía trên ô)
            btnRun.Margin = new Padding(btnRun.Margin.Left, lblSource.PreferredHeight + lblSource.Margin.Vertical, 0, btnRun.Margin.Bottom);
            // chỉ thống kê một loại sự kiện mỗi lần
            foreach (var s in sources) cbxSource.Items.Add(s.Name);
            if (cbxSource.Items.Count > 0) cbxSource.SelectedIndex = 0;
            FillModes();
            foreach (var g in Groupings) cbxGrouping.Items.Add(ReportPeriod.KindName(g));
            cbxCamera.Items.Add(ReportText.T("Tất cả camera", "All cameras"));
            cbxCamera.SelectedIndex = 0;
            foreach (var v in vehicleTypes) cbxVehicleType.Items.Add(v.Key);
            cbxVehicleType.SelectedIndex = 0;
            cbxPlateColor.Items.Add(ReportText.T("Tất cả", "All"));
            for (int c = 0; c <= 3; c++) cbxPlateColor.Items.Add(PlateCodes.PlateColorName(c));
            cbxPlateColor.SelectedIndex = 0;
            foreach (var v in PlateCodes.PlateFormatChoices) cbxPlateFormat.Items.Add(PlateCodes.PlateFormatName(v));
            cbxPlateFormat.SelectedIndex = 0;

            SetGrouping(ReportPeriod.SuggestGrouping(time.From, time.To));
            UpdateModeUi();
            lblStatus.Text = ReportText.T("Chọn thời gian, cách thống kê rồi bấm Thống kê.", "Choose the time range and grouping, then press Run.");
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "STATISTICS REPORT";
            lblSource.Text = "Event type";
            lblMode.Text = "Statistics";
            lblGrouping.Text = "Group by";
            lblVehicle.Text = "Vehicle";
            lblPlateColor.Text = "Plate color";
            lblPlateFormat.Text = "Plate format";
            btnRun.Text = "Run";
            btnExport.Text = "Export";
            toolTip.SetToolTip(btnExport, "Export data to a file");
        }

        void cbxGrouping_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!settingGrouping) groupingTouched = true;
        }

        void time_RangeChanged(object sender, EventArgs e)
        {
            // chưa tự chọn mức gom thì gợi ý theo độ dài khoảng thời gian
            if (!groupingTouched && time.IsValid) SetGrouping(ReportPeriod.SuggestGrouping(time.From, time.To));
        }

        void cbxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!fillingModes) UpdateModeUi();
        }

        void cbxSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillModes();
            UpdateModeUi();
        }

        void btnRun_Click(object sender, EventArgs e) { Run(); }
        void btnExport_Click(object sender, EventArgs e) { menuExport.Show(btnExport, 0, btnExport.Height); }
        void miExcel_Click(object sender, EventArgs e) { Export(ExportFormat.Excel); }
        void miPdf_Click(object sender, EventArgs e) { Export(ExportFormat.Pdf); }
        void miCsv_Click(object sender, EventArgs e) { Export(ExportFormat.Csv); }
        void DropDownButton_Paint(object sender, PaintEventArgs e) { ReportUi.DrawDropDownArrow(sender, e); }
        void pnlTop_Paint(object sender, PaintEventArgs e) { ReportUi.DrawBottomLine(pnlTop, e.Graphics); }

        /// <summary>Hàng ô lọc trải hết bề ngang (nút Xuất file sát mép phải), hẹp thì tự xuống dòng.</summary>
        void pnlTop_SizeChanged(object sender, EventArgs e) { LayoutRow(); }

        void LayoutRow()
        {
            if (tblRow == null) return;
            int w = Math.Max(400, pnlTop.ClientSize.Width - pnlTop.Padding.Horizontal);
            int fieldsMax = Math.Max(200, w - flowTools.Width - flowTools.Margin.Horizontal);
            flowFields.MaximumSize = new Size(fieldsMax, 0);
            int h = Math.Max(flowFields.GetPreferredSize(new Size(fieldsMax, 0)).Height, flowTools.Height + flowTools.Margin.Vertical);
            var size = new Size(w, h);
            if (tblRow.Size == size) return;
            tblRow.Size = size;
            pnlTop.Invalidate();
            if (IsHandleCreated) BeginInvoke(new Action(() => { flowRoot.PerformLayout(); pnlTop.PerformLayout(); PerformLayout(); }));
        }


        void StatisticsReportForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F5) Run();
        }

        bool fillingModes;

        /// <summary>Loại đang chọn (null nếu không có loại nào bật).</summary>
        ReportSource SelectedSource
        {
            get { return cbxSource.SelectedIndex >= 0 && cbxSource.SelectedIndex < sources.Count ? sources[cbxSource.SelectedIndex] : null; }
        }

        /// <summary>Cách thống kê: theo thời gian hoặc theo camera.</summary>
        void FillModes()
        {
            fillingModes = true;
            int keep = Math.Max(0, cbxMode.SelectedIndex);
            cbxMode.Items.Clear();
            cbxMode.Items.Add(ReportText.T("Theo thời gian", "By period"));
            cbxMode.Items.Add(ReportText.T("Theo camera", "By camera"));
            cbxMode.SelectedIndex = Math.Min(keep, cbxMode.Items.Count - 1);
            fillingModes = false;
        }

        StatisticsMode Mode { get { return (StatisticsMode)Math.Max(0, cbxMode.SelectedIndex); } }

        PeriodKind Grouping { get { return Groupings[Math.Max(0, cbxGrouping.SelectedIndex)]; } }

        void SetGrouping(PeriodKind k)
        {
            int i = Array.IndexOf(Groupings, k);
            if (i < 0) i = 0;
            settingGrouping = true;
            cbxGrouping.SelectedIndex = i;
            settingGrouping = false;
        }

        void UpdateModeUi()
        {
            fieldGrouping.Visible = Mode == StatisticsMode.ByPeriod;
            fieldVehicle.Visible = fieldPlateColor.Visible = fieldPlateFormat.Visible = PlateFilters;
            // hiện lại control chưa có handle thì WinForms đẩy nó xuống cuối danh sách: xếp lại đúng thứ tự
            Control[] order = { fieldSource, fieldMode, fieldGrouping, fieldCamera, fieldVehicle, fieldPlateColor, fieldPlateFormat, btnRun };
            for (int i = 0; i < order.Length; i++) flowFields.Controls.SetChildIndex(order[i], i);
            LayoutRow();
        }

        /// <summary>Loại đang chọn là biển số: có thêm ô loại xe / màu biển / định dạng biển.</summary>
        bool PlateFilters
        {
            get { var s = SelectedSource; return s != null && s.Kind == SourceKind.Plate; }
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            split.SplitterDistance = Math.Max(150, split.Height / 2);
            try
            {
                var list = await Task.Run(() => new StatisticsRepository(AppState.configs.db).Cameras());
                if (IsDisposed) return;
                cameraNames.Clear();
                foreach (var c in list) cameraNames[c.Id] = c.Name;
                cbxCamera.BeginUpdate();
                while (cbxCamera.Items.Count > 1) cbxCamera.Items.RemoveAt(1);
                foreach (var c in list) cbxCamera.Items.Add(c);
                cbxCamera.EndUpdate();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo thống kê: không đọc được danh sách camera", ex);
            }
        }

        string CameraName(int id)
        {
            string n;
            return cameraNames.TryGetValue(id, out n) ? n : (id > 0 ? "Camera " + id : "");
        }

        /// <summary>Điều kiện hiện tại; null (kèm thông báo) nếu chưa hợp lệ.</summary>
        bool TryBuild(out ReportFilter f, out ReportSource source)
        {
            f = null;
            source = SelectedSource;
            if (!time.IsValid)
            {
                Warn(ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."));
                return false;
            }
            if (source == null)
            {
                Warn(ReportText.T("Chưa có loại sự kiện nào để thống kê.", "There is no event type to report."));
                return false;
            }
            var cam = cbxCamera.SelectedItem as ReportCamera;
            f = new ReportFilter
            {
                From = time.From,
                To = time.To,
                Source = ReportSource.Plate,
                CameraId = cam == null ? (int?)null : cam.Id,
                CameraName = cam == null ? null : cam.Name,
            };
            if (PlateFilters)
            {
                var vt = vehicleTypes[Math.Max(0, cbxVehicleType.SelectedIndex)];
                f.VehicleTypes = vt.Value;
                f.VehicleTypeName = vt.Key;
                f.PlateColor = cbxPlateColor.SelectedIndex > 0 ? cbxPlateColor.SelectedIndex - 1 : (int?)null;
                f.PlateFormatValid = PlateCodes.PlateFormatChoices[Math.Max(0, cbxPlateFormat.SelectedIndex)];
            }
            return true;
        }

        void Warn(string msg)
        {
            MessageBox.Show(this, msg, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        Task<StatisticsResult> Compute(ReportFilter f, ReportSource source)
        {
            var mode = Mode;
            var grouping = Grouping;
            Func<int, string> camName = CameraName;
            return Task.Run(() => StatisticsBuilder.Build(f, source, mode, grouping, camName));
        }

        string ChartTitle(StatisticsResult r, ReportFilter f, ReportSource source)
        {
            switch (r.Mode)
            {
                case StatisticsMode.ByCamera: return source.Name + ReportText.T(" - theo camera", " - by camera");
                default: return source.Name + ReportText.T(" - theo ", " - by ") + ReportPeriod.KindName(Grouping).ToLowerInvariant() + " (" + new DateRange(f.From, f.To) + ")";
            }
        }

        async void Run()
        {
            ReportFilter f;
            ReportSource source;
            if (!TryBuild(out f, out source)) return;
            int my = ++session;
            SetBusy(true, ReportText.T("Đang thống kê...", "Computing..."));
            try
            {
                var r = await Compute(f, source);
                if (my != session) return;
                result = r;
                resultChartTitle = ChartTitle(r, f, source);
                ShowResult(r);
            }
            catch (Exception ex)
            {
                if (my == session) ShowError(ex);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        void ShowResult(StatisticsResult r)
        {
            var t = r.Table;
            grid.SuspendLayout();
            grid.Rows.Clear();
            grid.Columns.Clear();
            for (int c = 0; c < t.Columns.Count; c++)
            {
                var col = t.Columns[c];
                var gc = new DataGridViewTextBoxColumn
                {
                    HeaderText = col.Header,
                    FillWeight = col.Width * 100,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                };
                gc.DefaultCellStyle.Alignment = col.AlignRight ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
                grid.Columns.Add(gc);
            }
            var rows = new List<DataGridViewRow>();
            foreach (var values in t.Rows) rows.Add(MakeRow(values));
            if (t.TotalRow != null)
            {
                var total = MakeRow(t.TotalRow);
                total.DefaultCellStyle.Font = ReportUi.BoldFont;
                total.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                rows.Add(total);
            }
            grid.Rows.AddRange(rows.ToArray());
            grid.ResumeLayout();
            StatisticsChart.Fill(chart, r, resultChartTitle);
        }

        DataGridViewRow MakeRow(object[] values)
        {
            var row = new DataGridViewRow();
            row.CreateCells(grid);
            for (int c = 0; c < values.Length && c < row.Cells.Count; c++) row.Cells[c].Value = ReportTable.FormatCell(values[c]);
            return row;
        }

        void SetBusy(bool busy, string status)
        {
            btnRun.Enabled = btnExport.Enabled = !busy;
            UseWaitCursor = busy;
            if (busy) lblStatus.Text = status;
            else if (result != null)
            {
                string s = string.Format(ReportText.T("Tổng số sự kiện: {0:#,##0}", "Total events: {0:#,##0}"), result.GrandTotal);
                if (result.Warnings.Count > 0) s += "   —   " + ReportText.T("Thiếu số liệu: ", "Missing: ") + string.Join("; ", result.Warnings);
                lblStatus.Text = s;
            }
        }

        void ShowError(Exception ex)
        {
            AppLog.Add(LogType.Error, LogModule.UI, "Báo cáo thống kê", ex);
            lblStatus.Text = ReportText.T("Lỗi: ", "Error: ") + UserError.Text(ex);
            MessageBox.Show(this, ReportText.T("Không lấy được số liệu thống kê:\n", "Could not compute the statistics:\n") + UserError.Text(ex),
                StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Xuất theo điều kiện đang chọn (tính lại để file khớp với điều kiện trên màn hình).</summary>
        async void Export(ExportFormat format)
        {
            ReportFilter f;
            ReportSource source;
            if (!TryBuild(out f, out source)) return;
            string baseName = ReportText.T("BaoCaoThongKe_", "Statistics_") + source.Key.Replace(':', '_') + "_" + (Mode == StatisticsMode.ByCamera ? "Camera" : Grouping.ToString());
            string path = ReportExport.AskPath(this, format, baseName);
            if (path == null) return;

            int my = ++session;
            SetBusy(true, ReportText.T("Đang thống kê...", "Computing..."));
            try
            {
                var r = await Compute(f, source);
                if (my != session) return;
                result = r;
                resultChartTitle = ChartTitle(r, f, source);
                ShowResult(r);
                if (r.Table.Rows.Count == 0)
                {
                    MessageBox.Show(this, ReportText.T("Không có dữ liệu để xuất.", "There is no data to export."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                lblStatus.Text = ReportText.T("Đang ghi file...", "Writing file...");
                if (format != ExportFormat.Csv && r.GrandTotal > 0) r.Table.Chart = StatisticsChart.Render(r, resultChartTitle);
                await Task.Run(() => ReportExport.Save(new[] { r.Table }, format, path));
                if (my == session) SetBusy(false, null);
                ReportExport.AskOpen(this, path);
            }
            catch (Exception ex)
            {
                if (my == session) ShowError(ex);
            }
            finally
            {
                if (my == session) SetBusy(false, null);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            session++;
            base.OnFormClosed(e);
        }
    }
}
