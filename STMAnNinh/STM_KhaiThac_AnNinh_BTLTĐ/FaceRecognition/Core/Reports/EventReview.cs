using System;
using System.Collections.Generic;
using System.Data;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Plates;
using STM_KhaiThac_AnNinh.Models.Results;

namespace STM_KhaiThac_AnNinh.Core.Reports
{
    /// <summary>Sự kiện cần xử lý / ghi chú: dòng trong CSDL (khuôn mặt, an ninh) hoặc tài liệu biển số trên Elasticsearch.</summary>
    public sealed class ReviewTarget
    {
        public string Table = "";
        public long Id;
        public string EsId = "";
        public string PlateIndex = "";

        public bool IsPlate { get { return Table == ""; } }

        public static ReviewTarget Row(string table, long id) { return new ReviewTarget { Table = table, Id = id }; }
        public static ReviewTarget Plate(string esId, string index) { return new ReviewTarget { EsId = esId, PlateIndex = index }; }
        public static ReviewTarget Plate(string esId, DateTime time) { return Plate(esId, "tbleventbs_" + time.ToString("yyyy_MM")); }
    }

    public sealed class ReviewState
    {
        /// <summary>0 chưa xử lý, 1 đã xử lý, 2 bỏ qua.</summary>
        public int Status;
        public string Reviewer = "";
        /// <summary>null khi lưu = giữ ghi chú đang có.</summary>
        public string Note;
    }

    /// <summary>
    /// Đọc / ghi trạng thái xử lý và ghi chú của sự kiện. CSDL: cột review_status, reviewer, review_note.
    /// Biển số: trường TocDoXe, ChucVu, LyDoBoBienSo của tài liệu (cùng quy ước ở cả hai app).
    /// </summary>
    public static class EventReview
    {
        /// <summary>review_note của tbl_face_events là varchar(200).</summary>
        public const int NoteMaxLength = 200;

        // lúc lưu biển số, app xử lý ghi lý do bỏ biển vào cùng trường LyDoBoBienSo: không phải ghi chú của người dùng
        static readonly string[] AutoPlateReasons = { "bien so khong co", "bien so co do dai < 3", "biển xe lập lại", "sai định dạng biển số" };

        public static string PlateNote(string value)
        {
            return string.IsNullOrEmpty(value) || Array.IndexOf(AutoPlateReasons, value) >= 0 ? "" : value;
        }

        /// <summary>null nếu không đọc được sự kiện.</summary>
        public static ReviewState Load(ReviewTarget t)
        {
            try
            {
                if (t.IsPlate)
                {
                    var r = AppState.configs.clientES.Get<BienSoLuuES>(t.EsId, g => g.Index(t.PlateIndex));
                    if (!r.Found) return null;
                    return new ReviewState { Status = r.Source.TocDoXe, Reviewer = r.Source.ChucVu ?? "", Note = PlateNote(r.Source.LyDoBoBienSo) };
                }
                DataTable table = AppState.Database.Try(() => AppState.configs.Repo.Reports.Event(t.Table, t.Id,
                    new[] { "TrangThaiKiemDuyet", "NguoiKiemDuyet", "GhiChuKiemDuyet" }), (DataTable)null);
                if (table == null || table.Rows.Count == 0) return null;
                DataRow row = table.Rows[0];
                return new ReviewState
                {
                    Status = row["TrangThaiKiemDuyet"] == DBNull.Value ? 0 : Convert.ToInt32(row["TrangThaiKiemDuyet"]),
                    Reviewer = Convert.ToString(row["NguoiKiemDuyet"]),
                    Note = Convert.ToString(row["GhiChuKiemDuyet"]),
                };
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi đọc trạng thái xử lý sự kiện", ex);
                return null;
            }
        }

        /// <summary>Xác nhận xử lý (status 1) hoặc bỏ qua (status 2).</summary>
        public static bool Review(ReviewTarget t, ReviewState s)
        {
            if (!t.IsPlate)
            {
                var sets = new Dictionary<string, object> { { "TrangThaiKiemDuyet", s.Status }, { "NguoiKiemDuyet", s.Reviewer } };
                if (s.Note != null) sets["GhiChuKiemDuyet"] = s.Note;
                return UpdateRow(t, sets);
            }
            if (s.Note == null)
                return UpdatePlate(t, new BienSoLuuES_Skip { TocDoXe = s.Status, ChucVu = s.Reviewer });
            return UpdatePlate(t, new BienSoLuuES_KiemDuyet { TocDoXe = s.Status, ChucVu = s.Reviewer, LyDoBoBienSo = s.Note });
        }

        /// <summary>Chỉ ghi chú, không đổi trạng thái xử lý.</summary>
        public static bool SaveNote(ReviewTarget t, string note)
        {
            if (t.IsPlate) return UpdatePlate(t, new BienSoLuuES_Note { LyDoBoBienSo = note });
            return UpdateRow(t, new Dictionary<string, object> { { "GhiChuKiemDuyet", note } });
        }

        static bool UpdateRow(ReviewTarget t, Dictionary<string, object> sets)
        {
            return AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(t.Table, t.Id, sets));
        }

        /// <summary>Xóa tạm (deleted = true) hoặc khôi phục một sự kiện. plate = biển số, chỉ cần với sự kiện biển số.</summary>
        public static bool SetDeleted(ReviewTarget t, bool deleted, string plate)
        {
            if (!t.IsPlate)
                return AppState.Database.Try(() => AppState.configs.Repo.Reports.UpdateEvent(t.Table, t.Id, new Dictionary<string, object> { { "XacNhanXoa", deleted } }));
            if (deleted) return UpdatePlate(t, new BienSoLuuES_update { PlateNumber = plate, XacNhanXoa = true });
            // khôi phục: tính lại cờ định dạng vì xe lặp lại (tự xóa) không được đánh dấu đúng định dạng
            return UpdatePlate(t, new BienSoLuuES_PlateUpdate { PlateNumber = plate, XacNhanXoa = false, IsDungDinhDangBS = PlateFormat.IsValid(plate) });
        }

        static bool UpdatePlate<T>(ReviewTarget t, T doc) where T : class
        {
            try
            {
                var r = AppState.configs.clientES.Update<BienSoLuuES, T>(t.EsId,
                    d => d.Index(t.PlateIndex).Doc(doc).Refresh(Elasticsearch.Net.Refresh.True));
                if (!r.IsValid)
                    AppLog.Add(LogType.Error, LogModule.UI, "Không cập nhật được sự kiện biển số", data: new { t.EsId, index = t.PlateIndex, error = r.DebugInformation });
                return r.IsValid;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi cập nhật sự kiện biển số", ex);
                return false;
            }
        }
    }
}
