using System;
using System.Drawing;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    /// <summary>
    /// Chọn thời gian cho báo cáo: nút chọn nhanh (Hôm nay, Hôm qua, 3 ngày trước, Tuần này, Tháng này),
    /// chọn theo kỳ (Ngày / Tuần / Tháng / Quý / Năm) hoặc tùy chọn từ - đến. Luôn hiện khoảng thời gian thực tế.
    /// </summary>
    public partial class TimeRangePicker : UserControl
    {
        public event EventHandler RangeChanged;

        bool updating;

        static readonly PeriodKind[] Kinds = { PeriodKind.Day, PeriodKind.Week, PeriodKind.Month, PeriodKind.Quarter, PeriodKind.Year, PeriodKind.Custom };

        public TimeRangePicker()
        {
            InitializeComponent();
            Lang.Apply(this);
            ApplyLanguage();

            updating = true;
            foreach (var k in Kinds) cbxKind.Items.Add(ReportPeriod.KindName(k));
            for (int m = 1; m <= 12; m++) cbxMonth.Items.Add(ReportText.T("Tháng ", "Month ") + m);
            for (int q = 1; q <= 4; q++) cbxQuarter.Items.Add(ReportText.T("Quý ", "Q") + q);

            DateTime now = DateTime.Now;
            dtpAnchor.Value = now.Date;
            cbxMonth.SelectedIndex = now.Month - 1;
            cbxQuarter.SelectedIndex = (now.Month - 1) / 3;
            numYear.Value = now.Year;
            dtpFrom.Value = now.Date;
            dtpTo.Value = now.Date.AddDays(1).AddSeconds(-1);
            cbxKind.SelectedIndex = 0;
            updating = false;

            UpdateInputs();
            Recalc();
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            lblQuick.Text = "Quick:";
            btnToday.Text = "Today";
            btnYesterday.Text = "Yesterday";
            btnLast3Days.Text = "Last 3 days";
            btnThisWeek.Text = "This week";
            btnThisMonth.Text = "This month";
            btnCustom.Text = "Custom";
            lblKind.Text = "Period:";
            lblFromTo.Text = "From";
        }

        void btnQuick_Click(object sender, EventArgs e)
        {
            ApplyQuick((QuickRange)((Button)sender).Tag);
        }

        /// <summary>Nút "Tùy chọn": chuyển ô "Theo kỳ" sang Tùy chọn, bắt đầu từ khoảng đang chọn.</summary>
        void btnCustom_Click(object sender, EventArgs e)
        {
            if (Kind != PeriodKind.Custom)
            {
                updating = true;
                dtpFrom.Value = From;
                dtpTo.Value = To;
                updating = false;
                cbxKind.SelectedIndex = Array.IndexOf(Kinds, PeriodKind.Custom);
            }
            dtpFrom.Focus();
        }

        void cbxKind_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (updating) return;
            UpdateInputs();
            Recalc();
        }

        void Input_Changed(object sender, EventArgs e)
        {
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
            flowCustom.Visible = custom;   // ẩn/hiện cả nhóm để giữ đúng thứ tự các ô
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
    }
}
