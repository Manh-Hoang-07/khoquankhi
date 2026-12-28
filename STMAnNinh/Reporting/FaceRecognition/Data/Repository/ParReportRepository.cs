using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Results;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>
    /// Báo cáo người (PAR) — đếm sự kiện theo camera và theo giờ trong khoảng
    /// thời gian. Đọc thẳng Elasticsearch tblpar_yyyy_MM, không qua DB.
    /// </summary>
    public static class ParReportRepository
    {
        public sealed class ParDemTheoCamera
        {
            public int CameraID { get; set; }
            public long SoLuong { get; set; }
        }

        public sealed class ParDemTheoGio
        {
            public string Gio { get; set; } = "";   // "yyyy-MM-dd HH:00"
            public long SoLuong { get; set; }
        }

        /// <summary>Đếm sự kiện PAR theo camera trong [from, to].</summary>
        public static List<ParDemTheoCamera> DemTheoCamera(DateTime from, DateTime to, IElasticClient client = null)
        {
            client = client ?? AppState.configs.clientES;
            if (client == null) return new List<ParDemTheoCamera>(); // thống kê phụ: không throw khi chưa kết nối
            var indices = ParEventSearch.ExistingIndices(client, from, to);
            if (indices.Length == 0) return new List<ParDemTheoCamera>();

            var r = client.Search<ParLuuES>(s => s
                .Index(Nest.Indices.Index(indices))
                .Size(0)
                .Query(q => q.DateRange(f => f.Field(f1 => f1.ngaygio).GreaterThanOrEquals(from).LessThanOrEquals(to)))
                .Aggregations(a => a
                    .Terms("theo_camera", t => t.Field(f => f.CameraID).Size(200))));
            if (!r.IsValid || r.Aggregations == null) return new List<ParDemTheoCamera>();

            var agg = r.Aggregations.Terms("theo_camera");
            if (agg == null) return new List<ParDemTheoCamera>();
            return agg.Buckets.Select(b => new ParDemTheoCamera
            {
                CameraID = b.Key == null ? 0 : int.Parse(b.Key),
                SoLuong = b.DocCount ?? 0
            }).OrderByDescending(x => x.SoLuong).ToList();
        }

        /// <summary>Đếm sự kiện PAR theo giờ (yyyy-MM-dd HH:00) trong [from, to].</summary>
        public static List<ParDemTheoGio> DemTheoGio(DateTime from, DateTime to, IElasticClient client = null)
        {
            client = client ?? AppState.configs.clientES;
            if (client == null) return new List<ParDemTheoGio>(); // thống kê phụ: không throw khi chưa kết nối
            var indices = ParEventSearch.ExistingIndices(client, from, to);
            if (indices.Length == 0) return new List<ParDemTheoGio>();

            var r = client.Search<ParLuuES>(s => s
                .Index(Nest.Indices.Index(indices))
                .Size(0)
                .Query(q => q.DateRange(f => f.Field(f1 => f1.ngaygio).GreaterThanOrEquals(from).LessThanOrEquals(to)))
                .Aggregations(a => a
                    .DateHistogram("theo_gio", h => h
                        .Field(f => f.ngaygio)
                        .CalendarInterval(DateInterval.Hour))));
            if (!r.IsValid || r.Aggregations == null) return new List<ParDemTheoGio>();

            var agg = r.Aggregations.DateHistogram("theo_gio");
            if (agg == null) return new List<ParDemTheoGio>();
            return agg.Buckets.Select(b => new ParDemTheoGio
            {
                Gio = b.KeyAsString ?? "",
                SoLuong = b.DocCount ?? 0
            }).OrderBy(x => x.Gio).ToList();
        }
    }
}
