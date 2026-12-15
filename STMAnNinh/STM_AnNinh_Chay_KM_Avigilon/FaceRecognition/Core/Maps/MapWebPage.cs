using System;
using System.Globalization;
using GMap.NET;

namespace STM_AnNinh.Core.Maps
{
    /// <summary>
    /// Trang bản đồ của máy chủ trong mạng LAN (MapLibre vẽ từ dữ liệu vector, có tên đường và địa điểm),
    /// mở trong trình duyệt nhúng (xem WebMapView). Trang đó khai báo biến toàn cục "map" và khung bên trái "#sidebar".
    /// </summary>
    public static class MapWebPage
    {
        /// <summary>Tin nhắn trang gửi về khi bấm Esc trên bản đồ.</summary>
        public const string CloseMessage = "close";

        /// <summary>Đầu tin nhắn trang gửi về khi bấm chuột phải chọn điểm: "pick:vĩ độ,kinh độ".</summary>
        public const string PickPrefix = "pick:";

        /// <summary>Địa chỉ trang bản đồ (gốc của máy chủ); chuỗi rỗng khi chưa cấu hình.</summary>
        public static string Url(string address)
        {
            string template = MapServer.TileTemplate(address);
            if (template == "") return "";
            return new Uri(MapServer.TileUrl(template, 0, 0, 0)).GetLeftPart(UriPartial.Authority) + "/";
        }

        /// <summary>
        /// Script chạy sau khi trang tải xong: chỉ để lại bản đồ, bỏ các camera minh họa có sẵn trên trang
        /// để không nhầm với camera thật. Kết quả là true khi bản đồ vẽ được.
        /// compact: ô nhỏ, ẩn cả nút phóng to thu nhỏ. pickable: bấm chuột phải để chọn điểm.
        /// </summary>
        public static string PrepareScript(bool compact, bool pickable)
        {
            return Prepare.Replace("$compact", compact ? "true" : "false").Replace("$pickable", pickable ? "true" : "false")
                .Replace("$close", CloseMessage).Replace("$pick", PickPrefix);
        }

        /// <summary>Kết quả là ảnh PNG (base64) của bản đồ đang hiện, kèm ghim.</summary>
        public const string SnapshotScript = "return window.appSnapshot();";

        /// <summary>Đưa bản đồ tới điểm (pin: cắm ghim tại đó); xong khi bản đồ ở chỗ mới đã vẽ.</summary>
        public static string MoveScript(PointLatLng point, int zoom, bool pin)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "return window.appMove({0}, {1}, {2}, {3});", point.Lng, point.Lat, zoom, pin ? "true" : "false");
        }

        const string Prepare = @"
return new Promise(function (resolve) {
    var tries = 0;
    function prepare(m) {
        var css = document.createElement('style');
        css.textContent = '#sidebar, .maplibregl-ctrl-fullscreen { display: none !important; }'
            + ($compact ? ' .maplibregl-control-container { display: none !important; }' : '');
        document.head.appendChild(css);
        var full = document.querySelector('.maplibregl-ctrl-fullscreen');
        if (full) full.parentElement.style.display = 'none';
        m.resize();

        var pin = null;
        window.appPin = function (lngLat) {
            if (pin) pin.remove();
            pin = lngLat ? new maplibregl.Marker({ color: '#e53935' }).setLngLat(lngLat).addTo(m) : null;
        };
        window.appMove = function (lng, lat, zoom, showPin) {
            m.resize();
            m.jumpTo({ center: [lng, lat], zoom: zoom });
            window.appPin(showPin ? [lng, lat] : null);
            return new Promise(function (done) {
                var n = 0, wait = setInterval(function () {
                    if (m.loaded() || ++n > 100) { clearInterval(wait); done(true); }
                }, 50);
            });
        };
        // ảnh bản đồ đang hiện (PNG base64) kèm ghim; chụp ngay trong lần vẽ để không phụ thuộc cấu hình của trang
        window.appSnapshot = function () {
            return new Promise(function (done) {
                m.once('render', function () {
                    var source = m.getCanvas(), canvas = document.createElement('canvas');
                    canvas.width = source.width;
                    canvas.height = source.height;
                    var g = canvas.getContext('2d');
                    g.drawImage(source, 0, 0);
                    if (pin) {
                        var k = source.width / source.clientWidth, p = m.project(pin.getLngLat());
                        g.scale(k, k);
                        g.translate(p.x, p.y);
                        g.fillStyle = '#e53935';
                        g.beginPath();
                        g.moveTo(0, 0);
                        g.bezierCurveTo(-4, -10, -13, -16, -13, -25);
                        g.arc(0, -25, 13, Math.PI, 0);
                        g.bezierCurveTo(13, -16, 4, -10, 0, 0);
                        g.fill();
                        g.fillStyle = '#ffffff';
                        g.beginPath();
                        g.arc(0, -25, 5, 0, 2 * Math.PI);
                        g.fill();
                    }
                    done(canvas.toDataURL('image/png').split(',')[1]);
                });
                m.triggerRepaint();
            });
        };
        document.addEventListener('keydown', function (e) { if (e.key === 'Escape') CefSharp.PostMessage('$close'); });
        if ($pickable) m.on('contextmenu', function (e) {
            window.appPin(e.lngLat);
            CefSharp.PostMessage('$pick' + e.lngLat.lat.toFixed(6) + ',' + e.lngLat.lng.toFixed(6));
        });
    }
    // Chỉ cần kiểu bản đồ đã nạp là đưa tới điểm cần xem ngay, không chờ vẽ xong vị trí mặc định của trang.
    var timer = setInterval(function () {
        var m = typeof map !== 'undefined' && map && map.jumpTo ? map : null;
        var styled = false;
        try { styled = !!(m && m.getStyle()); } catch (e) { }
        if (styled) {
            clearInterval(timer);
            prepare(m);
            // camera minh họa có thể được trang thêm sau: gỡ ngay khi xuất hiện
            function removeDemo() {
                document.querySelectorAll('.maplibregl-marker').forEach(function (e) {
                    if (e.textContent.indexOf('📹') >= 0) e.remove();
                });
            }
            removeDemo();
            new MutationObserver(removeDemo).observe(m.getContainer(), { childList: true, subtree: true });
            resolve(true);
        } else if (++tries > 300) {
            clearInterval(timer);
            resolve(false);
        }
    }, 50);
});";
    }
}
