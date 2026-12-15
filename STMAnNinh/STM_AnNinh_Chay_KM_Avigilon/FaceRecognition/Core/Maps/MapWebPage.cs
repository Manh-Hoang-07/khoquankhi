using System;
using System.Globalization;
using GMap.NET;

namespace STM_AnNinh.Core.Maps
{
    /// <summary>
    /// Trang bản đồ của máy chủ trong mạng LAN (MapLibre vẽ từ dữ liệu vector, có tên đường và địa điểm),
    /// mở trong trình duyệt nhúng. Trang đó khai báo biến toàn cục "map" và khung bên trái "#sidebar".
    /// </summary>
    public static class MapWebPage
    {
        /// <summary>Tin nhắn trang gửi về khi bấm Esc trên bản đồ.</summary>
        public const string CloseMessage = "close";

        /// <summary>Địa chỉ trang bản đồ (gốc của máy chủ); chuỗi rỗng khi chưa cấu hình.</summary>
        public static string Url(string address)
        {
            string template = MapServer.TileTemplate(address);
            if (template == "") return "";
            return new Uri(MapServer.TileUrl(template, 0, 0, 0)).GetLeftPart(UriPartial.Authority) + "/";
        }

        /// <summary>
        /// Đoạn script chạy sau khi trang tải xong: chỉ để lại bản đồ, đưa tới tọa độ và cắm ghim.
        /// Bỏ các camera minh họa có sẵn trên trang để không nhầm với camera thật.
        /// Kết quả là true khi bản đồ vẽ được.
        /// </summary>
        public static string ShowScript(PointLatLng point, int zoom)
        {
            return string.Format(CultureInfo.InvariantCulture, Script, point.Lng, point.Lat, zoom, CloseMessage);
        }

        // {0} kinh độ, {1} vĩ độ, {2} mức zoom, {3} tin nhắn đóng cửa sổ
        const string Script = @"
return new Promise(function (resolve) {{
    var tries = 0, moved = false;
    function clean() {{
        document.querySelectorAll('.maplibregl-marker').forEach(function (e) {{
            if (e.textContent.indexOf('📹') >= 0) e.remove();
        }});
    }}
    var timer = setInterval(function () {{
        var m = typeof map !== 'undefined' && map && map.jumpTo ? map : null;
        if (m && !moved) {{
            moved = true;
            var css = document.createElement('style');
            css.textContent = '#sidebar, .maplibregl-ctrl-group:has(.maplibregl-ctrl-fullscreen) {{ display: none !important; }}';
            document.head.appendChild(css);
            var full = document.querySelector('.maplibregl-ctrl-fullscreen');
            if (full) full.parentElement.style.display = 'none';
            var side = document.getElementById('sidebar');
            if (side) side.style.display = 'none';
            m.resize();
            m.jumpTo({{ center: [{0}, {1}], zoom: {2} }});
            new maplibregl.Marker({{ color: '#e53935' }}).setLngLat([{0}, {1}]).addTo(m);
            document.addEventListener('keydown', function (e) {{ if (e.key === 'Escape') CefSharp.PostMessage('{3}'); }});
        }}
        if (m && m.loaded()) {{
            clearInterval(timer);
            setTimeout(function () {{ clean(); resolve(true); }}, 400);
        }} else if (++tries > 75) {{
            clearInterval(timer);
            resolve(false);
        }}
    }}, 200);
}})";
    }
}
