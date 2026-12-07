using System;
using System.Collections.Generic;
using System.Linq;

namespace STM_KhaiThac_AnNinh.Data.Repository
{
    /// <summary>
    /// Ánh xạ tên cột cũ (SQL Server, tiếng Việt) → cột mới của PostgreSQL (snake_case) cho các bảng KhaiThac đọc.
    /// Nguồn: Avigilon\Tools\DbMigrator\column_map.tsv. Repository trả DataTable với **tên cột cũ** (select cột_mới as "TênCũ")
    /// để các form báo cáo giữ nguyên cách đọc dtr["EventDateTime"]...; mọi điều kiện/giá trị đều là tham số, tên cột chỉ lấy từ bảng này.
    /// </summary>
    public static class LegacyColumns
    {
        // Cột chung của cảnh báo AI trong tbl_events (tên cũ → tên mới). Phải đứng trước `maps` (khởi tạo static theo thứ tự).
        static readonly string[][] aiCommon =
        {
            new[] { "ID", "id" },
            new[] { "EventDateTime", "event_time" },
            new[] { "indexCamera", "camera_index" },
            new[] { "FileAnhGoc", "original_image_file" },
            new[] { "FileAnh", "image_file" },
            new[] { "RecognizeTime", "recognize_time" },
            new[] { "XacNhanXoa", "is_confirmed_delete" },
            new[] { "ThumbnailTime", "thumbnail_time" },
            new[] { "LyDoXoaTam", "temp_delete_reason" },
            new[] { "ToaDoCanhBao", "alert_coordinates" },
            new[] { "NoiDungCanhBao", "alert_content" },
            new[] { "MaSoDiemGS", "point_code" },
            new[] { "MaSoHuongGS", "direction_code" },
            new[] { "Confidence", "detect_confidence" },
            new[] { "TraLoiFullAI", "ai_response_json" },
            new[] { "VungGioiHanGiamSat", "monitoring_limit_area" },
            new[] { "ListRecCanhBao", "rec_list_json" },
            new[] { "ViTri", "camera_name" },
            new[] { "IPMayXuLy", "processing_ip" },
            new[] { "KinhDo", "longitude" },
            new[] { "ViDo", "latitude" },
            new[] { "TrangThaiKiemDuyet", "review_status" },
            new[] { "NguoiKiemDuyet", "reviewer" },
            new[] { "GhiChuKiemDuyet", "review_note" },
        };

        static string[][] Ai(params string[][] extra)
        {
            return aiCommon.Concat(extra).ToArray();
        }

        /// <summary>true nếu cột mới là biểu thức đọc từ extra (jsonb): chỉ đọc/lọc được, không ghi bằng UPDATE trực tiếp.</summary>
        public static bool IsExtra(string table, string oldName)
        {
            return Column(table, oldName).Contains("extra->>");
        }

