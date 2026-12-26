using System;
using System.Collections.Generic;
using System.Linq;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Core.Tracing
{
    /// <summary>Các lần xuất hiện tìm được, sắp theo thời gian tăng dần.</summary>
    public sealed class TraceResult
    {
        public List<EventItem> Items = new List<EventItem>();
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
            // tên camera lấy theo tên lưu trong sự kiện (cameraName trả null)
            result.Items = search.Open(MaxPoints, false).Select(h => EventItem.FromPlate(h.Id, h.Source, id => null)).OrderBy(e => e.Time).ToList();
            result.Total = search.Total;
            return result;
        }

        /// <summary>Người đã nhận dạng trong sự kiện khuôn mặt <paramref name="eventId"/>; người lạ thì không có kết quả.</summary>
        public static TraceResult FindPerson(long eventId, DateTime from, DateTime to)
        {
            var result = new TraceResult();
            long total;
            result.Items = AppState.configs.Repo.Reports.SamePersonFaces(eventId, from, to, MaxPoints, out total);
            result.Items.Reverse();
            result.Total = total;
            return result;
        }
    }
}
