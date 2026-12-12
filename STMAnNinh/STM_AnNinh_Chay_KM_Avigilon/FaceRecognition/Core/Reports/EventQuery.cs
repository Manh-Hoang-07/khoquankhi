using System;
using System.Collections.Generic;
using System.Linq;
using STM_AnNinh.Core.Reports.Export;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Reports
{
    /// <summary>Một lần tìm sự kiện theo bộ lọc: đếm, lấy trang, đọc hết để xuất. Biển số đi Elasticsearch, còn lại đi PostgreSQL.</summary>
    public abstract class EventQuery
    {
        public ReportFilter Filter { get; private set; }
        public long Total { get; protected set; }

        protected EventQuery(ReportFilter f) { Filter = f; }

        /// <summary>Đếm và trả trang đầu.</summary>
        public abstract List<EventItem> Open(int pageSize);
        public abstract List<EventItem> GetPage(long offset, int size);
        public abstract IEnumerable<List<EventItem>> ReadAll(int batch);

        /// <summary>Tạo truy vấn phù hợp loại sự kiện. cameraName dùng để điền tên camera cho biển số.</summary>
        public static EventQuery Create(ReportFilter f, Func<int, string> cameraName)
        {
            if (f.Source.Kind == SourceKind.Plate)
                return new PlateQuery(f, new PlateReportRepository(AppState.configs.clientES), cameraName);
            return new DbQuery(f, AppState.configs.Repo.Reports, cameraName);
        }

        sealed class PlateQuery : EventQuery
        {
            readonly PlateEventSearch search;
            readonly Func<int, string> cameraName;

            public PlateQuery(ReportFilter f, PlateReportRepository repo, Func<int, string> cameraName) : base(f)
            {
                search = repo.Search(f);
                this.cameraName = cameraName;
            }

            public override List<EventItem> Open(int pageSize)
            {
                var hits = search.Open(pageSize, false);
                Total = search.Total;
                return hits.Select(h => EventItem.FromPlate(h.Id, h.Source, cameraName)).ToList();
            }

            public override List<EventItem> GetPage(long offset, int size)
            {
                var hits = search.GetPage(offset, size);
                Total = search.Total;
                return hits.Select(h => EventItem.FromPlate(h.Id, h.Source, cameraName)).ToList();
            }

            public override IEnumerable<List<EventItem>> ReadAll(int batch)
            {
                foreach (var hits in search.ReadAll(batch))
                    yield return hits.Select(h => EventItem.FromPlate(h.Id, h.Source, cameraName)).ToList();
            }
        }

        sealed class DbQuery : EventQuery
        {
            readonly EventReportRepository repo;
            readonly Func<int, string> cameraName;

            public DbQuery(ReportFilter f, EventReportRepository repo, Func<int, string> cameraName) : base(f) { this.repo = repo; this.cameraName = cameraName; }

            // tên camera theo cấu hình hiện tại (cùng cách đặt tên với bộ lọc camera); sự kiện chỉ lưu tên điểm giám sát
            List<EventItem> Named(List<EventItem> items)
            {
                foreach (var e in items)
                {
                    string n = cameraName == null ? null : cameraName(e.CameraId);
                    if (!string.IsNullOrEmpty(n)) e.CameraName = n;
                }
                return items;
            }

            public override List<EventItem> Open(int pageSize)
            {
                Total = repo.Count(Filter);
                return Total == 0 ? new List<EventItem>() : Named(repo.Page(Filter, 0, pageSize));
            }

            public override List<EventItem> GetPage(long offset, int size) { return Named(repo.Page(Filter, offset, size)); }

            public override IEnumerable<List<EventItem>> ReadAll(int batch)
            {
                foreach (var items in repo.ReadAll(Filter, batch)) yield return Named(items);
            }
        }
    }

    /// <summary>Cột hiển thị / xuất file của báo cáo sự kiện theo loại dữ liệu.</summary>
    public sealed class EventColumn
    {
        public string Header;
        public float Width;
        public Func<EventItem, object> Value;

        public EventColumn(string header, float width, Func<EventItem, object> value) { Header = header; Width = width; Value = value; }

        public static List<EventColumn> For(SourceKind kind)
        {
            var cols = new List<EventColumn>
            {
                new EventColumn(ReportText.T("Thời gian", "Time"), 1.5f, e => e.Time),
                new EventColumn(ReportText.T("Camera", "Camera"), 1.6f, e => e.CameraName),
                new EventColumn(ReportText.T("Tọa độ GPS", "GPS"), 1.2f, e => e.Gps),
            };
            switch (kind)
            {
                case SourceKind.Plate:
                    cols.Add(new EventColumn(ReportText.T("Biển số", "Plate"), 1.1f, e => e.Plate));
                    cols.Add(new EventColumn(ReportText.T("Loại xe", "Vehicle"), 1f, e => e.VehicleType));
                    cols.Add(new EventColumn(ReportText.T("Màu biển", "Plate color"), 0.8f, e => e.PlateColor));
                    cols.Add(new EventColumn(ReportText.T("Màu xe", "Color"), 0.8f, e => e.VehicleColor));
                    cols.Add(new EventColumn(ReportText.T("Đối tượng / chủ xe", "Owner"), 1.4f, e => e.Content));
                    cols.Add(new EventColumn(ReportText.T("Trạng thái", "Status"), 1f, e => e.Status));
                    break;
                case SourceKind.Face:
                    cols.Add(new EventColumn(ReportText.T("Họ tên", "Name"), 1.6f, e => e.Content));
                    cols.Add(new EventColumn(ReportText.T("Trạng thái", "Status"), 1f, e => e.Status));
                    cols.Add(new EventColumn(ReportText.T("Ghi chú", "Note"), 2f, e => e.Note));
                    break;
                default:
                    cols.Add(new EventColumn(ReportText.T("Loại cảnh báo", "Alert type"), 1.3f, e => e.TypeName));
                    cols.Add(new EventColumn(ReportText.T("Nội dung", "Content"), 1f, e => e.Content));
                    cols.Add(new EventColumn(ReportText.T("Trạng thái", "Status"), 1.3f, e => e.Status));
                    cols.Add(new EventColumn(ReportText.T("Ghi chú xử lý", "Review note"), 2f, e => e.Note));
                    break;
            }
            return cols;
        }

        /// <summary>Bảng xuất file từ danh sách sự kiện (có cột STT).</summary>
        public static ReportTable ToTable(string title, ReportFilter f, IList<EventItem> items, bool withImages, string footer)
        {
            var cols = For(f.Source.Kind);
            var t = new ReportTable { Title = title, SheetName = f.Source.Name };
            t.Info.AddRange(f.Describe());
            t.Info.Add(ReportText.T("Tổng số: ", "Total: ") + items.Count.ToString("#,##0", ReportText.Vi) + " - " + ReportExport.ExportedBy());
            t.Columns.Add(new ReportColumn(ReportText.T("STT", "No."), 0.5f, true));
            t.Columns.AddRange(cols.Select(c => new ReportColumn(c.Header, c.Width)));
            int i = 0;
            foreach (var e in items)
            {
                var row = new object[cols.Count + 1];
                row[0] = ++i;
                for (int c = 0; c < cols.Count; c++) row[c + 1] = cols[c].Value(e);
                t.Rows.Add(row);
            }
            if (withImages) t.RowImages = items.Select(e => e.BestImage()).ToList();
            t.Footer = footer;
            return t;
        }
    }
}