        static readonly Dictionary<string, string[][]> maps = new Dictionary<string, string[][]>(StringComparer.OrdinalIgnoreCase)
        {
            { "tbl_face_events", new[] {
                new[] { "ID", "id" },
                new[] { "EventDateTime", "event_time" },
                new[] { "indexCamera", "camera_index" },
                new[] { "FileAnhGoc", "original_image_file" },
                new[] { "FileAnh", "image_file" },
                new[] { "FaceRecX", "face_rec_x" },
                new[] { "FaceRecY", "face_rec_y" },
                new[] { "FaceRecWidth", "face_rec_width" },
                new[] { "FaceRecHeight", "face_rec_height" },
                new[] { "GioiTinh", "gender" },
                new[] { "Tuoi", "age" },
                new[] { "ListRec", "rec_list_json" },
                new[] { "Quality", "quality" },
                new[] { "Sharpness", "sharpness" },
                new[] { "Noise", "noise" },
                new[] { "Contrast", "contrast" },
                new[] { "isXoaTam", "is_temp_deleted" },
                new[] { "IsDoiChieuThanhCong", "is_match_success" },
                new[] { "IDNhanVien", "employee_id" },
                new[] { "TenNhanVien", "employee_name" },
                new[] { "DiaChi", "address" },
                new[] { "MaSoNhanVien", "employee_code" },
                new[] { "PhongBan", "department" },
                new[] { "ChucVu", "position" },
                new[] { "FileAnhKhuonMatChinh", "main_face_image_file" },
                new[] { "FileAnhTrungKhop", "matched_image_file" },
                new[] { "GhiChu", "note" },
                new[] { "DiemDoiChieu", "match_score" },
                new[] { "DiemDoiChieuHienThi", "display_match_score" },
                new[] { "DiemDoiChieuGH", "match_score_limit" },
                new[] { "NguongChonTrackbarDoiChieu", "match_trackbar_threshold" },
                new[] { "ScoreNhoNhatSetting", "min_score_setting" },
                new[] { "ScoreLonNhatSetting", "max_score_setting" },
                new[] { "IsSuKienLienKet", "is_linked_event" },
                new[] { "IsKhoaNhanVien", "is_locked" },
                new[] { "IsMoCua", "is_door_opened" },
                new[] { "MaKhongMoCua", "door_not_open_code" },
                new[] { "BieuHien", "expression" },
                new[] { "DacTinh", "characteristic" },
                new[] { "IsCoCamXuc", "has_emotion" },
                new[] { "TenCamXucMax", "max_emotion_name" },
                new[] { "ConfidenceCamXuc", "emotion_confidence" },
                new[] { "NguongDatDiemDoiChieu", "match_score_threshold" },
                new[] { "NguongDatSaiSo", "deviation_threshold" },
                new[] { "MaUID", "uid_code" },
                new[] { "CountLapLai", "repeat_count" },
                new[] { "IsChiDetectFace", "is_detect_face_only" },
                new[] { "ConfidenceDetect", "detect_confidence" },
                new[] { "ChiTietJson", "detail_json" },
                new[] { "IsXuLyVideo", "is_video_processed" },
                new[] { "TenCam", "camera_name" },
                new[] { "IsFaceAnalyze", "is_face_analyze" },
                new[] { "Race", "race" },
                new[] { "Emotion", "emotion" },
                new[] { "CamXuc", "emotion_text" },
                new[] { "KhauTrang", "mask" },
                new[] { "DeoKinh", "glasses" },
                new[] { "RauRia", "beard" },
                new[] { "NamSinh", "birth_year" },
                new[] { "BietDanh", "alias" },
                new[] { "VuViec", "case_name" },
                new[] { "DonViCanCanhBao", "alert_unit" },
                new[] { "IsMatTrucDien", "is_frontal_face" },
                new[] { "GateID", "gate_id" },
                new[] { "LaneLocation", "lane_location" },
                new[] { "CameraID", "camera_id" },
                new[] { "KiemDuyetKM", "face_review" },
                new[] { "GhiChuKiemDuyet", "review_note" },
                new[] { "IPMayXuLy", "processing_ip" },
                new[] { "KinhDo", "longitude" },
                new[] { "ViDo", "latitude" },
                new[] { "TrangThaiKiemDuyet", "review_status" },
                new[] { "NguoiKiemDuyet", "reviewer" },
            } },
            // Cảnh báo AI: mọi loại nằm trong tbl_events (cột chung) + cột riêng trong extra (jsonb). Khóa = EventTables.* (xem Source/TypeCode).
            { EventTables.Crowd, Ai(new[] { "SoNguoi", "(extra->>'person_count')" }) },
            { EventTables.RestrictedArea, Ai() },
            { EventTables.Fight, Ai(
                new[] { "TraLoiFullAINguoi", "(extra->>'ai_person_response_json')" },
                new[] { "RecCropImage", "(extra->>'rec_crop_image')" }) },
            { EventTables.FireSmoke, Ai() },
            { EventTables.Fall, Ai(
                new[] { "GocTrai", "((extra->>'left_angle')::double precision)" },
                new[] { "GocPhai", "((extra->>'right_angle')::double precision)" },
                new[] { "GocGioiHan", "((extra->>'limit_angle')::double precision)" }) },
            { EventTables.Weapon, Ai(
                new[] { "ThuatToanVuKhi", "((extra->>'weapon_algorithm')::integer)" },
                new[] { "ToaDoNguoiTrungKhop", "(extra->>'matched_person_coordinates')" }) },
            { EventTables.CameraTamper, Ai() },
            { "tbl_employees", new[] {
                new[] { "ID", "id" },
                new[] { "MaDinhDanh", "identity_code" },
                new[] { "HoTen", "full_name" },
                new[] { "NamSinh", "birth_year" },
                new[] { "GioiTinh", "gender" },
                new[] { "DienThoai", "phone" },
                new[] { "DiaChi", "address" },
                new[] { "MaSoNhanVien", "employee_code" },
                new[] { "ChucVu", "position" },
                new[] { "PhongBan", "department" },
                new[] { "DonVi", "unit" },
                new[] { "GhiChu", "note" },
                new[] { "FileAnhKhuonMatChinh", "main_face_image_file" },
                new[] { "ThongTinKhuonMat", "face_info_json" },
                new[] { "NguongChonTrackbarDoiChieu", "match_trackbar_threshold" },
                new[] { "GioiHanDiemDoiChieu", "match_score_limit" },
                new[] { "SoLanNhanDangLapLai", "repeat_recognition_count" },
                new[] { "KhongSoSanhSaiLech", "is_skip_deviation_compare" },
                new[] { "IsKhoaNhanVien", "is_locked" },
                new[] { "IsGioiHanMoCua", "is_door_limited" },
                new[] { "ListIndexCameraMoCua", "door_camera_indexes" },
                new[] { "IDLichMoCua", "door_schedule_id" },
                new[] { "ADAcount", "ad_account" },
                new[] { "BienSo", "plate_number" },
                new[] { "BietDanh", "alias" },
                new[] { "VuViec", "case_name" },
                new[] { "Nhom", "group_name" },
                new[] { "NgayPhatLenhTruyTim", "wanted_order_date" },
                new[] { "DonViTruyTim", "wanted_unit" },
                new[] { "LyDoTruyTim", "wanted_reason" },
                new[] { "DonViCanCanhBao", "alert_unit" },
                new[] { "BlackList", "is_blacklist" },
                new[] { "BlackListGroupName", "blacklist_group_name" },
                new[] { "WhiteList", "is_whitelist" },
                new[] { "WhiteListGroupName", "whitelist_group_name" },
                new[] { "Status", "status" },
                new[] { "Description", "description" },
            } },
            { "tbl_vehicles", new[] {
                new[] { "ID", "id" },
                new[] { "PlateNumber", "plate_number" },
                new[] { "VehicleType", "vehicle_type" },
                new[] { "VehicleColor", "vehicle_color" },
                new[] { "VehicleBrand", "vehicle_brand" },
                new[] { "VehicleModel", "vehicle_model" },
                new[] { "VehicleGroup", "vehicle_group" },
                new[] { "VehicleDetailInfo", "vehicle_detail_info" },
                new[] { "OwnerCode", "owner_code" },
                new[] { "OwnerName", "owner_name" },
                new[] { "OwnerBirthday", "owner_birthday" },
                new[] { "OwnerSex", "owner_gender" },
                new[] { "OwnerPhone", "owner_phone" },
                new[] { "OwnerAddress", "owner_address" },
                new[] { "OwnerGroup", "owner_group" },
                new[] { "OwnerCompany", "owner_company" },
                new[] { "OwnerDepartment", "owner_department" },
                new[] { "OwnerDetailInfo", "owner_detail_info" },
                new[] { "Nhom", "group_name" },
                new[] { "NgayPhatLenhTruyTim", "wanted_order_date" },
                new[] { "DonViTruyTim", "wanted_unit" },
                new[] { "LyDoTruyTim", "wanted_reason" },
                new[] { "DonViCanCanhBao", "alert_unit" },
                new[] { "BlackList", "is_blacklist" },
                new[] { "BlackListGroupName", "blacklist_group_name" },
                new[] { "WhiteList", "is_whitelist" },
                new[] { "WhiteListGroupName", "whitelist_group_name" },
                new[] { "Status", "status" },
                new[] { "Description", "description" },
            } },
            { "tbl_logs", new[] {
                new[] { "ID", "id" },
                new[] { "IPMayTinh", "computer_ip" },
                new[] { "NgayGio", "logged_at" },
                new[] { "TenDangNhap", "login_name" },
                new[] { "TenDayDu", "full_name" },
                new[] { "MoTa", "description" },
                new[] { "GhiChu", "note" },
            } },
        };

