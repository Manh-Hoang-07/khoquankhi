using System;
using System.Collections.Generic;
using System.Globalization;
using GMap.NET;
using Newtonsoft.Json;

namespace STM_KhaiThac_AnNinh.Core.Maps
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

        /// <summary>Đầu tin nhắn trang gửi về khi bấm đúp vào một điểm hành trình: "open:index".</summary>
        public const string OpenPrefix = "open:";

        /// <summary>Đầu tin nhắn trang gửi về khi khoanh vùng camera (Shift + kéo chuột trái): "area:index,index".</summary>
        public const string AreaPrefix = "area:";

        /// <summary>Vẽ các camera (thay các camera đang có); fit: thu phóng cho vừa, ngược lại giữ nguyên khung nhìn.</summary>
        public static string CamerasScript(IList<CameraPoint> points, bool fit)
        {
            return "return window.appCameras(" + JsonConvert.SerializeObject(points) + ", " + (fit ? "true" : "false") + ");";
        }

        /// <summary>Bật/tắt khoanh vùng camera bằng Shift + kéo chuột trái.</summary>
        public static string AreaSelectScript(bool enabled)
        {
            return "return window.appAreaSelect(" + (enabled ? "true" : "false") + ");";
        }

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
                .Replace("$close", CloseMessage).Replace("$pick", PickPrefix).Replace("$open", OpenPrefix).Replace("$area", AreaPrefix);
        }

        /// <summary>Vẽ hành trình lên bản đồ (thay hành trình đang có).</summary>
        public static string TrackScript(IList<TrackPoint> points, int active)
        {
            return "return window.appTrack(" + JsonConvert.SerializeObject(points) + ", " + active.ToString(CultureInfo.InvariantCulture) + ");";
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
            // ghim nằm đè lên icon camera ở cùng tọa độ: bấm đúp vào ghim cũng mở camera đó
            if (pin) pin.getElement().addEventListener('dblclick', function (e) {
                var at = pin && pin.getLngLat();
                var camera = at && cameras.filter(function (p) { return Math.abs(p.lng - at.lng) < 1e-7 && Math.abs(p.lat - at.lat) < 1e-7; })[0];
                if (!camera) return;
                e.stopPropagation();
                CefSharp.PostMessage('$open' + camera.index);
            });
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
        // ----- hành trình -----
        var trackMarkers = [], trackKey = '';
        window.appTrack = function (points, active) {
            m.resize();
            window.appPin(null);
            trackMarkers.forEach(function (t) { t.remove(); });
            trackMarkers = [];
            function add(marker) { trackMarkers.push(marker.addTo(m)); return marker; }
            function el(tag, style, text) {
                var e = document.createElement(tag);
                e.style.cssText = style;
                if (text) e.textContent = text;
                return e;
            }

            var line = { type: 'Feature', geometry: { type: 'LineString', coordinates: points.map(function (p) { return [p.lng, p.lat]; }) } };
            if (m.getSource('track')) m.getSource('track').setData(line);
            else {
                m.addSource('track', { type: 'geojson', data: line });
                m.addLayer({ id: 'track', type: 'line', source: 'track', layout: { 'line-cap': 'round', 'line-join': 'round' },
                    paint: { 'line-color': '#00008b', 'line-width': 4 } });
            }

            // mũi tên chỉ hướng ở giữa mỗi đoạn
            for (var i = 1; i < points.length; i++) {
                var a = maplibregl.MercatorCoordinate.fromLngLat([points[i - 1].lng, points[i - 1].lat]);
                var b = maplibregl.MercatorCoordinate.fromLngLat([points[i].lng, points[i].lat]);
                if (a.x === b.x && a.y === b.y) continue;
                var middle = new maplibregl.MercatorCoordinate((a.x + b.x) / 2, (a.y + b.y) / 2).toLngLat();
                var arrow = el('div', 'width:0;height:0;border-left:8px solid transparent;border-right:8px solid transparent;border-bottom:15px solid #00008b;');
                add(new maplibregl.Marker({ element: arrow, rotationAlignment: 'map',
                    rotation: Math.atan2(b.x - a.x, a.y - b.y) * 180 / Math.PI }).setLngLat(middle));
            }

            // các sự kiện cùng tọa độ gộp vào một điểm
            var places = {}, order = [];
            points.forEach(function (p) {
                var key = p.lat + ',' + p.lng;
                if (!places[key]) { places[key] = []; order.push(key); }
                places[key].push(p);
            });
            order.forEach(function (key) {
                var list = places[key], chosen = list.filter(function (p) { return p.index === active; })[0];
                var label = list.map(function (p) { return p.number; });
                if (label.length > 4) label = label.slice(0, 3).concat('…');
                var badge = el('div', 'min-width:26px;height:26px;padding:0 5px;border-radius:13px;box-sizing:border-box;cursor:pointer;'
                    + 'border:2px solid #fff;box-shadow:0 1px 4px rgba(0,0,0,.5);color:#fff;font:bold 12px/22px Segoe UI,sans-serif;text-align:center;'
                    + 'background:' + (chosen ? '#e53935' : '#1565c0'), label.join(', '));

                var box = el('div', 'color:#1f2937;font:12px Segoe UI,sans-serif;max-height:180px;overflow:auto;');
                list.forEach(function (p) {
                    var row = el('div', 'padding:2px 0;cursor:pointer;');
                    row.appendChild(el('div', 'font-weight:600;', p.title));
                    row.appendChild(el('div', '', p.detail));
                    row.ondblclick = function () { CefSharp.PostMessage('$open' + p.index); };
                    box.appendChild(row);
                });
                var popup = new maplibregl.Popup({ offset: 16, closeButton: false, closeOnClick: false }).setDOMContent(box);
                var position = [list[0].lng, list[0].lat], pinned = !!chosen;
                function open() { if (!popup.isOpen()) { popup.setLngLat(position).addTo(m); trackMarkers.push(popup); } }
                badge.onmouseenter = open;
                badge.onmouseleave = function () { if (!pinned) popup.remove(); };
                badge.onclick = function (e) { e.stopPropagation(); pinned = !pinned; if (pinned) open(); else popup.remove(); };
                badge.ondblclick = function (e) {
                    e.stopPropagation();
                    CefSharp.PostMessage('$open' + (chosen || list[0]).index);
                };
                var marker = add(new maplibregl.Marker({ element: badge }).setLngLat(position));
                if (chosen) { marker.getElement().style.zIndex = 2; open(); }
            });

            // hành trình mới thì thu phóng cho vừa; chỉ đổi điểm đang chọn thì đưa nó ra giữa
            var newKey = JSON.stringify(points.map(function (p) { return [p.lat, p.lng, p.number]; }));
            var activePoint = points.filter(function (p) { return p.index === active; })[0];
            if (activePoint) m.jumpTo({ center: [activePoint.lng, activePoint.lat], zoom: newKey === trackKey ? m.getZoom() : 16 });
            else if (points.length) {
                var bounds = new maplibregl.LngLatBounds();
                points.forEach(function (p) { bounds.extend([p.lng, p.lat]); });
                m.fitBounds(bounds, { padding: 60, maxZoom: 16, animate: false });
            }
            trackKey = newKey;

            return new Promise(function (done) {
                var n = 0, wait = setInterval(function () {
                    if (m.loaded() || ++n > 100) { clearInterval(wait); done(true); }
                }, 50);
            });
        };
        // ----- camera -----
        var cameras = [], cameraMarkers = [], areaSelect = false;
        window.appAreaSelect = function (on) {
            areaSelect = on;
            if (on) m.boxZoom.disable(); else m.boxZoom.enable();
            return true;
        };
        window.appCameras = function (points, fit) {
            m.resize();
            window.appPin(null);
            cameraMarkers.forEach(function (t) { t.remove(); });
            cameraMarkers = [];
            cameras = points;
            function el(tag, style, text) {
                var e = document.createElement(tag);
                e.style.cssText = style;
                if (text) e.textContent = text;
                return e;
            }
            function add(marker) { cameraMarkers.push(marker.addTo(m)); }

            [[111.6033, 16.5369, 'Quần đảo Hoàng Sa\n(Đà Nẵng, Việt Nam)'], [111.92, 8.63, 'Quần đảo Trường Sa\n(Khánh Hòa, Việt Nam)']].forEach(function (island) {
                var box = el('div', 'display:flex;flex-direction:column;align-items:center;pointer-events:none;');
                box.appendChild(el('div', 'background:rgba(230,20,20,.88);color:#ff0;border:2px solid #ff0;border-radius:6px;padding:3px 8px;'
                    + 'font:bold 11px Arial,sans-serif;text-align:center;white-space:pre;', island[2]));
                box.appendChild(el('div', 'width:12px;height:12px;border-radius:6px;background:#e53935;border:2px solid #fff;margin-top:3px;'));
                add(new maplibregl.Marker({ element: box, anchor: 'bottom', offset: [0, 7] }).setLngLat([island[0], island[1]]));
            });

            points.forEach(function (p) {
                var icon = el('img', 'cursor:pointer;');
                icon.src = p.icon;
                icon.title = p.title;
                icon.draggable = false;
                icon.ondblclick = function (e) { e.stopPropagation(); CefSharp.PostMessage('$open' + p.index); };
                add(new maplibregl.Marker({ element: icon, anchor: 'bottom' }).setLngLat([p.lng, p.lat]));
            });

            if (fit && points.length) {
                var bounds = new maplibregl.LngLatBounds();
                points.forEach(function (p) { bounds.extend([p.lng, p.lat]); });
                m.fitBounds(bounds, { padding: 80, maxZoom: 15, animate: false });
            } else if (fit) m.jumpTo({ center: [106.1946, 21.2731], zoom: 12 });

            return new Promise(function (done) {
                var n = 0, wait = setInterval(function () {
                    if (m.loaded() || ++n > 100) { clearInterval(wait); done(true); }
                }, 50);
            });
        };
        m.getContainer().addEventListener('mousedown', function (e) {
            if (!areaSelect || !e.shiftKey || e.button !== 0) return;
            e.stopPropagation();
            e.preventDefault();
            var frame = m.getContainer().getBoundingClientRect();
            var x0 = e.clientX - frame.left, y0 = e.clientY - frame.top, x1 = x0, y1 = y0;
            var box = document.createElement('div');
            box.style.cssText = 'position:absolute;z-index:10;pointer-events:none;border:1px solid #4169e1;background:rgba(65,105,225,.15);';
            m.getContainer().appendChild(box);
            function move(ev) {
                x1 = ev.clientX - frame.left; y1 = ev.clientY - frame.top;
                box.style.left = Math.min(x0, x1) + 'px'; box.style.top = Math.min(y0, y1) + 'px';
                box.style.width = Math.abs(x1 - x0) + 'px'; box.style.height = Math.abs(y1 - y0) + 'px';
            }
            function up(ev) {
                document.removeEventListener('mousemove', move, true);
                document.removeEventListener('mouseup', up, true);
                move(ev);
                box.remove();
                var found = cameras.filter(function (p) {
                    var q = m.project([p.lng, p.lat]);
                    return q.x >= Math.min(x0, x1) && q.x <= Math.max(x0, x1) && q.y >= Math.min(y0, y1) && q.y <= Math.max(y0, y1);
                }).map(function (p) { return p.index; });
                if (found.length) CefSharp.PostMessage('$area' + found.join(','));
            }
            document.addEventListener('mousemove', move, true);
            document.addEventListener('mouseup', up, true);
        }, true);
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
