using System;
using System.Collections.Generic;
using System.Linq;
using STM_AnNinh.Core.Reports.Export;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Core.Reports
{
    public enum StatisticsMode { ByPeriod, ByCamera, ByPlate }

    /// <summary>Kết quả thống kê: bảng (hiển thị và xuất) + số liệu cho biểu đồ.</summary>
    public sealed class StatisticsResult
    {
        public ReportTable Table;
        /// <summary>Nhãn trục X (kỳ / camera / biển số).</summary>
        public List<string> Categories = new List<string>();
        /// <summary>Tên chuỗi số liệu (nhóm chi tiết) và giá trị theo từng nhãn.</summary>
        public List<KeyValuePair<string, long[]>> Series = new List<KeyValuePair<string, long[]>>();
        public long GrandTotal;
        public StatisticsMode Mode;
        /// <summary>Lỗi của từng nguồn dữ liệu (nguồn khác vẫn có số liệu).</summary>
        public List<string> Warnings = new List<string>();
    }

    /// <summary>Một cột chi tiết của bảng thống kê một loại sự kiện.</summary>
    sealed class DetailColumn
    {
        public string Key;
        public string Header;
        /// <summary>Nhóm các cột cộng lại bằng tổng (0 = nhóm vẽ biểu đồ); -1 = không cộng được (số biển khác nhau).</summary>
        public int Group;
        /// <summary>Cột "khác": chỉ hiện khi có số liệu.</summary>
        public bool HideIfEmpty;
        public DetailColumn(string key, string header, int group, bool hideIfEmpty = false) { Key = key; Header = header; Group = group; HideIfEmpty = hideIfEmpty; }
    }

    /// <summary>
    /// Báo cáo thống kê một loại sự kiện (biển số, một loại cảnh báo AI hoặc khuôn mặt): theo kỳ (Ngày/Tuần/Tháng/Quý/Năm),
    /// theo camera hoặc (biển số) theo từng biển số, mỗi dòng chia nhỏ theo các cột chi tiết của loại đó.
    /// Biển số đếm bằng aggregation trên Elasticsearch, cảnh báo AI / khuôn mặt bằng GROUP BY trên PostgreSQL.
    /// </summary>
    public static class StatisticsBuilder
    {
        /// <summary>Số kỳ tối đa của một bảng (ví dụ gom theo ngày trong nhiều năm).</summary>
        public const int MaxBuckets = 3000;

        const string TotalKey = "total";

        /// <param name="f">Thời gian, camera, điều kiện biển số (Source bị bỏ qua).</param>
        /// <param name="source">Loại sự kiện thống kê (chỉ một loại).</param>
        public static StatisticsResult Build(ReportFilter f, ReportSource source, StatisticsMode mode, PeriodKind grouping, int topPlates, Func<int, string> cameraName)
        {
            if (mode == StatisticsMode.ByPlate)
            {
                if (source.Kind != SourceKind.Plate) throw new InvalidOperationException(ReportText.T("Thống kê theo biển số chỉ dùng cho loại Biển số.", "Statistics by plate only applies to plates."));
                return BuildByPlate(f, topPlates, cameraName);
            }

            if (mode == StatisticsMode.ByPeriod && ReportPeriod.Buckets(grouping, f.From, f.To).Count > MaxBuckets)
                throw new InvalidOperationException(string.Format(ReportText.T(
                    "Khoảng thời gian quá dài để gom theo {0} (hơn {1:#,##0} dòng). Hãy chọn mức gom lớn hơn.",
                    "The time range is too long to group by {0} (more than {1:#,##0} rows). Choose a larger grouping."),
                    ReportPeriod.KindName(grouping).ToLowerInvariant(), MaxBuckets));

            var result = new StatisticsResult { Mode = mode };
            var counts = new Dictionary<object, Dictionary<string, long>>();
            var cameraLabels = new Dictionary<int, string>();
            long distinctAll = 0;
            PeriodKind? kind = mode == StatisticsMode.ByPeriod ? grouping : (PeriodKind?)null;

            if (source.Kind == SourceKind.Plate)
            {
                var repo = new PlateReportRepository(AppState.configs.clientES);
                var pf = f.Clone();
                pf.Source = source;
                var br = repo.Breakdown(pf, kind);
                counts = br.Rows;
                distinctAll = br.Distinct;
            }
            else
            {
                var af = f.Clone();
                af.Source = source;
                foreach (var r in AppState.configs.Repo.Reports.Breakdown(af, kind))
                {
                    object key = kind.HasValue ? (object)ReportPeriod.BucketStart(grouping, r.Bucket) : r.CameraId;
                    Dictionary<string, long> d;
                    if (!counts.TryGetValue(key, out d)) counts[key] = d = new Dictionary<string, long>();
                    Add(d, TotalKey, r.Count);
                    Add(d, "st:" + r.Status, r.Count);
                    if (!string.IsNullOrEmpty(r.Content)) Add(d, "ct:" + r.Content, r.Count);
                    if (!kind.HasValue) Label(cameraLabels, r.CameraId, r.CameraName);
                }
            }
            return Assemble(result, f, source, grouping, counts, distinctAll, cameraLabels, cameraName);
        }

        static void Add(Dictionary<string, long> d, string key, long n)
        {
            long old;
            d.TryGetValue(key, out old);
            d[key] = old + n;
        }

        /// <summary>Các cột chi tiết của từng loại sự kiện (sau cột Tổng).</summary>
        static List<DetailColumn> Columns(ReportSource s)
        {
            var c = new List<DetailColumn>();
            if (s.Kind == SourceKind.Plate)
            {
                c.Add(new DetailColumn("distinct", ReportText.T("Số biển khác nhau", "Distinct plates"), -1));
                c.Add(new DetailColumn("vt:motor", PlateCodes.VehicleTypeName("motor"), 0));
                c.Add(new DetailColumn("vt:car", PlateCodes.VehicleTypeName("car"), 0));
                c.Add(new DetailColumn("vt:bus", PlateCodes.VehicleTypeName("bus"), 0));
                c.Add(new DetailColumn("vt:truck", PlateCodes.VehicleTypeName("truck"), 0));
                c.Add(new DetailColumn("vt:other", ReportText.T("Loại xe khác", "Other vehicle"), 0, true));
                for (int i = 0; i <= 3; i++)
                    c.Add(new DetailColumn("pc:" + i, ReportText.T("Biển ", "Plate ") + PlateCodes.PlateColorName(i).ToLowerInvariant(), 1));
                c.Add(new DetailColumn("pc:other", ReportText.T("Biển màu khác", "Other plate color"), 1, true));
                c.Add(new DetailColumn("alert", ReportText.T("Khớp biển cảnh báo", "Alert plate matches"), 2));
            }
            else if (s.Kind == SourceKind.Face)
            {
                c.Add(new DetailColumn("st:1", ReportText.T("Nhận ra người", "Recognized"), 0));
                c.Add(new DetailColumn("st:0", ReportText.T("Người lạ", "Unknown"), 0));
            }
            else
            {
                c.Add(new DetailColumn("st:0", ReportText.T("Chưa xử lý", "Pending"), 0));
                c.Add(new DetailColumn("st:1", ReportText.T("Đã xử lý", "Handled"), 0));
                c.Add(new DetailColumn("st:2", ReportText.T("Bỏ qua", "Skipped"), 0));
                if (s.AiType == EventTypes.FireSmoke)
                {
                    c.Add(new DetailColumn("ct:smoke", ReportText.T("Khói", "Smoke"), 1));
                    c.Add(new DetailColumn("ct:fire", ReportText.T("Cháy", "Fire"), 1));
                }
                else if (s.AiType == EventTypes.Weapon)
                {
                    c.Add(new DetailColumn("ct:sung", ReportText.T("Súng", "Gun"), 1));
                    c.Add(new DetailColumn("ct:dao", ReportText.T("Dao", "Knife"), 1));
                }
            }
            return c;
        }

        /// <summary>
        /// Dựng bảng và chuỗi biểu đồ từ số liệu đã đếm.
        /// counts: khóa dòng (đầu kỳ kiểu DateTime, hoặc id camera kiểu int) → (khóa cột → số; "total" là tổng của dòng).
        /// </summary>
        public static StatisticsResult Assemble(StatisticsResult result, ReportFilter f, ReportSource source, PeriodKind grouping,
            Dictionary<object, Dictionary<string, long>> counts, long distinctAll, Dictionary<int, string> cameraLabels, Func<int, string> cameraName)
        {
            var mode = result.Mode;
            // các dòng: mọi kỳ trong khoảng (kể cả kỳ trống) hoặc các camera có dữ liệu
            var rowKeys = new List<object>();
            if (mode == StatisticsMode.ByPeriod)
            {
                foreach (var b in ReportPeriod.Buckets(grouping, f.From, f.To)) rowKeys.Add(b);
                result.Categories.AddRange(rowKeys.Select(k => ReportPeriod.BucketLabel(grouping, (DateTime)k)));
            }
            else
            {
                Func<int, string> camLabel = id =>
                {
                    string n = cameraName(id);
                    string fromEvents;
                    if ((string.IsNullOrEmpty(n) || n.StartsWith("Camera ")) && cameraLabels.TryGetValue(id, out fromEvents) && fromEvents != "") n = fromEvents;
                    return id == 0 && string.IsNullOrEmpty(n) ? ReportText.T("(không rõ camera)", "(unknown camera)") : n;
                };
                var ids = counts.Keys.Cast<int>().OrderBy(id => camLabel(id), StringComparer.CurrentCultureIgnoreCase).ToList();
                rowKeys.AddRange(ids.Cast<object>());
                result.Categories.AddRange(ids.Select(camLabel));
            }

            Func<object, string, long> get = (row, key) =>
            {
                Dictionary<string, long> d;
                long n = 0;
                if (counts.TryGetValue(row, out d)) d.TryGetValue(key, out n);
                return n;
            };

            // cột chi tiết: bỏ cột "khác" không có số liệu
            var cols = Columns(source).Where(c => !c.HideIfEmpty || rowKeys.Any(r => get(r, c.Key) != 0)).ToList();

            var t = new ReportTable
            {
                Title = ReportText.T("BÁO CÁO THỐNG KÊ ", "STATISTICS REPORT - ") + source.Name.ToUpperInvariant(),
                SheetName = mode == StatisticsMode.ByPeriod ? ReportText.T("Theo ", "By ") + ReportPeriod.KindName(grouping).ToLowerInvariant() : ReportText.T("Theo camera", "By camera"),
            };
            t.Info.Add(ReportText.T("Loại sự kiện: ", "Event type: ") + source.Name);
            t.Info.Add(ReportText.T("Thời gian: ", "Time: ") + new DateRange(f.From, f.To));
            t.Info.Add(mode == StatisticsMode.ByPeriod
                ? ReportText.T("Thống kê theo: ", "Grouped by: ") + ReportPeriod.KindName(grouping)
                : ReportText.T("Thống kê theo: camera", "Grouped by: camera"));
            t.Info.Add(ReportText.T("Camera: ", "Camera: ") + (f.CameraId.HasValue ? f.CameraName : ReportText.T("Tất cả", "All")));
            if (source.Kind == SourceKind.Plate)
                foreach (string line in PlateConditions(f)) t.Info.Add(line);

            string totalHeader = source.Kind == SourceKind.Plate ? ReportText.T("Tổng lượt", "Total passes") : ReportText.T("Tổng số", "Total");
            t.Columns.Add(new ReportColumn(ReportText.T("STT", "No."), 0.5f, true));
            t.Columns.Add(new ReportColumn(mode == StatisticsMode.ByPeriod ? ReportPeriod.KindName(grouping) : ReportText.T("Camera", "Camera"), mode == StatisticsMode.ByPeriod && grouping == PeriodKind.Week ? 2.2f : 1.6f));
            t.Columns.Add(new ReportColumn(totalHeader, 1f, true));
            foreach (var c in cols) t.Columns.Add(new ReportColumn(c.Header, 1f, true));

            var colTotals = new long[cols.Count];
            long grand = 0;
            for (int i = 0; i < rowKeys.Count; i++)
            {
                var row = new object[cols.Count + 3];
                row[0] = i + 1;
                row[1] = result.Categories[i];
                long rowTotal = get(rowKeys[i], TotalKey);
                row[2] = rowTotal;
                grand += rowTotal;
                for (int c = 0; c < cols.Count; c++)
                {
                    long n = get(rowKeys[i], cols[c].Key);
                    row[c + 3] = n;
                    colTotals[c] += n;
                }
                t.Rows.Add(row);
            }
            var total = new object[cols.Count + 3];
            total[1] = ReportText.T("TỔNG CỘNG", "TOTAL");
            total[2] = grand;
            for (int c = 0; c < cols.Count; c++) total[c + 3] = cols[c].Key == "distinct" ? distinctAll : colTotals[c];
            t.TotalRow = total;
            result.GrandTotal = grand;

            // biểu đồ: cột chồng theo nhóm chi tiết đầu tiên; không có thì một chuỗi tổng
            var chartCols = cols.Select((c, i) => new { c, i }).Where(x => x.c.Group == 0).ToList();
            if (chartCols.Count == 0)
                result.Series.Add(new KeyValuePair<string, long[]>(totalHeader, t.Rows.Select(r => (long)r[2]).ToArray()));
            else
                foreach (var x in chartCols)
                    result.Series.Add(new KeyValuePair<string, long[]>(x.c.Header, t.Rows.Select(r => (long)r[x.i + 3]).ToArray()));

            t.Info.Add(ReportExport.ExportedBy());
            result.Table = t;
            return result;
        }

        static StatisticsResult BuildByPlate(ReportFilter f, int top, Func<int, string> cameraName)
        {
            var result = new StatisticsResult { Mode = StatisticsMode.ByPlate };
            var pf = f.Clone();
            pf.Source = ReportSource.Plate;
            var repo = new PlateReportRepository(AppState.configs.clientES);
            long distinct;
            List<PlateStat> stats = repo.TopPlates(pf, top, out distinct);
            long total = repo.Count(pf);

            var t = new ReportTable { Title = ReportText.T("BÁO CÁO THỐNG KÊ THEO BIỂN SỐ", "STATISTICS BY LICENSE PLATE"), SheetName = ReportText.T("Theo biển số", "By plate") };
            t.Info.Add(ReportText.T("Loại sự kiện: ", "Event type: ") + ReportSource.Plate.Name);
            t.Info.Add(ReportText.T("Thời gian: ", "Time: ") + new DateRange(f.From, f.To));
            t.Info.Add(ReportText.T("Camera: ", "Camera: ") + (f.CameraId.HasValue ? f.CameraName : ReportText.T("Tất cả", "All")));
            foreach (string line in PlateConditions(f)) t.Info.Add(line);
            t.Info.Add(string.Format(ReportText.T("Tổng số lượt: {0:#,##0} - Số biển số khác nhau: {1:#,##0} - Hiển thị {2:#,##0} biển nhiều lượt nhất",
                                                  "Total passes: {0:#,##0} - Distinct plates: {1:#,##0} - Showing the top {2:#,##0}"), total, distinct, stats.Count));

            t.Columns.Add(new ReportColumn(ReportText.T("STT", "No."), 0.5f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Biển số", "Plate"), 1.2f));
            t.Columns.Add(new ReportColumn(ReportText.T("Số lượt", "Passes"), 0.8f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Loại xe", "Vehicle"), 1f));
            t.Columns.Add(new ReportColumn(ReportText.T("Màu biển", "Plate color"), 0.8f));
            t.Columns.Add(new ReportColumn(ReportText.T("Khớp cảnh báo", "Alert matches"), 0.9f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Lần đầu", "First seen"), 1.4f));
            t.Columns.Add(new ReportColumn(ReportText.T("Lần cuối", "Last seen"), 1.4f));
            t.Columns.Add(new ReportColumn(ReportText.T("Camera", "Cameras"), 3f));
            int i = 0;
            foreach (var s in stats)
            {
                t.Rows.Add(new object[]
                {
                    ++i, s.Plate, s.Count, s.VehicleType, s.PlateColor, s.Matched,
                    s.First == default(DateTime) ? (object)"" : s.First,
                    s.Last == default(DateTime) ? (object)"" : s.Last,
                    string.Join(", ", s.CameraIds.Select(cameraName))
                });
            }
            var top20 = stats.Take(20).ToList();
            result.Categories.AddRange(top20.Select(s => s.Plate));
            result.Series.Add(new KeyValuePair<string, long[]>(ReportText.T("Số lượt", "Passes"), top20.Select(s => s.Count).ToArray()));
            result.GrandTotal = total;
            t.Info.Add(ReportExport.ExportedBy());
            result.Table = t;
            return result;
        }

        static IEnumerable<string> PlateConditions(ReportFilter f)
        {
            if (!string.IsNullOrWhiteSpace(f.PlateText)) yield return ReportText.T("Biển số chứa: ", "Plate contains: ") + f.PlateText.Trim();
            if (f.VehicleTypes != null && f.VehicleTypes.Length > 0) yield return ReportText.T("Loại xe: ", "Vehicle type: ") + f.VehicleTypeName;
            if (f.PlateColor.HasValue) yield return ReportText.T("Màu biển: ", "Plate color: ") + PlateCodes.PlateColorName(f.PlateColor.Value);
        }

        static void Label(Dictionary<int, string> labels, int id, string name)
        {
            if (!string.IsNullOrEmpty(name) && !labels.ContainsKey(id)) labels[id] = name;
        }
    }
}
