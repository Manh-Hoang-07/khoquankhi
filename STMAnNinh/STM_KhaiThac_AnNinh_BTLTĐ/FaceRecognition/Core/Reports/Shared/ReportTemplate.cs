using System;
using System.Collections.Generic;
using System.Linq;

namespace STM_Shared.Reports
{
    /// <summary>
    /// Mọi cột có thể có trên báo cáo của cả hai phần mềm. Thứ tự khai báo ở đây là thứ tự cột trên mọi báo cáo
    /// (lưới, ảnh; Excel, PDF, CSV). Báo cáo nào không có dữ liệu cho cột nào thì bỏ cột đó, thứ tự còn lại giữ nguyên.
    /// </summary>
    public enum ReportField
    {
        Time, Camera, Gps,
        UserName, AccountName, Role, Module, Category, ActionCode, Result, Action,
        AlertType, Plate, VehicleType, PlateColor, VehicleColor, VehicleBrand, VehicleModel,
        OwnerName, Name, BirthYear, Alias, VehicleGroup, Group,
        Content, Confidence, Case, AlertUnit,
        Status, Note, Handler, ProcessingPc,
        // đường dẫn ảnh luôn ở cuối
        Image, PlateImage, PanoramaImage
    }

    /// <summary>Một dòng báo cáo: giá trị theo cột.</summary>
    public sealed class ReportRow : Dictionary<ReportField, object> { }

    /// <summary>Mẫu chung: tiêu đề, điều kiện lọc, tổng số, người xuất, cột STT rồi các cột theo thứ tự chuẩn.</summary>
    public static class ReportTemplate
    {
        /// <summary>"BÁO CÁO SỰ KIỆN ..." hoặc "BÁO CÁO ẢNH ..."; typeName là tên loại sự kiện đã dịch.</summary>
        public static string Title(bool pictures, string typeName)
        {
            string head = pictures ? ReportHost.T("BÁO CÁO ẢNH", "PHOTO REPORT") : ReportHost.T("BÁO CÁO SỰ KIỆN", "EVENT REPORT");
            return head + (ReportHost.T(" ", " - ")) + (typeName ?? "").ToUpper(ReportHost.Vi);
        }

        public static string FileName(bool pictures, string typeKey)
        {
            return (pictures ? ReportHost.T("BaoCaoAnh_", "PhotoReport_") : ReportHost.T("BaoCaoSuKien_", "EventReport_")) + typeKey;
        }

        /// <summary>Các dòng điều kiện lọc; camera trống = tất cả.</summary>
        public static List<string> Conditions(DateTime from, DateTime to, string eventType, string camera)
        {
            var lines = new List<string> { ReportHost.T("Thời gian: ", "Time: ") + ReportHost.Period(from, to) };
            if (!string.IsNullOrEmpty(eventType)) lines.Add(ReportHost.T("Loại sự kiện: ", "Event type: ") + eventType);
            lines.Add(ReportHost.T("Camera: ", "Camera: ") + (string.IsNullOrEmpty(camera) ? ReportHost.T("Tất cả", "All") : camera));
            return lines;
        }

        /// <summary>Dựng bảng theo mẫu chung; dùng nguyên bảng này cho cả Excel, PDF và CSV.</summary>
        public static ReportTable Build(string title, string sheetName, IEnumerable<string> conditions,
            IEnumerable<ReportField> fields, IEnumerable<ReportRow> rows)
        {
            var cols = fields.Distinct().OrderBy(f => f).ToList();

            var t = new ReportTable { Title = title, SheetName = sheetName };
            t.Columns.Add(new ReportColumn(ReportHost.T("STT", "No."), 0.5f, true));
            foreach (var f in cols)
            {
                var column = Column(f);
                column.IsImage = f >= ReportField.Image;
                t.Columns.Add(column);
            }

            foreach (var r in rows)
            {
                var cells = new object[cols.Count + 1];
                cells[0] = t.Rows.Count + 1;
                for (int c = 0; c < cols.Count; c++)
                {
                    object v;
                    cells[c + 1] = r.TryGetValue(cols[c], out v) ? v : "";
                }
                t.Rows.Add(cells);
            }

            t.Info.AddRange(conditions);
            t.Info.Add(ReportHost.T("Tổng số: ", "Total: ") + t.Rows.Count.ToString("#,##0", ReportHost.Vi) + " - " + ReportExport.ExportedBy());
            return t;
        }

        /// <summary>
        /// Bảng xuất danh sách phương tiện / biển số. columns ánh xạ cột báo cáo sang tên cột trong data
        /// (hai phần mềm đặt tên cột khác nhau); plate, owner là điều kiện tìm kiếm đang dùng.
        /// </summary>
        public static ReportTable VehicleList(System.Data.DataTable data, IDictionary<ReportField, string> columns, string plate, string owner)
        {
            string all = ReportHost.T("Tất cả", "All");
            var conditions = new List<string>
            {
                ReportHost.T("Biển số: ", "Plate: ") + (string.IsNullOrWhiteSpace(plate) ? all : plate.Trim()),
                ReportHost.T("Chủ xe: ", "Owner: ") + (string.IsNullOrWhiteSpace(owner) ? all : owner.Trim())
            };
            return Build(ReportHost.T("DANH SÁCH PHƯƠNG TIỆN / BIỂN SỐ XE", "VEHICLE / LICENSE PLATE LIST"),
                         ReportHost.T("Danh sách biển số", "License plates"), conditions, columns.Keys, Rows(data, columns));
        }

