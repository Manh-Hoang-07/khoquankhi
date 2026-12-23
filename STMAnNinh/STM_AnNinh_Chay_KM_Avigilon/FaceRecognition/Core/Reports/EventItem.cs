using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using STM_AnNinh.Models.Results;

namespace STM_AnNinh.Core.Reports
{
    /// <summary>Một sự kiện trên báo cáo (biển số, cảnh báo AI hoặc khuôn mặt) ở dạng chung cho lưới, lưới ảnh và xuất file.</summary>
    public sealed class EventItem
    {
        public SourceKind Kind;
        /// <summary>id của dòng trong tbl_events / tbl_face_events; 0 với biển số.</summary>
        public long Id;
        /// <summary>_id của tài liệu biển số trên Elasticsearch.</summary>
        public string EsId;
        public DateTime Time;
        public int AiType;
        public string TypeName = "";
        public int CameraId;
        public string CameraName = "";
        /// <summary>Tên địa điểm lưu trong sự kiện. Báo cáo thay <see cref="CameraName"/> bằng tên camera để hiển thị, còn tra ghi hình thì cần tên gốc này.</summary>
        public string LocationName = "";
        /// <summary>Mã điểm giám sát (0 = sự kiện không lưu mã; khi đó tìm theo tên địa điểm).</summary>
        public int PointCode;

        // biển số
        public string Plate = "";
        public string VehicleType = "";
        public string VehicleTypeRaw = "";
        public string PlateColor = "";
        public string VehicleColor = "";
        public string VehicleColorRaw = "";

        /// <summary>Nội dung chính: nội dung cảnh báo, tên người (khuôn mặt), đối tượng khớp (biển số).</summary>
        public string Content = "";
        /// <summary>Trạng thái: đã xử lý / khớp danh sách...</summary>
        public string Status = "";
        public string Note = "";

        // phần không đổi của Status / Note và phần xử lý, để ghép lại khi người dùng vừa xử lý / ghi chú trên danh sách
        string statusBase = "", noteBase = "", faceNote = "";
        int reviewStatus;
        string reviewer = "", reviewNote = "";

        /// <summary>Cập nhật phần xử lý của sự kiện; tham số null = giữ nguyên.</summary>
        public void ApplyReview(int? status, string by, string note)
        {
            if (status.HasValue) reviewStatus = status.Value;
            if (by != null) reviewer = by;
            if (note != null) reviewNote = note;

            string handled = reviewStatus == 1 || reviewStatus == 2 ? ReviewStatusName(reviewStatus, reviewer) : "";
            switch (Kind)
            {
                case SourceKind.Ai:
                    Status = ReviewStatusName(reviewStatus, reviewer);
                    Note = reviewNote;
                    break;
                case SourceKind.Face:
                    Status = Join(statusBase, handled);
                    Note = Join(noteBase, reviewNote != "" ? reviewNote : faceNote);
                    break;
                default:
                    Status = Join(statusBase, handled);
                    Note = reviewNote != "" ? reviewNote : noteBase;
                    break;
            }
        }

        static string Join(params string[] parts) { return string.Join(" - ", parts.Where(s => !string.IsNullOrEmpty(s))); }

        /// <summary>Ảnh nhỏ đại diện (ảnh phương tiện / ảnh cảnh báo / ảnh mặt).</summary>
        public string ImagePath = "";
        /// <summary>Ảnh toàn cảnh (nếu có).</summary>
        public string FullImagePath = "";
        /// <summary>Ảnh riêng biển số (chỉ biển số).</summary>
        public string PlateImagePath = "";
        public string ProcessingIp = "";
        /// <summary>Tọa độ GPS "vĩ độ, kinh độ" của điểm giám sát; rỗng nếu chưa cấu hình.</summary>
        public string Gps = "";
        /// <summary>Tài liệu biển số gốc trên Elasticsearch (để mở form chi tiết biển số); null với sự kiện khác.</summary>
        public BienSoLuuES PlateDoc;

