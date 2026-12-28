using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>
    /// TÃ¬m sá»± kiá»‡n ngÆ°á»i (PAR) trÃªn Elasticsearch â€” index theo thÃ¡ng tblpar_yyyy_MM.
    /// Má»™t truy váº¥n cho cáº£ khoáº£ng [from, to] (má»i index thÃ¡ng cÃ³ tháº­t), sáº¯p theo
    /// ngaygio giáº£m dáº§n. DÃ¹ng tá»« luá»“ng ná»n; cÃ¡c lá»i gá»i Ä‘Æ°á»£c tuáº§n tá»± hoÃ¡.
    /// RiÃªng vá»›i khuÃ´n máº·t (SQL) vÃ  biá»ƒn sá»‘ (PlateEventSearch).
    /// </summary>
    public sealed class ParEventSearch
    {
        public const string IndexPrefix = "tblpar_";

        readonly IElasticClient client;
        readonly Func<QueryContainerDescriptor<ParLuuES>, QueryContainer> query;
        readonly string[] indices;
        readonly object gate = new object();

        /// <summary>Sá»‘ sá»± kiá»‡n khá»›p Ä‘iá»u kiá»‡n, theo láº§n há»i ES gáº§n nháº¥t.</summary>
        public long Total { get; private set; }

        public ParEventSearch(IElasticClient client, DateTime from, DateTime to,
                                Func<QueryContainerDescriptor<ParLuuES>, QueryContainer> query)
        {
            this.client = client;
            this.query = query;
            indices = ExistingIndices(client, from, to);
        }

        public static List<string> MonthIndices(DateTime from, DateTime to)
        {
            var list = new List<string>();
            for (var m = new DateTime(from.Year, from.Month, 1); m <= to; m = m.AddMonths(1))
                list.Add(IndexPrefix + m.ToString("yyyy_MM"));
            return list;
        }

        public static string[] ExistingIndices(IElasticClient client, DateTime from, DateTime to)
        {
            var wanted = MonthIndices(from, to);
            if (wanted.Count == 0) return new string[0];
            var cat = client.Cat.Indices(c => c.Index(IndexPrefix + "*"));
            if (!cat.IsValid) return new string[0];
            var have = new HashSet<string>(cat.Records.Select(r => r.Index));
            return wanted.Where(have.Contains).ToArray();
        }

        /// <summary>Äáº¿m sá»‘ khá»›p rá»“i láº¥y trang Ä‘áº§u.</summary>
        public List<IHit<ParLuuES>> Open(int pageSize)
        {
            lock (gate)
            {
                Total = 0;
                if (indices.Length == 0 || pageSize <= 0) return new List<IHit<ParLuuES>>();
                var r = Run(s => s.From(0).Size(pageSize));
                UpdateTotal(r);
                return r.Hits.ToList();
            }
        }

        /// <summary>CÃ¡c dÃ²ng [offset, offset + size) theo dá»¯ liá»‡u ES hiá»‡n táº¡i.</summary>
        public List<IHit<ParLuuES>> GetPage(long offset, int size)
        {
            lock (gate)
            {
                if (indices.Length == 0 || size <= 0 || offset < 0) return new List<IHit<ParLuuES>>();
                var r = Run(s => s.From((int)offset).Size(size));
                UpdateTotal(r);
                return r.Hits.ToList();
            }
        }

        /// <summary>Äáº¿m sá»± kiá»‡n khá»›p Ä‘iá»u kiá»‡n (khÃ´ng láº¥y tÃ i liá»‡u).</summary>
        public long Count()
        {
            lock (gate)
            {
                if (indices.Length == 0) return 0;
                var r = client.Count<ParLuuES>(c => c.Index(Nest.Indices.Index(indices)).Query(query));
                if (!r.IsValid) return 0;
                Total = r.Count;
                return r.Count;
            }
        }

        private ISearchResponse<ParLuuES> Run(Func<SearchDescriptor<ParLuuES>, SearchDescriptor<ParLuuES>> shape)
        {
            return client.Search<ParLuuES>(s => shape(s
                .Index(Nest.Indices.Index(indices))
                .IgnoreUnavailable()
                .TrackTotalHits(true)
                .Query(query)
                .Sort(so => so.Field(f => f.ngaygio, SortOrder.Descending).Field(f => f.CameraID, SortOrder.Descending))));
        }

        private void UpdateTotal(ISearchResponse<ParLuuES> r)
        {
            if (r != null && r.IsValid) Total = r.Total;
        }
    }
}

