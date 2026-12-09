using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Controls.Reports
{
    /// <summary>Biểu đồ của báo cáo thống kê: cột chồng theo loại sự kiện (theo kỳ / camera), thanh ngang theo biển số.</summary>
    public static class StatisticsChart
    {
        static readonly Color[] Palette =
        {
            Color.FromArgb(0, 79, 159), Color.FromArgb(230, 81, 0), Color.FromArgb(46, 125, 50), Color.FromArgb(198, 40, 40),
            Color.FromArgb(106, 27, 154), Color.FromArgb(0, 131, 143), Color.FromArgb(249, 168, 37), Color.FromArgb(93, 64, 55),
            Color.FromArgb(84, 110, 122), Color.FromArgb(216, 27, 96),
        };

        public static Chart Create()
        {
            var chart = new Chart();
            Style(chart);
            return chart;
        }

        /// <summary>Kiểu hiển thị chung của biểu đồ (vùng vẽ, trục, chú thích, tiêu đề); dùng cho biểu đồ trên form và biểu đồ xuất file.</summary>
        public static void Style(Chart chart)
        {
            chart.BackColor = Color.White;
            chart.ChartAreas.Clear();
            chart.Legends.Clear();
            chart.Titles.Clear();
            var area = new ChartArea("main") { BackColor = Color.White };
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
            area.AxisX.IsLabelAutoFit = true;
            area.AxisX.LabelAutoFitStyle = LabelAutoFitStyles.LabelsAngleStep45 | LabelAutoFitStyles.DecreaseFont;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(225, 225, 225);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
            area.AxisY.LabelStyle.Format = "#,##0";
            area.AxisY.IsLabelAutoFit = false;
            chart.ChartAreas.Add(area);
            chart.Legends.Add(new Legend("legend") { Docking = Docking.Bottom, Font = new Font("Segoe UI", 8.5F), Alignment = StringAlignment.Center, LegendItemOrder = LegendItemOrder.ReversedSeriesOrder });
            chart.Titles.Add(new Title { Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = ReportUi.Blue });
        }

        public static void Fill(Chart chart, StatisticsResult r, string title)
        {
            chart.Series.Clear();
            chart.Titles[0].Text = title ?? "";
            if (r == null) return;
            bool plate = r.Mode == StatisticsMode.ByPlate;
            for (int s = 0; s < r.Series.Count; s++)
            {
                var data = r.Series[s];
                // bỏ loại không có sự kiện nào để chú thích gọn
                bool any = false;
                foreach (long v in data.Value) if (v != 0) { any = true; break; }
                if (!any && r.Series.Count > 1) continue;
                var series = new Series(data.Key)
                {
                    ChartType = plate ? SeriesChartType.Bar : SeriesChartType.StackedColumn,
                    Color = Palette[s % Palette.Length],
                    IsVisibleInLegend = !plate,
                    ToolTip = "#SERIESNAME: #VALY{#,##0}",
                };
                // biểu đồ thanh ngang vẽ từ dưới lên: đảo để biển nhiều lượt nhất ở trên cùng
                for (int i = 0; i < r.Categories.Count; i++)
                {
                    int k = plate ? r.Categories.Count - 1 - i : i;
                    series.Points.AddXY(r.Categories[k], data.Value[k]);
                }
                if (plate) { series.IsValueShownAsLabel = true; series.LabelFormat = "#,##0"; }
                chart.Series.Add(series);
            }
            var area = chart.ChartAreas[0];
            area.AxisX.Interval = r.Categories.Count > 40 ? 0 : 1;
        }

        /// <summary>Vẽ biểu đồ thành ảnh để chèn vào file Excel / PDF.</summary>
        public static Image Render(StatisticsResult r, string title, int width = 1400, int height = 620)
        {
            if (r == null || r.Categories.Count == 0) return null;
            using (var chart = Create())
            {
                chart.Size = new Size(width, height);
                Fill(chart, r, title);
                using (var ms = new MemoryStream())
                {
                    chart.SaveImage(ms, ChartImageFormat.Png);
                    ms.Position = 0;
                    using (var tmp = Image.FromStream(ms)) return new Bitmap(tmp);
                }
            }
        }
    }
}
