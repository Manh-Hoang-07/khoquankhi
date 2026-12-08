using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Thống kê một biển số trong khoảng thời gian.</summary>
    public sealed class PlateStat
    {
        public string Plate;
        public long Count;
        public DateTime First;
        public DateTime Last;
        public List<int> CameraIds = new List<int>();
    }

    /// <summary>
    /// Báo cáo biển số trên Elasticsearch (index tháng tbleventbs_yyyy_MM, ghi ở ucCamera.BienSo.Luu.cs).
    /// Danh sách dùng PlateEventSearch (phân trang phía server); thống kê dùng aggregation nên không phải kéo dữ liệu về máy.
    /// Thời gian lưu dạng "yyyy-MM-ddTHH:mm:ss.fffffff+07:00" nên mọi truy vấn thời gian đều theo múi giờ +07:00.
    /// </summary>
    public sealed class PlateReportRepository
    {
        public const string TimeZone = "+07:00";
        static readonly TimeSpan Offset = TimeSpan.FromHours(7);

        readonly IElasticClient client;

        public PlateReportRepository(IElasticClient client)
        {
            this.client = client;
        }

        public bool Available { get { return client != null; } }

        /// <summary>Bắt đầu một lần tìm danh sách (đếm + phân trang).</summary>
        public PlateEventSearch Search(ReportFilter f)
        {
            Require();
            return new PlateEventSearch(client, f.From, f.To, BuildQuery(f), f.NewestFirst);
        }

        /// <summary>Số sự kiện theo từng kỳ (chỉ các kỳ có dữ liệu). Khóa = đầu kỳ theo giờ địa phương.</summary>
        public Dictionary<DateTime, long> CountByPeriod(ReportFilter f, PeriodKind kind)
        {
            var result = new Dictionary<DateTime, long>();
            string[] idx = Indices(f);
            if (idx.Length == 0) return result;

            var r = client.Search<BienSoLuuES>(s => s
                .Index(Nest.Indices.Index(idx)).IgnoreUnavailable().Size(0)
                .Query(BuildQuery(f))
                .Aggregations(a => a.DateHistogram("p", h => h
                    .Field(x => x.EventDateTime)
                    .CalendarInterval(Interval(kind))
                    .TimeZone(TimeZone)
                    .MinimumDocumentCount(1))));
            Check(r);
            foreach (var b in r.Aggregations.DateHistogram("p").Buckets)
            {
                DateTime start = ReportPeriod.BucketStart(kind, FromEsMillis(b.Key));
                long n;
                result.TryGetValue(start, out n);
                result[start] = n + (b.DocCount ?? 0);
            }
            return result;
        }

        /// <summary>Số sự kiện theo camera (CamID).</summary>
        public Dictionary<int, long> CountByCamera(ReportFilter f)
        {
            var result = new Dictionary<int, long>();
            string[] idx = Indices(f);
            if (idx.Length == 0) return result;

            var r = client.Search<BienSoLuuES>(s => s
                .Index(Nest.Indices.Index(idx)).IgnoreUnavailable().Size(0)
                .Query(BuildQuery(f))
                .Aggregations(a => a.Terms("c", t => t.Field(x => x.CamID).Size(2000))));
            Check(r);
            foreach (var b in r.Aggregations.Terms("c").Buckets)
            {
                int cam;
                if (int.TryParse(b.Key, out cam)) result[cam] = b.DocCount ?? 0;
            }
            return result;
        }

        /// <summary>Tổng số sự kiện khớp điều kiện.</summary>
        public long Count(ReportFilter f)
        {
            string[] idx = Indices(f);
            if (idx.Length == 0) return 0;
            var r = client.Count<BienSoLuuES>(c => c.Index(Nest.Indices.Index(idx)).IgnoreUnavailable().Query(BuildQuery(f)));
            if (!r.IsValid) throw new InvalidOperationException("Đếm biển số trên Elasticsearch lỗi: " + r.DebugInformation);
            return r.Count;
        }

        /// <summary>Các biển số xuất hiện nhiều nhất (tối đa top biển), kèm số biển khác nhau trong khoảng thời gian.</summary>
        public List<PlateStat> TopPlates(ReportFilter f, int top, out long distinctPlates)
        {
            distinctPlates = 0;
            var list = new List<PlateStat>();
            string[] idx = Indices(f);
            if (idx.Length == 0) return list;
            top = Math.Max(1, Math.Min(top, 5000));

            var r = client.Search<BienSoLuuES>(s => s
                .Index(Nest.Indices.Index(idx)).IgnoreUnavailable().Size(0)
                .Query(BuildQuery(f))
                .Aggregations(a => a
                    .Cardinality("distinct", c => c.Field(x => x.PlateNumber.Suffix("keyword")))
                    .Terms("pl", t => t
                        .Field(x => x.PlateNumber.Suffix("keyword"))
                        .Size(top)
                        .Order(o => o.CountDescending())
                        .Aggregations(aa => aa
                            .Min("first", m => m.Field(x => x.EventDateTime))
                            .Max("last", m => m.Field(x => x.EventDateTime))
                            .Terms("cams", c => c.Field(x => x.CamID).Size(20))))));
            Check(r);

            var card = r.Aggregations.Cardinality("distinct");
            if (card != null && card.Value.HasValue) distinctPlates = (long)card.Value.Value;

            foreach (var b in r.Aggregations.Terms("pl").Buckets)
            {
                var st = new PlateStat { Plate = b.Key, Count = b.DocCount ?? 0 };
                var mn = b.Min("first");
                var mx = b.Max("last");
                if (mn != null && mn.Value.HasValue) st.First = FromEsMillis(mn.Value.Value);
                if (mx != null && mx.Value.HasValue) st.Last = FromEsMillis(mx.Value.Value);
                var cams = b.Terms("cams");
                if (cams != null)
                    foreach (var c in cams.Buckets)
                    {
                        int id;
                        if (int.TryParse(c.Key, out id)) st.CameraIds.Add(id);
                    }
                list.Add(st);
            }
            return list;
        }

        /// <summary>Câu truy vấn theo bộ lọc (chụp giá trị lúc gọi). Luôn bỏ các bản ghi đã xác nhận xóa.</summary>
        public static Func<QueryContainerDescriptor<BienSoLuuES>, QueryContainer> BuildQuery(ReportFilter f)
        {
            var filters = new List<QueryContainer>
            {
                new DateRangeQuery
                {
                    Field = Infer.Field<BienSoLuuES>(x => x.EventDateTime),
                    GreaterThanOrEqualTo = f.From,
                    LessThanOrEqualTo = f.To,
                    TimeZone = TimeZone
                }
            };
            if (f.CameraId.HasValue)
                filters.Add(new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.CamID), Value = f.CameraId.Value });

            string plate = NormalizePlate(f.PlateText);
            if (plate != "")
                filters.Add(new WildcardQuery { Field = Infer.Field<BienSoLuuES>(x => x.PlateNumber.Suffix("keyword")), Value = "*" + plate + "*" });

            if (f.VehicleTypes != null && f.VehicleTypes.Length > 0)
                filters.Add(new TermsQuery { Field = Infer.Field<BienSoLuuES>(x => x.VehicleTypeByAI.Suffix("keyword")), Terms = f.VehicleTypes.Cast<object>().ToArray() });

            if (f.PlateColor.HasValue)
                filters.Add(new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.MauBien), Value = f.PlateColor.Value });

            QueryContainer query = new BoolQuery
            {
                Filter = filters,
                MustNot = new QueryContainer[] { new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.XacNhanXoa), Value = true } }
            };
            return q => query;
        }

        /// <summary>Biển số người dùng gõ: bỏ khoảng trắng, viết hoa, bỏ ký tự đại diện của wildcard.</summary>
        public static string NormalizePlate(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            var chars = text.Trim().ToUpperInvariant().Where(c => !char.IsWhiteSpace(c) && c != '*' && c != '?' && c != '\\');
            return new string(chars.ToArray());
        }

        string[] Indices(ReportFilter f)
        {
            Require();
            return PlateEventSearch.ExistingIndices(client, f.From, f.To);
        }

        void Require()
        {
            if (client == null) throw new InvalidOperationException(ReportText.T("Chưa kết nối Elasticsearch (dữ liệu biển số).", "Elasticsearch (plate data) is not connected."));
        }

        static void Check(ISearchResponse<BienSoLuuES> r)
        {
            if (!r.IsValid) throw new InvalidOperationException("Thống kê biển số trên Elasticsearch lỗi: " + r.DebugInformation);
        }

        static DateInterval Interval(PeriodKind kind)
        {
            switch (kind)
            {
                case PeriodKind.Week: return DateInterval.Week;
                case PeriodKind.Month: return DateInterval.Month;
                case PeriodKind.Quarter: return DateInterval.Quarter;
                case PeriodKind.Year: return DateInterval.Year;
                default: return DateInterval.Day;
            }
        }

        /// <summary>Mốc thời gian ES (mili giây UTC) → giờ địa phương +07:00.</summary>
        static DateTime FromEsMillis(double ms)
        {
            return new DateTime(1970, 1, 1).AddMilliseconds(ms).Add(Offset);
        }
    }
}
