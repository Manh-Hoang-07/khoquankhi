using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>
    /// BÃ¡o cÃ¡o ngÆ°á»i (PAR) â€” Ä‘áº¿m sá»± kiá»‡n theo camera vÃ  theo giá» trong khoáº£ng
    /// thá»i gian. Äá»c tháº³ng Elasticsearch tblpar_yyyy_MM, khÃ´ng qua DB.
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

        /// <summary>Äáº¿m sá»± kiá»‡n PAR theo camera trong [from, to].</summary>
        public static List<ParDemTheoCamera> DemTheoCamera(DateTime from, DateTime to, IElasticClient client = null)
        {
            client = client ?? AppState.configs.clientES;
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

        /// <summary>Äáº¿m sá»± kiá»‡n PAR theo giá» (yyyy-MM-dd HH:00) trong [from, to].</summary>
        public static List<ParDemTheoGio> DemTheoGio(DateTime from, DateTime to, IElasticClient client = null)
        {
            client = client ?? AppState.configs.clientES;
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

