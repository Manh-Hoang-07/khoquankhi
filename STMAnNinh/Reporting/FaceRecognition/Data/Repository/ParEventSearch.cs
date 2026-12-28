using System;
using System.Collections.Generic;
using System.Linq;
using Nest;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>
    /// Tìm sự kiện người (PAR) trên Elasticsearch — index theo tháng tblpar_yyyy_MM.
    /// Một truy vấn cho cả khoảng [from, to] (mọi index tháng có thật), sắp theo
    /// ngaygio giảm dần. Dùng từ luồng nền; các lời gọi được tuần tự hoá.
    /// Riêng với khuôn mặt (SQL) và biển số (PlateEventSearch).
    /// </summary>
    public sealed class ParEventSearch
    {
        public const string IndexPrefix = "tblpar_";

        readonly IElasticClient client;
        readonly Func<QueryContainerDescriptor<ParLuuES>, QueryContainer> query;
        readonly bool descending;
        readonly string[] indices;
        readonly object gate = new object();

        /// <summary>Số sự kiện khớp điều kiện, theo lần hỏi ES gần nhất.</summary>
        public long Total { get; private set; }

        public ParEventSearch(IElasticClient client, DateTime from, DateTime to,
                                Func<QueryContainerDescriptor<ParLuuES>, QueryContainer> query, bool descending = true)
        {
            if (client == null)
                throw new UserMessageException(ReportText.T("Chưa kết nối được máy chủ dữ liệu người. Vui lòng báo quản trị viên.",
                    "The person data server is not connected. Please contact the administrator."));
            this.client = client;
            this.query = query;
            this.descending = descending;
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
            if (!cat.IsValid) throw new UserMessageException(ReportText.T("Không lấy được dữ liệu người từ máy chủ. Vui lòng thử lại sau hoặc báo quản trị viên.",
                    "Cannot get person data from the server. Please try again later or contact the administrator."), new Exception(cat.DebugInformation));
            var have = new HashSet<string>(cat.Records.Select(r => r.Index));
            return wanted.Where(have.Contains).ToArray();
        }

        /// <summary>Đếm số khớp rồi lấy trang đầu.</summary>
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

        /// <summary>Các dòng [offset, offset + size) theo dữ liệu ES hiện tại.</summary>
        public List<IHit<ParLuuES>> GetPage(long offset, int size)
        {
            lock (gate)
            {
                if (indices.Length == 0 || size <= 0 || offset < 0) return new List<IHit<ParLuuES>>();
                // offset + size > 10000 (giới hạn max_result_window mặc định): vẫn From/Size trực tiếp,
                // chưa nâng max_result_window cho tblpar_*; giữ hành vi như bản Processing.
                var r = Run(s => s.From((int)offset).Size(size));
                UpdateTotal(r);
                return r.Hits.ToList();
            }
        }

        /// <summary>Đếm sự kiện khớp điều kiện (không lấy tài liệu).</summary>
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

        ISearchResponse<ParLuuES> Run(Func<SearchDescriptor<ParLuuES>, SearchDescriptor<ParLuuES>> shape)
        {
            SortOrder order = descending ? SortOrder.Descending : SortOrder.Ascending;
            return client.Search<ParLuuES>(s => shape(s
                .Index(Nest.Indices.Index(indices))
                .IgnoreUnavailable()
                .TrackTotalHits(true)
                .Query(query)
                .Sort(so => so.Field(f => f.ngaygio, order).Field(f => f.CameraID, order))));
        }

        void UpdateTotal(ISearchResponse<ParLuuES> r)
        {
            if (r != null && r.IsValid) Total = r.Total;
        }
    }
}