        /// <summary>
        /// Bảng xuất danh sách khuôn mặt cảnh báo. filters là điều kiện tìm kiếm theo cột; giá trị trống thì không in.
        /// </summary>
        public static ReportTable WatchlistFaces(System.Data.DataTable data, IDictionary<ReportField, string> columns, IDictionary<ReportField, string> filters)
        {
            var conditions = filters.Where(f => !string.IsNullOrWhiteSpace(f.Value))
                                    .Select(f => Header(f.Key) + ": " + f.Value.Trim()).ToList();
            if (conditions.Count == 0) conditions.Add(ReportHost.T("Điều kiện tìm: Tất cả", "Search filters: All"));
            return Build(ReportHost.T("DANH SÁCH KHUÔN MẶT CẢNH BÁO", "WATCHLIST FACES"),
                         ReportHost.T("Khuôn mặt cảnh báo", "Watchlist faces"), conditions, columns.Keys, Rows(data, columns));
        }

        static IEnumerable<ReportRow> Rows(System.Data.DataTable data, IDictionary<ReportField, string> columns)
        {
            return data.Rows.Cast<System.Data.DataRow>().Select(dr =>
            {
                var r = new ReportRow();
                foreach (var c in columns) r[c.Key] = dr[c.Value].ToString();
                return r;
            });
        }

        public static string Header(ReportField f) { return Column(f).Header; }

        static ReportColumn Column(ReportField f)
        {
            switch (f)
            {
                case ReportField.Time: return Col("Thời gian", "Time", 1.5f);
                case ReportField.Camera: return Col("Camera", "Camera", 1.6f);
                case ReportField.Gps: return Col("Tọa độ GPS", "GPS", 1.3f);
                case ReportField.UserName: return Col("Tên đăng nhập", "Username", 1.3f);
                case ReportField.AccountName: return Col("Tên tài khoản", "Account name", 1.6f);
                case ReportField.Role: return Col("Vai trò", "Role", 1.3f);
                case ReportField.Module: return Col("Phần mềm", "Software", 1.3f);
                case ReportField.Category: return Col("Nhóm", "Group", 0.9f);
                case ReportField.ActionCode: return Col("Hành động", "Action code", 1.6f);
                case ReportField.Result: return Col("Kết quả", "Result", 0.9f);
                case ReportField.Action: return Col("Nội dung thao tác", "Action", 4f);
                case ReportField.AlertType: return Col("Loại cảnh báo", "Alert type", 1.3f);
                case ReportField.Plate: return Col("Biển số", "Plate", 1.1f);
                case ReportField.VehicleType: return Col("Loại xe", "Vehicle type", 0.9f);
                case ReportField.PlateColor: return Col("Màu biển", "Plate color", 0.8f);
                case ReportField.VehicleColor: return Col("Màu xe", "Vehicle color", 0.8f);
                case ReportField.VehicleBrand: return Col("Nhãn hiệu xe", "Brand", 1.1f);
                case ReportField.VehicleModel: return Col("Mã xe", "Model", 0.9f);
                case ReportField.OwnerName: return Col("Tên chủ xe", "Owner name", 1.6f);
                case ReportField.VehicleGroup: return Col("Nhóm xe", "Vehicle group", 1.1f);
                case ReportField.Name: return Col("Họ tên", "Name", 1.6f);
                case ReportField.BirthYear: return Col("Năm sinh", "Year of birth", 0.8f);
                case ReportField.AlertUnit: return Col("Đơn vị cần cảnh báo", "Alert unit", 1.5f);
                case ReportField.Alias: return Col("Biệt danh", "Alias", 1.1f);
                case ReportField.Group: return Col("Nhóm", "Group", 1.1f);
                case ReportField.Content: return Col("Nội dung", "Content", 1.4f);
                case ReportField.Confidence: return new ReportColumn(ReportHost.T("Độ tin cậy", "Confidence"), 0.8f, true);
                case ReportField.Case: return Col("Vụ việc", "Case", 1.5f);
                case ReportField.Status: return Col("Trạng thái", "Status", 1.2f);
                case ReportField.Note: return Col("Ghi chú", "Note", 1.8f);
                case ReportField.Handler: return Col("Người xử lý", "Handled by", 1.1f);
                case ReportField.ProcessingPc: return Col("Máy xử lý", "Processing PC", 1.1f);
                case ReportField.Image: return Col("Ảnh", "Image", 3f);
                case ReportField.PlateImage: return Col("Ảnh biển số", "Plate image", 3f);
                case ReportField.PanoramaImage: return Col("Ảnh toàn cảnh", "Panorama image", 3f);
                default: throw new ArgumentOutOfRangeException("f");
            }
        }

        static ReportColumn Col(string vi, string en, float width) { return new ReportColumn(ReportHost.T(vi, en), width); }
    }
}
