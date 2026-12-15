using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Reports.Plate;
using STM_KhaiThac_AnNinh.Models.AI;

namespace STM_KhaiThac_AnNinh.Core.Tracing
{
    /// <summary>Các lần xuất hiện tìm được, sắp theo thời gian tăng dần.</summary>
    public sealed class TraceResult
    {
        public List<DoiTuongChonTracking> Items = new List<DoiTuongChonTracking>();
        /// <summary>Tổng số lần khớp; lớn hơn Items.Count khi bị cắt bớt.</summary>
        public long Total;
    }

    /// <summary>
    /// Truy vết một đối tượng từ form chi tiết: tìm mọi lần xuất hiện trong khoảng thời gian,
    /// lấy tối đa <see cref="MaxPoints"/> lần gần nhất. Truy vấn chậm, gọi từ luồng nền.
    /// </summary>
    public static class TraceService
    {
        public const int MaxPoints = 200;

        /// <summary>Theo đúng biển số (không khớp một phần như báo cáo), dữ liệu trên Elasticsearch.</summary>
        public static TraceResult FindPlate(string plate, DateTime from, DateTime to)
        {
            var filter = new ReportFilter { From = from, To = to, PlateExact = plate, PlateFormatValid = null };
            var search = new PlateReportRepository(AppState.configs.clientES).Search(filter);

            var result = new TraceResult();
            foreach (var hit in search.Open(MaxPoints, false))
            {
                var bs = frmBCBienSo.ToResult(hit.Source, hit.Id);
                result.Items.Add(new DoiTuongChonTracking
                {
                    loaiBaoCao = 1,
                    ngaygio = hit.Source.EventDateTime,
                    tenbang = hit.Index,
                    idElasticBienSo = hit.Id,
                    bienSo = hit.Source.PlateNumber,
                    vitri = hit.Source.ViTri ?? "",
                    kinhdo = Coordinate(hit.Source.KinhDo),
                    vido = Coordinate(hit.Source.ViDo),
                    vehicleimagepath = hit.Source.PathImageToanCanh ?? "",
                    ketQua = bs
                });
            }
            result.Total = search.Total;
            result.Items = result.Items.OrderBy(x => x.ngaygio).ToList();
            return result;
        }

        /// <summary>
        /// Người đã nhận dạng trong sự kiện khuôn mặt <paramref name="eventId"/>: các sự kiện khớp cùng mã nhân viên
        /// (không có mã thì theo ID nhân viên). Sự kiện đã xóa tạm không tính.
        /// </summary>
        public static TraceResult FindPerson(long eventId, DateTime eventTime, DateTime from, DateTime to)
        {
            var reports = AppState.configs.Repo.Reports;
            var result = new TraceResult();

            DataTable source = reports.Event(EventTables.Face, eventId, new[] { "MaSoNhanVien", "IDNhanVien" }, eventTime);
            if (source.Rows.Count == 0) return result;
            string code = Convert.ToString(source.Rows[0]["MaSoNhanVien"]);
            object id = source.Rows[0]["IDNhanVien"];

            var conds = new List<EventCond> { new EventCond("IsDoiChieuThanhCong", "=", true), new EventCond("isXoaTam", "=", false) };
            if (code != "") conds.Add(new EventCond("MaSoNhanVien", "=", code));
            else if (id != DBNull.Value && Convert.ToInt64(id) > 0) conds.Add(new EventCond("IDNhanVien", "=", id));
            else return result;

            var cols = new[] { "ID", "EventDateTime", "TenCam", "KinhDo", "ViDo", "TenNhanVien" };
            foreach (DataRow row in reports.Events(EventTables.Face, from, to, conds, cols, true, MaxPoints).Rows)
            {
                long idEvent = Convert.ToInt64(row["ID"]);
                DateTime time = Convert.ToDateTime(row["EventDateTime"]);
                string camera = Convert.ToString(row["TenCam"]);
                string name = Convert.ToString(row["TenNhanVien"]);
                result.Items.Add(new DoiTuongChonTracking
                {
                    loaiBaoCao = 0,
                    idEvent = idEvent,
                    ngaygio = time,
                    tenbang = EventTables.Face,
                    bienSo = name,
                    vitri = camera,
                    kinhdo = Coordinate(row["KinhDo"]),
                    vido = Coordinate(row["ViDo"]),
                    ketQua = new KetQuaObjectAI
                    {
                        LoaiBaoCao = "khuon_mat", IdEvent = idEvent, EventDateTime = time,
                        TenCam = camera, TenDoiTuong = name, IsDoiChieuOK = true
                    }
                });
            }
            result.Total = result.Items.Count < MaxPoints ? result.Items.Count : reports.CountEventsMatching(EventTables.Face, from, to, conds);
            result.Items.Reverse();
            return result;
        }

        /// <summary>Tọa độ lưu dạng số hoặc chuỗi (có thể dùng dấu phẩy); thiếu hoặc sai thì 0.</summary>
        static double Coordinate(object value)
        {
            double d;
            string text = Convert.ToString(value, CultureInfo.InvariantCulture).Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? d : 0;
        }
    }
}
