using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using STM_AnNinh.Controls.Reports;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Core.Reports.Export;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Forms.Reports
{
    /// <summary>
    /// Báo cáo thống kê: số sự kiện theo Ngày / Tuần / Tháng / Quý / Năm, theo camera hoặc theo biển số,
    /// trong khoảng thời gian chọn nhanh hoặc tùy chọn; bảng + biểu đồ; xuất Excel / PDF (kèm biểu đồ) / CSV.
    /// </summary>
    public class StatisticsReportForm : Form
    {
        static readonly PeriodKind[] Groupings = { PeriodKind.Day, PeriodKind.Week, PeriodKind.Month, PeriodKind.Quarter, PeriodKind.Year };

        readonly TimeRangePicker time = new TimeRangePicker();
        readonly ComboBox cbxMode = ReportUi.Combo(150);
        readonly ComboBox cbxGrouping = ReportUi.Combo(100);
        readonly Label lblGrouping = ReportUi.FieldLabel(ReportText.T("Gom theo:", "Group by:"));
        readonly ComboBox cbxCamera = ReportUi.Combo(200);
        readonly FlowLayoutPanel sourcePanel = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Margin = new Padding(0, 4, 0, 0), MaximumSize = new Size(1100, 0) };
        readonly List<CheckBox> sourceChecks = new List<CheckBox>();
        readonly FlowLayoutPanel platePanel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 0) };
        readonly TextBox txtPlate = new TextBox { Width = 120, Margin = new Padding(2, 3, 2, 0), CharacterCasing = CharacterCasing.Upper };
        readonly ComboBox cbxVehicleType = ReportUi.Combo(130);
        readonly ComboBox cbxPlateColor = ReportUi.Combo(90);
        readonly Label lblTop = ReportUi.FieldLabel(ReportText.T("Số biển hiển thị:", "Show top:"));
        readonly NumericUpDown numTop = new NumericUpDown { Minimum = 10, Maximum = 10000, Increment = 50, Value = 100, Width = 70, Margin = new Padding(2, 3, 2, 0), ThousandsSeparator = true };
        readonly Button btnRun = ReportUi.PrimaryButton(ReportText.T("Thống kê", "Run"), 100);
        readonly Button btnExcel = ReportUi.Button(ReportText.T("Xuất Excel", "Excel"), 90);
        readonly Button btnPdf = ReportUi.Button(ReportText.T("Xuất PDF", "PDF"), 90);
        readonly Button btnCsv = ReportUi.Button(ReportText.T("Xuất CSV", "CSV"), 90);

        readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill };
        readonly Chart chart = StatisticsChart.Create();
        readonly SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        readonly Label lblStatus = new Label { Dock = DockStyle.Bottom, Height = 26, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0), BackColor = Color.FromArgb(240, 240, 240) };

        readonly List<KeyValuePair<string, string[]>> vehicleTypes = PlateCodes.VehicleTypeChoices();
        readonly Dictionary<int, string> cameraNames = new Dictionary<int, string>();
        bool groupingTouched;
        bool settingGrouping;
        StatisticsResult result;
        string resultChartTitle;
        int session;

        public StatisticsReportForm()
        {
            ReportUi.StyleForm(this, ReportText.T("BÁO CÁO THỐNG KÊ", "STATISTICS REPORT"));

            var top = new Panel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 6, 8, 4) };
            var root = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(8, 6), FlowDirection = FlowDirection.TopDown, WrapContents = false };
            root.Controls.Add(time);

            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 0) };
            row.Controls.Add(FirstLabel(ReportText.T("Thống kê:", "Statistics:")));
            cbxMode.Items.Add(ReportText.T("Theo thời gian", "By period"));
            cbxMode.Items.Add(ReportText.T("Theo camera", "By camera"));
            if (StaticPool.isCoBienSo) cbxMode.Items.Add(ReportText.T("Theo biển số", "By license plate"));
            cbxMode.SelectedIndex = 0;
            row.Controls.Add(cbxMode);
            row.Controls.Add(lblGrouping);
            foreach (var g in Groupings) cbxGrouping.Items.Add(ReportPeriod.KindName(g));
            row.Controls.Add(cbxGrouping);
            row.Controls.Add(ReportUi.FieldLabel(ReportText.T("Camera:", "Camera:")));
            cbxCamera.Items.Add(ReportText.T("Tất cả camera", "All cameras"));
            cbxCamera.SelectedIndex = 0;
            row.Controls.Add(cbxCamera);
            root.Controls.Add(row);

            // loại sự kiện: mỗi loại một cột của bảng
            sourcePanel.Controls.Add(FirstLabel(ReportText.T("Loại sự kiện:", "Event types:")));
            var all = new CheckBox { Text = ReportText.T("Tất cả", "All"), AutoSize = true, Checked = true, Margin = new Padding(2, 4, 8, 0), Font = ReportUi.BoldFont };
            sourcePanel.Controls.Add(all);
            foreach (var s in ReportSource.ForStatistics())
            {
                var c = new CheckBox { Text = s.Name, Tag = s, AutoSize = true, Checked = true, Margin = new Padding(2, 4, 6, 0) };
                c.CheckedChanged += (o, e) => { if (!settingAll) { settingAll = true; all.Checked = sourceChecks.All(x => x.Checked); settingAll = false; } UpdatePlateRow(); };
                sourceChecks.Add(c);
                sourcePanel.Controls.Add(c);
            }
            all.CheckedChanged += (o, e) => { if (settingAll) return; settingAll = true; foreach (var c in sourceChecks) c.Checked = all.Checked; settingAll = false; UpdatePlateRow(); };
            root.Controls.Add(sourcePanel);

            platePanel.Controls.Add(FirstLabel(ReportText.T("Biển số:", "Plate:")));
            platePanel.Controls.Add(txtPlate);
            platePanel.Controls.Add(ReportUi.FieldLabel(ReportText.T("Loại xe:", "Vehicle:")));
            foreach (var v in vehicleTypes) cbxVehicleType.Items.Add(v.Key);
            cbxVehicleType.SelectedIndex = 0;
            platePanel.Controls.Add(cbxVehicleType);
            platePanel.Controls.Add(ReportUi.FieldLabel(ReportText.T("Màu biển:", "Plate color:")));
            cbxPlateColor.Items.Add(ReportText.T("Tất cả", "All"));
            for (int c = 0; c <= 3; c++) cbxPlateColor.Items.Add(PlateCodes.PlateColorName(c));
            cbxPlateColor.SelectedIndex = 0;
            platePanel.Controls.Add(cbxPlateColor);
            platePanel.Controls.Add(lblTop);
            platePanel.Controls.Add(numTop);
            root.Controls.Add(platePanel);

            var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 6, 0, 0) };
            buttons.Controls.Add(btnRun);
            buttons.Controls.Add(btnExcel);
            buttons.Controls.Add(btnPdf);
            buttons.Controls.Add(btnCsv);
            root.Controls.Add(buttons);
            top.Controls.Add(root);

            ReportUi.StyleGrid(grid);
            grid.AllowUserToOrderColumns = false;
            chart.Dock = DockStyle.Fill;
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(chart);
            split.Panel2.BackColor = Color.White;

            Controls.Add(split);
            Controls.Add(lblStatus);
            Controls.Add(top);
            Controls.Add(ReportUi.TitleBar(Text));

            SetGrouping(ReportPeriod.SuggestGrouping(time.From, time.To));
            cbxGrouping.SelectedIndexChanged += (s, e) => { if (!settingGrouping) groupingTouched = true; };
            time.RangeChanged += (s, e) =>
            {
                // chưa tự chọn mức gom thì gợi ý theo độ dài khoảng thời gian
                if (!groupingTouched && time.IsValid) SetGrouping(ReportPeriod.SuggestGrouping(time.From, time.To));
            };
            cbxMode.SelectedIndexChanged += (s, e) => UpdateModeUi();
            btnRun.Click += (s, e) => Run();
            txtPlate.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Run(); } };
            btnExcel.Click += (s, e) => Export(ExportFormat.Excel);
            btnPdf.Click += (s, e) => Export(ExportFormat.Pdf);
            btnCsv.Click += (s, e) => Export(ExportFormat.Csv);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); else if (e.KeyCode == Keys.F5) Run(); };
            UpdateModeUi();
            lblStatus.Text = ReportText.T("Chọn thời gian, cách thống kê rồi bấm Thống kê.", "Choose the time range and grouping, then press Run.");
        }

        bool settingAll;

        static Label FirstLabel(string text)
        {
            var l = ReportUi.FieldLabel(text, 80);
            l.Margin = new Padding(0, 2, 2, 0);
            return l;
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
            sourcePanel.Visible = !byPlate;
            lblTop.Visible = numTop.Visible = byPlate;
            UpdatePlateRow();
        }

        void UpdatePlateRow()
        {
            platePanel.Visible = Mode == StatisticsMode.ByPlate || SelectedSources().Any(s => s.Kind == SourceKind.Plate);
        }

        List<ReportSource> SelectedSources()
        {
            return sourceChecks.Where(c => c.Checked).Select(c => (ReportSource)c.Tag).ToList();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            split.SplitterDistance = Math.Max(150, split.Height / 2);
            try
            {
                var list = await Task.Run(() => AppState.configs.Repo.Reports.Cameras());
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
        bool TryBuild(out ReportFilter f, out List<ReportSource> sources)
        {
            f = null;
            sources = SelectedSources();
            if (!time.IsValid)
            {
                Warn(ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc.", "Start time must be before end time."));
                return false;
            }
            if (Mode != StatisticsMode.ByPlate && sources.Count == 0)
            {
                Warn(ReportText.T("Hãy chọn ít nhất một loại sự kiện.", "Select at least one event type."));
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

        Task<StatisticsResult> Compute(ReportFilter f, List<ReportSource> sources)
        {
            var mode = Mode;
            var grouping = Grouping;
            int topN = (int)numTop.Value;
            Func<int, string> camName = CameraName;
            return Task.Run(() => StatisticsBuilder.Build(f, sources, mode, grouping, topN, camName));
        }

        string ChartTitle(StatisticsResult r, ReportFilter f)
        {
            switch (r.Mode)
            {
                case StatisticsMode.ByPlate: return ReportText.T("Biển số xuất hiện nhiều nhất", "Most frequent plates");
                case StatisticsMode.ByCamera: return ReportText.T("Số sự kiện theo camera", "Events by camera");
                default: return ReportText.T("Số sự kiện theo ", "Events by ") + ReportPeriod.KindName(Grouping).ToLowerInvariant() + " (" + new DateRange(f.From, f.To) + ")";
            }
        }

        async void Run()
        {
            ReportFilter f;
            List<ReportSource> sources;
            if (!TryBuild(out f, out sources)) return;
            int my = ++session;
            SetBusy(true, ReportText.T("Đang thống kê...", "Computing..."));
            try
            {
                var r = await Compute(f, sources);
                if (my != session) return;
                result = r;
                resultChartTitle = ChartTitle(r, f);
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
            List<ReportSource> sources;
            if (!TryBuild(out f, out sources)) return;
            string baseName = ReportText.T("BaoCaoThongKe_", "Statistics_") + (Mode == StatisticsMode.ByPlate ? "BienSo" : Mode == StatisticsMode.ByCamera ? "Camera" : Grouping.ToString());
            string path = ReportExport.AskPath(this, format, baseName);
            if (path == null) return;

            int my = ++session;
            SetBusy(true, ReportText.T("Đang thống kê...", "Computing..."));
            try
            {
                var r = await Compute(f, sources);
                if (my != session) return;
                result = r;
                resultChartTitle = ChartTitle(r, f);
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
