using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        /// <summary>Tên chuỗi số liệu (loại sự kiện) và giá trị theo từng nhãn.</summary>
        public List<KeyValuePair<string, long[]>> Series = new List<KeyValuePair<string, long[]>>();
        public long GrandTotal;
        public StatisticsMode Mode;
        /// <summary>Lỗi của từng nguồn dữ liệu (nguồn khác vẫn có số liệu).</summary>
        public List<string> Warnings = new List<string>();
    }

    /// <summary>
    /// Báo cáo thống kê: đếm sự kiện theo kỳ (Ngày/Tuần/Tháng/Quý/Năm), theo camera hoặc theo biển số.
    /// Biển số đếm bằng aggregation trên Elasticsearch, cảnh báo AI / khuôn mặt bằng GROUP BY trên PostgreSQL.
    /// </summary>
    public static class StatisticsBuilder
    {
        /// <summary>Số kỳ tối đa của một bảng (ví dụ gom theo ngày trong nhiều năm).</summary>
        public const int MaxBuckets = 3000;

        /// <param name="f">Thời gian, camera, điều kiện biển số (Source bị bỏ qua).</param>
        /// <param name="sources">Các loại sự kiện là cột của bảng.</param>
        public static StatisticsResult Build(ReportFilter f, IList<ReportSource> sources, StatisticsMode mode, PeriodKind grouping, int topPlates, Func<int, string> cameraName)
        {
            if (mode == StatisticsMode.ByPlate) return BuildByPlate(f, topPlates, cameraName);

            if (mode == StatisticsMode.ByPeriod && ReportPeriod.Buckets(grouping, f.From, f.To).Count > MaxBuckets)
                throw new InvalidOperationException(string.Format(ReportText.T(
                    "Khoảng thời gian quá dài để gom theo {0} (hơn {1:#,##0} dòng). Hãy chọn mức gom lớn hơn.",
                    "The time range is too long to group by {0} (more than {1:#,##0} rows). Choose a larger grouping."),
                    ReportPeriod.KindName(grouping).ToLowerInvariant(), MaxBuckets));

            var result = new StatisticsResult { Mode = mode };
            // số liệu: khóa dòng (đầu kỳ hoặc id camera) → (key nguồn → số)
            var counts = new Dictionary<object, Dictionary<string, long>>();
            var cameraLabels = new Dictionary<int, string>();
            Action<object, string, long> add = (row, key, n) =>
            {
                Dictionary<string, long> d;
                lock (counts)
                {
                    if (!counts.TryGetValue(row, out d)) counts[row] = d = new Dictionary<string, long>();
                    long old;
                    d.TryGetValue(key, out old);
                    d[key] = old + n;
                }
            };

            var tasks = new List<Task>();
            if (sources.Any(s => s.Kind == SourceKind.Plate))
                tasks.Add(Task.Run(() => Guard(result, ReportSource.Plate.Name, () =>
                {
                    var repo = new PlateReportRepository(AppState.configs.clientES);
                    var pf = f.Clone();
                    pf.Source = ReportSource.Plate;
                    if (mode == StatisticsMode.ByPeriod)
                        foreach (var kv in repo.CountByPeriod(pf, grouping)) add(ReportPeriod.BucketStart(grouping, kv.Key), ReportSource.Plate.Key, kv.Value);
                    else
                        foreach (var kv in repo.CountByCamera(pf)) add(kv.Key, ReportSource.Plate.Key, kv.Value);
                })));

            var aiTypes = sources.Where(s => s.Kind == SourceKind.Ai && s.AiType > 0).ToList();
            if (aiTypes.Count > 0)
                tasks.Add(Task.Run(() => Guard(result, ReportText.T("Cảnh báo AI", "AI alerts"), () =>
                {
                    var af = f.Clone();
                    af.Source = aiTypes.Count == 1 ? aiTypes[0] : ReportSource.AllAi;
                    var wanted = new HashSet<int>(aiTypes.Select(x => x.AiType));
                    var rows = mode == StatisticsMode.ByPeriod ? AppState.configs.Repo.Reports.CountByPeriod(af, grouping) : AppState.configs.Repo.Reports.CountByCamera(af);
                    foreach (var r in rows)
                    {
                        if (!wanted.Contains(r.AiType)) continue;
                        var src = aiTypes.First(x => x.AiType == r.AiType);
                        if (mode == StatisticsMode.ByPeriod) add(ReportPeriod.BucketStart(grouping, r.Bucket), src.Key, r.Count);
                        else { add(r.CameraId, src.Key, r.Count); Label(cameraLabels, r.CameraId, r.CameraName); }
                    }
                })));

            if (sources.Any(s => s.Kind == SourceKind.Face))
                tasks.Add(Task.Run(() => Guard(result, ReportSource.Face.Name, () =>
                {
                    var ff = f.Clone();
                    ff.Source = ReportSource.Face;
                    var rows = mode == StatisticsMode.ByPeriod ? AppState.configs.Repo.Reports.CountByPeriod(ff, grouping) : AppState.configs.Repo.Reports.CountByCamera(ff);
                    foreach (var r in rows)
                    {
                        if (mode == StatisticsMode.ByPeriod) add(ReportPeriod.BucketStart(grouping, r.Bucket), ReportSource.Face.Key, r.Count);
                        else { add(r.CameraId, ReportSource.Face.Key, r.Count); Label(cameraLabels, r.CameraId, r.CameraName); }
                    }
                })));

            Task.WaitAll(tasks.ToArray());
            return Assemble(result, f, sources, grouping, counts, cameraLabels, cameraName);
        }

        /// <summary>
        /// Dựng bảng và chuỗi biểu đồ từ số liệu đã đếm.
        /// counts: khóa dòng (đầu kỳ kiểu DateTime, hoặc id camera kiểu int) → (ReportSource.Key → số).
        /// </summary>
        public static StatisticsResult Assemble(StatisticsResult result, ReportFilter f, IList<ReportSource> sources, PeriodKind grouping,
            Dictionary<object, Dictionary<string, long>> counts, Dictionary<int, string> cameraLabels, Func<int, string> cameraName)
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

            var t = new ReportTable
            {
                Title = ReportText.T("BÁO CÁO THỐNG KÊ", "STATISTICS REPORT"),
                SheetName = mode == StatisticsMode.ByPeriod ? ReportText.T("Theo ", "By ") + ReportPeriod.KindName(grouping).ToLowerInvariant() : ReportText.T("Theo camera", "By camera"),
            };
            t.Info.Add(ReportText.T("Thời gian: ", "Time: ") + new DateRange(f.From, f.To));
            t.Info.Add(mode == StatisticsMode.ByPeriod
                ? ReportText.T("Thống kê theo: ", "Grouped by: ") + ReportPeriod.KindName(grouping)
                : ReportText.T("Thống kê theo: camera", "Grouped by: camera"));
            t.Info.Add(ReportText.T("Camera: ", "Camera: ") + (f.CameraId.HasValue ? f.CameraName : ReportText.T("Tất cả", "All")));
            if (sources.Any(s => s.Kind == SourceKind.Plate))
                foreach (string line in PlateConditions(f)) t.Info.Add(line);

            t.Columns.Add(new ReportColumn(ReportText.T("STT", "No."), 0.5f, true));
            t.Columns.Add(new ReportColumn(mode == StatisticsMode.ByPeriod ? ReportPeriod.KindName(grouping) : ReportText.T("Camera", "Camera"), mode == StatisticsMode.ByPeriod && grouping == PeriodKind.Week ? 2.2f : 1.6f));
            foreach (var s in sources) t.Columns.Add(new ReportColumn(s.Name, 1f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Tổng", "Total"), 1f, true));

            var colTotals = new long[sources.Count];
            for (int i = 0; i < rowKeys.Count; i++)
            {
                Dictionary<string, long> d;
                counts.TryGetValue(rowKeys[i], out d);
                var row = new object[sources.Count + 3];
                row[0] = i + 1;
                row[1] = result.Categories[i];
                long rowTotal = 0;
                for (int c = 0; c < sources.Count; c++)
                {
                    long n = 0;
                    if (d != null) d.TryGetValue(sources[c].Key, out n);
                    row[c + 2] = n;
                    rowTotal += n;
                    colTotals[c] += n;
                }
                row[sources.Count + 2] = rowTotal;
                t.Rows.Add(row);
            }
            var total = new object[sources.Count + 3];
            total[1] = ReportText.T("TỔNG CỘNG", "TOTAL");
            for (int c = 0; c < sources.Count; c++) total[c + 2] = colTotals[c];
            result.GrandTotal = colTotals.Sum();
            total[sources.Count + 2] = result.GrandTotal;
            t.TotalRow = total;

            for (int c = 0; c < sources.Count; c++)
                result.Series.Add(new KeyValuePair<string, long[]>(sources[c].Name, t.Rows.Select(r => (long)r[c + 2]).ToArray()));

            AddWarnings(t, result);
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
            t.Info.Add(ReportText.T("Thời gian: ", "Time: ") + new DateRange(f.From, f.To));
            t.Info.Add(ReportText.T("Camera: ", "Camera: ") + (f.CameraId.HasValue ? f.CameraName : ReportText.T("Tất cả", "All")));
            foreach (string line in PlateConditions(f)) t.Info.Add(line);
            t.Info.Add(string.Format(ReportText.T("Tổng số lượt: {0:#,##0} - Số biển số khác nhau: {1:#,##0} - Hiển thị {2:#,##0} biển nhiều lượt nhất",
                                                  "Total passes: {0:#,##0} - Distinct plates: {1:#,##0} - Showing the top {2:#,##0}"), total, distinct, stats.Count));

            t.Columns.Add(new ReportColumn(ReportText.T("STT", "No."), 0.5f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Biển số", "Plate"), 1.2f));
            t.Columns.Add(new ReportColumn(ReportText.T("Số lượt", "Passes"), 0.8f, true));
            t.Columns.Add(new ReportColumn(ReportText.T("Lần đầu", "First seen"), 1.4f));
            t.Columns.Add(new ReportColumn(ReportText.T("Lần cuối", "Last seen"), 1.4f));
            t.Columns.Add(new ReportColumn(ReportText.T("Camera", "Cameras"), 3f));
            int i = 0;
            foreach (var s in stats)
            {
                t.Rows.Add(new object[]
                {
                    ++i, s.Plate, s.Count,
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
            lock (labels)
                if (!string.IsNullOrEmpty(name) && !labels.ContainsKey(id)) labels[id] = name;
        }

        static void Guard(StatisticsResult r, string sourceName, Action work)
        {
            try { work(); }
            catch (Exception ex)
            {
                Configuration.logger.Error("Thống kê " + sourceName + ": " + ex);
                lock (r.Warnings) r.Warnings.Add(sourceName + ": " + ex.Message);
            }
        }

        static void AddWarnings(ReportTable t, StatisticsResult r)
        {
            foreach (string w in r.Warnings)
                t.Info.Add(ReportText.T("Không lấy được số liệu ", "Missing data for ") + w);
        }
    }
}
