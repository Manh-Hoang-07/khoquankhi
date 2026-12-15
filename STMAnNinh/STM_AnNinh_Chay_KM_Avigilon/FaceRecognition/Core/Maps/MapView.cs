using System;
using System.Globalization;
using GMap.NET;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Maps
{
    /// <summary>Thiết lập chung cho các bản đồ của app (GMapControl) khi dùng máy chủ bản đồ trong mạng LAN.</summary>
    public static class MapView
    {
        /// <summary>Máy chủ chỉ có dữ liệu đến mức 14: phóng quá mức này bản đồ gần như trắng.</summary>
        public const int MaxZoom = 17;
        public const int EventZoom = 16;

        /// <summary>Đã cấu hình máy chủ bản đồ trong Tùy chọn hay chưa.</summary>
        public static bool IsConfigured { get { return Template != ""; } }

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

        /// <summary>Cho bản đồ lấy ô từ máy chủ trong mạng LAN.</summary>
        public static void UseServer(GMapControl map)
        {
            LanMapProvider.Instance.Template = Template;
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.MapProvider = LanMapProvider.Instance;
            map.MaxZoom = MaxZoom;
        }

        /// <summary>Đưa bản đồ về điểm cần xem và đặt một ghim đỏ tại đó.</summary>
        public static void Show(GMapControl map, PointLatLng point, int zoom)
        {
            LanMapProvider.Instance.Template = Template;
            map.Position = point;
            map.Zoom = zoom;

            map.Overlays.Clear();
            var overlay = new GMapOverlay("markers");
            overlay.Markers.Add(new GMarkerGoogle(point, GMarkerGoogleType.red_dot));
            map.Overlays.Add(overlay);
        }
    }
}
