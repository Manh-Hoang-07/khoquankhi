using System;
using System.Collections.Generic;
using System.Linq;
using STM_Shared.Reports;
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

        /// <summary>Đếm và tải lại sau khi xóa tạm / khôi phục: tổng số đổi, trang đang xem có thể không còn.</summary>
        public static Tuple<EventQuery, List<EventItem>, int> Reload(ReportFilter f, Func<int, string> cameraName, int page, int size)
        {
            var q = Create(f, cameraName);
            var items = q.Open(size);
            int p = (int)Math.Max(1, Math.Min(page, (q.Total + size - 1) / size));
            if (p > 1) items = q.GetPage((long)(p - 1) * size, size);
            return Tuple.Create(q, items, p);
        }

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
        public ReportField Field;
        public string Header;
        public float Width;
        public Func<EventItem, object> Value;

        public EventColumn(ReportField field, float width, Func<EventItem, object> value) { Field = field; Header = ReportTemplate.Header(field); Width = width; Value = value; }

        public static List<EventColumn> For(SourceKind kind)
        {
            var cols = new List<EventColumn>
            {
                new EventColumn(ReportField.Time, 1.5f, e => e.Time),
                new EventColumn(ReportField.Camera, 1.6f, e => e.CameraName),
                new EventColumn(ReportField.Gps, 1.2f, e => e.Gps),
            };
            switch (kind)
            {
                case SourceKind.Plate:
                    cols.Add(new EventColumn(ReportField.Plate, 1.1f, e => e.Plate));
                    cols.Add(new EventColumn(ReportField.VehicleType, 1f, e => e.VehicleType));
                    cols.Add(new EventColumn(ReportField.PlateColor, 0.8f, e => e.PlateColor));
                    cols.Add(new EventColumn(ReportField.VehicleColor, 0.8f, e => e.VehicleColor));
                    cols.Add(new EventColumn(ReportField.Name, 1.4f, e => e.Content));
                    cols.Add(new EventColumn(ReportField.Status, 1f, e => e.Status));
                    break;
                case SourceKind.Face:
                    cols.Add(new EventColumn(ReportField.Name, 1.6f, e => e.Content));
                    cols.Add(new EventColumn(ReportField.Status, 1f, e => e.Status));
                    cols.Add(new EventColumn(ReportField.Note, 2f, e => e.Note));
                    break;
                default:
                    cols.Add(new EventColumn(ReportField.AlertType, 1.3f, e => e.TypeName));
                    cols.Add(new EventColumn(ReportField.Content, 1f, e => e.Content));
                    cols.Add(new EventColumn(ReportField.Status, 1.3f, e => e.Status));
                    cols.Add(new EventColumn(ReportField.Note, 2f, e => e.Note));
                    break;
            }
            return cols;
        }

        public static ReportTable ToTable(ReportFilter f, IList<EventItem> items, bool pictures, string footer)
        {
            var cols = For(f.Source.Kind);
            var fields = cols.Select(c => c.Field).Concat(new[] { ReportField.Image, ReportField.PanoramaImage }).ToList();
            if (f.Source.Kind == SourceKind.Plate) fields.Add(ReportField.PlateImage);

            var rows = items.Select(e =>
            {
                var row = new ReportRow();
                foreach (var c in cols) row[c.Field] = c.Value(e);
                row[ReportField.Image] = e.Locate(e.ImagePath);
                row[ReportField.PanoramaImage] = e.Locate(e.FullImagePath);
                row[ReportField.PlateImage] = e.Locate(e.PlateImagePath);
                return row;
            });
            var t = ReportTemplate.Build(ReportTemplate.Title(pictures, f.Source.Name), f.Source.Name, f.Describe(), fields, rows);
            t.Footer = footer;
            return t;
        }
    }
}
