using System;
using System.Collections.Generic;
using System.Linq;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Reports
{
    /// <summary>Nơi chứa dữ liệu: biển số ở Elasticsearch, cảnh báo AI ở tbl_events, khuôn mặt ở tbl_face_events.</summary>
    public enum SourceKind { Plate, Ai, Face, Person }

    /// <summary>Một loại sự kiện chọn được trên báo cáo.</summary>
    public sealed class ReportSource
    {
        public string Key { get; private set; }
        public SourceKind Kind { get; private set; }
        /// <summary>Mã event_type của cảnh báo AI; 0 = mọi loại cảnh báo AI.</summary>
        public int AiType { get; private set; }
        readonly string vi, en;

        ReportSource(string key, SourceKind kind, int aiType, string vi, string en)
        {
            Key = key; Kind = kind; AiType = aiType; this.vi = vi; this.en = en;
        }

        public string Name { get { return ReportText.T(vi, en); } }
        public override string ToString() { return Name; }

        public static readonly ReportSource Plate = new ReportSource("plate", SourceKind.Plate, 0, "Biển số", "License plate");
        public static readonly ReportSource AllAi = new ReportSource("ai", SourceKind.Ai, 0, "Tất cả cảnh báo AI", "All AI alerts");
        public static readonly ReportSource FireSmoke = new ReportSource("fire_smoke", SourceKind.Ai, EventTypes.FireSmoke, "Khói lửa", "Fire / smoke");
        public static readonly ReportSource Crowd = new ReportSource("crowd", SourceKind.Ai, EventTypes.Crowd, "Đám đông", "Crowd");
        public static readonly ReportSource RestrictedArea = new ReportSource("restricted_area", SourceKind.Ai, EventTypes.RestrictedArea, "Xâm nhập vùng cấm", "Restricted area");
        public static readonly ReportSource Fight = new ReportSource("fight", SourceKind.Ai, EventTypes.Fight, "Đánh nhau", "Fight");
        public static readonly ReportSource Fall = new ReportSource("fall", SourceKind.Ai, EventTypes.Fall, "Ngã", "Fall");
        public static readonly ReportSource Weapon = new ReportSource("weapon", SourceKind.Ai, EventTypes.Weapon, "Vũ khí", "Weapon");
        public static readonly ReportSource CameraTamper = new ReportSource("camera_tamper", SourceKind.Ai, EventTypes.CameraTamper, "Camera bị che", "Camera tamper");
        public static readonly ReportSource Face = new ReportSource("face", SourceKind.Face, 0, "Khuôn mặt", "Face");
        public static readonly ReportSource Person = new ReportSource("person", SourceKind.Person, 0, "Người (PAR)", "Person (PAR)");

        /// <summary>Các loại cảnh báo AI riêng lẻ, theo thứ tự mã.</summary>
        public static readonly ReportSource[] AiTypes = { FireSmoke, Crowd, RestrictedArea, Fight, Fall, Weapon, CameraTamper };

        /// <summary>Tên loại cảnh báo AI theo mã event_type.</summary>
        public static string AiTypeName(int code)
        {
            var s = AiTypes.FirstOrDefault(t => t.AiType == code);
            return s == null ? code.ToString() : s.Name;
        }

        /// <summary>Loại cảnh báo AI có đang được bật không (cùng cờ StaticPool dùng ẩn/hiện ở màn Tùy chọn, Cài đặt ảnh).</summary>
        public bool Enabled
        {
            get
            {
                switch (Kind)
                {
                    case SourceKind.Plate: return StaticPool.isCoBienSo;
                    case SourceKind.Face: return StaticPool.isCoKhuonMat;
                    case SourceKind.Person: return StaticPool.isCoNguoiPar;
                }
                if (AiType == EventTypes.FireSmoke) return StaticPool.isCoKhoiChay;
                if (AiType == EventTypes.Crowd) return StaticPool.isCoDamDong;
                if (AiType == EventTypes.RestrictedArea) return StaticPool.isCoVungCam;
                if (AiType == EventTypes.Fight) return StaticPool.isCoDanhNhau;
                if (AiType == EventTypes.Fall) return StaticPool.isCoNga;
                if (AiType == EventTypes.Weapon) return StaticPool.isCoVuKhi;
                if (AiType == EventTypes.CameraTamper) return StaticPool.isCoCamChe;
                return true;
            }
        }

        /// <summary>Các loại cảnh báo AI đang bật.</summary>
        public static List<ReportSource> EnabledAiTypes()
        {
            return AiTypes.Where(t => t.Enabled).ToList();
        }

        /// <summary>Có ít nhất một loại sự kiện đang bật (không thì báo cáo sự kiện / ảnh / thống kê không có gì để chọn).</summary>
        public static bool AnyEnabled()
        {
            return StaticPool.isCoBienSo || StaticPool.isCoKhuonMat || StaticPool.isCoNguoiPar || EnabledAiTypes().Count > 0;
        }

        /// <summary>Danh sách để chọn trên báo cáo sự kiện / ảnh: ẩn biển số, khuôn mặt nếu tính năng đó đang tắt.</summary>
        public static List<ReportSource> ForEventReports()
        {
            var list = new List<ReportSource>();
            if (StaticPool.isCoBienSo) list.Add(Plate);
            var ai = EnabledAiTypes();
            if (ai.Count > 1) list.Add(AllAi);
            list.AddRange(ai);
            if (StaticPool.isCoKhuonMat) list.Add(Face);
            if (StaticPool.isCoNguoiPar) list.Add(Person);
            return list;
        }

        /// <summary>Các cột (loại) của báo cáo thống kê: mỗi loại cảnh báo AI một cột riêng.</summary>
        public static List<ReportSource> ForStatistics()
        {
            var list = new List<ReportSource>();
            if (StaticPool.isCoBienSo) list.Add(Plate);
            list.AddRange(EnabledAiTypes());
            if (StaticPool.isCoKhuonMat) list.Add(Face);
            if (StaticPool.isCoNguoiPar) list.Add(Person);
            return list;
        }
    }

    /// <summary>Điều kiện lọc chung của các báo cáo.</summary>
    public sealed class ReportFilter
    {
        public DateTime From;
        public DateTime To;
        public ReportSource Source = ReportSource.AllAi;
        /// <summary>Camera (= tbl_cameras.id = camera_index của sự kiện = CamID của biển số); null = tất cả.</summary>
        public int? CameraId;
        public string CameraName;

        // chỉ dùng cho biển số
        public string PlateText;
        /// <summary>Đúng nguyên biển số này (truy vết), khác PlateText là khớp một phần.</summary>
        public string PlateExact;
        /// <summary>Giá trị VehicleTypeByAI cần lọc (motor, car, bus, truck); rỗng = tất cả.</summary>
        public string[] VehicleTypes = new string[0];
        public string VehicleTypeName;
        /// <summary>Màu biển: 0 trắng, 1 xanh, 2 đỏ, 3 vàng; null = tất cả.</summary>
        public int? PlateColor;
        /// <summary>Định dạng biển số (cờ IsDungDinhDangBS lúc ghi): true = đúng (mặc định), false = sai; null = tất cả.</summary>
        public bool? PlateFormatValid = true;

        // chỉ dùng cho khuôn mặt: tên nhóm đối tượng; rỗng = tất cả
        public string GroupName;

        public bool NewestFirst = true;

        /// <summary>true = chỉ lấy bản ghi đã xóa tạm; false (mặc định) = bỏ các bản ghi đó.</summary>
        public bool Deleted;

        public ReportFilter Clone() { return (ReportFilter)MemberwiseClone(); }

        /// <summary>Các dòng mô tả điều kiện lọc để in trên đầu file xuất.</summary>
        public List<string> Describe()
        {
            var lines = new List<string>();
            if (Deleted) lines.Add(ReportText.T("Dữ liệu đã xóa tạm", "Temporarily deleted data"));
            lines.Add(ReportText.T("Thời gian: ", "Time: ") + new DateRange(From, To));
            if (Source != null) lines.Add(ReportText.T("Loại sự kiện: ", "Event type: ") + Source.Name);
            lines.Add(ReportText.T("Camera: ", "Camera: ") + (CameraId.HasValue ? CameraName : ReportText.T("Tất cả", "All")));
            if (Source != null && Source.Kind == SourceKind.Face && !string.IsNullOrEmpty(GroupName))
                lines.Add(ReportText.T("Nhóm: ", "Group: ") + GroupName);
            if (Source != null && Source.Kind == SourceKind.Plate)
            {
                if (!string.IsNullOrWhiteSpace(PlateText)) lines.Add(ReportText.T("Biển số chứa: ", "Plate contains: ") + PlateText.Trim());
                if (VehicleTypes != null && VehicleTypes.Length > 0) lines.Add(ReportText.T("Loại xe: ", "Vehicle type: ") + VehicleTypeName);
                if (PlateColor.HasValue) lines.Add(ReportText.T("Màu biển: ", "Plate color: ") + PlateCodes.PlateColorName(PlateColor.Value));
                lines.Add(ReportText.T("Định dạng biển số: ", "Plate format: ") + PlateCodes.PlateFormatName(PlateFormatValid));
            }
            return lines;
        }
    }

    /// <summary>Tên hiển thị cho các mã lưu trong sự kiện biển số.</summary>
    public static class PlateCodes
    {
        /// <summary>Các lựa chọn của ô "Định dạng biển" theo thứ tự hiển thị; mục đầu là mặc định.</summary>
        public static readonly bool?[] PlateFormatChoices = { true, false, null };

        public static string PlateFormatName(bool? valid)
        {
            if (valid == null) return ReportText.T("Tất cả", "All");
            return valid.Value ? ReportText.T("Đúng định dạng", "Valid") : ReportText.T("Sai định dạng", "Invalid");
        }

        public static string PlateColorName(int code)
        {
            switch (code)
            {
                case 0: return ReportText.T("Trắng", "White");
                case 1: return ReportText.T("Xanh", "Blue");
                case 2: return ReportText.T("Đỏ", "Red");
                case 3: return ReportText.T("Vàng", "Yellow");
                default: return code.ToString();
            }
        }

        public static string VehicleTypeName(string byAi)
        {
            switch ((byAi ?? "").Trim().ToLowerInvariant())
            {
                case "motor": return ReportText.T("Xe máy", "Motorbike");
                case "car": return ReportText.T("Ô tô con", "Car");
                case "bus": return ReportText.T("Xe khách", "Bus");
                case "truck": return ReportText.T("Xe tải", "Truck");
                case "": return "";
                default: return byAi;
            }
        }

        public static string VehicleColorName(string color)
        {
            switch ((color ?? "").Trim().ToLowerInvariant())
            {
                case "black": return ReportText.T("Đen", "Black");
                case "white": return ReportText.T("Trắng", "White");
                case "gray": case "silver": return ReportText.T("Xám/bạc", "Gray/silver");
                case "blue": return ReportText.T("Xanh dương", "Blue");
                case "red": return ReportText.T("Đỏ", "Red");
                case "green": return ReportText.T("Xanh lá", "Green");
                case "cyan": return ReportText.T("Xanh lơ", "Cyan");
                case "brown": return ReportText.T("Nâu", "Brown");
                case "beige": return ReportText.T("Be", "Beige");
                case "bordeaux": return ReportText.T("Đỏ booc-đô", "Bordeaux");
                case "yellow": return ReportText.T("Vàng", "Yellow");
                case "orange": return ReportText.T("Cam", "Orange");
                case "violet": return ReportText.T("Tím", "Violet");
                case "pink": return ReportText.T("Hồng", "Pink");
                default: return color ?? "";
            }
        }

        /// <summary>Các lựa chọn loại xe trên bộ lọc: (tên, giá trị VehicleTypeByAI).</summary>
        public static List<KeyValuePair<string, string[]>> VehicleTypeChoices()
        {
            return new List<KeyValuePair<string, string[]>>
            {
                new KeyValuePair<string, string[]>(ReportText.T("Tất cả", "All"), new string[0]),
                new KeyValuePair<string, string[]>(ReportText.T("Xe máy", "Motorbike"), new[] { "motor" }),
                new KeyValuePair<string, string[]>(ReportText.T("Ô tô (mọi loại)", "Automobile (all)"), new[] { "car", "bus", "truck" }),
                new KeyValuePair<string, string[]>(ReportText.T("Ô tô con", "Car"), new[] { "car" }),
                new KeyValuePair<string, string[]>(ReportText.T("Xe khách", "Bus"), new[] { "bus" }),
                new KeyValuePair<string, string[]>(ReportText.T("Xe tải", "Truck"), new[] { "truck" }),
            };
        }
    }
}
