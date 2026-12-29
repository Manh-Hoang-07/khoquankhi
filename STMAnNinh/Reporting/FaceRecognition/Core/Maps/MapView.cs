using System;
using System.Globalization;
using GMap.NET;
using GMap.NET.Geometry;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Core.Maps
{
    /// <summary>Thiết lập chung cho các bản đồ của app khi dùng máy chủ bản đồ trong mạng LAN.</summary>
    public static class MapView
    {
        public const int EventZoom = 16;

        /// <summary>Đã cấu hình máy chủ bản đồ trong Tùy chọn hay chưa.</summary>
        public static bool IsConfigured { get { return Template != ""; } }

        /// <summary>Các màn hình bản đồ dùng máy chủ bản đồ trong mạng LAN (ngược lại: Google Maps).</summary>
        public static bool UseOffline
        {
            get
            {
                string provider = AppState.configs == null ? "" : AppState.configs.mapProvider;
                if (provider == "offline") return true;
                if (provider == "google") return false;
                return IsConfigured; // chưa chọn: theo việc đã nhập link hay chưa
            }
        }

        static string Template
        {
            get { return AppState.configs == null ? "" : MapServer.TileTemplate(AppState.configs.mapServerUrl); }
        }

        /// <summary>Đọc tọa độ lưu dạng chuỗi (dấu chấm hoặc dấu phẩy thập phân). Trống, ngoài phạm vi hoặc bằng 0 coi như không có.</summary>
        public static bool TryParsePoint(string latitude, string longitude, out PointLatLng point)
        {
            double lat, lng;
            bool ok = TryParse(latitude, out lat) & TryParse(longitude, out lng);
            point = new PointLatLng(lat, lng);
            return ok && lat != 0 && lng != 0 && Math.Abs(lat) <= 90 && Math.Abs(lng) <= 180;
        }

        /// <summary>
        /// Một ô tọa độ của điểm giám sát: gõ tay, chọn trên bản đồ hay đọc từ DB đều qua đây để ra cùng một giá trị.
        /// Nhận dấu chấm hoặc dấu phẩy thập phân, làm tròn 6 số lẻ, trống là 0. limit: 90 cho vĩ độ, 180 cho kinh độ.
        /// </summary>
        public static bool TryParseCoordinate(string text, double limit, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return true;
            double parsed;
            if (!TryParse(text, out parsed) || !(Math.Abs(parsed) <= limit)) return false;
            value = Math.Round(parsed, 6);
            return true;
        }

        /// <summary>Dạng hiển thị và lưu DB của một tọa độ: luôn dùng dấu chấm, không phụ thuộc định dạng số của Windows.</summary>
        public static string FormatCoordinate(double value)
        {
            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }

        static bool TryParse(string s, out double value)
        {
            return double.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Chữ cho dòng tọa độ trên form chi tiết; chưa có tọa độ thì "—".</summary>
        public static string FormatText(string latitude, string longitude)
        {
            PointLatLng p;
            return TryParsePoint(latitude, longitude, out p) ? Format(p) : "—";
        }

        public static string Format(PointLatLng p)
        {
            return p.Lat.ToString("0.000000", CultureInfo.InvariantCulture) + ", " + p.Lng.ToString("0.000000", CultureInfo.InvariantCulture);
        }
    }
}
