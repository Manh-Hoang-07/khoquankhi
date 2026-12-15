using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>
    /// (Chép từ Khai Thác: Data/Repository/PlateEventSearch.cs.) Điều kiện một lần tìm sự kiện biển số trên Elasticsearch (index theo tháng tbleventbs_yyyy_MM), phân trang phía server.
    /// - Một truy vấn cho cả khoảng thời gian (mọi index tháng có thật), ES tự sắp chung theo thời gian.
    /// - Mỗi lần lấy trang là hỏi lại ES dữ liệu hiện tại: sự kiện mới ghi vào thì Total và trang tăng theo,
    ///   dữ liệu hiển thị luôn đúng như ES trả về lúc đó (không chụp cố định lúc bấm Tìm).
    /// - Sắp theo (eventDateTime, pathImageBienSo) - ảnh biển số là duy nhất cho mỗi sự kiện - nên thứ tự xác định.
    /// - Trang trong 10.000 dòng đầu/cuối: from/size. Trang ở giữa xa hơn: search_after từ mốc gần nhất
    ///   (không còn giới hạn 10.000 như trước).
    /// Dùng từ luồng nền; các lời gọi được tuần tự hoá.
    /// </summary>
    public sealed class PlateEventSearch
    {
        public const string IndexPrefix = "tbleventbs_";
        const string TieBreaker = "pathImageBienSo.keyword";

        /// <summary>Trường ảnh base64 trong tài liệu: không cần cho lưới/Excel, bỏ đi cho nhẹ.</summary>
        public static readonly string[] HeavyFields = { "base64StringImgBienSo", "base64StringImgPhuongTien" };

        readonly IElasticClient client;
        readonly Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer> query;
        readonly bool descending;
        readonly string[] indices;
        readonly object gate = new object();
        // mốc search_after: khoá = số dòng đứng trước, giá trị = sort của dòng (khoá - 1); bỏ hết khi Total đổi
        readonly SortedDictionary<long, object[]> anchors = new SortedDictionary<long, object[]>();

        /// <summary>Số dòng tối đa lấy được bằng from/size (index.max_result_window, mặc định 10.000).</summary>
        public int MaxWindow { get; set; } = 10000;

        /// <summary>Số sự kiện khớp điều kiện, theo lần hỏi ES gần nhất.</summary>
        public long Total { get; private set; }

        /// <summary>Tổng số sự kiện trong các tháng đã tìm (không điều kiện), để hiện "x / y".</summary>
        public long TotalInIndices { get; private set; }

        public PlateEventSearch(IElasticClient client, DateTime from, DateTime to,
                                Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer> query, bool descending)
        {
            this.client = client;
            this.query = query;
            this.descending = descending;
            indices = ExistingIndices(client, from, to);
        }

        /// <summary>Tên index của các tháng trong [from, to].</summary>
        public static List<string> MonthIndices(DateTime from, DateTime to)
        {
            var list = new List<string>();
            for (var m = new DateTime(from.Year, from.Month, 1); m <= to; m = m.AddMonths(1))
                list.Add(IndexPrefix + m.ToString("yyyy_MM"));
            return list;
        }

        /// <summary>Các index tháng trong [from, to] đang có trên ES (tháng chưa có dữ liệu thì chưa có index).</summary>
        public static string[] ExistingIndices(IElasticClient client, DateTime from, DateTime to)
        {
            var wanted = MonthIndices(from, to);
            if (wanted.Count == 0) return new string[0];
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var cat = client.Cat.Indices(c => c.Index(IndexPrefix + "*"));
            AppLog.Add(LogType.Info, LogModule.Db, "Đo báo cáo: đọc danh sách index", data: new { ms = watch.ElapsedMilliseconds, indexCount = cat.IsValid ? cat.Records.Count : -1, months = wanted.Count });
            if (!cat.IsValid)
            {
                // chi tiết đầy đủ chỉ ghi log; người dùng chỉ cần biết nguyên nhân và chỗ sửa
                AppLog.Add(LogType.Error, LogModule.Db, "Không đọc được danh sách index biển số", data: new { debugInformation = cat.DebugInformation });
                string reason = cat.OriginalException != null ? cat.OriginalException.GetBaseException().Message : (cat.ServerError != null ? cat.ServerError.ToString() : "");
                throw new InvalidOperationException(string.Format(ReportText.T(
                    "Không kết nối được Elasticsearch ({0}).\nKiểm tra Elasticsearch đã chạy chưa, và địa chỉ trong Hệ thống > Kết nối CSDL.\n\nChi tiết: {1}",
                    "Cannot reach Elasticsearch ({0}).\nCheck that Elasticsearch is running and the address in System > Database connection.\n\nDetails: {1}"),
                    Configuration.uriES, reason));
            }
            var have = new HashSet<string>(cat.Records.Select(r => r.Index));
            return wanted.Where(have.Contains).ToArray();
        }

        /// <summary>Đếm số khớp (và tổng trong các tháng nếu cần) rồi lấy trang đầu.</summary>
        public List<IHit<BienSoLuuES>> Open(int firstPageSize, bool countAllInIndices)
        {
            lock (gate)
            {
                Total = 0;
                TotalInIndices = 0;
                anchors.Clear();
                if (indices.Length == 0) return new List<IHit<BienSoLuuES>>();

                if (countAllInIndices)
                {
                    var all = client.Count<BienSoLuuES>(c => c.Index(Nest.Indices.Index(indices)));
                    if (all.IsValid) TotalInIndices = all.Count;
                }
                var r = Run(s => s.From(0).Size(firstPageSize).Source(Light));
                UpdateTotal(r.Total);
                Remember(0, r.Hits);
                return r.Hits.ToList();
            }
        }

        /// <summary>
        /// Các dòng [offset, offset + size) theo dữ liệu ES hiện tại (bỏ ảnh base64). Total được cập nhật theo ES;
        /// trang vượt quá cuối (do dữ liệu bị bớt) thì trả về rỗng.
        /// </summary>
        public List<IHit<BienSoLuuES>> GetPage(long offset, int size)
        {
            lock (gate)
            {
                if (indices.Length == 0 || size <= 0 || offset < 0) return new List<IHit<BienSoLuuES>>();

                if (offset + size <= MaxWindow)
                {
                    var r = Run(s => s.From((int)offset).Size(size).Source(Light));
                    UpdateTotal(r.Total);
                    Remember(offset, r.Hits);
                    return r.Hits.ToList();
                }

                // hỏi tổng hiện tại trước để biết trang gần đầu cuối hay ở giữa
                UpdateTotal(Run(s => s.Size(0)).Total);
                if (offset >= Total) return new List<IHit<BienSoLuuES>>();
                long end = Math.Min(offset + size, Total);
                int count = (int)(end - offset);

                if (Total - offset <= MaxWindow)
                {
                    // gần cuối: sắp ngược rồi đảo lại
                    long fromEnd = Total - end;
                    var r = Run(s => s.From((int)fromEnd).Size(count).Source(Light), reverse: true);
                    var hits = r.Hits.Reverse().ToList();
                    Remember(offset, hits);
                    return hits;
                }

                // ở giữa, xa hơn 10.000 dòng từ hai đầu: đi bằng search_after từ mốc gần nhất
                long at = 0;
                object[] after = null;
                foreach (var a in anchors)
                {
                    if (a.Key > offset) break;
                    at = a.Key;
                    after = a.Value;
                }
                while (at < offset)
                {
                    int step = (int)Math.Min(MaxWindow, offset - at);
                    object[] cur = after;
                    var hits = Run(s => After(s, cur).Size(step).Source(false)).Hits.ToList();
                    if (hits.Count == 0) return new List<IHit<BienSoLuuES>>();
                    at += hits.Count;
                    after = hits[hits.Count - 1].Sorts.ToArray();
                    anchors[at] = after;
                }
                object[] start = after;
                var page = Run(s => After(s, start).Size(count).Source(Light));
                Remember(offset, page.Hits);
                return page.Hits.ToList();
            }
        }

        /// <summary>Đọc lần lượt toàn bộ kết quả hiện có trên ES theo lô (xuất Excel/PDF), bỏ ảnh base64.</summary>
        public IEnumerable<List<IHit<BienSoLuuES>>> ReadAll(int batch)
        {
            if (indices.Length == 0) yield break;
            object[] after = null;
            while (true)
            {
                List<IHit<BienSoLuuES>> hits;
                lock (gate)
                {
                    object[] cur = after;
                    hits = Run(s => After(s, cur).Size(batch).Source(Light)).Hits.ToList();
                }
                if (hits.Count == 0) yield break;
                after = hits[hits.Count - 1].Sorts.ToArray();
                yield return hits;
                if (hits.Count < batch) yield break;
            }
        }

        static ISourceFilter Light(SourceFilterDescriptor<BienSoLuuES> sf)
        {
            return sf.Excludes(e => e.Fields(HeavyFields.Select(f => (Field)f).ToArray()));
        }

        static SearchDescriptor<BienSoLuuES> After(SearchDescriptor<BienSoLuuES> s, object[] after)
        {
            return after == null ? s : s.SearchAfter(after);
        }

        void UpdateTotal(long total)
        {
            if (total != Total) anchors.Clear();   // dữ liệu đã đổi: mốc cũ không còn đúng vị trí
            Total = total;
        }

        void Remember(long offset, IEnumerable<IHit<BienSoLuuES>> hits)
        {
            var list = hits as IList<IHit<BienSoLuuES>> ?? hits.ToList();
            if (list.Count == 0) return;
            var sorts = list[list.Count - 1].Sorts;
            if (sorts != null && sorts.Count > 0)
                anchors[offset + list.Count] = sorts.ToArray();
        }

        ISearchResponse<BienSoLuuES> Run(Func<SearchDescriptor<BienSoLuuES>, SearchDescriptor<BienSoLuuES>> shape, bool reverse = false)
        {
            SortOrder order = (descending ^ reverse) ? SortOrder.Descending : SortOrder.Ascending;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var r = client.Search<BienSoLuuES>(s => shape(s
                .Index(Nest.Indices.Index(indices))
                .IgnoreUnavailable()
                .TrackTotalHits(true)
                .Query(query)
                .Sort(so => so.Field(f => f.EventDateTime, order).Field(TieBreaker, order))));

            // roundtripMs - esTookMs = đường truyền + đóng gói / giải mã ở hai đầu
            AppLog.Add(LogType.Info, LogModule.Db, "Đo báo cáo: truy vấn Elasticsearch", data: new { roundtripMs = watch.ElapsedMilliseconds, esTookMs = r.IsValid ? r.Took : -1, hits = r.IsValid ? r.Hits.Count : -1, total = r.IsValid ? r.Total : -1, indexCount = indices.Length });

            if (!r.IsValid)
                throw new InvalidOperationException("Tìm biển số trên Elasticsearch lỗi: " + r.DebugInformation);
            return r;
        }
    }
}