        /// <summary>Ảnh tốt nhất để hiển thị: ảnh đại diện, nếu không có thì ảnh toàn cảnh, ảnh biển số.</summary>
        public string BestImage()
        {
            foreach (string p in new[] { ImagePath, FullImagePath, PlateImagePath })
                if (!string.IsNullOrEmpty(p)) return Locate(p);
            return "";
        }

        /// <summary>Vị trí đọc ảnh (đường dẫn web của máy chủ ảnh).</summary>
        public string Locate(string path) { return ReportImages.Locate(path); }

        static bool SafeExists(string p)
        {
            try { return File.Exists(p); } catch { return false; }
        }

        /// <summary>Tiêu đề ngắn dùng dưới ảnh nhỏ.</summary>
        public string Caption
        {
            get
            {
                string what = Kind == SourceKind.Plate ? Plate : Kind == SourceKind.Face ? Content : TypeName;
                return Time.ToString("dd/MM/yyyy HH:mm:ss") + Environment.NewLine + CameraName + Environment.NewLine + what;
            }
        }

        public static EventItem FromPlate(string esId, BienSoLuuES d, Func<int, string> cameraName)
        {
            DateTime t;
            DateTimeOffset dto;
            if (DateTimeOffset.TryParse(d.EventDateTime, out dto)) t = dto.DateTime;
            else if (!DateTime.TryParse(d.EventDateTime, out t)) t = DateTime.MinValue;

            var e = new EventItem
            {
                Kind = SourceKind.Plate,
                EsId = esId,
                Time = t,
                TypeName = ReportSource.Plate.Name,
                CameraId = d.CamID,
                PointCode = d.MaSoDiemGS,
                CameraName = !string.IsNullOrEmpty(cameraName(d.CamID)) ? cameraName(d.CamID) : d.ViTri,
                LocationName = d.ViTri ?? "",
                Plate = d.PlateNumber ?? "",
                VehicleTypeRaw = d.VehicleTypeByAI ?? "",
                VehicleType = PlateCodes.VehicleTypeName(d.VehicleTypeByAI),
                PlateColor = PlateCodes.PlateColorName(d.MauBien),
                VehicleColorRaw = d.MauXe ?? "",
                VehicleColor = PlateCodes.VehicleColorName(d.MauXe),
                ImagePath = d.PathImagePhuongTien ?? "",
                FullImagePath = !string.IsNullOrEmpty(d.PathImageToanCanhVeHinh) ? d.PathImageToanCanhVeHinh : (d.PathImageToanCanh ?? ""),
                PlateImagePath = d.PathImageBienSo ?? "",
                ProcessingIp = d.IPMay ?? "",
                PlateDoc = d,
                Gps = FormatGps(d.ViDo.ToString(System.Globalization.CultureInfo.InvariantCulture), d.KinhDo.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            };
            if (!string.IsNullOrEmpty(d.HoTenDoiTuong)) e.Content = d.HoTenDoiTuong;
            else if (!string.IsNullOrEmpty(d.RegOwnerName)) e.Content = d.RegOwnerName;
            if (d.RegBlackList == 1) e.Status = ReportText.T("Biển số cảnh báo", "Alert plate");
            else if (d.RegWhiteList == 1) e.Status = ReportText.T("Biển số đặc biệt", "Special plate");
            else if (d.IsDoiChieuThanhCong) e.Status = ReportText.T("Khớp danh sách", "Matched");
            e.statusBase = e.Status;
            e.noteBase = d.GhiChuDoiTuong ?? "";
            bool handled = d.TocDoXe == 1 || d.TocDoXe == 2;
            e.ApplyReview(d.TocDoXe, handled ? d.ChucVu ?? "" : "", EventReview.PlateNote(d.LyDoBoBienSo));
            return e;
        }

        public static EventItem FromAiRow(DataRow r)
        {
            int type = ToInt(r["event_type"]);
            var e = new EventItem
            {
                Kind = SourceKind.Ai,
                Id = Convert.ToInt64(r["id"]),
                Time = Convert.ToDateTime(r["event_time"]),
                AiType = type,
                TypeName = ReportSource.AiTypeName(type),
                CameraId = ToInt(r["camera_index"]),
                CameraName = Str(r["camera_name"]),
                LocationName = Str(r["camera_name"]),
                PointCode = r.Table.Columns.Contains("point_code") ? ToInt(r["point_code"]) : 0,
                Content = AlertContentName(Str(r["alert_content"])),
                ImagePath = Str(r["image_file"]),
                FullImagePath = Str(r["original_image_file"]),
                ProcessingIp = Str(r["processing_ip"]),
                Gps = FormatGps(Str(r["latitude"]), Str(r["longitude"])),
            };
            e.ApplyReview(ToInt(r["review_status"]), Str(r["reviewer"]), Str(r["review_note"]));
            return e;
        }

        public static EventItem FromFaceRow(DataRow r)
        {
            var e = new EventItem
            {
                Kind = SourceKind.Face,
                Id = Convert.ToInt64(r["id"]),
                Time = Convert.ToDateTime(r["event_time"]),
                TypeName = ReportSource.Face.Name,
                CameraId = ToInt(r["camera_index"]),
                CameraName = Str(r["camera_name"]),
                LocationName = Str(r["camera_name"]),
                ImagePath = Str(r["image_file"]),
                FullImagePath = Str(r["original_image_file"]),
                ProcessingIp = Str(r["processing_ip"]),
                Gps = FormatGps(Str(r["latitude"]), Str(r["longitude"])),
                faceNote = Str(r["note"]),
            };
            string name = Str(r["employee_name"]);
            bool matched = r["is_match_success"] != DBNull.Value && Convert.ToBoolean(r["is_match_success"]);
            e.Content = matched && name != "" ? name : ReportText.T("Người lạ", "Unknown");
            string code = Str(r["employee_code"]), dept = Str(r["department"]);
            if (matched)
            {
                string score = r["display_match_score"] == DBNull.Value ? "" : " (" + Convert.ToDouble(r["display_match_score"]).ToString("0.#") + ")";
                e.statusBase = ReportText.T("Khớp", "Matched") + score;
                e.noteBase = Join(code, dept);
            }
            e.ApplyReview(ToInt(r["review_status"]), Str(r["reviewer"]), Str(r["review_note"]));
            return e;
        }

        /// <summary>"vĩ độ, kinh độ"; rỗng khi thiếu hoặc bằng 0 (camera chưa gắn tọa độ).</summary>
        public static string FormatGps(string lat, string lon)
        {
            lat = (lat ?? "").Trim().Replace(',', '.');
            lon = (lon ?? "").Trim().Replace(',', '.');
            double a, b;
            bool okA = double.TryParse(lat, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out a);
            bool okB = double.TryParse(lon, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out b);
            if (!okA || !okB || (a == 0 && b == 0)) return "";
            return a.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture) + ", " + b.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);
        }

        internal static string AlertContentName(string c)
        {
            switch ((c ?? "").Trim().ToLowerInvariant())
            {
                case "smoke": return ReportText.T("Khói", "Smoke");
                case "fire": return ReportText.T("Cháy", "Fire");
                case "sung": return ReportText.T("Súng", "Gun");
                case "dao": return ReportText.T("Dao", "Knife");
                default: return c ?? "";
            }
        }

        internal static string ReviewStatusName(object v, string reviewer)
        {
            if (v == null || v == DBNull.Value) return ReportText.T("Chưa xử lý", "Pending");
            int s = Convert.ToInt32(v);
            if (s == 0) return ReportText.T("Chưa xử lý", "Pending");
            // SetReview: 1 = đã xử lý, 2 = bỏ qua
            string text = s == 1 ? ReportText.T("Đã xử lý", "Handled") : s == 2 ? ReportText.T("Bỏ qua", "Skipped") : s.ToString();
            return string.IsNullOrEmpty(reviewer) ? text : text + " - " + reviewer;
        }

        static string Str(object v) { return v == null || v == DBNull.Value ? "" : v.ToString(); }
        static int ToInt(object v) { return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v); }
    }
}
