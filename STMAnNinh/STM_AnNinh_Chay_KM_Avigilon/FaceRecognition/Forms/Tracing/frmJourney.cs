using STM_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Maps;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Forms.Reports.Common;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Tracing
{
    /// <summary>
    /// Hành trình của một đối tượng: bảng các lần xuất hiện theo thời gian và bản đồ web đánh số các điểm.
    /// Bỏ tích để loại một lần khỏi đường đi; bấm đúp dòng hoặc điểm để mở chi tiết sự kiện.
    /// </summary>
    public partial class frmJourney : Form
    {
        readonly IList<EventItem> items;

        public frmJourney() : this(new List<EventItem>(), "") { }

        /// <param name="items">Các lần xuất hiện, sắp theo thời gian tăng dần.</param>
        /// <param name="subject">Biển số hoặc tên người đang truy vết.</param>
        public frmJourney(IList<EventItem> items, string subject)
        {
            this.items = items;
            InitializeComponent();
            grid.EnableDoubleBuffer();   // cuộn bảng cho mượt
            ApplyLanguage();
            if (subject != "") Text += " - " + subject;
            mapView.MarkerOpened += OpenDetail;
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "Journey";
            colShow.HeaderText = "Show";
            colNo.HeaderText = "No.";
            colTime.HeaderText = "Time";
            colLocation.HeaderText = "Location";
        }

        private void frmJourney_Load(object sender, EventArgs e)
        {
            int noGps = 0;
            for (int i = 0; i < items.Count; i++)
            {
                grid.Rows.Add(true, i + 1, items[i].Time.ToString("dd/MM/yyyy HH:mm:ss"), items[i].CameraName);
                if (items[i].Gps == "") noGps++;
            }
            lblSummary.Text = string.Format(ReportText.T("{0} lần xuất hiện", "{0} appearances"), items.Count);
            if (noGps > 0) lblSummary.Text += string.Format(ReportText.T(", {0} lần chưa có tọa độ", ", {0} without coordinates"), noGps);
            ShowTrack(-1);
        }

        /// <summary>Vẽ các dòng đang tích; active: dòng cần làm nổi, -1 nếu không.</summary>
        void ShowTrack(int active)
        {
            var points = new List<TrackPoint>();
            for (int i = 0; i < grid.Rows.Count; i++)
            {
                double lat, lng;
                if (!Convert.ToBoolean(grid.Rows[i].Cells[colShow.Index].Value) || !TryGps(items[i].Gps, out lat, out lng)) continue;
                points.Add(new TrackPoint
                {
                    index = i,
                    number = i + 1,
                    lat = lat,
                    lng = lng,
                    title = items[i].CameraName,
                    detail = items[i].Time.ToString("dd/MM/yyyy HH:mm:ss")
                });
            }
            mapView.ShowTrack(points, active);
        }

        /// <summary>Tách "vĩ độ, kinh độ" của <see cref="EventItem.Gps"/>; rỗng là chưa có tọa độ.</summary>
        static bool TryGps(string gps, out double lat, out double lng)
        {
            lat = lng = 0;
            string[] p = (gps ?? "").Split(',');
            return p.Length == 2 &&
                   double.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out lat) &&
                   double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out lng);
        }

        private void grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // ô tích: ghi giá trị ngay khi bấm để vẽ lại luôn
            if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colShow.Index) ShowTrack(-1);
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex != colShow.Index) ShowTrack(e.RowIndex);
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex != colShow.Index) OpenDetail(e.RowIndex);
        }

        void OpenDetail(int index)
        {
            try
            {
                if (index >= 0 && index < items.Count) EventReportForm.ShowDetail(this, items[index], false);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không mở được chi tiết sự kiện từ hành trình", ex);
                MessageBox.Show(this, UserError.Text(ex));
            }
        }
    }
}