        /// <summary>Danh sách cột của bảng, dạng: cột_mới as "TênCũ" (dùng trong select).</summary>
        public static string SelectList(string table)
        {
            string[][] m;
            if (!maps.TryGetValue(table, out m)) throw new ArgumentException("Bảng không có ánh xạ cột: " + table);
            // review_status NULL (sự kiện chưa duyệt) → 0, để form đọc Convert.ToInt32 không lỗi như bản SQL Server (bit/int NOT NULL)
            return string.Join(", ", m.Select(x => (x[1] == "review_status" ? "coalesce(review_status, 0)" : x[1]) + " as \"" + x[0] + "\""));
        }

        /// <summary>Tên cột mới từ tên cột cũ (không phân biệt hoa/thường). Ném lỗi nếu không có: ngăn đưa tên cột tùy ý vào SQL.</summary>
        public static string Column(string table, string oldName)
        {
            string[][] m;
            if (!maps.TryGetValue(table, out m)) throw new ArgumentException("Bảng không có ánh xạ cột: " + table);
            foreach (string[] x in m)
                if (string.Equals(x[0], oldName, StringComparison.OrdinalIgnoreCase)) return x[1];
            throw new ArgumentException("Cột " + oldName + " không có trong " + table);
        }

        public static bool HasColumn(string table, string oldName)
        {
            string[][] m;
            if (!maps.TryGetValue(table, out m)) return false;
            return m.Any(x => string.Equals(x[0], oldName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
