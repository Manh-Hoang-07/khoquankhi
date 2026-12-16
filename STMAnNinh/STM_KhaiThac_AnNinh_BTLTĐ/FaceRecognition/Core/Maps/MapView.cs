using System;
using System.Globalization;
using GMap.NET;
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

        static bool TryParse(string s, out double value)
        {
            return double.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        public static string Format(PointLatLng p)
        {
            return p.Lat.ToString("0.000000", CultureInfo.InvariantCulture) + ", " + p.Lng.ToString("0.000000", CultureInfo.InvariantCulture);
        }
    }
}
