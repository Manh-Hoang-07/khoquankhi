using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Controls.Reports
{
    /// <summary>
    /// Chọn thời gian cho báo cáo: nút chọn nhanh (Hôm nay, Hôm qua, 3 ngày trước, Tuần này, Tháng này),
    /// chọn theo kỳ (Ngày / Tuần / Tháng / Quý / Năm) hoặc tùy chọn từ - đến. Luôn hiện khoảng thời gian thực tế.
    /// </summary>
    public class TimeRangePicker : UserControl
    {
        public event EventHandler RangeChanged;

        readonly ComboBox cbxKind = new ComboBox();
        readonly DateTimePicker dtpAnchor = new DateTimePicker();
        readonly ComboBox cbxMonth = new ComboBox();
        readonly ComboBox cbxQuarter = new ComboBox();
        readonly NumericUpDown numYear = new NumericUpDown();
        readonly DateTimePicker dtpFrom = new DateTimePicker();
        readonly DateTimePicker dtpTo = new DateTimePicker();
        readonly Label lblFromTo = new Label();
        readonly Label lblRange = new Label();
        readonly Label lblArrow = new Label { Text = "→", AutoSize = true, Margin = new Padding(2, 6, 2, 0) };
        readonly Button[] quickButtons;
        bool updating;

        static readonly PeriodKind[] Kinds = { PeriodKind.Day, PeriodKind.Week, PeriodKind.Month, PeriodKind.Quarter, PeriodKind.Year, PeriodKind.Custom };

        public TimeRangePicker()
        {
            Font = new Font("Segoe UI", 9F);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var root = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Location = new Point(0, 0), Margin = new Padding(0) };

            // Dòng 1: chọn nhanh
            var rowQuick = Row();
            rowQuick.Controls.Add(Caption(ReportText.T("Chọn nhanh:", "Quick:")));
            var quick = new[]
            {
                new { R = QuickRange.Today, Text = ReportText.T("Hôm nay", "Today") },
                new { R = QuickRange.Yesterday, Text = ReportText.T("Hôm qua", "Yesterday") },
                new { R = QuickRange.Last3Days, Text = ReportText.T("3 ngày trước", "Last 3 days") },
                new { R = QuickRange.ThisWeek, Text = ReportText.T("Tuần này", "This week") },
                new { R = QuickRange.ThisMonth, Text = ReportText.T("Tháng này", "This month") },
            };
            quickButtons = new Button[quick.Length];
            for (int i = 0; i < quick.Length; i++)
            {
                QuickRange r = quick[i].R;
                var b = new Button { Text = quick[i].Text, AutoSize = true, Height = 26, Margin = new Padding(0, 0, 4, 0), UseVisualStyleBackColor = true, Tag = r };
                b.Click += (s, e) => ApplyQuick(r);
                quickButtons[i] = b;
                rowQuick.Controls.Add(b);
            }
            root.Controls.Add(rowQuick);

            // Dòng 2: kỳ + mốc của kỳ
            var rowKind = Row();
            rowKind.Controls.Add(Caption(ReportText.T("Theo kỳ:", "Period:")));
            cbxKind.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxKind.Width = 95;
            foreach (var k in Kinds) cbxKind.Items.Add(ReportPeriod.KindName(k));
            rowKind.Controls.Add(cbxKind);

            dtpAnchor.Format = DateTimePickerFormat.Custom;
            dtpAnchor.CustomFormat = "dd/MM/yyyy";
            dtpAnchor.Width = 110;
            rowKind.Controls.Add(dtpAnchor);

            cbxMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxMonth.Width = 90;
            for (int m = 1; m <= 12; m++) cbxMonth.Items.Add(ReportText.T("Tháng ", "Month ") + m);
            rowKind.Controls.Add(cbxMonth);

            cbxQuarter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxQuarter.Width = 80;
            for (int q = 1; q <= 4; q++) cbxQuarter.Items.Add(ReportText.T("Quý ", "Q") + q);
            rowKind.Controls.Add(cbxQuarter);

            numYear.Minimum = 2000;
            numYear.Maximum = 2100;
            numYear.Width = 65;
            rowKind.Controls.Add(numYear);

            lblFromTo.Text = ReportText.T("Từ", "From");
            lblFromTo.AutoSize = true;
            lblFromTo.Margin = new Padding(6, 6, 2, 0);
            rowKind.Controls.Add(lblFromTo);
            foreach (var d in new[] { dtpFrom, dtpTo })
            {
                d.Format = DateTimePickerFormat.Custom;
                d.CustomFormat = "dd/MM/yyyy HH:mm:ss";
                d.Width = 150;
            }
            rowKind.Controls.Add(dtpFrom);
            rowKind.Controls.Add(lblArrow);
            rowKind.Controls.Add(dtpTo);
            root.Controls.Add(rowKind);

            // Dòng 3: khoảng thời gian thực tế
            lblRange.AutoSize = true;
            lblRange.ForeColor = Color.FromArgb(0, 79, 159);
            lblRange.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRange.Margin = new Padding(3, 2, 0, 2);
            root.Controls.Add(lblRange);

            Controls.Add(root);

            DateTime now = DateTime.Now;
            dtpAnchor.Value = now.Date;
            cbxMonth.SelectedIndex = now.Month - 1;
            cbxQuarter.SelectedIndex = (now.Month - 1) / 3;
            numYear.Value = now.Year;
            dtpFrom.Value = now.Date;
            dtpTo.Value = now.Date.AddDays(1).AddSeconds(-1);
            cbxKind.SelectedIndex = 0;

            cbxKind.SelectedIndexChanged += (s, e) => { UpdateInputs(); Recalc(); };
            dtpAnchor.ValueChanged += (s, e) => Recalc();
            cbxMonth.SelectedIndexChanged += (s, e) => Recalc();
            cbxQuarter.SelectedIndexChanged += (s, e) => Recalc();
            numYear.ValueChanged += (s, e) => Recalc();
            dtpFrom.ValueChanged += (s, e) => Recalc();
            dtpTo.ValueChanged += (s, e) => Recalc();

            UpdateInputs();
            Recalc();
        }

        /// <summary>Kỳ đang chọn (chọn nhanh "3 ngày trước" là Tùy chọn).</summary>
        public PeriodKind Kind { get { return Kinds[Math.Max(0, cbxKind.SelectedIndex)]; } }

        public DateTime From { get; private set; }
        public DateTime To { get; private set; }

        public void ApplyQuick(QuickRange r)
        {
            DateTime now = DateTime.Now;
            updating = true;
            try
            {
                switch (r)
                {
                    case QuickRange.Today:
                    case QuickRange.Yesterday:
                        cbxKind.SelectedIndex = Array.IndexOf(Kinds, PeriodKind.Day);
                        dtpAnchor.Value = r == QuickRange.Today ? now.Date : now.Date.AddDays(-1);
                        break;
                    case QuickRange.ThisWeek:
                        cbxKind.SelectedIndex = Array.IndexOf(Kinds, PeriodKind.Week);
                        dtpAnchor.Value = now.Date;
                        break;
                    case QuickRange.ThisMonth:
                        cbxKind.SelectedIndex = Array.IndexOf(Kinds, PeriodKind.Month);
                        cbxMonth.SelectedIndex = now.Month - 1;
                        numYear.Value = now.Year;
                        break;
                    default:
                        DateRange d = ReportPeriod.Quick(r, now);
                        cbxKind.SelectedIndex = Array.IndexOf(Kinds, PeriodKind.Custom);
                        dtpFrom.Value = d.From;
                        dtpTo.Value = d.To;
                        break;
                }
            }
            finally { updating = false; }
            UpdateInputs();
            Recalc();
        }

        void UpdateInputs()
        {
            PeriodKind k = Kind;
            dtpAnchor.Visible = k == PeriodKind.Day || k == PeriodKind.Week;
            cbxMonth.Visible = k == PeriodKind.Month;
            cbxQuarter.Visible = k == PeriodKind.Quarter;
            numYear.Visible = k == PeriodKind.Month || k == PeriodKind.Quarter || k == PeriodKind.Year;
            bool custom = k == PeriodKind.Custom;
            lblFromTo.Visible = lblArrow.Visible = dtpFrom.Visible = dtpTo.Visible = custom;
        }

        void Recalc()
        {
            if (updating) return;
            DateRange r;
            int year = (int)numYear.Value;
            switch (Kind)
            {
                case PeriodKind.Day:
                case PeriodKind.Week:
                    r = ReportPeriod.Of(Kind, dtpAnchor.Value);
                    break;
                case PeriodKind.Month:
                    r = ReportPeriod.Of(PeriodKind.Month, new DateTime(year, Math.Max(0, cbxMonth.SelectedIndex) + 1, 1));
                    break;
                case PeriodKind.Quarter:
                    r = ReportPeriod.Of(PeriodKind.Quarter, new DateTime(year, Math.Max(0, cbxQuarter.SelectedIndex) * 3 + 1, 1));
                    break;
                case PeriodKind.Year:
                    r = ReportPeriod.Of(PeriodKind.Year, new DateTime(year, 1, 1));
                    break;
                default:
                    r = new DateRange(dtpFrom.Value, dtpTo.Value);
                    break;
            }
            From = r.From;
            To = r.To;
            bool ok = From <= To;
            lblRange.ForeColor = ok ? Color.FromArgb(0, 79, 159) : Color.Firebrick;
            lblRange.Text = ok
                ? ReportText.T("Khoảng thời gian: ", "Time range: ") + r
                : ReportText.T("Thời gian bắt đầu phải trước thời gian kết thúc", "Start time must be before end time");
            RangeChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>true nếu khoảng thời gian hợp lệ.</summary>
        public bool IsValid { get { return From <= To; } }

        static FlowLayoutPanel Row()
        {
            return new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 4) };
        }

        static Label Caption(string text)
        {
            return new Label { Text = text, AutoSize = false, Width = 80, Height = 24, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 1, 2, 0) };
        }
    }
}
