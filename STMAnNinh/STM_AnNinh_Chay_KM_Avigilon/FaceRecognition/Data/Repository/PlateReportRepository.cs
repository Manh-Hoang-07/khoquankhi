using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Số liệu thống kê chi tiết biển số theo kỳ hoặc camera.</summary>
    public sealed class PlateBreakdown
    {
        public Dictionary<object, Dictionary<string, long>> Rows = new Dictionary<object, Dictionary<string, long>>();
        /// <summary>Số biển số khác nhau trong cả khoảng thời gian.</summary>
        public long Distinct;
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

        /// <summary>Chuẩn hóa loại xe (VehicleTypeByAI) về khóa cột: motor / car / bus / truck / other.</summary>
        public static string VehicleKey(string raw)
        {
            string v = (raw ?? "").Trim().ToLowerInvariant();
            return v == "motor" || v == "car" || v == "bus" || v == "truck" ? v : "other";
        }

        public static string ColorKey(string code)
        {
            return code == "0" || code == "1" || code == "2" || code == "3" ? code : "other";
        }

        /// <summary>
        /// Thống kê chi tiết: theo kỳ (kind != null) hoặc theo camera. Mỗi dòng có các khóa:
        /// total, distinct (số biển khác nhau), vt:{loại xe}, pc:{màu biển}, alert (khớp danh sách cảnh báo).
        /// Khóa dòng: đầu kỳ (DateTime) hoặc CamID (int). Distinct = số biển khác nhau trong cả khoảng thời gian.
        /// </summary>
        public PlateBreakdown Breakdown(ReportFilter f, PeriodKind? kind)
        {
            var result = new PlateBreakdown();
            string[] idx = Indices(f);
            if (idx.Length == 0) return result;

            Func<AggregationContainerDescriptor<BienSoLuuES>, IAggregationContainer> subs = aa => aa
                .Terms("vt", t => t.Field(x => x.VehicleTypeByAI.Suffix("keyword")).Size(30))
                .Terms("pc", t => t.Field(x => x.MauBien).Size(20))
                .Cardinality("dist", c => c.Field(x => x.PlateNumber.Suffix("keyword")))
                .Filter("alert", fl => fl.Filter(q => q.Term(x => x.IsDoiChieuThanhCong, true)));

            var r = client.Search<BienSoLuuES>(s =>
            {
                var q = s.Index(Nest.Indices.Index(idx)).IgnoreUnavailable().Size(0).Query(BuildQuery(f));
                return kind.HasValue
                    ? q.Aggregations(a => a
                        .Cardinality("distAll", c => c.Field(x => x.PlateNumber.Suffix("keyword")))
                        .DateHistogram("rows", h => h.Field(x => x.EventDateTime).CalendarInterval(Interval(kind.Value)).TimeZone(TimeZone).MinimumDocumentCount(1).Aggregations(subs)))
                    : q.Aggregations(a => a
                        .Cardinality("distAll", c => c.Field(x => x.PlateNumber.Suffix("keyword")))
                        .Terms("rows", t => t.Field(x => x.CamID).Size(2000).Aggregations(subs)));
            });
            Check(r);

            var all = r.Aggregations.Cardinality("distAll");
            if (all != null && all.Value.HasValue) result.Distinct = (long)all.Value.Value;

            if (kind.HasValue)
            {
                foreach (var b in r.Aggregations.DateHistogram("rows").Buckets)
                    Put(result.Rows, ReportPeriod.BucketStart(kind.Value, FromEsMillis(b.Key)), b.DocCount ?? 0, b.Terms("vt"), b.Terms("pc"), b.Cardinality("dist"), b.Filter("alert"));
            }
            else
            {
                foreach (var b in r.Aggregations.Terms("rows").Buckets)
                {
                    int cam;
                    if (int.TryParse(b.Key, out cam))
                        Put(result.Rows, cam, b.DocCount ?? 0, b.Terms("vt"), b.Terms("pc"), b.Cardinality("dist"), b.Filter("alert"));
                }
            }
            return result;
        }

        static void Put(Dictionary<object, Dictionary<string, long>> rows, object key, long total, TermsAggregate<string> vt, TermsAggregate<string> pc, ValueAggregate dist, SingleBucketAggregate alert)
        {
            Dictionary<string, long> d;
            if (!rows.TryGetValue(key, out d)) rows[key] = d = new Dictionary<string, long>();
            Action<string, long> add = (k, n) => { long o; d.TryGetValue(k, out o); d[k] = o + n; };
            add("total", total);
            if (dist != null && dist.Value.HasValue) add("distinct", (long)dist.Value.Value);
            if (alert != null) add("alert", alert.DocCount);
            if (vt != null) foreach (var x in vt.Buckets) add("vt:" + VehicleKey(x.Key), x.DocCount ?? 0);
            if (pc != null) foreach (var x in pc.Buckets) add("pc:" + ColorKey(x.Key), x.DocCount ?? 0);
        }

        /// <summary>Tổng số sự kiện khớp điều kiện.</summary>
        public long Count(ReportFilter f)
        {
            string[] idx = Indices(f);
            if (idx.Length == 0) return 0;
            var r = client.Count<BienSoLuuES>(c => c.Index(Nest.Indices.Index(idx)).IgnoreUnavailable().Query(BuildQuery(f)));
            if (!r.IsValid) throw new UserMessageException(ReportText.T("Không lấy được dữ liệu biển số từ máy chủ. Vui lòng thử lại sau hoặc báo quản trị viên.",
                    "Cannot get plate data from the server. Please try again later or contact the administrator."), new Exception(r.DebugInformation));
            return r.Count;
        }

        /// <summary>Câu truy vấn theo bộ lọc (chụp giá trị lúc gọi). Bỏ các bản ghi đã xóa, trừ khi f.Deleted (chỉ lấy đúng các bản ghi đó).</summary>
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

            if (!string.IsNullOrEmpty(f.PlateExact))
                filters.Add(new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.PlateNumber.Suffix("keyword")), Value = f.PlateExact });

            if (f.VehicleTypes != null && f.VehicleTypes.Length > 0)
                filters.Add(new TermsQuery { Field = Infer.Field<BienSoLuuES>(x => x.VehicleTypeByAI.Suffix("keyword")), Terms = f.VehicleTypes.Cast<object>().ToArray() });

            if (f.PlateColor.HasValue)
                filters.Add(new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.MauBien), Value = f.PlateColor.Value });

            if (f.PlateFormatValid.HasValue)
                filters.Add(new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.IsDungDinhDangBS), Value = f.PlateFormatValid.Value });

            var deleted = new TermQuery { Field = Infer.Field<BienSoLuuES>(x => x.XacNhanXoa), Value = true };
            if (f.Deleted) filters.Add(deleted);

            QueryContainer query = new BoolQuery
            {
                Filter = filters,
                MustNot = f.Deleted ? new QueryContainer[0] : new QueryContainer[] { deleted }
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
            if (client == null) throw new UserMessageException(ReportText.T("Chưa kết nối được máy chủ dữ liệu biển số. Vui lòng báo quản trị viên.", "The plate data server is not connected. Please contact the administrator."));
        }

        static void Check(ISearchResponse<BienSoLuuES> r)
        {
            if (!r.IsValid) throw new UserMessageException(ReportText.T("Không lấy được dữ liệu biển số từ máy chủ. Vui lòng thử lại sau hoặc báo quản trị viên.",
                    "Cannot get plate data from the server. Please try again later or contact the administrator."), new Exception(r.DebugInformation));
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
