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
using STM_KhaiThac_AnNinh.Core.Reports.Export;
using STM_KhaiThac_AnNinh.Data.Repository;

namespace STM_KhaiThac_AnNinh.Forms.Reports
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
            Lang.Apply(this);
            ApplyLanguage();
            ReportUi.StyleGrid(grid);
            StatisticsChart.Style(chart);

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

            SetGrouping(ReportPeriod.SuggestGrouping(time.From, time.To));
            UpdateModeUi();
            lblStatus.Text = ReportText.T("Chọn thời gian, cách thống kê rồi bấm Thống kê.", "Choose the time range and grouping, then press Run.");
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "STATISTICS REPORT";
            lblSource.Text = "Event type:";
            lblMode.Text = "Statistics:";
            lblGrouping.Text = "Group by:";
            lblPlate.Text = "Plate:";
            lblVehicle.Text = "Vehicle:";
            lblPlateColor.Text = "Plate color:";
            lblTop.Text = "Show top:";
            btnRun.Text = "Run";
            btnExcel.Text = "Excel";
            btnPdf.Text = "PDF";
            btnCsv.Text = "CSV";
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
        void btnExcel_Click(object sender, EventArgs e) { Export(ExportFormat.Excel); }
        void btnPdf_Click(object sender, EventArgs e) { Export(ExportFormat.Pdf); }
        void btnCsv_Click(object sender, EventArgs e) { Export(ExportFormat.Csv); }

        void txtPlate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Run();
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

        /// <summary>Cách thống kê: theo thời gian, theo camera; riêng Biển số có thêm theo từng biển số.</summary>
        void FillModes()
        {
            fillingModes = true;
            int keep = Math.Max(0, cbxMode.SelectedIndex);
            cbxMode.Items.Clear();
            cbxMode.Items.Add(ReportText.T("Theo thời gian", "By period"));
            cbxMode.Items.Add(ReportText.T("Theo camera", "By camera"));
            var s = SelectedSource;
            if (s != null && s.Kind == SourceKind.Plate) cbxMode.Items.Add(ReportText.T("Theo biển số", "By license plate"));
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
            bool byPlate = Mode == StatisticsMode.ByPlate;
            lblGrouping.Visible = cbxGrouping.Visible = Mode == StatisticsMode.ByPeriod;
            lblTop.Visible = numTop.Visible = byPlate;
            UpdatePlateRow();
        }

        void UpdatePlateRow()
        {
            var s = SelectedSource;
            platePanel.Visible = s != null && s.Kind == SourceKind.Plate;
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
                Configuration.logger.Error("Báo cáo thống kê: không đọc được danh sách camera: " + ex);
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
            if (platePanel.Visible)
            {
                f.PlateText = txtPlate.Text;
                var vt = vehicleTypes[Math.Max(0, cbxVehicleType.SelectedIndex)];
                f.VehicleTypes = vt.Value;
                f.VehicleTypeName = vt.Key;
                f.PlateColor = cbxPlateColor.SelectedIndex > 0 ? cbxPlateColor.SelectedIndex - 1 : (int?)null;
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
            int topN = (int)numTop.Value;
            Func<int, string> camName = CameraName;
            return Task.Run(() => StatisticsBuilder.Build(f, source, mode, grouping, topN, camName));
        }

        string ChartTitle(StatisticsResult r, ReportFilter f, ReportSource source)
        {
            switch (r.Mode)
            {
                case StatisticsMode.ByPlate: return ReportText.T("Biển số xuất hiện nhiều nhất", "Most frequent plates");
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
            btnRun.Enabled = btnExcel.Enabled = btnPdf.Enabled = btnCsv.Enabled = !busy;
            UseWaitCursor = busy;
            if (busy) lblStatus.Text = status;
            else if (result != null)
            {
                string s = result.Mode == StatisticsMode.ByPlate
                    ? string.Format(ReportText.T("Tổng số lượt xe: {0:#,##0}", "Total passes: {0:#,##0}"), result.GrandTotal)
                    : string.Format(ReportText.T("Tổng số sự kiện: {0:#,##0}", "Total events: {0:#,##0}"), result.GrandTotal);
                if (result.Warnings.Count > 0) s += "   —   " + ReportText.T("Thiếu số liệu: ", "Missing: ") + string.Join("; ", result.Warnings);
                lblStatus.Text = s;
            }
        }

        void ShowError(Exception ex)
        {
            Configuration.logger.Error("Báo cáo thống kê: " + ex);
            lblStatus.Text = ReportText.T("Lỗi: ", "Error: ") + ex.Message;
            MessageBox.Show(this, ReportText.T("Không lấy được số liệu thống kê:\n", "Could not compute the statistics:\n") + ex.Message,
                StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Xuất theo điều kiện đang chọn (tính lại để file khớp với điều kiện trên màn hình).</summary>
        async void Export(ExportFormat format)
        {
            ReportFilter f;
            ReportSource source;
            if (!TryBuild(out f, out source)) return;
            string baseName = ReportText.T("BaoCaoThongKe_", "Statistics_") + source.Key.Replace(':', '_') + "_" + (Mode == StatisticsMode.ByPlate ? "BienSo" : Mode == StatisticsMode.ByCamera ? "Camera" : Grouping.ToString());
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
