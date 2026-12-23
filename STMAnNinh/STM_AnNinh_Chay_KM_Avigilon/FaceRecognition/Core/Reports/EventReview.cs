using System;
using System.Data;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Core.Reports
{
    /// <summary>Sự kiện cần xử lý / ghi chú: dòng trong CSDL (khuôn mặt, an ninh) hoặc tài liệu biển số trên Elasticsearch.</summary>
    public sealed class ReviewTarget
    {
        public string Table = "";
        public long Id;
        public string EsId = "";
        public DateTime Time;

        public bool IsPlate { get { return Table == ""; } }
        public string PlateIndex { get { return "tbleventbs_" + Time.ToString("yyyy_MM"); } }

        public static ReviewTarget Row(string table, long id) { return new ReviewTarget { Table = table, Id = id }; }
        public static ReviewTarget Plate(string esId, DateTime time) { return new ReviewTarget { EsId = esId, Time = time }; }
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

        // lúc lưu biển số, app ghi lý do bỏ biển vào cùng trường LyDoBoBienSo: không phải ghi chú của người dùng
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
                DataTable table = AppState.Database.Try(() => AppState.configs.Repo.Events.GetTableById(t.Table, t.Id), (DataTable)null);
                if (table == null || table.Rows.Count == 0) return null;
                DataRow row = table.Rows[0];
                return new ReviewState
                {
                    Status = row["review_status"] == DBNull.Value ? 0 : Convert.ToInt32(row["review_status"]),
                    Reviewer = Convert.ToString(row["reviewer"]),
                    Note = Convert.ToString(row["review_note"]),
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
                return AppState.Database.Try(() => { AppState.configs.Repo.Events.SetReview(t.Table, t.Id, s.Status, s.Reviewer, s.Note); return true; });
            if (s.Note == null)
                return UpdatePlate(t, new BienSoLuuES_Skip { TocDoXe = s.Status, ChucVu = s.Reviewer });
            return UpdatePlate(t, new BienSoLuuES_KiemDuyet { TocDoXe = s.Status, ChucVu = s.Reviewer, LyDoBoBienSo = s.Note });
        }

        /// <summary>Chỉ ghi chú, không đổi trạng thái xử lý.</summary>
        public static bool SaveNote(ReviewTarget t, string note)
        {
            if (t.IsPlate) return UpdatePlate(t, new BienSoLuuES_Note { LyDoBoBienSo = note });
            return AppState.Database.Try(() => { AppState.configs.Repo.Events.SetReviewNote(t.Table, t.Id, note); return true; });
        }

        /// <summary>Xóa tạm (deleted = true) hoặc khôi phục một sự kiện.</summary>
        public static bool SetDeleted(ReviewTarget t, bool deleted)
        {
            if (!t.IsPlate)
                return AppState.Database.Try(() => { AppState.configs.Repo.Events.SetDeleted(t.Table, t.Id, deleted); return true; });
            return UpdatePlate(t, new BienSoLuuES_Delete { XacNhanXoa = deleted });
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
